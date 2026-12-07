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
                var employes = context.Employes.ToList();

                dgvDonnee.DataSource = null;

                dgvDonnee.DataSource = employes;

            }
        }

        private void btnDepartements_Click(object sender, EventArgs e)
        {
            using (var context = new PostgreSQLDbContext())
            // Crée un contexte Entity Framework Core pour accéder à la base de données.
            {

                var departements = context.Departements.ToList();

                dgvDonnee.DataSource = null;

                dgvDonnee.DataSource = departements;

            }

        }

        private void btnProjets_Click(object sender, EventArgs e)
        {

            using (var context = new PostgreSQLDbContext())
            // Crée un contexte Entity Framework Core pour accéder à la base de données.
            {

                var projets = context.Projets.ToList();

                dgvDonnee.DataSource = null;

                dgvDonnee.DataSource = projets;

            }

        }

        private void btnRoles_Click(object sender, EventArgs e)
        {
            using (var context = new PostgreSQLDbContext())
            // Crée un contexte Entity Framework Core pour accéder à la base de données.
            {

                var roles = context.Roles.ToList();

                dgvDonnee.DataSource = null;

                dgvDonnee.DataSource = roles;

            }

        }

        private void btnEmployesProjets_Click(object sender, EventArgs e)
        {
            using (var context = new PostgreSQLDbContext())
            // Crée un contexte Entity Framework Core pour accéder à la base de données.
            {

                var employesProjets = context.Employes_Projets.ToList();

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
    }
}
