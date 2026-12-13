
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Travail_Pratique2
{
    public partial class FormAjouterEnregistrement : Form
    {
        // Contient le nom de la table sélectionnée.
        private string tableActive;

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

                date_embauche = dtpDateEmbauche.Value.Date,

                date_fin = dtpDateFinEmploye.Checked
                    ? dtpDateFinEmploye.Value.Date
                    : null,

                id_departement = cmbDepartement.SelectedIndex != -1
                    ? (int)cmbDepartement.SelectedValue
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

                date_debut = dtpDateDebutProjet.Value.Date,

                date_fin = dtpDateFinProjet.Checked
                    ? dtpDateFinProjet.Value.Date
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

    }
}
