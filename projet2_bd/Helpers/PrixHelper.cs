using System;
using System.Linq;

namespace WindowsFormsApp1
{

    public static class PrixHelper
    {
   
        public static PrixDepensesAbonnement GetPrixCourant(LaBaseDataContext db, int noTypeAbonnement, int annee)
        {
            return (from p in db.PrixDepensesAbonnements
                    where p.NoTypeAbonnement == noTypeAbonnement && p.Annee <= annee
                    orderby p.Annee descending
                    select p).FirstOrDefault();
        }

        public static PrixDepensesAbonnement GetPrixCourant(LaBaseDataContext db, int noTypeAbonnement)
        {
            return GetPrixCourant(db, noTypeAbonnement, DateTime.Today.Year);
        }

        public static bool PrixModifiablesCetteAnnee(LaBaseDataContext db)
        {
            int annee = DateTime.Today.Year;
            var prixDeCetteAnnee = from p in db.PrixDepensesAbonnements
                                   where p.Annee == annee
                                   select p;
            return !prixDeCetteAnnee.Any();
        }
    }
}
