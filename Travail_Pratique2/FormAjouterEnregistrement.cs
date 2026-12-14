
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace Travail_Pratique2
{
    public partial class FormAjouterEnregistrement : Form
    {
        // Contient le nom de la table sélectionnée.
        private string tableActive;

        private bool modeModification = false;

        private object? enregistrementSelectionne;

        public Departements? NouveauDepartement { get; private set; }
       
        public Employes? NouvelEmploye { get; private set; }

        public Projets? NouveauProjet { get; private set; }

        public Roles? NouveauRole { get; private set; }

        public Employes_Projets? NouveauEmployeProjet { get; private set; }

        public FormAjouterEnregistrement(string nomTable)
        {
            InitializeComponent();

            tableActive = nomTable;

            Text = "Ajouter un enregistrement - " + tableActive;

            StartPosition = FormStartPosition.CenterParent;

            AfficherPanel();

            Load += FormAjouterEnregistrement_Load;
        }

        public FormAjouterEnregistrement(
        string nomTable, object enregistrement)
        : this(nomTable)
        {
            modeModification = true;

            enregistrementSelectionne = enregistrement;

            Text = "Modifier un enregistrement - " + tableActive;

            btnAjouter.Text = "Modifier";
        }



        private void AfficherPanel()
        {
            // Masquer tous les panneaux.
            panelDepartements.Enabled = false;
            panelEmployes.Enabled = false;
            panelProjets.Enabled = false;
            panelRoles.Enabled = false;
            panelEmployesProjets.Enabled = false;

            // Afficher uniquement le panneau correspondant.
            switch (tableActive)
            {
                case "Departements":
                    panelDepartements.Enabled = true;
                    break;

                case "Employes":
                    panelEmployes.Enabled = true;
                    break;

                case "Projets":
                    panelProjets.Enabled = true;
                    break;

                case "Roles":
                    panelRoles.Enabled = true;
                    break;

                case "Employes_Projets":
                    panelEmployesProjets.Enabled = true;
                    break;
            }
        }


        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            switch (tableActive)
            {
                case "Departements":
                    AjouterDepartement();
                    break;

                case "Employes":
                    AjouterEmploye();
                    break;

                case "Projets":
                    AjouterProjet();
                    break;

                case "Roles":
                    AjouterRole();
                    break;

                case "Employes_Projets":
                    AjouterEmployeProjet();
                    break;
            }
        }

        private void AjouterDepartement()
        {
            if (string.IsNullOrWhiteSpace(txtNomDepartement.Text))
            {
                MessageBox.Show("Le nom du département est obligatoire.");
                return;
            }

            NouveauDepartement = new Departements
            {
                nom_departement = txtNomDepartement.Text.Trim()
            };

            DialogResult = DialogResult.OK;
            Close();
        }


        private void AjouterEmploye()
        {
            if (string.IsNullOrWhiteSpace(txtPrenom.Text))
            {
                MessageBox.Show("Le prénom est obligatoire.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNom.Text))
            {
                MessageBox.Show("Le nom est obligatoire.");
                return;
            }

            decimal? salaire = null;
          

            if (!string.IsNullOrWhiteSpace(txtSalaire.Text))
            {
                if (!decimal.TryParse(txtSalaire.Text, out decimal montant))
                {
                    MessageBox.Show("Le salaire doit être un nombre.");
                    return;
                }

                if (montant < 0)
                {
                    MessageBox.Show("Le salaire ne peut pas être négatif.");
                    return;
                }

                if (montant > 9999999999.99m)
                {
                    MessageBox.Show("Le salaire est trop élevé.");
                    return;
                }

                if (decimal.Round(montant, 2) != montant)
                {
                    MessageBox.Show(
                        "Le salaire doit avoir au maximum deux décimales.");
                    return;
                }

                salaire = montant;
            }

            if (dtpDateFinEmploye.Checked &&
                dtpDateFinEmploye.Value.Date < dtpDateEmbauche.Value.Date)
            {
                MessageBox.Show("La date de fin doit être supérieure ou égale à la date d'embauche.");
                return;
            }

            NouvelEmploye = new Employes
            {
                prenom = txtPrenom.Text.Trim(),
                nom = txtNom.Text.Trim(),

                date_embauche = DateTime.SpecifyKind(
                dtpDateEmbauche.Value.Date, DateTimeKind.Utc),

                date_fin = dtpDateFinEmploye.Checked
                ? DateTime.SpecifyKind(
                dtpDateFinEmploye.Value.Date, DateTimeKind.Utc)
                : null,

                id_departement = cmbDepartement.SelectedValue is int id
                ? id
                : null,

                salaire = salaire
            };

            DialogResult = DialogResult.OK;
            Close();
        }

        private void AjouterProjet()
        {
            if (string.IsNullOrWhiteSpace(txtNomProjet.Text))
            {
                MessageBox.Show("Le nom du projet est obligatoire.");
                return;
            }

            if (dtpDateFinProjet.Checked &&
                dtpDateFinProjet.Value.Date < dtpDateDebutProjet.Value.Date)
            {
                MessageBox.Show("La date de fin ne peut pas précéder la date de début.");
                return;
            }

            NouveauProjet = new Projets
            {
                nom_projet = txtNomProjet.Text.Trim(),

                date_debut = DateTime.SpecifyKind(
             dtpDateDebutProjet.Value.Date, DateTimeKind.Utc),

             date_fin = dtpDateFinProjet.Checked
             ? DateTime.SpecifyKind(
             dtpDateFinProjet.Value.Date, DateTimeKind.Utc)
             : null
            };

            DialogResult = DialogResult.OK;
            Close();
        }


        private void AjouterRole()
        {
            if (string.IsNullOrWhiteSpace(txtNomRole.Text))
            {
                MessageBox.Show("Le nom du rôle est obligatoire.");
                return;
            }

            NouveauRole = new Roles
            {
                nom_role = txtNomRole.Text.Trim()
            };

            DialogResult = DialogResult.OK;
            Close();
        }


        private void AjouterEmployeProjet()
        {
            if (cmbEmploye.SelectedIndex == -1)
            {
                MessageBox.Show("Veuillez sélectionner un employé.");
                return;
            }

            if (cmbProjet.SelectedIndex == -1)
            {
                MessageBox.Show("Veuillez sélectionner un projet.");
                return;
            }

            if (cmbRole.SelectedIndex == -1)
            {
                MessageBox.Show("Veuillez sélectionner un rôle.");
                return;
            }

            NouveauEmployeProjet = new Employes_Projets
            {
                id_employe = (int)cmbEmploye.SelectedValue,
                id_projet = (int)cmbProjet.SelectedValue,
                id_role = (int)cmbRole.SelectedValue
            };

            DialogResult = DialogResult.OK;
            Close();
        }



        private async Task ChargerDepartementsAsync()
        {
            using (var context = new PostgreSQLDbContext())
            {
                cmbDepartement.DisplayMember = "nom_departement";
                cmbDepartement.ValueMember = "id_departement";

                cmbDepartement.DataSource = await context.Departements
                    .OrderBy(d => d.nom_departement)
                    .ToListAsync();

                cmbDepartement.SelectedIndex = -1;
            }
        }

        private async Task ChargerEmployesAsync()
        {
            using (var context = new PostgreSQLDbContext())
            {
                cmbEmploye.DisplayMember = "nom_complet";
                cmbEmploye.ValueMember = "id_employe";

                cmbEmploye.DataSource = await context.Employes
                    .OrderBy(e => e.nom)
                    .Select(e => new
                    {
                        e.id_employe,
                        nom_complet = e.prenom + " " + e.nom
                    })
                    .ToListAsync();

                cmbEmploye.SelectedIndex = -1;
            }
        }


        private async Task ChargerProjetsAsync()
        {
            using (var context = new PostgreSQLDbContext())
            {
                cmbProjet.DisplayMember = "nom_projet";
                cmbProjet.ValueMember = "id_projet";

                cmbProjet.DataSource = await context.Projets
                    .OrderBy(p => p.nom_projet)
                    .ToListAsync();

                cmbProjet.SelectedIndex = -1;
            }
        }

        private async Task ChargerRolesAsync()
        {
            using (var context = new PostgreSQLDbContext())
            {
                cmbRole.DisplayMember = "nom_role";
                cmbRole.ValueMember = "id_role";

                cmbRole.DataSource = await context.Roles
                    .OrderBy(r => r.nom_role)
                    .ToListAsync();

                cmbRole.SelectedIndex = -1;
            }
        }

        private void RemplirChampsModification()
        {
            switch (tableActive)
            {
                case "Departements":

                    if (enregistrementSelectionne is Departements departement)
                    {
                        txtNomDepartement.Text = departement.nom_departement;
                    }

                    break;

                case "Employes":

                    if (enregistrementSelectionne is Employes employe)
                    {
                        txtPrenom.Text = employe.prenom;
                        txtNom.Text = employe.nom;

                        dtpDateEmbauche.Value = employe.date_embauche;

                        dtpDateFinEmploye.Value =
                            employe.date_fin ?? DateTime.Today;

                        dtpDateFinEmploye.Checked =
                            employe.date_fin.HasValue;

                        txtSalaire.Text = employe.salaire?.ToString() ?? "";

                        if (employe.id_departement.HasValue)
                        {
                            cmbDepartement.SelectedValue =
                                employe.id_departement.Value;
                        }
                        else
                        {
                            cmbDepartement.SelectedIndex = -1;
                        }
                    }

                    break;

                case "Projets":

                    if (enregistrementSelectionne is Projets projet)
                    {
                        txtNomProjet.Text = projet.nom_projet;

                        dtpDateDebutProjet.Value = projet.date_debut;

                        dtpDateFinProjet.Value =
                            projet.date_fin ?? DateTime.Today;

                        dtpDateFinProjet.Checked =
                            projet.date_fin.HasValue;
                    }

                    break;

                case "Roles":

                    if (enregistrementSelectionne is Roles role)
                    {
                        txtNomRole.Text = role.nom_role;
                    }

                    break;

                case "Employes_Projets":

                    if (enregistrementSelectionne is Employes_Projets ep)
                    {
                        cmbEmploye.SelectedValue = ep.id_employe;
                        cmbProjet.SelectedValue = ep.id_projet;
                        cmbRole.SelectedValue = ep.id_role;

                        // Protéger la clé primaire composée.
                        cmbEmploye.Enabled = false;
                        cmbProjet.Enabled = false;

                        cmbRole.Enabled = true;
                    }

                    break;
            }
        }
        private async void FormAjouterEnregistrement_Load(object? sender, EventArgs e)
        {
            btnAjouter.Enabled = false;

            try
            {
                switch (tableActive)
                {
                    case "Employes":
                        await ChargerDepartementsAsync();
                        break;

                    case "Employes_Projets":
                        await ChargerEmployesAsync();
                        await ChargerProjetsAsync();
                        await ChargerRolesAsync();
                        break;
                }

                // Remplir les champs uniquement en mode modification.
                if (modeModification)
                {
                    RemplirChampsModification();
                }

                btnAjouter.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur de chargement : " + ex.Message);
            }
        }
    }
}
