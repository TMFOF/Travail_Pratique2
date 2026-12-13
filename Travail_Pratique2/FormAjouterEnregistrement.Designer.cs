namespace Travail_Pratique2
{
    partial class FormAjouterEnregistrement
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelDepartements = new Panel();
            txtNomDepartement = new TextBox();
            lblNomDepartement = new Label();
            btnAjouter = new Button();
            btnAnnuler = new Button();
            panelDepartements.SuspendLayout();
            SuspendLayout();
            // 
            // panelDepartements
            // 
            panelDepartements.BorderStyle = BorderStyle.FixedSingle;
            panelDepartements.Controls.Add(txtNomDepartement);
            panelDepartements.Controls.Add(lblNomDepartement);
            panelDepartements.Location = new Point(218, 50);
            panelDepartements.Name = "panelDepartements";
            panelDepartements.Size = new Size(400, 141);
            panelDepartements.TabIndex = 0;
            // 
            // txtNomDepartement
            // 
            txtNomDepartement.Location = new Point(181, 54);
            txtNomDepartement.Name = "txtNomDepartement";
            txtNomDepartement.Size = new Size(100, 23);
            txtNomDepartement.TabIndex = 1;
            // 
            // lblNomDepartement
            // 
            lblNomDepartement.AutoSize = true;
            lblNomDepartement.Location = new Point(24, 62);
            lblNomDepartement.Name = "lblNomDepartement";
            lblNomDepartement.Size = new Size(131, 15);
            lblNomDepartement.TabIndex = 0;
            lblNomDepartement.Text = "Nom du département : ";
            // 
            // btnAjouter
            // 
            btnAjouter.Location = new Point(249, 211);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(125, 23);
            btnAjouter.TabIndex = 1;
            btnAjouter.Text = "Ajouter";
            btnAjouter.UseVisualStyleBackColor = true;
            btnAjouter.Click += btnAjouter_Click;
            // 
            // btnAnnuler
            // 
            btnAnnuler.Location = new Point(434, 211);
            btnAnnuler.Name = "btnAnnuler";
            btnAnnuler.Size = new Size(134, 23);
            btnAnnuler.TabIndex = 2;
            btnAnnuler.Text = "Annuler";
            btnAnnuler.UseVisualStyleBackColor = true;
            btnAnnuler.Click += btnAnnuler_Click;
            // 
            // FormAjouterEnregistrement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnAnnuler);
            Controls.Add(btnAjouter);
            Controls.Add(panelDepartements);
            Name = "FormAjouterEnregistrement";
            Text = "FormAjouterEnregistrement";
            panelDepartements.ResumeLayout(false);
            panelDepartements.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelDepartements;
        private TextBox txtNomDepartement;
        private Label lblNomDepartement;
        private Button btnAjouter;
        private Button btnAnnuler;
    }
}