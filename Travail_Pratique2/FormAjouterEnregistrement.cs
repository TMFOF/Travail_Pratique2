
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Travail_Pratique2
{
    public partial class FormAjouterEnregistrement : Form
    {
        // Contient le nom de la table sélectionnée.
        private string tableActive;


        public FormAjouterEnregistrement(string nomTable)
        {
            InitializeComponent();

            tableActive = nomTable;

            Text = "Ajouter un enregistrement - " + tableActive;

            StartPosition = FormStartPosition.CenterParent;
        }
    }
}
