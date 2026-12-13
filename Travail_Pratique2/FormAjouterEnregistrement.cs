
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
            // Masquer le panneau.
            panelDepartements.Visible = false;

            switch (tableActive)
            {
                case "Departements":
                    panelDepartements.Visible = true;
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
