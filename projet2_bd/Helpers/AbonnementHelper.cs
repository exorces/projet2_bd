using System;
using System.Linq;

namespace WindowsFormsApp1
{
    /// <summary>
    /// Partagé : utilisé par l'inscription d'une partie (C) et d'une dépense (A).
    /// (Owned by Person B — keep this signature if you rewrite it.)
    /// </summary>
    public static class AbonnementHelper
    {
        /// <summary>
        /// Un abonnement est actif s'il a été pris ou renouvelé pendant l'année en cours.
        /// Ex. : en 2026, sans abonnement ni réabonnement en 2026 =&gt; désabonné.
        /// </summary>
        public static bool EstAbonnementActif(GolfDataContext db, string idAbonnement)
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
