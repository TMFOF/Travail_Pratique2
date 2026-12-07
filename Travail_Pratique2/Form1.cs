using Microsoft.EntityFrameworkCore;

namespace Travail_Pratique2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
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
        }

        private void btnEmployes_Click(object sender, EventArgs e)
        {
            using (var context = new PostgreSQLDbContext())
            // Crée un contexte Entity Framework Core pour accéder à la base de données.
            {
                var employes = context.Employes
                    .Take(10000)
                    .ToList();

                dgvDonnee.DataSource = null;

                dgvDonnee.DataSource = employes;

            }
        }

        private void btnDepartements_Click(object sender, EventArgs e)
        {
            using (var context = new PostgreSQLDbContext())
            // Crée un contexte Entity Framework Core pour accéder à la base de données.
            {

                var departements = context.Departements
                    .Take(10000)
                    .ToList();

                dgvDonnee.DataSource = null;

                dgvDonnee.DataSource = departements;

            }

        }

        private void btnProjets_Click(object sender, EventArgs e)
        {

            using (var context = new PostgreSQLDbContext())
            // Crée un contexte Entity Framework Core pour accéder à la base de données.
            {

                var projets = context.Projets
                    .Take(10000)
                    .ToList();

                dgvDonnee.DataSource = null;

                dgvDonnee.DataSource = projets;

            }

        }

        private void btnRoles_Click(object sender, EventArgs e)
        {
            using (var context = new PostgreSQLDbContext())
            // Crée un contexte Entity Framework Core pour accéder à la base de données.
            {

                var roles = context.Roles
                    .Take(10000)
                    .ToList();

                dgvDonnee.DataSource = null;

                dgvDonnee.DataSource = roles;

            }

        }

        private void btnEmployesProjets_Click(object sender, EventArgs e)
        {
            using (var context = new PostgreSQLDbContext())
            // Crée un contexte Entity Framework Core pour accéder à la base de données.
            {

                var employesProjets = context.Employes_Projets
                    .Take(10000)
                    .ToList();

                dgvDonnee.DataSource = null;

                dgvDonnee.DataSource = employesProjets;

            }
        }

        private void btnEmployesDepartements_Click(object sender, EventArgs e)
        {
            using (var context = new PostgreSQLDbContext())
            // Crée un contexte Entity Framework Core pour accéder à la base de données.
            {
                var employesDepartement = context.Employes
                    .Include(ep => ep.departement)
                    .Take(10000)
                    .ToList();

                dgvDonnee.DataSource = null;

                dgvDonnee.DataSource = employesDepartement;

            }

        }

        private void btnrelationEmployesProjets_Click(object sender, EventArgs e)
        {
            using (var context = new PostgreSQLDbContext())
            // Crée un contexte Entity Framework Core pour accéder à la base de données.
            {
                var employeProjet = context.Employes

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
                    .ToList();

                dgvDonnee.DataSource = null;

                dgvDonnee.DataSource = employeProjet;

            }
        }

        private void btnEmployesRoles_Click(object sender, EventArgs e)
        {
            using (var context = new PostgreSQLDbContext())
            // Crée un contexte Entity Framework Core pour accéder à la base de données.
            {
                var employeRoles = context.Employes

                    .Include(ep => ep.Employes_Projets)
                    .ThenInclude(ep => ep.role)
                    .SelectMany(e => e.Employes_Projets.Select(ep => new     
                    {                                                        
                        e.id_employe,
                        e.prenom,
                        e.nom,
                        ep.role.id_role,
                        ep.role.nom_role,
                      
                    }))
                    .Take(10000)
                    .ToList();

                dgvDonnee.DataSource = null;

                dgvDonnee.DataSource = employeRoles;

            }
        }
    }
}
