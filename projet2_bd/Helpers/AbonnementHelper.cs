using System;
using System.Linq;

namespace WindowsFormsApp1
{

    public static class AbonnementHelper
    {

        public static bool EstAbonnementActif(LaBaseDataContext db, string idAbonnement)
        {
            int annee = DateTime.Today.Year;

            bool abonneCetteAnnee = (from a in db.Abonnements
                                     where a.Id == idAbonnement && a.DateAbonnement.Year == annee
                                     select a).Any();

            bool reabonneCetteAnnee = (from r in db.Reabonnements
                                       where r.IdAbonnement == idAbonnement && r.DateRenouvellement.Year == annee
                                       select r).Any();

            return abonneCetteAnnee || reabonneCetteAnnee;
        }
    }
}
