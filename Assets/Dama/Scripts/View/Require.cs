using UnityEngine;

namespace Dama.View
{
    /// <summary>Échouer bruyamment (section 2.15) : vérifie une référence de l'Inspector et nomme l'objet et le champ.</summary>
    public static class Require
    {
        /// <returns>true si la référence est présente.</returns>
        public static bool Field(Object owner, Object value, string fieldName)
        {
            if (value != null) return true;
            Debug.LogError($"[{owner.GetType().Name}] Le champ « {fieldName} » est vide sur l'objet « {owner.name} ». " +
                           "Remplis-le dans l'Inspector (ou relance Dama > Construire la scène).", owner);
            return false;
        }
    }
}
