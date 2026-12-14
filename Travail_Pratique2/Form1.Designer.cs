namespace Travail_Pratique2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            progressBar1 = new ProgressBar();
            groupBox5 = new GroupBox();
            btnEmployesRoles = new Button();
            btnrelationEmployesProjets = new Button();
            btnEmployesDepartements = new Button();
            groupBox4 = new GroupBox();
            btnEmployes = new Button();
            btnDepartements = new Button();
            btnEmployesProjets = new Button();
            btnRoles = new Button();
            btnProjets = new Button();
            groupBox2 = new GroupBox();
            lbMessage = new Label();
            lbStatut = new Label();
            btnSuivants = new Button();
            btnBlocPrecedent = new Button();
            btnBlocSuivant = new Button();
            btnSuivant = new Button();
            btnPrecedent = new Button();
            btnPrecedents = new Button();
            dgvDonnee = new DataGridView();
            btnAnnulerModifications = new GroupBox();
            btnTestConnexion = new Button();
            btnEnregister = new Button();
            btnSupprimer = new Button();
            btnModifier = new Button();
            btnAjouter = new Button();
            button1 = new Button();
            groupBox1.SuspendLayout();
            groupBox5.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDonnee).BeginInit();
            btnAnnulerModifications.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(progressBar1);
            groupBox1.Controls.Add(groupBox5);
            groupBox1.Controls.Add(groupBox4);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(216, 445);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Menu";
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(12, 385);
            progressBar1.MarqueeAnimationSpeed = 30;
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(192, 44);
            progressBar1.Style = ProgressBarStyle.Marquee;
            progressBar1.TabIndex = 2;
            progressBar1.Visible = false;
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(btnEmployesRoles);
            groupBox5.Controls.Add(btnrelationEmployesProjets);
            groupBox5.Controls.Add(btnEmployesDepartements);
            groupBox5.Location = new Point(6, 214);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(204, 165);
            groupBox5.TabIndex = 1;
            groupBox5.TabStop = false;
            groupBox5.Text = "Relation entre les Tables";
            // 
            // btnEmployesRoles
            // 
            btnEmployesRoles.BackColor = SystemColors.ControlLight;
            btnEmployesRoles.Location = new Point(6, 126);
            btnEmployesRoles.Name = "btnEmployesRoles";
            btnEmployesRoles.Size = new Size(192, 23);
            btnEmployesRoles.TabIndex = 3;
            btnEmployesRoles.Text = "Employés par rôle";
            btnEmployesRoles.UseVisualStyleBackColor = false;
            btnEmployesRoles.Click += btnEmployesRoles_Click;
            // 
            // btnrelationEmployesProjets
            // 
            btnrelationEmployesProjets.BackColor = SystemColors.ControlLight;
            btnrelationEmployesProjets.Location = new Point(6, 78);
            btnrelationEmployesProjets.Name = "btnrelationEmployesProjets";
            btnrelationEmployesProjets.Size = new Size(192, 23);
            btnrelationEmployesProjets.TabIndex = 2;
            btnrelationEmployesProjets.Text = "Employés par projet";
            btnrelationEmployesProjets.UseVisualStyleBackColor = false;
            btnrelationEmployesProjets.Click += btnrelationEmployesProjets_Click;
            // 
            // btnEmployesDepartements
            // 
            btnEmployesDepartements.BackColor = SystemColors.ControlLight;
            btnEmployesDepartements.Location = new Point(6, 31);
            btnEmployesDepartements.Name = "btnEmployesDepartements";
            btnEmployesDepartements.Size = new Size(192, 23);
            btnEmployesDepartements.TabIndex = 1;
            btnEmployesDepartements.Text = "Employés par departement";
            btnEmployesDepartements.UseVisualStyleBackColor = false;
            btnEmployesDepartements.Click += btnEmployesDepartements_Click;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(btnEmployes);
            groupBox4.Controls.Add(btnDepartements);
            groupBox4.Controls.Add(btnEmployesProjets);
            groupBox4.Controls.Add(btnRoles);
            groupBox4.Controls.Add(btnProjets);
            groupBox4.Location = new Point(6, 31);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(204, 165);
            groupBox4.TabIndex = 0;
            groupBox4.TabStop = false;
            groupBox4.Text = "Tables";
            // 
            // btnEmployes
            // 
            btnEmployes.BackColor = SystemColors.ControlLight;
            btnEmployes.Location = new Point(6, 22);
            btnEmployes.Name = "btnEmployes";
            btnEmployes.Size = new Size(192, 23);
            btnEmployes.TabIndex = 5;
            btnEmployes.Text = "Employés ";
            btnEmployes.UseVisualStyleBackColor = false;
            btnEmployes.Click += btnEmployes_Click;
            // 
            // btnDepartements
            // 
            btnDepartements.BackColor = SystemColors.ControlLight;
            btnDepartements.Location = new Point(6, 51);
            btnDepartements.Name = "btnDepartements";
            btnDepartements.Size = new Size(192, 23);
            btnDepartements.TabIndex = 4;
            btnDepartements.Text = "Departements";
            btnDepartements.UseVisualStyleBackColor = false;
            btnDepartements.Click += btnDepartements_Click;
            // 
            // btnEmployesProjets
            // 
            btnEmployesProjets.BackColor = SystemColors.ControlLight;
            btnEmployesProjets.Location = new Point(6, 135);
            btnEmployesProjets.Name = "btnEmployesProjets";
            btnEmployesProjets.Size = new Size(192, 23);
            btnEmployesProjets.TabIndex = 3;
            btnEmployesProjets.Text = "Employés -> Projets";
            btnEmployesProjets.UseVisualStyleBackColor = false;
            btnEmployesProjets.Click += btnEmployesProjets_Click;
            // 
            // btnRoles
            // 
            btnRoles.BackColor = SystemColors.ControlLight;
            btnRoles.Location = new Point(6, 106);
            btnRoles.Name = "btnRoles";
            btnRoles.Size = new Size(192, 23);
            btnRoles.TabIndex = 2;
            btnRoles.Text = "Rôles";
            btnRoles.UseVisualStyleBackColor = false;
            btnRoles.Click += btnRoles_Click;
            // 
            // btnProjets
            // 
            btnProjets.BackColor = SystemColors.ControlLight;
            btnProjets.Location = new Point(6, 77);
            btnProjets.Name = "btnProjets";
            btnProjets.Size = new Size(192, 23);
            btnProjets.TabIndex = 1;
            btnProjets.Text = "Projets";
            btnProjets.UseVisualStyleBackColor = false;
            btnProjets.Click += btnProjets_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lbMessage);
            groupBox2.Controls.Add(lbStatut);
            groupBox2.Controls.Add(btnSuivants);
            groupBox2.Controls.Add(btnBlocPrecedent);
            groupBox2.Controls.Add(btnBlocSuivant);
            groupBox2.Controls.Add(btnSuivant);
            groupBox2.Controls.Add(btnPrecedent);
            groupBox2.Controls.Add(btnPrecedents);
            groupBox2.Controls.Add(dgvDonnee);
            groupBox2.Location = new Point(248, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(868, 445);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Affichage  des tables";
            // 
            // lbMessage
            // 
            lbMessage.AutoSize = true;
            lbMessage.Location = new Point(126, 414);
            lbMessage.Name = "lbMessage";
            lbMessage.Size = new Size(0, 15);
            lbMessage.TabIndex = 8;
            // 
            // lbStatut
            // 
            lbStatut.AutoSize = true;
            lbStatut.Location = new Point(6, 414);
            lbStatut.Name = "lbStatut";
            lbStatut.Size = new Size(100, 15);
            lbStatut.TabIndex = 7;
            lbStatut.Text = "Téléchargement : ";
            // 
            // btnSuivants
            // 
            btnSuivants.Location = new Point(754, 410);
            btnSuivants.Name = "btnSuivants";
            btnSuivants.Size = new Size(33, 23);
            btnSuivants.TabIndex = 6;
            btnSuivants.Text = ">>";
            btnSuivants.UseVisualStyleBackColor = true;
            btnSuivants.Click += btnSuivants_Click;
            // 
            // btnBlocPrecedent
            // 
            btnBlocPrecedent.Location = new Point(793, 410);
            btnBlocPrecedent.Name = "btnBlocPrecedent";
            btnBlocPrecedent.Size = new Size(34, 23);
            btnBlocPrecedent.TabIndex = 5;
            btnBlocPrecedent.Text = "|<";
            btnBlocPrecedent.UseVisualStyleBackColor = true;
            btnBlocPrecedent.Click += btnBlocPrecedent_Click;
            // 
            // btnBlocSuivant
            // 
            btnBlocSuivant.Location = new Point(833, 410);
            btnBlocSuivant.Name = "btnBlocSuivant";
            btnBlocSuivant.Size = new Size(29, 23);
            btnBlocSuivant.TabIndex = 4;
            btnBlocSuivant.Text = ">|";
            btnBlocSuivant.UseVisualStyleBackColor = true;
            btnBlocSuivant.Click += btnBlocSuivant_Click;
            // 
            // btnSuivant
            // 
            btnSuivant.Location = new Point(683, 410);
            btnSuivant.Name = "btnSuivant";
            btnSuivant.Size = new Size(28, 23);
            btnSuivant.TabIndex = 3;
            btnSuivant.Text = ">";
            btnSuivant.UseVisualStyleBackColor = true;
            btnSuivant.Click += btnSuivant_Click;
            // 
            // btnPrecedent
            // 
            btnPrecedent.Location = new Point(651, 410);
            btnPrecedent.Name = "btnPrecedent";
            btnPrecedent.Size = new Size(26, 23);
            btnPrecedent.TabIndex = 2;
            btnPrecedent.Text = "<";
            btnPrecedent.UseVisualStyleBackColor = true;
            btnPrecedent.Click += btnPrecedent_Click;
            // 
            // btnPrecedents
            // 
            btnPrecedents.Location = new Point(717, 410);
            btnPrecedents.Name = "btnPrecedents";
            btnPrecedents.Size = new Size(31, 23);
            btnPrecedents.TabIndex = 1;
            btnPrecedents.Text = "<<";
            btnPrecedents.UseVisualStyleBackColor = true;
            btnPrecedents.Click += btnPrecedents_Click;
            // 
            // dgvDonnee
            // 
            dgvDonnee.AllowUserToAddRows = false;
            dgvDonnee.AllowUserToDeleteRows = false;
            dgvDonnee.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDonnee.Location = new Point(6, 22);
            dgvDonnee.MultiSelect = false;
            dgvDonnee.Name = "dgvDonnee";
            dgvDonnee.ReadOnly = true;
            dgvDonnee.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDonnee.Size = new Size(856, 370);
            dgvDonnee.TabIndex = 0;
            // 
            // btnAnnulerModifications
            // 
            btnAnnulerModifications.Controls.Add(button1);
            btnAnnulerModifications.Controls.Add(btnTestConnexion);
            btnAnnulerModifications.Controls.Add(btnEnregister);
            btnAnnulerModifications.Controls.Add(btnSupprimer);
            btnAnnulerModifications.Controls.Add(btnModifier);
            btnAnnulerModifications.Controls.Add(btnAjouter);
            btnAnnulerModifications.Location = new Point(7, 460);
            btnAnnulerModifications.Name = "btnAnnulerModifications";
            btnAnnulerModifications.Size = new Size(1109, 253);
            btnAnnulerModifications.TabIndex = 2;
            btnAnnulerModifications.TabStop = false;
            btnAnnulerModifications.Text = "Enregistrement";
            // 
            // btnTestConnexion
            // 
            btnTestConnexion.Location = new Point(11, 218);
            btnTestConnexion.Name = "btnTestConnexion";
            btnTestConnexion.Size = new Size(141, 25);
            btnTestConnexion.TabIndex = 14;
            btnTestConnexion.Text = "Test de connexion";
            btnTestConnexion.UseVisualStyleBackColor = true;
            btnTestConnexion.Click += button12_Click;
            // 
            // btnEnregister
            // 
            btnEnregister.Location = new Point(1012, 218);
            btnEnregister.Name = "btnEnregister";
            btnEnregister.Size = new Size(91, 23);
            btnEnregister.TabIndex = 13;
            btnEnregister.Text = "Enregistrer";
            btnEnregister.UseVisualStyleBackColor = true;
            btnEnregister.Click += btnEnregister_Click;
            // 
            // btnSupprimer
            // 
            btnSupprimer.Location = new Point(596, 220);
            btnSupprimer.Name = "btnSupprimer";
            btnSupprimer.Size = new Size(83, 23);
            btnSupprimer.TabIndex = 12;
            btnSupprimer.Text = "Supprimer";
            btnSupprimer.UseVisualStyleBackColor = true;
            btnSupprimer.Click += btnSupprimer_Click;
            // 
            // btnModifier
            // 
            btnModifier.Location = new Point(499, 219);
            btnModifier.Name = "btnModifier";
            btnModifier.Size = new Size(91, 23);
            btnModifier.TabIndex = 11;
            btnModifier.Text = "Modifier";
            btnModifier.UseVisualStyleBackColor = true;
            btnModifier.Click += btnModifier_Click;
            // 
            // btnAjouter
            // 
            btnAjouter.Location = new Point(401, 218);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(92, 23);
            btnAjouter.TabIndex = 10;
            btnAjouter.Text = "Ajouter";
            btnAjouter.UseVisualStyleBackColor = true;
            btnAjouter.Click += btnAjouter_Click;
            // 
            // button1
            // 
            button1.Location = new Point(685, 220);
            button1.Name = "button1";
            button1.Size = new Size(174, 23);
            button1.TabIndex = 15;
            button1.Text = "Annuler les modifications";
            button1.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1148, 725);
            Controls.Add(btnAnnulerModifications);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox5.ResumeLayout(false);
            groupBox4.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDonnee).EndInit();
            btnAnnulerModifications.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private DataGridView dgvDonnee;
        private Button btnSuivants;
        private Button btnBlocPrecedent;
        private Button btnBlocSuivant;
        private Button btnSuivant;
        private Button btnPrecedent;
        private Button btnPrecedents;
        private GroupBox btnAnnulerModifications;
        private Button btnAjouter;
        private Button btnEnregister;
        private Button btnSupprimer;
        private Button btnModifier;
        private Button btnTestConnexion;
        private GroupBox groupBox4;
        private GroupBox groupBox5;
        private Button btnDepartements;
        private Button btnEmployesProjets;
        private Button btnRoles;
        private Button btnProjets;
        private Button btnEmployesRoles;
        private Button btnrelationEmployesProjets;
        private Button btnEmployesDepartements;
        private Button btnEmployes;
        private Label lbStatut;
        private Label lbMessage;
        private ProgressBar progressBar1;
        private Button button1;
    }
}
