namespace frame
{
    partial class FormVeterinaire
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabUsers = new System.Windows.Forms.TabPage();
            this.btnLoadRDV = new System.Windows.Forms.Button();
            this.gridRDV = new System.Windows.Forms.DataGridView();
            this.tabMed = new System.Windows.Forms.TabPage();
            this.txtDiag = new System.Windows.Forms.TextBox();
            this.txtTraitement = new System.Windows.Forms.TextBox();
            this.txtRemarques = new System.Windows.Forms.TextBox();
            this.txtIdAnimal = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnAddConsult = new System.Windows.Forms.Button();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.txtVaccin = new System.Windows.Forms.TextBox();
            this.dtVaccin = new System.Windows.Forms.DateTimePicker();
            this.dtRappel = new System.Windows.Forms.DateTimePicker();
            this.txtIdAnima = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnAddVaccin = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.gridMed = new System.Windows.Forms.DataGridView();
            this.btnLoadMed = new System.Windows.Forms.Button();
            this.btnUtiliserMed = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.txtIdMed = new System.Windows.Forms.TextBox();
            this.txtQuantiteUtilisee = new System.Windows.Forms.TextBox();
            this.tabControl1.SuspendLayout();
            this.tabUsers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridRDV)).BeginInit();
            this.tabMed.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridMed)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(198, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(318, 38);
            this.label1.TabIndex = 0;
            this.label1.Text = "Page du vétérinaire";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabUsers);
            this.tabControl1.Controls.Add(this.tabMed);
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(21, 59);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(755, 383);
            this.tabControl1.TabIndex = 1;
            // 
            // tabUsers
            // 
            this.tabUsers.Controls.Add(this.btnLoadRDV);
            this.tabUsers.Controls.Add(this.gridRDV);
            this.tabUsers.Location = new System.Drawing.Point(4, 25);
            this.tabUsers.Name = "tabUsers";
            this.tabUsers.Size = new System.Drawing.Size(747, 354);
            this.tabUsers.TabIndex = 0;
            this.tabUsers.Text = "RENDEZ-VOUS";
            // 
            // btnLoadRDV
            // 
            this.btnLoadRDV.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoadRDV.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnLoadRDV.Location = new System.Drawing.Point(454, 297);
            this.btnLoadRDV.Name = "btnLoadRDV";
            this.btnLoadRDV.Size = new System.Drawing.Size(205, 37);
            this.btnLoadRDV.TabIndex = 0;
            this.btnLoadRDV.Text = "Afficher rendez-vous";
            this.btnLoadRDV.Click += new System.EventHandler(this.btnLoadRDV_Click);
            // 
            // gridRDV
            // 
            this.gridRDV.ColumnHeadersHeight = 29;
            this.gridRDV.Location = new System.Drawing.Point(73, 26);
            this.gridRDV.Name = "gridRDV";
            this.gridRDV.RowHeadersWidth = 51;
            this.gridRDV.Size = new System.Drawing.Size(449, 256);
            this.gridRDV.TabIndex = 1;
            // 
            // tabMed
            // 
            this.tabMed.Controls.Add(this.txtDiag);
            this.tabMed.Controls.Add(this.txtTraitement);
            this.tabMed.Controls.Add(this.txtRemarques);
            this.tabMed.Controls.Add(this.txtIdAnimal);
            this.tabMed.Controls.Add(this.label9);
            this.tabMed.Controls.Add(this.label8);
            this.tabMed.Controls.Add(this.label7);
            this.tabMed.Controls.Add(this.label4);
            this.tabMed.Controls.Add(this.btnAddConsult);
            this.tabMed.Location = new System.Drawing.Point(4, 25);
            this.tabMed.Name = "tabMed";
            this.tabMed.Size = new System.Drawing.Size(747, 354);
            this.tabMed.TabIndex = 1;
            this.tabMed.Text = "CONSULTATION";
            // 
            // txtDiag
            // 
            this.txtDiag.Location = new System.Drawing.Point(219, 56);
            this.txtDiag.Name = "txtDiag";
            this.txtDiag.Size = new System.Drawing.Size(100, 22);
            this.txtDiag.TabIndex = 0;
            // 
            // txtTraitement
            // 
            this.txtTraitement.Location = new System.Drawing.Point(219, 125);
            this.txtTraitement.Name = "txtTraitement";
            this.txtTraitement.Size = new System.Drawing.Size(100, 22);
            this.txtTraitement.TabIndex = 1;
            // 
            // txtRemarques
            // 
            this.txtRemarques.Location = new System.Drawing.Point(219, 187);
            this.txtRemarques.Name = "txtRemarques";
            this.txtRemarques.Size = new System.Drawing.Size(100, 22);
            this.txtRemarques.TabIndex = 2;
            // 
            // txtIdAnimal
            // 
            this.txtIdAnimal.Location = new System.Drawing.Point(219, 240);
            this.txtIdAnimal.Name = "txtIdAnimal";
            this.txtIdAnimal.Size = new System.Drawing.Size(100, 22);
            this.txtIdAnimal.TabIndex = 3;
            // 
            // label9
            // 
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.label9.Location = new System.Drawing.Point(69, 59);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(100, 23);
            this.label9.TabIndex = 4;
            this.label9.Text = "Diagnostic";
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.label8.Location = new System.Drawing.Point(69, 125);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(100, 23);
            this.label8.TabIndex = 5;
            this.label8.Text = "Traitement";
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.label7.Location = new System.Drawing.Point(69, 186);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(100, 23);
            this.label7.TabIndex = 6;
            this.label7.Text = "Remarques";
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.label4.Location = new System.Drawing.Point(69, 243);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(100, 23);
            this.label4.TabIndex = 7;
            this.label4.Text = "ID Animal";
            // 
            // btnAddConsult
            // 
            this.btnAddConsult.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddConsult.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnAddConsult.Location = new System.Drawing.Point(451, 279);
            this.btnAddConsult.Name = "btnAddConsult";
            this.btnAddConsult.Size = new System.Drawing.Size(157, 37);
            this.btnAddConsult.TabIndex = 8;
            this.btnAddConsult.Text = "Ajouter";
            this.btnAddConsult.Click += new System.EventHandler(this.btnAddConsult_Click);
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.txtVaccin);
            this.tabPage1.Controls.Add(this.dtVaccin);
            this.tabPage1.Controls.Add(this.dtRappel);
            this.tabPage1.Controls.Add(this.txtIdAnima);
            this.tabPage1.Controls.Add(this.label6);
            this.tabPage1.Controls.Add(this.label5);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.btnAddVaccin);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Size = new System.Drawing.Size(747, 354);
            this.tabPage1.TabIndex = 2;
            this.tabPage1.Text = "VACCINATION";
            // 
            // txtVaccin
            // 
            this.txtVaccin.Location = new System.Drawing.Point(199, 43);
            this.txtVaccin.Name = "txtVaccin";
            this.txtVaccin.Size = new System.Drawing.Size(100, 22);
            this.txtVaccin.TabIndex = 0;
            // 
            // dtVaccin
            // 
            this.dtVaccin.Location = new System.Drawing.Point(199, 110);
            this.dtVaccin.Name = "dtVaccin";
            this.dtVaccin.Size = new System.Drawing.Size(200, 22);
            this.dtVaccin.TabIndex = 1;
            // 
            // dtRappel
            // 
            this.dtRappel.Location = new System.Drawing.Point(199, 177);
            this.dtRappel.Name = "dtRappel";
            this.dtRappel.Size = new System.Drawing.Size(200, 22);
            this.dtRappel.TabIndex = 2;
            // 
            // txtIdAnima
            // 
            this.txtIdAnima.Location = new System.Drawing.Point(199, 227);
            this.txtIdAnima.Name = "txtIdAnima";
            this.txtIdAnima.Size = new System.Drawing.Size(100, 22);
            this.txtIdAnima.TabIndex = 3;
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.label6.Location = new System.Drawing.Point(54, 43);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(139, 23);
            this.label6.TabIndex = 4;
            this.label6.Text = "Vaccin";
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.label5.Location = new System.Drawing.Point(54, 109);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(139, 23);
            this.label5.TabIndex = 5;
            this.label5.Text = "Date Vaccin";
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.label3.Location = new System.Drawing.Point(54, 176);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(139, 23);
            this.label3.TabIndex = 6;
            this.label3.Text = "Date Rappel";
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.label2.Location = new System.Drawing.Point(54, 226);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(139, 23);
            this.label2.TabIndex = 7;
            this.label2.Text = "ID Animal";
            // 
            // btnAddVaccin
            // 
            this.btnAddVaccin.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddVaccin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnAddVaccin.Location = new System.Drawing.Point(419, 282);
            this.btnAddVaccin.Name = "btnAddVaccin";
            this.btnAddVaccin.Size = new System.Drawing.Size(115, 39);
            this.btnAddVaccin.TabIndex = 8;
            this.btnAddVaccin.Text = "Ajouter";
            this.btnAddVaccin.Click += new System.EventHandler(this.btnAddVaccin_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnLogout.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnLogout.Location = new System.Drawing.Point(597, 468);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(211, 29);
            this.btnLogout.TabIndex = 2;
            this.btnLogout.Text = "Déconnexion";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.txtQuantiteUtilisee);
            this.tabPage2.Controls.Add(this.txtIdMed);
            this.tabPage2.Controls.Add(this.label11);
            this.tabPage2.Controls.Add(this.label10);
            this.tabPage2.Controls.Add(this.btnUtiliserMed);
            this.tabPage2.Controls.Add(this.btnLoadMed);
            this.tabPage2.Controls.Add(this.gridMed);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Size = new System.Drawing.Size(747, 354);
            this.tabPage2.TabIndex = 3;
            this.tabPage2.Text = "MÉDICAMENTS";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // gridMed
            // 
            this.gridMed.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridMed.Location = new System.Drawing.Point(403, 21);
            this.gridMed.Name = "gridMed";
            this.gridMed.RowHeadersWidth = 51;
            this.gridMed.RowTemplate.Height = 24;
            this.gridMed.Size = new System.Drawing.Size(302, 217);
            this.gridMed.TabIndex = 0;
            // 
            // btnLoadMed
            // 
            this.btnLoadMed.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoadMed.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnLoadMed.Location = new System.Drawing.Point(253, 298);
            this.btnLoadMed.Name = "btnLoadMed";
            this.btnLoadMed.Size = new System.Drawing.Size(137, 44);
            this.btnLoadMed.TabIndex = 1;
            this.btnLoadMed.Text = "charger médicaments";
            this.btnLoadMed.UseVisualStyleBackColor = true;
            this.btnLoadMed.Click += new System.EventHandler(this.btnLoadMed_Click);
            // 
            // btnUtiliserMed
            // 
            this.btnUtiliserMed.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUtiliserMed.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnUtiliserMed.Location = new System.Drawing.Point(416, 298);
            this.btnUtiliserMed.Name = "btnUtiliserMed";
            this.btnUtiliserMed.Size = new System.Drawing.Size(118, 44);
            this.btnUtiliserMed.TabIndex = 2;
            this.btnUtiliserMed.Text = "consommer médicament";
            this.btnUtiliserMed.UseVisualStyleBackColor = true;
            this.btnUtiliserMed.Click += new System.EventHandler(this.btnUtiliserMed_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.label10.Location = new System.Drawing.Point(41, 67);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(135, 20);
            this.label10.TabIndex = 3;
            this.label10.Text = "ID medicament";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.label11.Location = new System.Drawing.Point(41, 144);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(160, 20);
            this.label11.TabIndex = 4;
            this.label11.Text = "Quantite a utiliser";
            // 
            // txtIdMed
            // 
            this.txtIdMed.Location = new System.Drawing.Point(222, 65);
            this.txtIdMed.Name = "txtIdMed";
            this.txtIdMed.Size = new System.Drawing.Size(100, 22);
            this.txtIdMed.TabIndex = 5;
            // 
            // txtQuantiteUtilisee
            // 
            this.txtQuantiteUtilisee.Location = new System.Drawing.Point(237, 142);
            this.txtQuantiteUtilisee.Name = "txtQuantiteUtilisee";
            this.txtQuantiteUtilisee.Size = new System.Drawing.Size(100, 22);
            this.txtQuantiteUtilisee.TabIndex = 6;
            // 
            // FormVeterinaire
            // 
            this.BackgroundImage = global::frame.Properties.Resources.job562_nunoon_10;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(820, 509);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.btnLogout);
            this.Name = "FormVeterinaire";
            this.Text = "FormVeterinaire";
            this.Load += new System.EventHandler(this.FormVeterinaire_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabUsers.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridRDV)).EndInit();
            this.tabMed.ResumeLayout(false);
            this.tabMed.PerformLayout();
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridMed)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabUsers;
        private System.Windows.Forms.Button btnLoadRDV;
        private System.Windows.Forms.DataGridView gridRDV;

        private System.Windows.Forms.TabPage tabMed;
        private System.Windows.Forms.Button btnAddConsult;
        private System.Windows.Forms.TextBox txtRemarques;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtTraitement;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtDiag;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtIdAnimal;
        private System.Windows.Forms.Label label4;

        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Button btnAddVaccin;
        private System.Windows.Forms.DateTimePicker dtRappel;
        private System.Windows.Forms.DateTimePicker dtVaccin;
        private System.Windows.Forms.TextBox txtIdAnima;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtVaccin;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TextBox txtQuantiteUtilisee;
        private System.Windows.Forms.TextBox txtIdMed;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button btnUtiliserMed;
        private System.Windows.Forms.Button btnLoadMed;
        private System.Windows.Forms.DataGridView gridMed;
    }
}