
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Travail_Pratique2
{
    public partial class FormAjouterEnregistrement : Form
    {
        // Contient le nom de la table sélectionnée.
        private string tableActive;

        public Departements NouveauDepartement { get; private set; }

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

                    // Vérifier que le champ n'est pas vide.
                    if (string.IsNullOrWhiteSpace(txtNomDepartement.Text))
                    {
                        MessageBox.Show(
                            "Le nom du département est obligatoire."
                        );

                        return;
                    }

                    // Créer un nouveau département.
                    NouveauDepartement = new Departements
                    {
                        nom_departement = txtNomDepartement.Text.Trim()
                    };

                    DialogResult = DialogResult.OK;

                    Close();

                    break;
            }
        }
    }
}
