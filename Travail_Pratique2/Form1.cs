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
        private bool operationEnCours = false;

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


        private void DebutOperation(string message)
        {
            operationEnCours = true;

            progressBar1.Visible = true;

            Cursor = Cursors.WaitCursor;

            afficherStatut(message);

            // Désactiver les boutons du menu.
            btnEmployes.Enabled = false;
            btnDepartements.Enabled = false;
            btnProjets.Enabled = false;
            btnRoles.Enabled = false;
            btnEmployesProjets.Enabled = false;

            // Désactiver les boutons des relations.
            btnEmployesDepartements.Enabled = false;
            btnrelationEmployesProjets.Enabled = false;
            btnEmployesRoles.Enabled = false;

            // Désactiver les boutons de navigation.
            btnPrecedent.Enabled = false;
            btnSuivant.Enabled = false;
            btnPrecedents.Enabled = false;
            btnSuivants.Enabled = false;
            btnBlocPrecedent.Enabled = false;
            btnBlocSuivant.Enabled = false;

            // Désactiver les boutons du CRUD.
            btnAjouter.Enabled = false;
            btnModifier.Enabled = false;
            btnSupprimer.Enabled = false;
            btnEnregister.Enabled = false;
            btnAnnulerModifications.Enabled = false;

            dgvDonnee.Enabled = false;
        }

        private void FinOperation()
        {
            operationEnCours = false;

            progressBar1.Visible = false;

            Cursor = Cursors.Default;

            // Réactiver les boutons du menu.
            btnEmployes.Enabled = true;
            btnDepartements.Enabled = true;
            btnProjets.Enabled = true;
            btnRoles.Enabled = true;
            btnEmployesProjets.Enabled = true;

            // Réactiver les boutons des relations.
            btnEmployesDepartements.Enabled = true;
            btnrelationEmployesProjets.Enabled = true;
            btnEmployesRoles.Enabled = true;

            // Réactiver les boutons de navigation.
            btnPrecedent.Enabled = true;
            btnSuivant.Enabled = true;
            btnPrecedents.Enabled = true;
            btnSuivants.Enabled = true;
            btnBlocPrecedent.Enabled = true;
            btnBlocSuivant.Enabled = true;

            dgvDonnee.Enabled = true;

            ActualiserBoutonsCRUD();
        }

        private void ActualiserBoutonsCRUD()
        {
            bool tableModifiable =
                tableActive == "Employes" ||
                tableActive == "Departements" ||
                tableActive == "Projets" ||
                tableActive == "Roles" ||
                tableActive == "Employes_Projets";

            btnAjouter.Enabled = tableModifiable;
            btnModifier.Enabled = tableModifiable;
            btnSupprimer.Enabled = tableModifiable;
            btnEnregister.Enabled = tableModifiable;
            btnAnnulerModifications.Enabled = tableModifiable;
        }

        private void Form1_FormClosing(
        object sender, FormClosingEventArgs e)
        {
            if (operationEnCours)
            {
                MessageBox.Show(
                    "Veuillez attendre la fin de l'opération.");

                e.Cancel = true;
                return;
            }

            if (!ConfirmerChangementEcran())
            {
                e.Cancel = true;
            }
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

                        return await context.Employes.CountAsync()
                            + employesAjoutes.Count
                            - employesSupprimes.Count;

                    case "Departements":

                        return await context.Departements.CountAsync()
                            + departementsAjoutes.Count
                            - departementsSupprimes.Count;

                    case "Projets":

                        return await context.Projets.CountAsync()
                            + projetsAjoutes.Count
                            - projetsSupprimes.Count;

                    case "Roles":

                        return await context.Roles.CountAsync()
                            + rolesAjoutes.Count
                            - rolesSupprimes.Count;

                    case "Employes_Projets":

                        return await context.Employes_Projets.CountAsync()
                            + employesProjetsAjoutes.Count
                            - employesProjetsSupprimes.Count;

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
            switch (tableActive)
            {
                case "Departements":

                    return departementsAjoutes.Count > 0 ||
                           departementsModifies.Count > 0 ||
                           departementsSupprimes.Count > 0;

                case "Employes":

                    return employesAjoutes.Count > 0 ||
                           employesModifies.Count > 0 ||
                           employesSupprimes.Count > 0;

                case "Projets":

                    return projetsAjoutes.Count > 0 ||
                           projetsModifies.Count > 0 ||
                           projetsSupprimes.Count > 0;

                case "Roles":

                    return rolesAjoutes.Count > 0 ||
                           rolesModifies.Count > 0 ||
                           rolesSupprimes.Count > 0;

                case "Employes_Projets":

                    return employesProjetsAjoutes.Count > 0 ||
                           employesProjetsModifies.Count > 0 ||
                           employesProjetsSupprimes.Count > 0;

                default:

                    return false;
            }
        }


        private bool ConfirmerChangementEcran()
        {
            if (ModificationsEnAttente())
            {
                DialogResult resultat = MessageBox.Show(
                    "Vous avez des modifications non enregistrées.\n\n" +
                    "Voulez-vous les abandonner et continuer ?",
                    "Attention",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2
                );

                if (resultat == DialogResult.No)
                {
                    return false;
                }

                AnnulerModifications();
            }

            return true;
        }




        private async Task ChargerTableActiveAsync()
        {

            bool operationLocale = !operationEnCours;

            if (operationLocale)
            {
                DebutOperation("Chargement des données...");
            }

            try
            {
                afficherStatut("Chargement des données...");

                using (var context = new PostgreSQLDbContext())
                {
                    int total = await CompterEnregistrementsAsync();

                    total = Math.Max(0, total);

                    decalage = Math.Max(
                        0,
                        Math.Min(decalage, total - tailleBloc));

                    switch (tableActive)
                    {
                        case "Employes":

                            var idsEmployesSupprimes = employesSupprimes
                                .Select(e => e.id_employe)
                                .ToList();

                            var requeteEmployes = context.Employes
                                .AsNoTracking()
                                .Where(e => !idsEmployesSupprimes.Contains(e.id_employe));

                            int nombreEmployes = await requeteEmployes.CountAsync();

                            var employes = await requeteEmployes
                                .OrderBy(e => e.id_employe)
                                .Skip(decalage)
                                .Take(tailleBloc)
                                .ToListAsync();

                            AppliquerModificationsEmployes(employes);

                            employes.AddRange(employesAjoutes
                                .Skip(Math.Max(0, decalage - nombreEmployes))
                                .Take(tailleBloc - employes.Count));

                            dgvDonnee.DataSource = employes;

                            break;

                        case "Departements":

                            var idsDepartementsSupprimes = departementsSupprimes
                                .Select(d => d.id_departement)
                                .ToList();

                            var requeteDepartements = context.Departements
                                .AsNoTracking()
                                .Where(d => !idsDepartementsSupprimes
                                    .Contains(d.id_departement));

                            int nombreDepartements =
                                await requeteDepartements.CountAsync();

                            var departements = await requeteDepartements
                                .OrderBy(d => d.id_departement)
                                .Skip(decalage)
                                .Take(tailleBloc)
                                .ToListAsync();

                            AppliquerModificationsDepartements(departements);

                            departements.AddRange(departementsAjoutes
                                .Skip(Math.Max(0, decalage - nombreDepartements))
                                .Take(tailleBloc - departements.Count));

                            dgvDonnee.DataSource = departements;

                            break;

                        case "Projets":

                            var idsProjetsSupprimes = projetsSupprimes
                                .Select(p => p.id_projet)
                                .ToList();

                            var requeteProjets = context.Projets
                                .AsNoTracking()
                                .Where(p => !idsProjetsSupprimes.Contains(p.id_projet));

                            int nombreProjets = await requeteProjets.CountAsync();

                            var projets = await requeteProjets
                                .OrderBy(p => p.id_projet)
                                .Skip(decalage)
                                .Take(tailleBloc)
                                .ToListAsync();

                            AppliquerModificationsProjets(projets);

                            projets.AddRange(projetsAjoutes
                                .Skip(Math.Max(0, decalage - nombreProjets))
                                .Take(tailleBloc - projets.Count));

                            dgvDonnee.DataSource = projets;

                            break;

                        case "Roles":

                            var idsRolesSupprimes = rolesSupprimes
                                .Select(r => r.id_role)
                                .ToList();

                            var requeteRoles = context.Roles
                                .AsNoTracking()
                                .Where(r => !idsRolesSupprimes.Contains(r.id_role));

                            int nombreRoles = await requeteRoles.CountAsync();

                            var roles = await requeteRoles
                                .OrderBy(r => r.id_role)
                                .Skip(decalage)
                                .Take(tailleBloc)
                                .ToListAsync();

                            AppliquerModificationsRoles(roles);

                            roles.AddRange(rolesAjoutes
                                .Skip(Math.Max(0, decalage - nombreRoles))
                                .Take(tailleBloc - roles.Count));

                            dgvDonnee.DataSource = roles;

                            break;

                        case "Employes_Projets":

                            var requeteEmployesProjets = context.Employes_Projets
                                .AsNoTracking();

                            foreach (var suppression in employesProjetsSupprimes)
                            {
                                int idEmploye = suppression.id_employe;
                                int idProjet = suppression.id_projet;

                                requeteEmployesProjets = requeteEmployesProjets
                                    .Where(ep => !(ep.id_employe == idEmploye &&
                                                   ep.id_projet == idProjet));
                            }

                            int nombreEmployesProjets =
                                await requeteEmployesProjets.CountAsync();

                            var employesProjets = await requeteEmployesProjets
                                .OrderBy(ep => ep.id_employe)
                                .ThenBy(ep => ep.id_projet)
                                .Skip(decalage)
                                .Take(tailleBloc)
                                .ToListAsync();

                            AppliquerModificationsEmployesProjets(employesProjets);

                            employesProjets.AddRange(employesProjetsAjoutes
                                .Skip(Math.Max(0, decalage - nombreEmployesProjets))
                                .Take(tailleBloc - employesProjets.Count));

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

                    int debut = total == 0 ? 0 : decalage + 1;

                    int fin = Math.Min(decalage + tailleBloc, total);

                    afficherStatut(
                        $"Table : {tableActive} | " +
                        $"Enregistrements : {debut} à {fin} | " +
                        $"Total : {total}");
                }
            }
            catch (Exception ex)
            {
                afficherStatut("Erreur : " + ex.Message);

                MessageBox.Show("Erreur de chargement : " + ex.Message);
            }
            finally
            {
                if (operationLocale)
                {
                    FinOperation();
                }
            }
        }



        private async void button12_Click(object sender, EventArgs e)
        {
            if (operationEnCours)
            {
                return;
            }

            DebutOperation("Connexion à PostgreSQL...");

            try
            {
                using (var context = new PostgreSQLDbContext())
                {
                    bool connexion = await context.Database.CanConnectAsync();

                    if (connexion)
                    {
                        afficherStatut("Connexion réussie.");

                        MessageBox.Show("Connexion réussie !");
                    }
                    else
                    {
                        afficherStatut("Connexion échouée.");

                        MessageBox.Show("Connexion impossible.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
            finally
            {
                FinOperation();
            }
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
            if (operationEnCours)
            {
                return;
            }

            DebutOperation("Chargement...");

            try
            {
                int total = await CompterEnregistrementsAsync();

                int dernierDecalage = Math.Max(0, total - tailleBloc);

                if (decalage < dernierDecalage)
                {
                    decalage++;
                }

                await ChargerTableActiveAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                FinOperation();
            }
        }

        private async void btnPrecedents_Click(object sender, EventArgs e)
        {
            decalage = Math.Max(0, decalage - tailleBloc);

            await ChargerTableActiveAsync();
        }

        private async void btnSuivants_Click(object sender, EventArgs e)
        {
            if (operationEnCours)
            {
                return;
            }

            DebutOperation("Chargement...");

            try
            {
                int total = await CompterEnregistrementsAsync();

                decalage = Math.Min(
                    decalage + tailleBloc,
                    Math.Max(0, total - tailleBloc));

                await ChargerTableActiveAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                FinOperation();
            }
        }

        private async void btnBlocPrecedent_Click(object sender, EventArgs e)
        {
            decalage = 0;

            await ChargerTableActiveAsync();
        }

        private async void btnBlocSuivant_Click(object sender, EventArgs e)
        {
            if (operationEnCours)
            {
                return;
            }

            DebutOperation("Chargement du dernier bloc...");

            try
            {
                int total = await CompterEnregistrementsAsync();

                decalage = Math.Max(0, total - tailleBloc);

                await ChargerTableActiveAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                FinOperation();
            }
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
            if (departementsAjoutes.Count == 0 &&
                departementsModifies.Count == 0 &&
                departementsSupprimes.Count == 0)
            {
                MessageBox.Show("Aucune modification à enregistrer.");
                return;
            }

            try
            {
                using (var context = new PostgreSQLDbContext())
                {
                    // Validation des ajouts et modifications.
                    await ValiderDepartementsAsync(context);

                    if (!ConfirmerEnregistrement())
                    {
                        return;
                    }

                    context.Departements.AddRange(departementsAjoutes);

                    await SauvegarderModificationsDepartementsAsync(context);

                    await SauvegarderSuppressionsDepartementsAsync(context);

                    await context.SaveChangesAsync();

                    departementsAjoutes.Clear();
                    departementsModifies.Clear();
                    departementsSupprimes.Clear();
                }

                await ChargerTableActiveAsync();

                MessageBox.Show("Enregistrement réussi !");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur : " + ex.Message +
                    "\n\nDétails : " + ex.InnerException?.Message);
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
                 employesModifies.Count == 0 &&
                 employesSupprimes.Count == 0)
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

                    await SauvegarderSuppressionsEmployesAsync(context);

                    await context.SaveChangesAsync();

                    employesAjoutes.Clear();
                    employesModifies.Clear();
                    employesSupprimes.Clear();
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
                projetsModifies.Count == 0 &&
                projetsSupprimes.Count == 0)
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

                    await SauvegarderSuppressionsProjetsAsync(context);

                    await context.SaveChangesAsync();

                    projetsAjoutes.Clear();
                    projetsModifies.Clear();
                    projetsSupprimes.Clear();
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
             rolesModifies.Count == 0 &&
             rolesSupprimes.Count == 0)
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

                    await SauvegarderSuppressionsRolesAsync(context);

                    await context.SaveChangesAsync();

                    rolesAjoutes.Clear();
                    rolesModifies.Clear();
                    rolesSupprimes.Clear();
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
            employesProjetsModifies.Count == 0 &&
            employesProjetsSupprimes.Count == 0)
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

                    await SauvegarderSuppressionsEmployesProjetsAsync(context);

                    await context.SaveChangesAsync();

                    employesProjetsAjoutes.Clear();
                    employesProjetsModifies.Clear();
                    employesProjetsSupprimes.Clear();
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
            if (operationEnCours)
            {
                return;
            }

            DebutOperation("Enregistrement des modifications...");

            try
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

                        MessageBox.Show(
                            "Cette table ne peut pas être enregistrée.");
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
            finally
            {
                FinOperation();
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

        private async Task SauvegarderSuppressionsDepartementsAsync(
        PostgreSQLDbContext context)
        {
            foreach (var suppression in departementsSupprimes)
            {
                bool utilise = await context.Employes.AnyAsync(
                    e => e.id_departement == suppression.id_departement);

                if (utilise)
                {
                    throw new Exception(
                        "Impossible de supprimer le département " +
                        suppression.nom_departement +
                        " : il est utilisé par des employés.");
                }

                var departement = await context.Departements.FindAsync(
                    suppression.id_departement);

                if (departement == null)
                {
                    throw new Exception("Le département n'existe plus.");
                }

                context.Departements.Remove(departement);
            }
        }

        private async Task SauvegarderSuppressionsEmployesAsync(
        PostgreSQLDbContext context)
        {
            foreach (var suppression in employesSupprimes)
            {
                bool utilise = await context.Employes_Projets.AnyAsync(
                    ep => ep.id_employe == suppression.id_employe);

                if (utilise)
                {
                    throw new Exception(
                        "Impossible de supprimer l'employé " +
                        suppression.prenom + " " + suppression.nom +
                        " : il est associé à un projet.");
                }

                var employe = await context.Employes.FindAsync(
                    suppression.id_employe);

                if (employe == null)
                {
                    throw new Exception("L'employé n'existe plus.");
                }

                context.Employes.Remove(employe);
            }
        }

        private async Task SauvegarderSuppressionsProjetsAsync(
        PostgreSQLDbContext context)
        {
            foreach (var suppression in projetsSupprimes)
            {
                bool utilise = await context.Employes_Projets.AnyAsync(
                    ep => ep.id_projet == suppression.id_projet);

                if (utilise)
                {
                    throw new Exception(
                        "Impossible de supprimer le projet " +
                        suppression.nom_projet +
                        " : des employés sont associés à ce projet.");
                }

                var projet = await context.Projets.FindAsync(
                    suppression.id_projet);

                if (projet == null)
                {
                    throw new Exception("Le projet n'existe plus.");
                }

                context.Projets.Remove(projet);
            }
        }

        private async Task SauvegarderSuppressionsRolesAsync(
        PostgreSQLDbContext context)
        {
            foreach (var suppression in rolesSupprimes)
            {
                bool utilise = await context.Employes_Projets.AnyAsync(
                    ep => ep.id_role == suppression.id_role);

                if (utilise)
                {
                    throw new Exception(
                        "Impossible de supprimer le rôle " +
                        suppression.nom_role +
                        " : il est utilisé dans une association.");
                }

                var role = await context.Roles.FindAsync(
                    suppression.id_role);

                if (role == null)
                {
                    throw new Exception("Le rôle n'existe plus.");
                }

                context.Roles.Remove(role);
            }
        }

        private async Task SauvegarderSuppressionsEmployesProjetsAsync(
        PostgreSQLDbContext context)
        {
            foreach (var suppression in employesProjetsSupprimes)
            {
                var ep = await context.Employes_Projets.FindAsync(
                    suppression.id_employe,
                    suppression.id_projet);

                if (ep == null)
                {
                    throw new Exception("L'association n'existe plus.");
                }

                context.Employes_Projets.Remove(ep);
            }
        }

        private async Task ValiderDepartementsAsync(
    PostgreSQLDbContext context)
        {
            var changements = departementsAjoutes
                .Concat(departementsModifies)
                .ToList();

            foreach (var departement in changements)
            {
                if (string.IsNullOrWhiteSpace(departement.nom_departement))
                {
                    throw new Exception(
                        "Le nom du département est obligatoire.");
                }

                if (departement.nom_departement.Length > 255)
                {
                    throw new Exception(
                        "Le nom du département est trop long.");
                }

                bool existe = await context.Departements.AnyAsync(d =>
                    d.nom_departement == departement.nom_departement &&
                    d.id_departement != departement.id_departement);

                if (existe)
                {
                    throw new Exception(
                        "Ce département existe déjà : " +
                        departement.nom_departement);
                }

                if (changements.Count(d =>
                    d.nom_departement == departement.nom_departement) > 1)
                {
                    throw new Exception(
                        "Deux départements ont le même nom.");
                }
            }
        }

        private async Task ValiderEmployesAsync(
    PostgreSQLDbContext context)
        {
            var changements = employesAjoutes
                .Concat(employesModifies)
                .ToList();

            foreach (var employe in changements)
            {
                if (string.IsNullOrWhiteSpace(employe.prenom) ||
                    string.IsNullOrWhiteSpace(employe.nom))
                {
                    throw new Exception(
                        "Le prénom et le nom sont obligatoires.");
                }

                if (employe.prenom.Length > 255 ||
                    employe.nom.Length > 255)
                {
                    throw new Exception(
                        "Le prénom ou le nom est trop long.");
                }

                bool existe = await context.Employes.AnyAsync(e =>
                    e.prenom == employe.prenom &&
                    e.nom == employe.nom &&
                    e.id_employe != employe.id_employe);

                if (existe)
                {
                    throw new Exception(
                        "Cet employé existe déjà : " +
                        employe.prenom + " " + employe.nom);
                }

                if (changements.Count(e =>
                    e.prenom == employe.prenom &&
                    e.nom == employe.nom) > 1)
                {
                    throw new Exception(
                        "Deux employés ont le même nom complet.");
                }

                if (employe.date_fin.HasValue &&
                    employe.date_fin.Value < employe.date_embauche)
                {
                    throw new Exception(
                        "La date de fin est incorrecte.");
                }

                if (employe.salaire.HasValue)
                {
                    decimal salaire = employe.salaire.Value;

                    if (salaire < 0 ||
                        salaire > 9999999999.99m ||
                        decimal.Round(salaire, 2) != salaire)
                    {
                        throw new Exception("Le salaire est invalide.");
                    }
                }

                if (employe.id_departement.HasValue)
                {
                    bool departementExiste =
                        await context.Departements.AnyAsync(d =>
                            d.id_departement == employe.id_departement);

                    if (!departementExiste)
                    {
                        throw new Exception(
                            "Le département sélectionné n'existe pas.");
                    }
                }
            }
        }

        private async Task ValiderProjetsAsync(
    PostgreSQLDbContext context)
        {
            var changements = projetsAjoutes
                .Concat(projetsModifies)
                .ToList();

            foreach (var projet in changements)
            {
                if (string.IsNullOrWhiteSpace(projet.nom_projet))
                {
                    throw new Exception(
                        "Le nom du projet est obligatoire.");
                }

                if (projet.nom_projet.Length > 255)
                {
                    throw new Exception(
                        "Le nom du projet est trop long.");
                }

                bool existe = await context.Projets.AnyAsync(p =>
                    p.nom_projet == projet.nom_projet &&
                    p.id_projet != projet.id_projet);

                if (existe)
                {
                    throw new Exception(
                        "Ce projet existe déjà : " + projet.nom_projet);
                }

                if (changements.Count(p =>
                    p.nom_projet == projet.nom_projet) > 1)
                {
                    throw new Exception(
                        "Deux projets ont le même nom.");
                }

                if (projet.date_fin.HasValue &&
                    projet.date_fin.Value < projet.date_debut)
                {
                    throw new Exception(
                        "La date de fin ne peut pas précéder " +
                        "la date de début.");
                }
            }
        }

        private async Task ValiderRolesAsync(
    PostgreSQLDbContext context)
        {
            var changements = rolesAjoutes
                .Concat(rolesModifies)
                .ToList();

            foreach (var role in changements)
            {
                if (string.IsNullOrWhiteSpace(role.nom_role))
                {
                    throw new Exception(
                        "Le nom du rôle est obligatoire.");
                }

                if (role.nom_role.Length > 255)
                {
                    throw new Exception(
                        "Le nom du rôle est trop long.");
                }

                bool existe = await context.Roles.AnyAsync(r =>
                    r.nom_role == role.nom_role &&
                    r.id_role != role.id_role);

                if (existe)
                {
                    throw new Exception(
                        "Ce rôle existe déjà : " + role.nom_role);
                }

                if (changements.Count(r =>
                    r.nom_role == role.nom_role) > 1)
                {
                    throw new Exception(
                        "Deux rôles ont le même nom.");
                }
            }
        }

        private async Task ValiderEmployesProjetsAsync(
    PostgreSQLDbContext context)
        {
            var changements = employesProjetsAjoutes
                .Concat(employesProjetsModifies)
                .ToList();

            foreach (var ep in changements)
            {
                bool employeExiste = await context.Employes.AnyAsync(e =>
                    e.id_employe == ep.id_employe);

                bool projetExiste = await context.Projets.AnyAsync(p =>
                    p.id_projet == ep.id_projet);

                bool roleExiste = await context.Roles.AnyAsync(r =>
                    r.id_role == ep.id_role);

                if (!employeExiste)
                {
                    throw new Exception("L'employé n'existe pas.");
                }

                if (!projetExiste)
                {
                    throw new Exception("Le projet n'existe pas.");
                }

                if (!roleExiste)
                {
                    throw new Exception("Le rôle n'existe pas.");
                }

                if (employesProjetsAjoutes.Contains(ep))
                {
                    bool existe = await context.Employes_Projets.AnyAsync(e =>
                        e.id_employe == ep.id_employe &&
                        e.id_projet == ep.id_projet);

                    if (existe)
                    {
                        throw new Exception(
                            "Cette association existe déjà.");
                    }
                }

                if (changements.Count(e =>
                    e.id_employe == ep.id_employe &&
                    e.id_projet == ep.id_projet) > 1)
                {
                    throw new Exception(
                        "Cette association est présente plusieurs fois.");
                }
            }
        }

        private void AnnulerModifications()
        {
            switch (tableActive)
            {
                case "Departements":

                    departementsAjoutes.Clear();
                    departementsModifies.Clear();
                    departementsSupprimes.Clear();

                    break;

                case "Employes":

                    employesAjoutes.Clear();
                    employesModifies.Clear();
                    employesSupprimes.Clear();

                    break;

                case "Projets":

                    projetsAjoutes.Clear();
                    projetsModifies.Clear();
                    projetsSupprimes.Clear();

                    break;

                case "Roles":

                    rolesAjoutes.Clear();
                    rolesModifies.Clear();
                    rolesSupprimes.Clear();

                    break;

                case "Employes_Projets":

                    employesProjetsAjoutes.Clear();
                    employesProjetsModifies.Clear();
                    employesProjetsSupprimes.Clear();

                    break;
            }
        }



    }
}
