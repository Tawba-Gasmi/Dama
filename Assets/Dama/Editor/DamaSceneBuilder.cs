using Dama.View;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Dama.EditorTools
{
    /// <summary>
    /// Menu « Dama > Construire la scène » : crée le jeu de règles, les matériaux et la scène complète
    /// (lumière, caméra, plateau, scripts reliés, interface), puis l'ajoute aux Build Profiles.
    /// Le relancer reconstruit la scène proprement.
    /// </summary>
    public static class DamaSceneBuilder
    {
        private const string Root = "Assets/Dama";
        private const string DataFolder = Root + "/Data";
        private const string MaterialsFolder = Root + "/Materials";
        private const string ScenesFolder = Root + "/Scenes";
        private const string RulesPath = DataFolder + "/RegleMarocaine.asset";
        private const string ScenePath = ScenesFolder + "/Dama.unity";

        private static Font _font;

        [MenuItem("Dama/Construire la scène", priority = 0)]
        public static void BuildScene()
        {
            if (EditorApplication.isPlaying)
            {
                EditorUtility.DisplayDialog("Dama", "Quitte le mode Play avant de construire la scène.", "OK");
                return;
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            // La nouvelle scène est créée AVANT de charger les assets : NewScene décharge les assets
            // non modifiés déjà chargés, ce qui laissait la référence au jeu de règles vide.
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            EnsureFolder(Root, "Data");
            EnsureFolder(Root, "Materials");
            EnsureFolder(Root, "Scenes");

            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            RuleSetAsset rules = LoadOrCreateRules();

            // Matériaux
            Material lightSquare = MakeMaterial("CaseClaire", new Color(0.93f, 0.84f, 0.68f), 0.2f);
            Material darkSquare = MakeMaterial("CaseFoncee", new Color(0.45f, 0.27f, 0.15f), 0.25f);
            Material frame = MakeMaterial("Cadre", new Color(0.22f, 0.12f, 0.06f), 0.4f);
            Material whitePiece = MakeMaterial("PionBlanc", new Color(0.96f, 0.94f, 0.88f), 0.6f);
            Material blackPiece = MakeMaterial("PionNoir", new Color(0.12f, 0.1f, 0.1f), 0.6f);
            Material crown = MakeMaterial("Couronne", new Color(0.95f, 0.75f, 0.2f), 0.8f, metallic: 0.8f);
            Material movable = MakeMaterial("EclairageJouable", new Color(0.55f, 0.42f, 0.2f), 0.3f);
            Material selected = MakeMaterial("EclairageSelection", new Color(0.95f, 0.75f, 0.15f), 0.3f);
            Material target = MakeMaterial("EclairageArrivee", new Color(0.25f, 0.75f, 0.3f), 0.3f);
            Material lastMove = MakeMaterial("EclairageDernierCoup", new Color(0.35f, 0.45f, 0.65f), 0.3f);

            // Lumière
            var lightGo = new GameObject("Lumière");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
            light.shadows = LightShadows.Soft;
            lightGo.transform.rotation = Quaternion.Euler(55f, -30f, 0f);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.45f, 0.45f, 0.5f);

            // Plateau
            var boardGo = new GameObject("Plateau");
            var boardView = boardGo.AddComponent<BoardView>();

            // Caméra
            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.1f, 0.11f, 0.14f);
            cam.fieldOfView = 45f;
            camGo.AddComponent<AudioListener>();
            var boardCamera = camGo.AddComponent<BoardCamera>();
            camGo.transform.SetPositionAndRotation(new Vector3(2f, 11f, -6.5f), Quaternion.Euler(60f, 0f, 0f));

            // Partie : contrôleur, joueur humain, ordinateur, raccourcis
            var gameGo = new GameObject("Partie");
            var controller = gameGo.AddComponent<GameController>();
            var ai = gameGo.AddComponent<AiController>();
            var click = gameGo.AddComponent<SquareClick>();
            var selection = gameGo.AddComponent<SelectionController>();
            var shortcuts = gameGo.AddComponent<KeyboardShortcuts>();
            gameGo.AddComponent<FrameRateSwitcher>();

            // Interface
            var hud = BuildUi(out Text turn, out Text status, out Text count, out Text moves,
                              out Button undo, out Button newGame, out Toggle aiToggle);

            // Liaisons (comme un glisser-déposer dans l'Inspector)
            Wire(controller, "rules", rules);
            Wire(controller, "ai", ai);

            Wire(boardView, "controller", controller);
            Wire(boardView, "lightSquare", lightSquare);
            Wire(boardView, "darkSquare", darkSquare);
            Wire(boardView, "whitePiece", whitePiece);
            Wire(boardView, "blackPiece", blackPiece);
            Wire(boardView, "crownMaterial", crown);
            Wire(boardView, "frameMaterial", frame);

            Wire(boardCamera, "rules", rules);
            Wire(boardCamera, "board", boardGo.transform);

            Wire(ai, "controller", controller);
            Wire(ai, "boardView", boardView);

            Wire(click, "viewCamera", cam);

            Wire(selection, "controller", controller);
            Wire(selection, "boardView", boardView);
            Wire(selection, "squareClick", click);
            Wire(selection, "ai", ai);
            Wire(selection, "movableMaterial", movable);
            Wire(selection, "selectedMaterial", selected);
            Wire(selection, "targetMaterial", target);
            Wire(selection, "lastMoveMaterial", lastMove);

            Wire(shortcuts, "controller", controller);

            Wire(hud, "controller", controller);
            Wire(hud, "ai", ai);
            Wire(hud, "turnText", turn);
            Wire(hud, "statusText", status);
            Wire(hud, "countText", count);
            Wire(hud, "movesText", moves);
            Wire(hud, "undoButton", undo);
            Wire(hud, "newGameButton", newGame);
            Wire(hud, "aiToggle", aiToggle);

            EditorSceneManager.SaveScene(scene, ScenePath);
            AddSceneToBuild(ScenePath);
            AssetDatabase.SaveAssets();

            Debug.Log($"[Dama] Scène construite et enregistrée dans {ScenePath}. Appuie sur Play !");
            Selection.activeObject = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);
        }

        [MenuItem("Dama/Ouvrir le jeu de règles", priority = 20)]
        public static void SelectRules()
        {
            Selection.activeObject = LoadOrCreateRules();
            EditorGUIUtility.PingObject(Selection.activeObject);
        }

        // ---------- Interface ----------

        private static HudView BuildUi(out Text turn, out Text status, out Text count, out Text moves,
                                       out Button undo, out Button newGame, out Toggle aiToggle)
        {
            var canvasGo = new GameObject("Interface");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();
            var hud = canvasGo.AddComponent<HudView>();

            // Panneau à droite
            var panel = NewUi("Panneau", canvasGo.transform);
            var rt = panel.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(1f, 0f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(1f, 0.5f);
            rt.sizeDelta = new Vector2(460f, -40f);
            rt.anchoredPosition = new Vector2(-20f, 0f);
            panel.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.55f);
            var layout = panel.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(24, 24, 20, 20);
            layout.spacing = 10f;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            NewText("Titre", panel.transform, "DAMA", 48, FontStyle.Bold, 60f, new Color(0.95f, 0.75f, 0.2f));
            turn = NewText("Tour", panel.transform, "Au tour des Blancs", 32, FontStyle.Bold, 44f, Color.white);
            status = NewText("Message", panel.transform, "", 22, FontStyle.Italic, 60f, new Color(0.85f, 0.9f, 1f));
            count = NewText("Compteur", panel.transform, "", 24, FontStyle.Normal, 32f, Color.white);

            var row = NewUi("Boutons", panel.transform);
            row.AddComponent<LayoutElement>().preferredHeight = 56f;
            var h = row.AddComponent<HorizontalLayoutGroup>();
            h.spacing = 12f;
            h.childControlWidth = true;
            h.childControlHeight = true;
            h.childForceExpandWidth = true;
            undo = NewButton("Annuler", row.transform, "Annuler (U)");
            newGame = NewButton("NouvellePartie", row.transform, "Nouvelle partie (N)");

            aiToggle = NewToggle(panel.transform, "Jouer contre l'ordinateur (Noirs)");

            NewText("TitreCoups", panel.transform, "Coups joués", 26, FontStyle.Bold, 36f, new Color(0.95f, 0.75f, 0.2f));
            moves = NewText("ListeCoups", panel.transform, "(aucun coup)", 22, FontStyle.Normal, 0f, Color.white);
            moves.GetComponent<LayoutElement>().flexibleHeight = 1f;
            moves.alignment = TextAnchor.UpperLeft;
            moves.verticalOverflow = VerticalWrapMode.Truncate;

            NewText("Aide", panel.transform,
                "Clic : choisir une pièce puis une case verte\nU / Ctrl+Z : annuler · N : nouvelle partie\nF1 / F2 / F3 : 30 / 144 / sans limite i/s",
                18, FontStyle.Normal, 76f, new Color(1f, 1f, 1f, 0.7f));

            var eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<InputSystemUIInputModule>();

            return hud;
        }

        private static GameObject NewUi(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go;
        }

        private static Text NewText(string name, Transform parent, string content, int size, FontStyle style, float height, Color color)
        {
            var go = NewUi(name, parent);
            var text = go.AddComponent<Text>();
            text.font = _font;
            text.text = content;
            text.fontSize = size;
            text.fontStyle = style;
            text.color = color;
            text.alignment = TextAnchor.MiddleLeft;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            var le = go.AddComponent<LayoutElement>();
            if (height > 0f) le.preferredHeight = height;
            return text;
        }

        private static Button NewButton(string name, Transform parent, string label)
        {
            var go = NewUi(name, parent);
            var image = go.AddComponent<Image>();
            image.color = new Color(0.45f, 0.27f, 0.15f);
            var button = go.AddComponent<Button>();
            var colors = button.colors;
            colors.highlightedColor = new Color(1.2f, 1.2f, 1.2f);
            colors.pressedColor = new Color(0.8f, 0.8f, 0.8f);
            colors.disabledColor = new Color(0.5f, 0.5f, 0.5f, 0.6f);
            button.colors = colors;

            Text text = NewText("Texte", go.transform, label, 22, FontStyle.Bold, 0f, Color.white);
            text.alignment = TextAnchor.MiddleCenter;
            Stretch(text.rectTransform);
            return button;
        }

        private static Toggle NewToggle(Transform parent, string label)
        {
            var go = NewUi("ContreOrdinateur", parent);
            go.AddComponent<LayoutElement>().preferredHeight = 40f;
            var toggle = go.AddComponent<Toggle>();

            var box = NewUi("Case", go.transform);
            var boxRt = box.GetComponent<RectTransform>();
            boxRt.anchorMin = boxRt.anchorMax = new Vector2(0f, 0.5f);
            boxRt.pivot = new Vector2(0f, 0.5f);
            boxRt.sizeDelta = new Vector2(32f, 32f);
            var boxImage = box.AddComponent<Image>();
            boxImage.color = Color.white;

            var check = NewUi("Coche", box.transform);
            var checkRt = check.GetComponent<RectTransform>();
            checkRt.anchorMin = Vector2.zero;
            checkRt.anchorMax = Vector2.one;
            checkRt.offsetMin = new Vector2(6f, 6f);
            checkRt.offsetMax = new Vector2(-6f, -6f);
            var checkImage = check.AddComponent<Image>();
            checkImage.color = new Color(0.25f, 0.75f, 0.3f);

            Text text = NewText("Texte", go.transform, label, 22, FontStyle.Normal, 0f, Color.white);
            var textRt = text.rectTransform;
            textRt.anchorMin = Vector2.zero;
            textRt.anchorMax = Vector2.one;
            textRt.offsetMin = new Vector2(44f, 0f);
            textRt.offsetMax = Vector2.zero;
            Object.DestroyImmediate(text.GetComponent<LayoutElement>());

            toggle.targetGraphic = boxImage;
            toggle.graphic = checkImage;
            toggle.isOn = false;
            return toggle;
        }

        private static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        // ---------- Ressources ----------

        private static RuleSetAsset LoadOrCreateRules()
        {
            var rules = AssetDatabase.LoadAssetAtPath<RuleSetAsset>(RulesPath);
            if (rules != null) return rules;

            EnsureFolder(Root, "Data");
            rules = ScriptableObject.CreateInstance<RuleSetAsset>();
            AssetDatabase.CreateAsset(rules, RulesPath);
            return rules;
        }

        private static Material MakeMaterial(string name, Color color, float smoothness, float metallic = 0f)
        {
            string path = $"{MaterialsFolder}/{name}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            Shader shader = GraphicsSettings.currentRenderPipeline != null
                ? Shader.Find("Universal Render Pipeline/Lit")
                : Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Standard");

            if (mat == null)
            {
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }
            else
            {
                mat.shader = shader;
            }

            mat.color = color;
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
            if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", smoothness);
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", metallic);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static void Wire(Object target, string field, Object value)
        {
            if (value == null)
            {
                Debug.LogError($"[Dama] Valeur vide pour « {field} » sur {target.GetType().Name} : la scène est incomplète.");
                return;
            }
            var so = new SerializedObject(target);
            SerializedProperty prop = so.FindProperty(field);
            if (prop == null)
            {
                Debug.LogError($"[Dama] Champ « {field} » introuvable sur {target.GetType().Name}.");
                return;
            }
            prop.objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void EnsureFolder(string parent, string child)
        {
            if (!AssetDatabase.IsValidFolder($"{parent}/{child}"))
                AssetDatabase.CreateFolder(parent, child);
        }

        private static void AddSceneToBuild(string path)
        {
            var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            scenes.RemoveAll(s => s.path == path);
            scenes.Insert(0, new EditorBuildSettingsScene(path, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
