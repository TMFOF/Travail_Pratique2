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
            label11 = new Label();
            txtNomDepartement = new TextBox();
            lblNomDepartement = new Label();
            btnAjouter = new Button();
            btnAnnuler = new Button();
            panelEmployes = new Panel();
            label12 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            cmbDepartement = new ComboBox();
            dtpDateFinEmploye = new DateTimePicker();
            dtpDateEmbauche = new DateTimePicker();
            txtSalaire = new TextBox();
            txtPrenom = new TextBox();
            txtNom = new TextBox();
            panelProjets = new Panel();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            dtpDateFinProjet = new DateTimePicker();
            dtpDateDebutProjet = new DateTimePicker();
            txtNomProjet = new TextBox();
            panelRoles = new Panel();
            label14 = new Label();
            txtNomRole = new TextBox();
            label10 = new Label();
            label13 = new Label();
            panelEmployesProjets = new Panel();
            label17 = new Label();
            label16 = new Label();
            label15 = new Label();
            cmbRole = new ComboBox();
            cmbProjet = new ComboBox();
            cmbEmploye = new ComboBox();
            label18 = new Label();
            panelDepartements.SuspendLayout();
            panelEmployes.SuspendLayout();
            panelProjets.SuspendLayout();
            panelRoles.SuspendLayout();
            panelEmployesProjets.SuspendLayout();
            SuspendLayout();
            // 
            // panelDepartements
            // 
            panelDepartements.BorderStyle = BorderStyle.FixedSingle;
            panelDepartements.Controls.Add(label11);
            panelDepartements.Controls.Add(txtNomDepartement);
            panelDepartements.Controls.Add(lblNomDepartement);
            panelDepartements.Location = new Point(442, 20);
            panelDepartements.Name = "panelDepartements";
            panelDepartements.Size = new Size(326, 120);
            panelDepartements.TabIndex = 0;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(3, 11);
            label11.Name = "label11";
            label11.Size = new Size(134, 15);
            label11.TabIndex = 1;
            label11.Text = "Ajouter un département";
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
            btnAjouter.Location = new Point(473, 593);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(125, 23);
            btnAjouter.TabIndex = 1;
            btnAjouter.Text = "Ajouter";
            btnAjouter.UseVisualStyleBackColor = true;
            btnAjouter.Click += btnAjouter_Click;
            // 
            // btnAnnuler
            // 
            btnAnnuler.Location = new Point(634, 593);
            btnAnnuler.Name = "btnAnnuler";
            btnAnnuler.Size = new Size(134, 23);
            btnAnnuler.TabIndex = 2;
            btnAnnuler.Text = "Annuler";
            btnAnnuler.UseVisualStyleBackColor = true;
            btnAnnuler.Click += btnAnnuler_Click;
            // 
            // panelEmployes
            // 
            panelEmployes.BorderStyle = BorderStyle.FixedSingle;
            panelEmployes.Controls.Add(label12);
            panelEmployes.Controls.Add(label6);
            panelEmployes.Controls.Add(label5);
            panelEmployes.Controls.Add(label4);
            panelEmployes.Controls.Add(label3);
            panelEmployes.Controls.Add(label2);
            panelEmployes.Controls.Add(label1);
            panelEmployes.Controls.Add(cmbDepartement);
            panelEmployes.Controls.Add(dtpDateFinEmploye);
            panelEmployes.Controls.Add(dtpDateEmbauche);
            panelEmployes.Controls.Add(txtSalaire);
            panelEmployes.Controls.Add(txtPrenom);
            panelEmployes.Controls.Add(txtNom);
            panelEmployes.Location = new Point(20, 20);
            panelEmployes.Name = "panelEmployes";
            panelEmployes.Size = new Size(400, 350);
            panelEmployes.TabIndex = 5;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(3, 11);
            label12.Name = "label12";
            label12.Size = new Size(112, 15);
            label12.TabIndex = 2;
            label12.Text = "Ajouter un employé";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(214, 45);
            label6.Name = "label6";
            label6.Size = new Size(40, 15);
            label6.TabIndex = 11;
            label6.Text = "Nom :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(31, 114);
            label5.Name = "label5";
            label5.Size = new Size(106, 15);
            label5.TabIndex = 10;
            label5.Text = "Date d'embauche :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(214, 114);
            label4.Name = "label4";
            label4.Size = new Size(70, 15);
            label4.TabIndex = 9;
            label4.Text = "Date de fin :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(31, 181);
            label3.Name = "label3";
            label3.Size = new Size(86, 15);
            label3.TabIndex = 8;
            label3.Text = "Départerment :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(31, 244);
            label2.Name = "label2";
            label2.Size = new Size(41, 15);
            label2.TabIndex = 7;
            label2.Text = "Salaire";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(31, 45);
            label1.Name = "label1";
            label1.Size = new Size(58, 15);
            label1.TabIndex = 6;
            label1.Text = "Prénom : ";
            // 
            // cmbDepartement
            // 
            cmbDepartement.FormattingEnabled = true;
            cmbDepartement.Location = new Point(31, 199);
            cmbDepartement.Name = "cmbDepartement";
            cmbDepartement.Size = new Size(324, 23);
            cmbDepartement.TabIndex = 5;
            // 
            // dtpDateFinEmploye
            // 
            dtpDateFinEmploye.Location = new Point(214, 132);
            dtpDateFinEmploye.Name = "dtpDateFinEmploye";
            dtpDateFinEmploye.Size = new Size(141, 23);
            dtpDateFinEmploye.TabIndex = 4;
            // 
            // dtpDateEmbauche
            // 
            dtpDateEmbauche.Location = new Point(31, 132);
            dtpDateEmbauche.Name = "dtpDateEmbauche";
            dtpDateEmbauche.Size = new Size(141, 23);
            dtpDateEmbauche.TabIndex = 3;
            // 
            // txtSalaire
            // 
            txtSalaire.Location = new Point(31, 262);
            txtSalaire.Name = "txtSalaire";
            txtSalaire.Size = new Size(324, 23);
            txtSalaire.TabIndex = 2;
            // 
            // txtPrenom
            // 
            txtPrenom.Location = new Point(31, 63);
            txtPrenom.Name = "txtPrenom";
            txtPrenom.Size = new Size(141, 23);
            txtPrenom.TabIndex = 1;
            // 
            // txtNom
            // 
            txtNom.Location = new Point(214, 63);
            txtNom.Name = "txtNom";
            txtNom.Size = new Size(141, 23);
            txtNom.TabIndex = 0;
            // 
            // panelProjets
            // 
            panelProjets.Controls.Add(label18);
            panelProjets.Controls.Add(label9);
            panelProjets.Controls.Add(label8);
            panelProjets.Controls.Add(label7);
            panelProjets.Controls.Add(dtpDateFinProjet);
            panelProjets.Controls.Add(dtpDateDebutProjet);
            panelProjets.Controls.Add(txtNomProjet);
            panelProjets.Location = new Point(442, 146);
            panelProjets.Name = "panelProjets";
            panelProjets.Size = new Size(326, 140);
            panelProjets.TabIndex = 6;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(14, 73);
            label9.Name = "label9";
            label9.Size = new Size(87, 15);
            label9.TabIndex = 5;
            label9.Text = "Date de début :";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(182, 73);
            label8.Name = "label8";
            label8.Size = new Size(70, 15);
            label8.TabIndex = 4;
            label8.Text = "Date de fin :";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(14, 29);
            label7.Name = "label7";
            label7.Size = new Size(91, 15);
            label7.TabIndex = 3;
            label7.Text = "Nom du projet :";
            // 
            // dtpDateFinProjet
            // 
            dtpDateFinProjet.Location = new Point(182, 91);
            dtpDateFinProjet.Name = "dtpDateFinProjet";
            dtpDateFinProjet.Size = new Size(132, 23);
            dtpDateFinProjet.TabIndex = 2;
            // 
            // dtpDateDebutProjet
            // 
            dtpDateDebutProjet.Location = new Point(14, 91);
            dtpDateDebutProjet.Name = "dtpDateDebutProjet";
            dtpDateDebutProjet.Size = new Size(132, 23);
            dtpDateDebutProjet.TabIndex = 1;
            // 
            // txtNomProjet
            // 
            txtNomProjet.Location = new Point(14, 47);
            txtNomProjet.Name = "txtNomProjet";
            txtNomProjet.Size = new Size(300, 23);
            txtNomProjet.TabIndex = 0;
            // 
            // panelRoles
            // 
            panelRoles.Controls.Add(label14);
            panelRoles.Controls.Add(txtNomRole);
            panelRoles.Controls.Add(label10);
            panelRoles.Location = new Point(442, 292);
            panelRoles.Name = "panelRoles";
            panelRoles.Size = new Size(326, 78);
            panelRoles.TabIndex = 7;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(14, 44);
            label14.Name = "label14";
            label14.Size = new Size(80, 15);
            label14.TabIndex = 2;
            label14.Text = "Nom du rôle :";
            // 
            // txtNomRole
            // 
            txtNomRole.Location = new Point(111, 36);
            txtNomRole.Name = "txtNomRole";
            txtNomRole.Size = new Size(203, 23);
            txtNomRole.TabIndex = 1;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(3, 14);
            label10.Name = "label10";
            label10.Size = new Size(86, 15);
            label10.TabIndex = 0;
            label10.Text = "Ajouter un rôle";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(4, 9);
            label13.Name = "label13";
            label13.Size = new Size(177, 15);
            label13.TabIndex = 8;
            label13.Text = "Associer un employé à un projet";
            // 
            // panelEmployesProjets
            // 
            panelEmployesProjets.Controls.Add(label17);
            panelEmployesProjets.Controls.Add(label16);
            panelEmployesProjets.Controls.Add(label15);
            panelEmployesProjets.Controls.Add(cmbRole);
            panelEmployesProjets.Controls.Add(cmbProjet);
            panelEmployesProjets.Controls.Add(cmbEmploye);
            panelEmployesProjets.Controls.Add(label13);
            panelEmployesProjets.Location = new Point(20, 376);
            panelEmployesProjets.Name = "panelEmployesProjets";
            panelEmployesProjets.Size = new Size(748, 195);
            panelEmployesProjets.TabIndex = 9;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(550, 52);
            label17.Name = "label17";
            label17.Size = new Size(36, 15);
            label17.TabIndex = 14;
            label17.Text = "Rôle :";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(269, 52);
            label16.Name = "label16";
            label16.Size = new Size(44, 15);
            label16.TabIndex = 13;
            label16.Text = "Projet :";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(15, 52);
            label15.Name = "label15";
            label15.Size = new Size(59, 15);
            label15.TabIndex = 12;
            label15.Text = "Employé :";
            // 
            // cmbRole
            // 
            cmbRole.FormattingEnabled = true;
            cmbRole.Location = new Point(550, 70);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(186, 23);
            cmbRole.TabIndex = 11;
            // 
            // cmbProjet
            // 
            cmbProjet.FormattingEnabled = true;
            cmbProjet.Location = new Point(269, 70);
            cmbProjet.Name = "cmbProjet";
            cmbProjet.Size = new Size(186, 23);
            cmbProjet.TabIndex = 10;
            // 
            // cmbEmploye
            // 
            cmbEmploye.FormattingEnabled = true;
            cmbEmploye.Location = new Point(15, 70);
            cmbEmploye.Name = "cmbEmploye";
            cmbEmploye.Size = new Size(186, 23);
            cmbEmploye.TabIndex = 9;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(4, 3);
            label18.Name = "label18";
            label18.Size = new Size(97, 15);
            label18.TabIndex = 6;
            label18.Text = "Ajouter un projet";
            // 
            // FormAjouterEnregistrement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 628);
            Controls.Add(panelEmployesProjets);
            Controls.Add(panelRoles);
            Controls.Add(panelProjets);
            Controls.Add(panelEmployes);
            Controls.Add(btnAnnuler);
            Controls.Add(btnAjouter);
            Controls.Add(panelDepartements);
            Name = "FormAjouterEnregistrement";
            Text = "FormAjouterEnregistrement";
            panelDepartements.ResumeLayout(false);
            panelDepartements.PerformLayout();
            panelEmployes.ResumeLayout(false);
            panelEmployes.PerformLayout();
            panelProjets.ResumeLayout(false);
            panelProjets.PerformLayout();
            panelRoles.ResumeLayout(false);
            panelRoles.PerformLayout();
            panelEmployesProjets.ResumeLayout(false);
            panelEmployesProjets.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelDepartements;
        private TextBox txtNomDepartement;
        private Label lblNomDepartement;
        private Button btnAjouter;
        private Button btnAnnuler;
        private FlowLayoutPanel flowLayoutPanel1;
        private Panel panelEmployes;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private ComboBox cmbDepartement;
        private DateTimePicker dtpDateFinEmploye;
        private DateTimePicker dtpDateEmbauche;
        private TextBox txtSalaire;
        private TextBox txtPrenom;
        private TextBox txtNom;
        private Panel panelProjets;
        private Label label9;
        private Label label8;
        private Label label7;
        private DateTimePicker dtpDateFinProjet;
        private DateTimePicker dtpDateDebutProjet;
        private TextBox txtNomProjet;
        private Label label11;
        private Label label12;
        private Panel panelRoles;
        private Label label14;
        private TextBox txtNomRole;
        private Label label10;
        private Label label13;
        private Panel panelEmployesProjets;
        private ComboBox cmbRole;
        private ComboBox cmbProjet;
        private ComboBox cmbEmploye;
        private Label label17;
        private Label label16;
        private Label label15;
        private Label label18;
    }
}