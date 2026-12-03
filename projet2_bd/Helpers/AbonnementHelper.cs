using System;
using System.Linq;

namespace WindowsFormsApp1
{

    public static class AbonnementHelper
    {

        public static bool EstAbonnementActif(LaBaseDataContext db, string idAbonnement)
        {
            int annee = DateTime.Today.Year;

            bool abonneCetteAnnee = db.Abonnements
                .Any(a => a.Id == idAbonnement && a.DateAbonnement.Year == annee);

            bool reabonneCetteAnnee = db.Reabonnements
                .Any(r => r.IdAbonnement == idAbonnement && r.DateRenouvellement.Year == annee);

            return abonneCetteAnnee || reabonneCetteAnnee;
        }
    }
}
