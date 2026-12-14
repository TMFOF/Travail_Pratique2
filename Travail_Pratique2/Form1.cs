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

        private List<Employes> employesModifies =
            new List<Employes>();

        private List<Projets> projetsModifies =
            new List<Projets>();

        private List<Roles> rolesModifies =
            new List<Roles>();

        private List<Employes_Projets> employesProjetsModifies =
            new List<Employes_Projets>();


        private List<Employes> employesAjoutes =
            new List<Employes>();

        private List<Projets> projetsAjoutes =
            new List<Projets>();

        private List<Roles> rolesAjoutes =
            new List<Roles>();

        private List<Employes_Projets> employesProjetsAjoutes =
            new List<Employes_Projets>();


        private List<Departements> departementsSupprimes =
        new List<Departements>();

        private List<Employes> employesSupprimes =
            new List<Employes>();

        private List<Projets> projetsSupprimes =
            new List<Projets>();

        private List<Roles> rolesSupprimes =
            new List<Roles>();

        private List<Employes_Projets> employesProjetsSupprimes =
            new List<Employes_Projets>();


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
            return departementsAjoutes.Count > 0 ||
                   employesAjoutes.Count > 0 ||
                   projetsAjoutes.Count > 0 ||
                   rolesAjoutes.Count > 0 ||
                   employesProjetsAjoutes.Count > 0 ||

                   departementsModifies.Count > 0 ||
                   employesModifies.Count > 0 ||
                   projetsModifies.Count > 0 ||
                   rolesModifies.Count > 0 ||
                   employesProjetsModifies.Count > 0 ||

                   departementsSupprimes.Count > 0 ||
                   employesSupprimes.Count > 0 ||
                   projetsSupprimes.Count > 0 ||
                   rolesSupprimes.Count > 0 ||
                   employesProjetsSupprimes.Count > 0;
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

                            var employes = await context.Employes
                                .OrderBy(e => e.id_employe)
                                .Skip(decalage)
                                .Take(tailleBloc)
                                .ToListAsync();

                            AppliquerModificationsEmployes(employes);

                            employes.RemoveAll(e =>
                            employesSupprimes.Any(s =>
                            s.id_employe == e.id_employe));

                            employes.AddRange(
                                employesAjoutes.Take(tailleBloc - employes.Count));

                            dgvDonnee.DataSource = employes;

                            break;

                        case "Departements":

                            var departements = await context.Departements
                                .AsNoTracking()
                                .OrderBy(d => d.id_departement)
                                .Skip(decalage)
                                .Take(tailleBloc)
                                .ToListAsync();

                            AppliquerModificationsDepartements(departements);

                            // Retirer les départements supprimés temporairement.
                            departements.RemoveAll(d =>
                                departementsSupprimes.Any(s =>
                                    s.id_departement == d.id_departement));

                            departements.AddRange(
                                departementsAjoutes.Take(
                                    tailleBloc - departements.Count));

                            dgvDonnee.DataSource = departements;

                            break;

                        case "Projets":

                            var projets = await context.Projets
                                .OrderBy(p => p.id_projet)
                                .Skip(decalage)
                                .Take(tailleBloc)
                                .ToListAsync();

                            AppliquerModificationsProjets(projets);

                            projets.RemoveAll(p =>
                            projetsSupprimes.Any(s =>
                            s.id_projet == p.id_projet));

                            projets.AddRange(
                                projetsAjoutes.Take(tailleBloc - projets.Count));

                            dgvDonnee.DataSource = projets;

                            break;

                        case "Roles":

                            var roles = await context.Roles
                                .OrderBy(r => r.id_role)
                                .Skip(decalage)
                                .Take(tailleBloc)
                                .ToListAsync();

                            AppliquerModificationsRoles(roles);

                            roles.RemoveAll(r =>
                            rolesSupprimes.Any(s =>
                            s.id_role == r.id_role));

                            roles.AddRange(
                                rolesAjoutes.Take(tailleBloc - roles.Count));

                            dgvDonnee.DataSource = roles;

                            break;

                        case "Employes_Projets":

                            var employesProjets = await context.Employes_Projets
                                .OrderBy(ep => ep.id_employe)
                                .ThenBy(ep => ep.id_projet)
                                .Skip(decalage)
                                .Take(tailleBloc)
                                .ToListAsync();

                            AppliquerModificationsEmployesProjets(employesProjets);

                            employesProjets.RemoveAll(ep =>
                            employesProjetsSupprimes.Any(s =>
                            s.id_employe == ep.id_employe &&
                            s.id_projet == ep.id_projet));

                            employesProjets.AddRange(
                                employesProjetsAjoutes.Take(
                                    tailleBloc - employesProjets.Count));

                            dgvDonnee.DataSource = employesProjets;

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
                        if (formulaire.NouveauDepartement != null)
                        {
                            departementsAjoutes.Add(
                                formulaire.NouveauDepartement);
                        }
                        break;

                    case "Employes":
                        if (formulaire.NouvelEmploye != null)
                        {
                            employesAjoutes.Add(
                                formulaire.NouvelEmploye);
                        }
                        break;

                    case "Projets":
                        if (formulaire.NouveauProjet != null)
                        {
                            projetsAjoutes.Add(
                                formulaire.NouveauProjet);
                        }
                        break;

                    case "Roles":
                        if (formulaire.NouveauRole != null)
                        {
                            rolesAjoutes.Add(
                                formulaire.NouveauRole);
                        }
                        break;

                    case "Employes_Projets":
                        if (formulaire.NouveauEmployeProjet != null)
                        {
                            employesProjetsAjoutes.Add(
                                formulaire.NouveauEmployeProjet);
                        }
                        break;
                }

                await ChargerTableActiveAsync();

                afficherStatut("Enregistrement ajouté temporairement. " +
                    "Veuillez enregistrer les modifications.");
            }
        }



        private async Task EnregistrerDepartementsAsync()
        {
            // Vérifier s'il existe des ajouts en attente.
            if (departementsAjoutes.Count == 0 &&
            departementsModifies.Count == 0)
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

                    await SauvegarderModificationsDepartementsAsync(context);

                    await context.SaveChangesAsync();

                    departementsAjoutes.Clear();
                    departementsModifies.Clear();
                }

                // Actualiser le DataGridView.
                await ChargerTableActiveAsync();

                MessageBox.Show("Enregistrement réussi !");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur : " + ex.Message +
                    "\n\nDétails : " + ex.InnerException?.Message
                );
            }
        }

        private bool ConfirmerEnregistrement()
        {
            DialogResult resultat = MessageBox.Show(
                "Voulez-vous enregistrer les modifications ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            return resultat == DialogResult.Yes;
        }

        private async Task EnregistrerEmployesAsync()
        {
            if (employesAjoutes.Count == 0 &&
                employesModifies.Count == 0)
            {
                MessageBox.Show("Aucune modification à enregistrer.");
                return;
            }

            try
            {
                using (var context = new PostgreSQLDbContext())
                {
                    foreach (var employe in employesAjoutes)
                    {
                        // Vérifier la clé étrangère.
                        if (employe.id_departement != null)
                        {
                            bool existe = await context.Departements
                                .AnyAsync(d => d.id_departement ==
                                    employe.id_departement);

                            if (!existe)
                            {
                                MessageBox.Show("Le département sélectionné n'existe pas.");
                                return;
                            }
                        }
                    }

                    if (!ConfirmerEnregistrement())
                    {
                        return;
                    }

                    context.Employes.AddRange(employesAjoutes);

                    await SauvegarderModificationsEmployesAsync(context);

                    await context.SaveChangesAsync();

                    employesAjoutes.Clear();
                    employesModifies.Clear();
                }

                await ChargerTableActiveAsync();

                MessageBox.Show("Enregistrement réussi !");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur : " + ex.Message +
                    "\n\nDétails : " + ex.InnerException?.Message
                );
            }
        }

        private async Task EnregistrerProjetsAsync()
        {
            if (projetsAjoutes.Count == 0 &&
                projetsModifies.Count == 0)
            {
                MessageBox.Show("Aucune modification à enregistrer.");
                return;
            }

            try
            {
                using (var context = new PostgreSQLDbContext())
                {
                    foreach (var projet in projetsAjoutes)
                    {
                        bool existe = await context.Projets.AnyAsync(
                            p => p.nom_projet == projet.nom_projet);

                        if (existe)
                        {
                            MessageBox.Show("Ce projet existe déjà : "
                                + projet.nom_projet);
                            return;
                        }

                        int nombre = projetsAjoutes.Count(
                            p => p.nom_projet == projet.nom_projet);

                        if (nombre > 1)
                        {
                            MessageBox.Show("Projet ajouté plusieurs fois : "
                                + projet.nom_projet);
                            return;
                        }
                    }

                    if (!ConfirmerEnregistrement())
                    {
                        return;
                    }

                    context.Projets.AddRange(projetsAjoutes);

                    await SauvegarderModificationsProjetsAsync(context);

                    await context.SaveChangesAsync();

                    projetsAjoutes.Clear();
                    projetsModifies.Clear();
                }

                await ChargerTableActiveAsync();

                MessageBox.Show("Enregistrement réussi !");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur : " + ex.Message +
                    "\n\nDétails : " + ex.InnerException?.Message
                );
            }
        }


        private async Task EnregistrerRolesAsync()
        {
            if (rolesAjoutes.Count == 0 &&
                rolesModifies.Count == 0)
            {
                MessageBox.Show("Aucune modification à enregistrer.");
                return;
            }

            try
            {
                using (var context = new PostgreSQLDbContext())
                {
                    foreach (var role in rolesAjoutes)
                    {
                        bool existe = await context.Roles.AnyAsync(
                            r => r.nom_role == role.nom_role);

                        if (existe)
                        {
                            MessageBox.Show("Ce rôle existe déjà : "
                                + role.nom_role);
                            return;
                        }

                        int nombre = rolesAjoutes.Count(
                            r => r.nom_role == role.nom_role);

                        if (nombre > 1)
                        {
                            MessageBox.Show("Rôle ajouté plusieurs fois : "
                                + role.nom_role);
                            return;
                        }
                    }

                    if (!ConfirmerEnregistrement())
                    {
                        return;
                    }

                    context.Roles.AddRange(rolesAjoutes);

                    await SauvegarderModificationsRolesAsync(context);

                    await context.SaveChangesAsync();

                    rolesAjoutes.Clear();
                    rolesModifies.Clear();
                }

                await ChargerTableActiveAsync();

                MessageBox.Show("Enregistrement réussi !");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur : " + ex.Message +
                    "\n\nDétails : " + ex.InnerException?.Message
                );
            }
        }

        private async Task EnregistrerEmployesProjetsAsync()
        {
            if (employesProjetsAjoutes.Count == 0 &&
            employesProjetsModifies.Count == 0)
            {
                MessageBox.Show("Aucune modification à enregistrer.");
                return;
            }

            try
            {
                using (var context = new PostgreSQLDbContext())
                {
                    foreach (var ep in employesProjetsAjoutes)
                    {
                        bool employeExiste = await context.Employes
                            .AnyAsync(e => e.id_employe == ep.id_employe);

                        bool projetExiste = await context.Projets
                            .AnyAsync(p => p.id_projet == ep.id_projet);

                        bool roleExiste = await context.Roles
                            .AnyAsync(r => r.id_role == ep.id_role);

                        if (!employeExiste || !projetExiste || !roleExiste)
                        {
                            MessageBox.Show("Une clé étrangère est invalide.");
                            return;
                        }

                        // Vérifier la clé primaire composée.
                        bool existe = await context.Employes_Projets
                            .AnyAsync(e =>
                                e.id_employe == ep.id_employe &&
                                e.id_projet == ep.id_projet);

                        if (existe)
                        {
                            MessageBox.Show("Cet employé est déjà associé à ce projet.");
                            return;
                        }

                        // Vérifier les doublons temporaires.
                        int nombre = employesProjetsAjoutes.Count(e =>
                            e.id_employe == ep.id_employe &&
                            e.id_projet == ep.id_projet);

                        if (nombre > 1)
                        {
                            MessageBox.Show("Cette association a été ajoutée plusieurs fois.");
                            return;
                        }
                    }

                    if (!ConfirmerEnregistrement())
                    {
                        return;
                    }

                    context.Employes_Projets.AddRange(employesProjetsAjoutes);

                    await SauvegarderModificationsEmployesProjetsAsync(context);

                    await context.SaveChangesAsync();

                    employesProjetsAjoutes.Clear();
                    employesProjetsModifies.Clear();
                }

                await ChargerTableActiveAsync();

                MessageBox.Show("Enregistrement réussi !");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur : " + ex.Message +
                    "\n\nDétails : " + ex.InnerException?.Message
                );
            }
        }

        private async void btnEnregister_Click(object sender, EventArgs e)
        {
            switch (tableActive)
            {
                case "Departements":
                    await EnregistrerDepartementsAsync();
                    break;

                case "Employes":
                    await EnregistrerEmployesAsync();
                    break;

                case "Projets":
                    await EnregistrerProjetsAsync();
                    break;

                case "Roles":
                    await EnregistrerRolesAsync();
                    break;

                case "Employes_Projets":
                    await EnregistrerEmployesProjetsAsync();
                    break;

                default:
                    MessageBox.Show("Cette table ne peut pas être enregistrée directement.");
                    break;
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (dgvDonnee.CurrentRow == null)
            {
                MessageBox.Show("Veuillez sélectionner un enregistrement.");
                return;
            }

            if (tableActive == "EmployesDepartements" ||
                tableActive == "EmployesProjets" ||
                tableActive == "EmployesRoles")
            {
                MessageBox.Show("Veuillez sélectionner une table principale.");
                return;
            }

            object? enregistrement = dgvDonnee.CurrentRow.DataBoundItem;

            if (enregistrement == null)
            {
                return;
            }

            using (var formulaire = new FormAjouterEnregistrement(
                tableActive, enregistrement))
            {
                if (formulaire.ShowDialog() == DialogResult.OK)
                {
                    switch (tableActive)
                    {
                        case "Departements":
                            ModifierDepartement(formulaire, enregistrement);
                            break;

                        case "Employes":
                            ModifierEmploye(formulaire, enregistrement);
                            break;

                        case "Projets":
                            ModifierProjet(formulaire, enregistrement);
                            break;

                        case "Roles":
                            ModifierRole(formulaire, enregistrement);
                            break;

                        case "Employes_Projets":
                            ModifierEmployeProjet(formulaire, enregistrement);
                            break;
                    }

                    dgvDonnee.Refresh();

                    afficherStatut("Modification temporaire. " +
                        "Veuillez enregistrer les modifications.");
                }
            }


        }

        private void ModifierDepartement(
        FormAjouterEnregistrement formulaire, object enregistrement)
        {
            if (enregistrement is Departements departement &&
                formulaire.NouveauDepartement != null)
            {
                departement.nom_departement =
                    formulaire.NouveauDepartement.nom_departement;

                if (departementsAjoutes.Contains(departement))
                {
                    return;
                }

                departementsModifies.RemoveAll(
                    d => d.id_departement == departement.id_departement);

                departementsModifies.Add(departement);
            }
        }

        private void ModifierEmploye(
    FormAjouterEnregistrement formulaire, object enregistrement)
        {
            if (enregistrement is Employes employe &&
                formulaire.NouvelEmploye != null)
            {
                employe.prenom = formulaire.NouvelEmploye.prenom;
                employe.nom = formulaire.NouvelEmploye.nom;

                employe.date_embauche =
                    formulaire.NouvelEmploye.date_embauche;

                employe.date_fin =
                    formulaire.NouvelEmploye.date_fin;

                employe.id_departement =
                    formulaire.NouvelEmploye.id_departement;

                employe.salaire =
                    formulaire.NouvelEmploye.salaire;

                if (employesAjoutes.Contains(employe))
                {
                    return;
                }

                employesModifies.RemoveAll(
                    e => e.id_employe == employe.id_employe);

                employesModifies.Add(employe);
            }
        }

        private void ModifierProjet(
        FormAjouterEnregistrement formulaire, object enregistrement)
        {
            if (enregistrement is Projets projet &&
                formulaire.NouveauProjet != null)
            {
                projet.nom_projet =
                    formulaire.NouveauProjet.nom_projet;

                projet.date_debut =
                    formulaire.NouveauProjet.date_debut;

                projet.date_fin =
                    formulaire.NouveauProjet.date_fin;

                if (projetsAjoutes.Contains(projet))
                {
                    return;
                }

                projetsModifies.RemoveAll(
                    p => p.id_projet == projet.id_projet);

                projetsModifies.Add(projet);
            }
        }

        private void ModifierRole(
        FormAjouterEnregistrement formulaire, object enregistrement)
        {
            if (enregistrement is Roles role &&
                formulaire.NouveauRole != null)
            {
                role.nom_role = formulaire.NouveauRole.nom_role;

                if (rolesAjoutes.Contains(role))
                {
                    return;
                }

                rolesModifies.RemoveAll(
                    r => r.id_role == role.id_role);

                rolesModifies.Add(role);
            }
        }


        private void ModifierEmployeProjet(
        FormAjouterEnregistrement formulaire, object enregistrement)
        {
            if (enregistrement is Employes_Projets ep &&
                formulaire.NouveauEmployeProjet != null)
            {
                ep.id_role = formulaire.NouveauEmployeProjet.id_role;

                if (employesProjetsAjoutes.Contains(ep))
                {
                    return;
                }

                employesProjetsModifies.RemoveAll(
                    e => e.id_employe == ep.id_employe &&
                         e.id_projet == ep.id_projet);

                employesProjetsModifies.Add(ep);
            }
        }

        private void AppliquerModificationsDepartements(
        List<Departements> departements)
        {
            foreach (var departement in departements)
            {
                var modification = departementsModifies.FirstOrDefault(
                    d => d.id_departement == departement.id_departement);

                if (modification != null)
                {
                    departement.nom_departement =
                        modification.nom_departement;
                }
            }
        }


        private void AppliquerModificationsEmployes(
        List<Employes> employes)
        {
            foreach (var employe in employes)
            {
                var modification = employesModifies.FirstOrDefault(
                    e => e.id_employe == employe.id_employe);

                if (modification != null)
                {
                    employe.prenom = modification.prenom;
                    employe.nom = modification.nom;
                    employe.date_embauche = modification.date_embauche;
                    employe.date_fin = modification.date_fin;
                    employe.id_departement = modification.id_departement;
                    employe.salaire = modification.salaire;
                }
            }
        }

        private void AppliquerModificationsProjets(
        List<Projets> projets)
        {
            foreach (var projet in projets)
            {
                var modification = projetsModifies.FirstOrDefault(
                    p => p.id_projet == projet.id_projet);

                if (modification != null)
                {
                    projet.nom_projet = modification.nom_projet;
                    projet.date_debut = modification.date_debut;
                    projet.date_fin = modification.date_fin;
                }
            }
        }

        private void AppliquerModificationsRoles(
        List<Roles> roles)
        {
            foreach (var role in roles)
            {
                var modification = rolesModifies.FirstOrDefault(
                    r => r.id_role == role.id_role);

                if (modification != null)
                {
                    role.nom_role = modification.nom_role;
                }
            }
        }

        private void AppliquerModificationsEmployesProjets(
        List<Employes_Projets> employesProjets)
        {
            foreach (var ep in employesProjets)
            {
                var modification = employesProjetsModifies.FirstOrDefault(
                    e => e.id_employe == ep.id_employe &&
                         e.id_projet == ep.id_projet);

                if (modification != null)
                {
                    ep.id_role = modification.id_role;
                }
            }
        }

        private async Task SauvegarderModificationsDepartementsAsync(
        PostgreSQLDbContext context)
        {
            foreach (var modification in departementsModifies)
            {
                var departement = await context.Departements.FindAsync(
                    modification.id_departement);

                if (departement == null)
                {
                    throw new Exception("Le département n'existe plus.");
                }

                departement.nom_departement =
                    modification.nom_departement;
            }
        }

        private async Task SauvegarderModificationsEmployesAsync(
        PostgreSQLDbContext context)
        {
            foreach (var modification in employesModifies)
            {
                var employe = await context.Employes.FindAsync(
                    modification.id_employe);

                if (employe == null)
                {
                    throw new Exception("L'employé n'existe plus.");
                }

                employe.prenom = modification.prenom;
                employe.nom = modification.nom;
                employe.date_embauche = modification.date_embauche;
                employe.date_fin = modification.date_fin;
                employe.id_departement = modification.id_departement;
                employe.salaire = modification.salaire;
            }
        }

        private async Task SauvegarderModificationsProjetsAsync(
        PostgreSQLDbContext context)
        {
            foreach (var modification in projetsModifies)
            {
                var projet = await context.Projets.FindAsync(
                    modification.id_projet);

                if (projet == null)
                {
                    throw new Exception("Le projet n'existe plus.");
                }

                projet.nom_projet = modification.nom_projet;
                projet.date_debut = modification.date_debut;
                projet.date_fin = modification.date_fin;
            }
        }

        private async Task SauvegarderModificationsRolesAsync(
        PostgreSQLDbContext context)
        {
            foreach (var modification in rolesModifies)
            {
                var role = await context.Roles.FindAsync(
                    modification.id_role);

                if (role == null)
                {
                    throw new Exception("Le rôle n'existe plus.");
                }

                role.nom_role = modification.nom_role;
            }
        }

        private async Task SauvegarderModificationsEmployesProjetsAsync(
        PostgreSQLDbContext context)
        {
            foreach (var modification in employesProjetsModifies)
            {
                var ep = await context.Employes_Projets.FindAsync(
                    modification.id_employe,
                    modification.id_projet);

                if (ep == null)
                {
                    throw new Exception("L'association n'existe plus.");
                }

                ep.id_role = modification.id_role;
            }
        }

        private async void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (dgvDonnee.CurrentRow == null)
            {
                MessageBox.Show("Veuillez sélectionner un enregistrement.");
                return;
            }

            if (tableActive == "EmployesDepartements" ||
                tableActive == "EmployesProjets" ||
                tableActive == "EmployesRoles")
            {
                MessageBox.Show("Veuillez sélectionner une table principale.");
                return;
            }

            object? enregistrement = dgvDonnee.CurrentRow.DataBoundItem;

            if (enregistrement == null)
            {
                return;
            }

            DialogResult confirmation = MessageBox.Show(
                "Voulez-vous supprimer cet enregistrement ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirmation != DialogResult.Yes)
            {
                return;
            }

            switch (tableActive)
            {
                case "Departements":
                    SupprimerDepartement(enregistrement);
                    break;

                case "Employes":
                    SupprimerEmploye(enregistrement);
                    break;

                case "Projets":
                    SupprimerProjet(enregistrement);
                    break;

                case "Roles":
                    SupprimerRole(enregistrement);
                    break;

                case "Employes_Projets":
                    SupprimerEmployeProjet(enregistrement);
                    break;
            }

            await ChargerTableActiveAsync();

            afficherStatut("Suppression temporaire. " +
                "Veuillez enregistrer les modifications.");
        }

        private void SupprimerDepartement(object enregistrement)
        {
            if (enregistrement is Departements departement)
            {
                if (departementsAjoutes.Contains(departement))
                {
                    departementsAjoutes.Remove(departement);
                    return;
                }

                departementsModifies.RemoveAll(
                    d => d.id_departement == departement.id_departement);

                departementsSupprimes.Add(departement);
            }
        }

        private void SupprimerEmploye(object enregistrement)
        {
            if (enregistrement is Employes employe)
            {
                if (employesAjoutes.Contains(employe))
                {
                    employesAjoutes.Remove(employe);
                    return;
                }

                employesModifies.RemoveAll(
                    e => e.id_employe == employe.id_employe);

                employesSupprimes.Add(employe);
            }
        }

        private void SupprimerProjet(object enregistrement)
        {
            if (enregistrement is Projets projet)
            {
                if (projetsAjoutes.Contains(projet))
                {
                    projetsAjoutes.Remove(projet);
                    return;
                }

                projetsModifies.RemoveAll(
                    p => p.id_projet == projet.id_projet);

                projetsSupprimes.Add(projet);
            }
        }

        private void SupprimerRole(object enregistrement)
        {
            if (enregistrement is Roles role)
            {
                if (rolesAjoutes.Contains(role))
                {
                    rolesAjoutes.Remove(role);
                    return;
                }

                rolesModifies.RemoveAll(
                    r => r.id_role == role.id_role);

                rolesSupprimes.Add(role);
            }
        }

        private void SupprimerEmployeProjet(object enregistrement)
        {
            if (enregistrement is Employes_Projets ep)
            {
                if (employesProjetsAjoutes.Contains(ep))
                {
                    employesProjetsAjoutes.Remove(ep);
                    return;
                }

                employesProjetsModifies.RemoveAll(
                    e => e.id_employe == ep.id_employe &&
                         e.id_projet == ep.id_projet);

                employesProjetsSupprimes.Add(ep);
            }
        }


    }
}
