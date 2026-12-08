using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace Travail_Pratique2
{
    public partial class Form1 : Form
    {
        private Action<string> afficherStatut;

        // Position de départ dans la table
        private int decalage = 0;

        // Nombre d'enregistrements affichés
        private const int tailleBloc = 10000;

        public Form1()
        {
            InitializeComponent();
            afficherStatut = AfficherStatut;

        }
        private void AfficherStatut(string message)
        {

            lbMessage.Text = message;

        }

        private void ChargerEmployes()
        {
            using (var context = new PostgreSQLDbContext())
            {
                var total = context.Employes.Count();

                var employes = context.Employes
                    .OrderBy(e => e.id_employe)
                    .Skip(decalage)
                    .Take(tailleBloc)
                    .ToList();

                dgvDonnee.DataSource = null;
                dgvDonnee.DataSource = employes;
            }
        }

        private void button12_Click(object sender, EventArgs e)
        {
            try
            {
                using (var context = new PostgreSQLDbContext())
                {
                    context.Database.OpenConnection();
                    context.Database.CloseConnection();
                }

                MessageBox.Show("Connexion Réussi");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur de connexion" + ex.Message);
            }

            btnTestConnexion.Enabled = false;
        }

        private async void btnEmployes_Click(object sender, EventArgs e)
        {

            using (var context = new PostgreSQLDbContext())
            // Crée un contexte Entity Framework Core pour accéder à la base de données.
            {
                afficherStatut("Téléchargement des données en cours");
                var employes = await context.Employes
                    .Take(10000)
                    .ToListAsync();

                dgvDonnee.DataSource = null;

                dgvDonnee.DataSource = employes;

                afficherStatut("Téléchargement terminé ( " + employes.Count + " ) données" + " trouvées");

            }
        }


        private async void btnDepartements_Click(object sender, EventArgs e)
        {
            afficherStatut("Téléchargement des données en cours");
            using (var context = new PostgreSQLDbContext())
            // Crée un contexte Entity Framework Core pour accéder à la base de données.
            {

                var departements = await context.Departements
                    .Take(10000)
                    .ToListAsync();

                dgvDonnee.DataSource = null;

                dgvDonnee.DataSource = departements;

                afficherStatut("Téléchargement terminé ( " + departements.Count + " ) données" + " trouvées");

            }

        }

        private async void btnProjets_Click(object sender, EventArgs e)
        {
            afficherStatut("Téléchargement des données en cours");
            using (var context = new PostgreSQLDbContext())
            // Crée un contexte Entity Framework Core pour accéder à la base de données.
            {

                var projets = await context.Projets
                    .Take(10000)
                    .ToListAsync();

                dgvDonnee.DataSource = null;

                dgvDonnee.DataSource = projets;
                afficherStatut("Téléchargement terminé ( " + projets.Count + " ) données" + " trouvées");
            }

        }

        private async void btnRoles_Click(object sender, EventArgs e)
        {
            afficherStatut("Téléchargement des données en cours");
            using (var context = new PostgreSQLDbContext())
            // Crée un contexte Entity Framework Core pour accéder à la base de données.
            {

                var roles = await context.Roles
                    .Take(10000)
                    .ToListAsync();

                dgvDonnee.DataSource = null;

                dgvDonnee.DataSource = roles;
                afficherStatut("Téléchargement terminé ( " + roles.Count + " ) données" + " trouvées");
            }

        }

        private async void btnEmployesProjets_Click(object sender, EventArgs e)
        {
            afficherStatut("Téléchargement des données en cours");
            using (var context = new PostgreSQLDbContext())
            // Crée un contexte Entity Framework Core pour accéder à la base de données.
            {

                var employesProjets = await context.Employes_Projets
                    .Take(10000)
                    .ToListAsync();

                dgvDonnee.DataSource = null;

                dgvDonnee.DataSource = employesProjets;
                afficherStatut("Téléchargement terminé ( " + employesProjets.Count + " ) données" + " trouvées");
            }
        }

        private async void btnEmployesDepartements_Click(object sender, EventArgs e)
        {
            afficherStatut("Téléchargement des données en cours");
            using (var context = new PostgreSQLDbContext())
            // Crée un contexte Entity Framework Core pour accéder à la base de données.
            {
                var employesDepartement = await context.Employes
                    .Include(ep => ep.departement)
                    .Take(10000)
                    .ToListAsync();

                dgvDonnee.DataSource = null;

                dgvDonnee.DataSource = employesDepartement;
                afficherStatut("Téléchargement terminé ( " + employesDepartement.Count + " ) données" + " trouvées");

            }

        }

        private async void btnrelationEmployesProjets_Click(object sender, EventArgs e)
        {
            afficherStatut("Téléchargement des données en cours");
            using (var context = new PostgreSQLDbContext())
            // Crée un contexte Entity Framework Core pour accéder à la base de données.
            {
                var employeProjet = await context.Employes

                    .Include(ep => ep.Employes_Projets)
                    .ThenInclude(ep => ep.projet)
                    .SelectMany(e => e.Employes_Projets.Select(ep => new     //selectMany permet de parcourir les associations de chaque employé
                    {                                                        //Le select permet de choisir directement les ionformations à récupérer.
                        e.id_employe,
                        e.prenom,
                        e.nom,
                        ep.projet.nom_projet,
                        ep.projet.date_debut,
                        ep.projet.date_fin
                    }))
                    .Take(10000)
                    .ToListAsync();

                dgvDonnee.DataSource = null;

                dgvDonnee.DataSource = employeProjet;
                afficherStatut("Téléchargement terminé ( " + employeProjet.Count + " ) données" + " trouvées");

            }
        }

        private async void btnEmployesRoles_Click(object sender, EventArgs e)
        {
            afficherStatut("Téléchargement des données en cours");
            using (var context = new PostgreSQLDbContext())
            // Crée un contexte Entity Framework Core pour accéder à la base de données.
            {
                var employeRoles = await context.Employes

                    .Include(ep => ep.Employes_Projets)
                    .ThenInclude(er => er.role)
                    .SelectMany(e => e.Employes_Projets.Select(er => new
                    {
                        e.id_employe,
                        e.prenom,
                        e.nom,
                        er.role.id_role,
                        er.role.nom_role,

                    }))
                    .Take(10000)
                    .ToListAsync();

                dgvDonnee.DataSource = null;

                dgvDonnee.DataSource = employeRoles;
                afficherStatut("Téléchargement terminé ( " + employeRoles.Count + " ) données" + " trouvées");
            }
        }

        private void btnPrecedent_Click(object sender, EventArgs e)
        {
            if (decalage > 0)
            {
                decalage--;
                ChargerEmployes();
            }
        }

        private void btnSuivant_Click(object sender, EventArgs e)
        {
            using (var context = new PostgreSQLDbContext())
            {
                int total = context.Employes.Count();

                if (decalage < total - tailleBloc)
                {
                    decalage++;
                    ChargerEmployes();
                }
            }
        }

        private void btnPrecedents_Click(object sender, EventArgs e)
        {
            decalage -= tailleBloc;

            if (decalage < 0)
                decalage = 0;

            ChargerEmployes();
        }

        private void btnSuivants_Click(object sender, EventArgs e)
        {
            using (var context = new PostgreSQLDbContext())
            {
                int total = context.Employes.Count();

                if (decalage + tailleBloc < total)
                {
                    decalage += tailleBloc;

                    if (decalage + tailleBloc > total)
                        decalage = Math.Max(0, total - tailleBloc);

                    ChargerEmployes();
                }
            }
        }

        private void btnBlocPrecedent_Click(object sender, EventArgs e)
        {
            decalage = 0;

            ChargerEmployes();
        }

        private void btnBlocSuivant_Click(object sender, EventArgs e)
        {
            using (var context = new PostgreSQLDbContext())
            {
                int total = context.Employes.Count();

                decalage = Math.Max(0, total - tailleBloc);

                ChargerEmployes();
            }
        }
    }
}
