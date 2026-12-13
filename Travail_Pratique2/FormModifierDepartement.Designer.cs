namespace Travail_Pratique2
{
    partial class FormModifierDepartement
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
            lblIdDepartement = new Label();
            txtIdDepartement = new TextBox();
            lblNomDepartement = new Label();
            txtNomDepartement = new TextBox();
            btnModifier = new Button();
            btnAnnuler = new Button();
            groupBox1 = new GroupBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // lblIdDepartement
            // 
            lblIdDepartement.AutoSize = true;
            lblIdDepartement.Location = new Point(60, 83);
            lblIdDepartement.Name = "lblIdDepartement";
            lblIdDepartement.Size = new Size(112, 15);
            lblIdDepartement.TabIndex = 0;
            lblIdDepartement.Text = "ID du département :";
            // 
            // txtIdDepartement
            // 
            txtIdDepartement.Location = new Point(212, 75);
            txtIdDepartement.Name = "txtIdDepartement";
            txtIdDepartement.Size = new Size(100, 23);
            txtIdDepartement.TabIndex = 1;
            // 
            // lblNomDepartement
            // 
            lblNomDepartement.AutoSize = true;
            lblNomDepartement.Location = new Point(60, 145);
            lblNomDepartement.Name = "lblNomDepartement";
            lblNomDepartement.Size = new Size(128, 15);
            lblNomDepartement.TabIndex = 2;
            lblNomDepartement.Text = "Nom du département :";
            // 
            // txtNomDepartement
            // 
            txtNomDepartement.Location = new Point(212, 137);
            txtNomDepartement.Name = "txtNomDepartement";
            txtNomDepartement.Size = new Size(100, 23);
            txtNomDepartement.TabIndex = 3;
            // 
            // btnModifier
            // 
            btnModifier.Location = new Point(113, 214);
            btnModifier.Name = "btnModifier";
            btnModifier.Size = new Size(75, 23);
            btnModifier.TabIndex = 4;
            btnModifier.Text = "Modifier";
            btnModifier.UseVisualStyleBackColor = true;
            // 
            // btnAnnuler
            // 
            btnAnnuler.Location = new Point(237, 214);
            btnAnnuler.Name = "btnAnnuler";
            btnAnnuler.Size = new Size(75, 23);
            btnAnnuler.TabIndex = 5;
            btnAnnuler.Text = "Annuler";
            btnAnnuler.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblIdDepartement);
            groupBox1.Controls.Add(btnAnnuler);
            groupBox1.Controls.Add(txtIdDepartement);
            groupBox1.Controls.Add(btnModifier);
            groupBox1.Controls.Add(txtNomDepartement);
            groupBox1.Controls.Add(lblNomDepartement);
            groupBox1.Location = new Point(171, 77);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(438, 271);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "Modifier un département";
            // 
            // FormModifierDepartement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox1);
            Name = "FormModifierDepartement";
            Text = "FormModifierDepartement";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblIdDepartement;
        private TextBox txtIdDepartement;
        private Label lblNomDepartement;
        private TextBox txtNomDepartement;
        private Button btnModifier;
        private Button btnAnnuler;
        private GroupBox groupBox1;
    }
}