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

        private string tableActive = "Employes";

        private List<Departements> departementsAjoutes =
        new List<Departements>();


        private List<Departements> departementsModifies =
        new List<Departements>();

        public Form1()
        {
            InitializeComponent();
            afficherStatut = AfficherStatut;

        }
        private void AfficherStatut(string message)
        {

            lbMessage.Text = message;

        }

        private async Task<int> CompterEnregistrementsAsync()
        {
            using (var context = new PostgreSQLDbContext())
            {
                switch (tableActive)
                {
                    case "Employes":
                        return await context.Employes.CountAsync();

                    case "Departements":
                        return await context.Departements.CountAsync();

                    case "Projets":
                        return await context.Projets.CountAsync();

                    case "Roles":
                        return await context.Roles.CountAsync();

                    case "Employes_Projets":
                        return await context.Employes_Projets.CountAsync();

                    case "EmployesDepartements":
                        return await context.Employes.CountAsync();

                    case "EmployesProjets":
                        return await context.Employes_Projets.CountAsync();

                    case "EmployesRoles":
                        return await context.Employes_Projets.CountAsync();

                    default:
                        return 0;
                }
            }
        }


        private bool ModificationsEnAttente()
        {
            if (departementsAjoutes.Count > 0)
            {
                return true;
            }

            return false;
        }


        private bool ConfirmerChangementEcran()
        {
            if (ModificationsEnAttente())
            {
                DialogResult resultat = MessageBox.Show(
                    "Vous avez des modifications non enregistrées.\n" +
                    "Voulez-vous changer d'écran sans enregistrer ?",
                    "Attention",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (resultat == DialogResult.No)
                {
                    return false;
                }
            }

            return true;
        }




        private async Task ChargerTableActiveAsync()
        {
            try
            {
                afficherStatut("Chargement des données...");

                using (var context = new PostgreSQLDbContext())
                {
                    int total = await CompterEnregistrementsAsync();

                    switch (tableActive)
                    {
                        case "Employes":
                            dgvDonnee.DataSource = await context.Employes
                                .OrderBy(e => e.id_employe)
                                .Skip(decalage)
                                .Take(tailleBloc)
                                .ToListAsync();
                            break;

                        case "Departements":

                            // Récupérer les départements de PostgreSQL.
                            var departements = await context.Departements
                                .OrderBy(d => d.id_departement)
                                .Skip(decalage)
                                .Take(tailleBloc)
                                .ToListAsync();

                            // Ajouter les nouveaux départements en attente
                            // dans les places disponibles du bloc.
                            departements.AddRange(
                                departementsAjoutes.Take(tailleBloc - departements.Count)
                            );

                            // Afficher les données.
                            dgvDonnee.DataSource = departements;

                            break;

                        case "Projets":
                            dgvDonnee.DataSource = await context.Projets
                                .OrderBy(p => p.id_projet)
                                .Skip(decalage)
                                .Take(tailleBloc)
                                .ToListAsync();
                            break;

                        case "Roles":
                            dgvDonnee.DataSource = await context.Roles
                                .OrderBy(r => r.id_role)
                                .Skip(decalage)
                                .Take(tailleBloc)
                                .ToListAsync();
                            break;

                        case "Employes_Projets":
                            dgvDonnee.DataSource = await context.Employes_Projets
                                .OrderBy(ep => ep.id_employe)
                                .ThenBy(ep => ep.id_projet)
                                .Skip(decalage)
                                .Take(tailleBloc)
                                .ToListAsync();
                            break;

                        case "EmployesDepartements":
                            dgvDonnee.DataSource = await context.Employes
                                .OrderBy(e => e.id_employe)
                                .Skip(decalage)
                                .Take(tailleBloc)
                                .Select(e => new
                                {
                                    e.id_employe,
                                    e.prenom,
                                    e.nom,
                                    e.id_departement,
                                    nom_departement = e.departement != null
                                        ? e.departement.nom_departement
                                        : null
                                })
                                .ToListAsync();
                            break;

                        case "EmployesProjets":
                            dgvDonnee.DataSource = await context.Employes_Projets
                                .OrderBy(ep => ep.id_employe)
                                .ThenBy(ep => ep.id_projet)
                                .Skip(decalage)
                                .Take(tailleBloc)
                                .Select(ep => new
                                {
                                    ep.id_employe,
                                    prenom = ep.employe!.prenom,
                                    nom = ep.employe!.nom,
                                    ep.id_projet,
                                    nom_projet = ep.projet!.nom_projet,
                                    ep.projet.date_debut,
                                    ep.projet.date_fin
                                })
                                .ToListAsync();
                            break;

                        case "EmployesRoles":
                            dgvDonnee.DataSource = await context.Employes_Projets
                                .OrderBy(ep => ep.id_employe)
                                .ThenBy(ep => ep.id_projet)
                                .Skip(decalage)
                                .Take(tailleBloc)
                                .Select(ep => new
                                {
                                    ep.id_employe,
                                    prenom = ep.employe!.prenom,
                                    nom = ep.employe!.nom,
                                    ep.id_projet,
                                    ep.id_role,
                                    nom_role = ep.role!.nom_role
                                })
                                .ToListAsync();
                            break;

                        default:
                            afficherStatut("Table inconnue.");
                            return;
                    }

                    afficherStatut(
                        $"Table : {tableActive} | " +
                        $"Position : {decalage} | " +
                        $"Total : {total}"
                    );
                }
            }
            catch (Exception ex)
            {
                afficherStatut("Erreur : " + ex.Message);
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
            if (!ConfirmerChangementEcran())
            {
                return;
            }

            tableActive = "Employes";
            decalage = 0;

            await ChargerTableActiveAsync();
        }


        private async void btnDepartements_Click(object sender, EventArgs e)
        {

            if (!ConfirmerChangementEcran())
            {
                return;
            }

            tableActive = "Departements";
            decalage = 0;

            await ChargerTableActiveAsync();

        }

        private async void btnProjets_Click(object sender, EventArgs e)
        {
            tableActive = "Projets";
            decalage = 0;

            await ChargerTableActiveAsync();

        }

        private async void btnRoles_Click(object sender, EventArgs e)
        {
            tableActive = "Roles";
            decalage = 0;

            await ChargerTableActiveAsync();

        }

        private async void btnEmployesProjets_Click(object sender, EventArgs e)
        {
            tableActive = "Employes_Projets";
            decalage = 0;

            await ChargerTableActiveAsync();
        }

        private async void btnEmployesDepartements_Click(object sender, EventArgs e)
        {
            tableActive = "EmployesDepartements";
            decalage = 0;

            await ChargerTableActiveAsync();

        }

        private async void btnrelationEmployesProjets_Click(object sender, EventArgs e)
        {
            tableActive = "EmployesProjets";
            decalage = 0;

            await ChargerTableActiveAsync();
        }

        private async void btnEmployesRoles_Click(object sender, EventArgs e)
        {
            tableActive = "EmployesRoles";
            decalage = 0;

            await ChargerTableActiveAsync();
        }

        private async void btnPrecedent_Click(object sender, EventArgs e)
        {
            if (decalage > 0)
            {
                decalage--;
                await ChargerTableActiveAsync();
            }
        }

        private async void btnSuivant_Click(object sender, EventArgs e)
        {
            int total = await CompterEnregistrementsAsync();

            if (decalage < total - 1)
            {
                decalage++;
                await ChargerTableActiveAsync();
            }
        }

        private async void btnPrecedents_Click(object sender, EventArgs e)
        {
            decalage = Math.Max(0, decalage - tailleBloc);

            await ChargerTableActiveAsync();
        }

        private async void btnSuivants_Click(object sender, EventArgs e)
        {
            int total = await CompterEnregistrementsAsync();

            if (decalage + tailleBloc < total)
            {
                decalage = Math.Min(
                    decalage + tailleBloc,
                    Math.Max(0, total - tailleBloc)
                );

                await ChargerTableActiveAsync();
            }
        }

        private async void btnBlocPrecedent_Click(object sender, EventArgs e)
        {
            decalage = 0;

            await ChargerTableActiveAsync();
        }

        private async void btnBlocSuivant_Click(object sender, EventArgs e)
        {
            int total = await CompterEnregistrementsAsync();

            decalage = Math.Max(0, total - tailleBloc);

            await ChargerTableActiveAsync();
        }

        private async void btnAjouter_Click(object sender, EventArgs e)
        {
            FormAjouterEnregistrement formulaire =
        new FormAjouterEnregistrement(tableActive);

            if (formulaire.ShowDialog() == DialogResult.OK)
            {
                switch (tableActive)
                {
                    case "Departements":

                        Departements nouveau =
                            formulaire.NouveauDepartement;

                        departementsAjoutes.Add(nouveau);

                        await ChargerTableActiveAsync();

                        afficherStatut(
                            "Département ajouté temporairement. " +
                            "Veuillez enregistrer les modifications."
                        );

                        break;
                }
            }
        }



        private async Task EnregistrerDepartementsAsync()
        {
            // Vérifier s'il existe des ajouts en attente.
            if (departementsAjoutes.Count == 0)
            {
                MessageBox.Show("Aucune modification à enregistrer.");
                return;
            }

            try
            {
                using (var context = new PostgreSQLDbContext())
                {
                    // Vérifier les doublons dans la base de données.
                    foreach (var departement in departementsAjoutes)
                    {
                        bool existe = await context.Departements.AnyAsync(
                            d => d.nom_departement == departement.nom_departement
                        );

                        if (existe)
                        {
                            MessageBox.Show(
                                "Le département " +
                                departement.nom_departement +
                                " existe déjà."
                            );

                            return;
                        }

                        // Vérifier les doublons dans la liste temporaire.
                        int nombre = departementsAjoutes.Count(
                            d => d.nom_departement == departement.nom_departement
                        );

                        if (nombre > 1)
                        {
                            MessageBox.Show(
                                "Le département " +
                                departement.nom_departement +
                                " a été ajouté plusieurs fois."
                            );

                            return;
                        }
                    }

                    // Demander une confirmation.
                    DialogResult confirmation = MessageBox.Show(
                        "Voulez-vous enregistrer les modifications ?",
                        "Confirmation",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );

                    if (confirmation != DialogResult.Yes)
                    {
                        return;
                    }

                    // Préparer les ajouts.
                    context.Departements.AddRange(departementsAjoutes);

                    // Enregistrer dans PostgreSQL.
                    await context.SaveChangesAsync();

                    // Vider la liste temporaire.
                    departementsAjoutes.Clear();
                }

                // Actualiser le DataGridView.
                await ChargerTableActiveAsync();

                MessageBox.Show("Enregistrement réussi !");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }


        private async void btnEnregister_Click(object sender, EventArgs e)
        {
            switch (tableActive)
            {
                case "Departements":
                    await EnregistrerDepartementsAsync();
                    break;

                default:
                    MessageBox.Show(
                        "La sauvegarde de cette table n'est pas encore disponible."
                    );
                    break;
            }
        }
    }
}
