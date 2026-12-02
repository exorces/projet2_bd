using System;
using System.Linq;

namespace WindowsFormsApp1
{
    /// <summary>
    /// Prix et dépenses obligatoires des types d'abonnement (Personne C).
    /// </summary>
    public static class PrixHelper
    {
        /// <summary>
        /// Prix courant d'un type pour une année : la ligne la plus récente
        /// dont l'année est &lt;= annee. Null si aucune.
        /// </summary>
        public static PrixDepensesAbonnement GetPrixCourant(GolfDataContext db, int noTypeAbonnement, int annee)
        {
            return (from p in db.PrixDepensesAbonnements
                    where p.NoTypeAbonnement == noTypeAbonnement && p.Annee <= annee
                    orderby p.Annee descending
                    select p).FirstOrDefault();
        }

        /// <summary>Prix courant pour l'année en cours.</summary>
        public static PrixDepensesAbonnement GetPrixCourant(GolfDataContext db, int noTypeAbonnement)
        {
            return GetPrixCourant(db, noTypeAbonnement, DateTime.Today.Year);
        }

        /// <summary>
        /// Les prix ne peuvent être modifiés qu'une fois par année :
        /// vrai s'il n'y a encore aucune ligne pour l'année en cours.
        /// </summary>
        public static bool PrixModifiablesCetteAnnee(GolfDataContext db)
        {
            int annee = DateTime.Today.Year;
            return !db.PrixDepensesAbonnements.Any(p => p.Annee == annee);
        }
    }
}
