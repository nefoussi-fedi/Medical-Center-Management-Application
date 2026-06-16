namespace frame
{
    partial class FormSecretaire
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.btnAddProp = new System.Windows.Forms.Button();
            this.btnLoadProp = new System.Windows.Forms.Button();
            this.btnUpdateProp = new System.Windows.Forms.Button();
            this.btnDeleteProp = new System.Windows.Forms.Button();
            this.txtNom = new System.Windows.Forms.TextBox();
            this.txtPrenom = new System.Windows.Forms.TextBox();
            this.txtTel = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtAdresse = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.gridProp = new System.Windows.Forms.DataGridView();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.btnAddAnimal = new System.Windows.Forms.Button();
            this.btnLoadAnimal = new System.Windows.Forms.Button();
            this.btnDeleteAnimal = new System.Windows.Forms.Button();
            this.txtNomAnimal = new System.Windows.Forms.TextBox();
            this.txtEspece = new System.Windows.Forms.TextBox();
            this.txtRace = new System.Windows.Forms.TextBox();
            this.txtSexe = new System.Windows.Forms.TextBox();
            this.dtNaissance = new System.Windows.Forms.DateTimePicker();
            this.txtPoids = new System.Windows.Forms.TextBox();
            this.txtIdProp = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.gridAnimal = new System.Windows.Forms.DataGridView();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.btnAddRDV = new System.Windows.Forms.Button();
            this.btnLoadRDV = new System.Windows.Forms.Button();
            this.btnDeleteRDV = new System.Windows.Forms.Button();
            this.dtDate = new System.Windows.Forms.DateTimePicker();
            this.txtHeure = new System.Windows.Forms.TextBox();
            this.txtMotif = new System.Windows.Forms.TextBox();
            this.txtIdAnimal = new System.Windows.Forms.TextBox();
            this.txtIdVet = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.gridRDV = new System.Windows.Forms.DataGridView();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.btnAddFacture = new System.Windows.Forms.Button();
            this.btnLoadFacture = new System.Windows.Forms.Button();
            this.txtMontant = new System.Windows.Forms.TextBox();
            this.txtIdPro = new System.Windows.Forms.TextBox();
            this.montant = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.gridFacture = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.label19 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.label25 = new System.Windows.Forms.Label();
            this.label26 = new System.Windows.Forms.Label();
            this.label27 = new System.Windows.Forms.Label();
            this.label28 = new System.Windows.Forms.Label();
            this.label29 = new System.Windows.Forms.Label();
            this.label30 = new System.Windows.Forms.Label();
            this.label31 = new System.Windows.Forms.Label();
            this.label32 = new System.Windows.Forms.Label();
            this.label33 = new System.Windows.Forms.Label();
            this.label34 = new System.Windows.Forms.Label();
            this.label35 = new System.Windows.Forms.Label();
            this.label36 = new System.Windows.Forms.Label();
            this.label37 = new System.Windows.Forms.Label();
            this.label38 = new System.Windows.Forms.Label();
            this.tabPage5 = new System.Windows.Forms.TabPage();
            this.gridRecherche = new System.Windows.Forms.DataGridView();
            this.txtNomProprietaire = new System.Windows.Forms.TextBox();
            this.txtNomAnima = new System.Windows.Forms.TextBox();
            this.txtDateRDV = new System.Windows.Forms.TextBox();
            this.label39 = new System.Windows.Forms.Label();
            this.label40 = new System.Windows.Forms.Label();
            this.label41 = new System.Windows.Forms.Label();
            this.btnRechercheMulti = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridProp)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridAnimal)).BeginInit();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridRDV)).BeginInit();
            this.tabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridFacture)).BeginInit();
            this.tabPage5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridRecherche)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Controls.Add(this.tabPage4);
            this.tabControl1.Controls.Add(this.tabPage5);
            this.tabControl1.Location = new System.Drawing.Point(50, 62);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(694, 358);
            this.tabControl1.TabIndex = 1;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.label24);
            this.tabPage1.Controls.Add(this.label23);
            this.tabPage1.Controls.Add(this.label22);
            this.tabPage1.Controls.Add(this.label21);
            this.tabPage1.Controls.Add(this.label19);
            this.tabPage1.Controls.Add(this.btnAddProp);
            this.tabPage1.Controls.Add(this.btnLoadProp);
            this.tabPage1.Controls.Add(this.btnUpdateProp);
            this.tabPage1.Controls.Add(this.btnDeleteProp);
            this.tabPage1.Controls.Add(this.txtNom);
            this.tabPage1.Controls.Add(this.txtPrenom);
            this.tabPage1.Controls.Add(this.txtTel);
            this.tabPage1.Controls.Add(this.txtEmail);
            this.tabPage1.Controls.Add(this.txtAdresse);
            this.tabPage1.Controls.Add(this.label5);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.label4);
            this.tabPage1.Controls.Add(this.label6);
            this.tabPage1.Controls.Add(this.gridProp);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Size = new System.Drawing.Size(686, 329);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "PROPRIÉTAIRES";
            // 
            // btnAddProp
            // 
            this.btnAddProp.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddProp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnAddProp.Location = new System.Drawing.Point(226, 277);
            this.btnAddProp.Name = "btnAddProp";
            this.btnAddProp.Size = new System.Drawing.Size(97, 35);
            this.btnAddProp.TabIndex = 0;
            this.btnAddProp.Text = "Ajouter";
            this.btnAddProp.Click += new System.EventHandler(this.btnAddProp_Click);
            // 
            // btnLoadProp
            // 
            this.btnLoadProp.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoadProp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnLoadProp.Location = new System.Drawing.Point(345, 277);
            this.btnLoadProp.Name = "btnLoadProp";
            this.btnLoadProp.Size = new System.Drawing.Size(97, 35);
            this.btnLoadProp.TabIndex = 1;
            this.btnLoadProp.Text = "Afficher";
            this.btnLoadProp.Click += new System.EventHandler(this.btnLoadProp_Click);
            // 
            // btnUpdateProp
            // 
            this.btnUpdateProp.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateProp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnUpdateProp.Location = new System.Drawing.Point(449, 277);
            this.btnUpdateProp.Name = "btnUpdateProp";
            this.btnUpdateProp.Size = new System.Drawing.Size(97, 35);
            this.btnUpdateProp.TabIndex = 2;
            this.btnUpdateProp.Text = "Modifier";
            this.btnUpdateProp.Click += new System.EventHandler(this.btnUpdateProp_Click);
            // 
            // btnDeleteProp
            // 
            this.btnDeleteProp.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteProp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnDeleteProp.Location = new System.Drawing.Point(573, 277);
            this.btnDeleteProp.Name = "btnDeleteProp";
            this.btnDeleteProp.Size = new System.Drawing.Size(97, 35);
            this.btnDeleteProp.TabIndex = 3;
            this.btnDeleteProp.Text = "Supprimer";
            this.btnDeleteProp.Click += new System.EventHandler(this.btnDeleteProp_Click);
            // 
            // txtNom
            // 
            this.txtNom.Location = new System.Drawing.Point(156, 16);
            this.txtNom.Name = "txtNom";
            this.txtNom.Size = new System.Drawing.Size(100, 22);
            this.txtNom.TabIndex = 4;
            // 
            // txtPrenom
            // 
            this.txtPrenom.Location = new System.Drawing.Point(156, 62);
            this.txtPrenom.Name = "txtPrenom";
            this.txtPrenom.Size = new System.Drawing.Size(100, 22);
            this.txtPrenom.TabIndex = 5;
            // 
            // txtTel
            // 
            this.txtTel.Location = new System.Drawing.Point(156, 119);
            this.txtTel.Name = "txtTel";
            this.txtTel.Size = new System.Drawing.Size(100, 22);
            this.txtTel.TabIndex = 6;
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(156, 173);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(100, 22);
            this.txtEmail.TabIndex = 7;
            // 
            // txtAdresse
            // 
            this.txtAdresse.Location = new System.Drawing.Point(156, 223);
            this.txtAdresse.Name = "txtAdresse";
            this.txtAdresse.Size = new System.Drawing.Size(100, 22);
            this.txtAdresse.TabIndex = 8;
            // 
            // label5
            // 
            this.label5.Location = new System.Drawing.Point(0, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(100, 23);
            this.label5.TabIndex = 9;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(0, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 23);
            this.label2.TabIndex = 10;
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(0, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 23);
            this.label3.TabIndex = 11;
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(0, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(100, 23);
            this.label4.TabIndex = 12;
            // 
            // label6
            // 
            this.label6.Location = new System.Drawing.Point(0, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(100, 23);
            this.label6.TabIndex = 13;
            // 
            // gridProp
            // 
            this.gridProp.ColumnHeadersHeight = 29;
            this.gridProp.Location = new System.Drawing.Point(345, 16);
            this.gridProp.Name = "gridProp";
            this.gridProp.RowHeadersWidth = 51;
            this.gridProp.Size = new System.Drawing.Size(299, 229);
            this.gridProp.TabIndex = 14;
            this.gridProp.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridProp_CellContentClick);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.label31);
            this.tabPage2.Controls.Add(this.label30);
            this.tabPage2.Controls.Add(this.label25);
            this.tabPage2.Controls.Add(this.label26);
            this.tabPage2.Controls.Add(this.label27);
            this.tabPage2.Controls.Add(this.label28);
            this.tabPage2.Controls.Add(this.label29);
            this.tabPage2.Controls.Add(this.btnAddAnimal);
            this.tabPage2.Controls.Add(this.btnLoadAnimal);
            this.tabPage2.Controls.Add(this.btnDeleteAnimal);
            this.tabPage2.Controls.Add(this.txtNomAnimal);
            this.tabPage2.Controls.Add(this.txtEspece);
            this.tabPage2.Controls.Add(this.txtRace);
            this.tabPage2.Controls.Add(this.txtSexe);
            this.tabPage2.Controls.Add(this.dtNaissance);
            this.tabPage2.Controls.Add(this.txtPoids);
            this.tabPage2.Controls.Add(this.txtIdProp);
            this.tabPage2.Controls.Add(this.label10);
            this.tabPage2.Controls.Add(this.label9);
            this.tabPage2.Controls.Add(this.label8);
            this.tabPage2.Controls.Add(this.label7);
            this.tabPage2.Controls.Add(this.label11);
            this.tabPage2.Controls.Add(this.label12);
            this.tabPage2.Controls.Add(this.label13);
            this.tabPage2.Controls.Add(this.gridAnimal);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Size = new System.Drawing.Size(686, 329);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "ANIMAUX";
            // 
            // btnAddAnimal
            // 
            this.btnAddAnimal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddAnimal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnAddAnimal.Location = new System.Drawing.Point(327, 284);
            this.btnAddAnimal.Name = "btnAddAnimal";
            this.btnAddAnimal.Size = new System.Drawing.Size(102, 33);
            this.btnAddAnimal.TabIndex = 0;
            this.btnAddAnimal.Text = "Ajouter";
            this.btnAddAnimal.Click += new System.EventHandler(this.btnAddAnimal_Click);
            // 
            // btnLoadAnimal
            // 
            this.btnLoadAnimal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoadAnimal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnLoadAnimal.Location = new System.Drawing.Point(447, 284);
            this.btnLoadAnimal.Name = "btnLoadAnimal";
            this.btnLoadAnimal.Size = new System.Drawing.Size(102, 33);
            this.btnLoadAnimal.TabIndex = 1;
            this.btnLoadAnimal.Text = "Afficher";
            this.btnLoadAnimal.Click += new System.EventHandler(this.btnLoadAnimal_Click);
            // 
            // btnDeleteAnimal
            // 
            this.btnDeleteAnimal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteAnimal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnDeleteAnimal.Location = new System.Drawing.Point(571, 284);
            this.btnDeleteAnimal.Name = "btnDeleteAnimal";
            this.btnDeleteAnimal.Size = new System.Drawing.Size(102, 33);
            this.btnDeleteAnimal.TabIndex = 2;
            this.btnDeleteAnimal.Text = "Supprimer";
            this.btnDeleteAnimal.Click += new System.EventHandler(this.btnDeleteAnimal_Click);
            // 
            // txtNomAnimal
            // 
            this.txtNomAnimal.Location = new System.Drawing.Point(155, 25);
            this.txtNomAnimal.Name = "txtNomAnimal";
            this.txtNomAnimal.Size = new System.Drawing.Size(100, 22);
            this.txtNomAnimal.TabIndex = 3;
            // 
            // txtEspece
            // 
            this.txtEspece.Location = new System.Drawing.Point(155, 73);
            this.txtEspece.Name = "txtEspece";
            this.txtEspece.Size = new System.Drawing.Size(100, 22);
            this.txtEspece.TabIndex = 4;
            // 
            // txtRace
            // 
            this.txtRace.Location = new System.Drawing.Point(155, 122);
            this.txtRace.Name = "txtRace";
            this.txtRace.Size = new System.Drawing.Size(100, 22);
            this.txtRace.TabIndex = 5;
            // 
            // txtSexe
            // 
            this.txtSexe.Location = new System.Drawing.Point(155, 164);
            this.txtSexe.Name = "txtSexe";
            this.txtSexe.Size = new System.Drawing.Size(100, 22);
            this.txtSexe.TabIndex = 6;
            // 
            // dtNaissance
            // 
            this.dtNaissance.Location = new System.Drawing.Point(155, 203);
            this.dtNaissance.Name = "dtNaissance";
            this.dtNaissance.Size = new System.Drawing.Size(200, 22);
            this.dtNaissance.TabIndex = 7;
            // 
            // txtPoids
            // 
            this.txtPoids.Location = new System.Drawing.Point(155, 248);
            this.txtPoids.Name = "txtPoids";
            this.txtPoids.Size = new System.Drawing.Size(100, 22);
            this.txtPoids.TabIndex = 8;
            // 
            // txtIdProp
            // 
            this.txtIdProp.Location = new System.Drawing.Point(155, 290);
            this.txtIdProp.Name = "txtIdProp";
            this.txtIdProp.Size = new System.Drawing.Size(100, 22);
            this.txtIdProp.TabIndex = 9;
            // 
            // label10
            // 
            this.label10.Location = new System.Drawing.Point(0, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(100, 23);
            this.label10.TabIndex = 10;
            // 
            // label9
            // 
            this.label9.Location = new System.Drawing.Point(0, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(100, 23);
            this.label9.TabIndex = 11;
            // 
            // label8
            // 
            this.label8.Location = new System.Drawing.Point(0, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(100, 23);
            this.label8.TabIndex = 12;
            // 
            // label7
            // 
            this.label7.Location = new System.Drawing.Point(0, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(100, 23);
            this.label7.TabIndex = 13;
            // 
            // label11
            // 
            this.label11.Location = new System.Drawing.Point(0, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(100, 23);
            this.label11.TabIndex = 14;
            // 
            // label12
            // 
            this.label12.Location = new System.Drawing.Point(0, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(100, 23);
            this.label12.TabIndex = 15;
            // 
            // label13
            // 
            this.label13.Location = new System.Drawing.Point(0, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(100, 23);
            this.label13.TabIndex = 16;
            // 
            // gridAnimal
            // 
            this.gridAnimal.ColumnHeadersHeight = 29;
            this.gridAnimal.Location = new System.Drawing.Point(361, 16);
            this.gridAnimal.Name = "gridAnimal";
            this.gridAnimal.RowHeadersWidth = 51;
            this.gridAnimal.Size = new System.Drawing.Size(299, 243);
            this.gridAnimal.TabIndex = 17;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.label36);
            this.tabPage3.Controls.Add(this.label35);
            this.tabPage3.Controls.Add(this.label34);
            this.tabPage3.Controls.Add(this.label33);
            this.tabPage3.Controls.Add(this.label32);
            this.tabPage3.Controls.Add(this.btnAddRDV);
            this.tabPage3.Controls.Add(this.btnLoadRDV);
            this.tabPage3.Controls.Add(this.btnDeleteRDV);
            this.tabPage3.Controls.Add(this.dtDate);
            this.tabPage3.Controls.Add(this.txtHeure);
            this.tabPage3.Controls.Add(this.txtMotif);
            this.tabPage3.Controls.Add(this.txtIdAnimal);
            this.tabPage3.Controls.Add(this.txtIdVet);
            this.tabPage3.Controls.Add(this.label17);
            this.tabPage3.Controls.Add(this.label16);
            this.tabPage3.Controls.Add(this.label15);
            this.tabPage3.Controls.Add(this.label14);
            this.tabPage3.Controls.Add(this.label18);
            this.tabPage3.Controls.Add(this.gridRDV);
            this.tabPage3.Location = new System.Drawing.Point(4, 25);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(686, 329);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "RENDEZ-VOUS";
            // 
            // btnAddRDV
            // 
            this.btnAddRDV.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddRDV.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnAddRDV.Location = new System.Drawing.Point(329, 277);
            this.btnAddRDV.Name = "btnAddRDV";
            this.btnAddRDV.Size = new System.Drawing.Size(113, 29);
            this.btnAddRDV.TabIndex = 0;
            this.btnAddRDV.Text = "ajouter";
            this.btnAddRDV.Click += new System.EventHandler(this.btnAddRDV_Click);
            // 
            // btnLoadRDV
            // 
            this.btnLoadRDV.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoadRDV.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnLoadRDV.Location = new System.Drawing.Point(448, 277);
            this.btnLoadRDV.Name = "btnLoadRDV";
            this.btnLoadRDV.Size = new System.Drawing.Size(113, 29);
            this.btnLoadRDV.TabIndex = 1;
            this.btnLoadRDV.Text = "afficher";
            this.btnLoadRDV.Click += new System.EventHandler(this.btnLoadRDV_Click);
            // 
            // btnDeleteRDV
            // 
            this.btnDeleteRDV.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteRDV.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnDeleteRDV.Location = new System.Drawing.Point(570, 277);
            this.btnDeleteRDV.Name = "btnDeleteRDV";
            this.btnDeleteRDV.Size = new System.Drawing.Size(113, 29);
            this.btnDeleteRDV.TabIndex = 2;
            this.btnDeleteRDV.Text = "supprimer";
            this.btnDeleteRDV.Click += new System.EventHandler(this.btnDeleteRDV_Click);
            // 
            // dtDate
            // 
            this.dtDate.Location = new System.Drawing.Point(148, 31);
            this.dtDate.Name = "dtDate";
            this.dtDate.Size = new System.Drawing.Size(200, 22);
            this.dtDate.TabIndex = 3;
            // 
            // txtHeure
            // 
            this.txtHeure.Location = new System.Drawing.Point(148, 77);
            this.txtHeure.Name = "txtHeure";
            this.txtHeure.Size = new System.Drawing.Size(100, 22);
            this.txtHeure.TabIndex = 4;
            // 
            // txtMotif
            // 
            this.txtMotif.Location = new System.Drawing.Point(148, 137);
            this.txtMotif.Name = "txtMotif";
            this.txtMotif.Size = new System.Drawing.Size(100, 22);
            this.txtMotif.TabIndex = 5;
            // 
            // txtIdAnimal
            // 
            this.txtIdAnimal.Location = new System.Drawing.Point(148, 196);
            this.txtIdAnimal.Name = "txtIdAnimal";
            this.txtIdAnimal.Size = new System.Drawing.Size(100, 22);
            this.txtIdAnimal.TabIndex = 6;
            // 
            // txtIdVet
            // 
            this.txtIdVet.Location = new System.Drawing.Point(148, 250);
            this.txtIdVet.Name = "txtIdVet";
            this.txtIdVet.Size = new System.Drawing.Size(100, 22);
            this.txtIdVet.TabIndex = 7;
            // 
            // label17
            // 
            this.label17.Location = new System.Drawing.Point(0, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(100, 23);
            this.label17.TabIndex = 8;
            // 
            // label16
            // 
            this.label16.Location = new System.Drawing.Point(0, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(100, 23);
            this.label16.TabIndex = 9;
            // 
            // label15
            // 
            this.label15.Location = new System.Drawing.Point(0, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(100, 23);
            this.label15.TabIndex = 10;
            // 
            // label14
            // 
            this.label14.Location = new System.Drawing.Point(0, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(100, 23);
            this.label14.TabIndex = 11;
            // 
            // label18
            // 
            this.label18.Location = new System.Drawing.Point(0, 0);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(100, 23);
            this.label18.TabIndex = 12;
            // 
            // gridRDV
            // 
            this.gridRDV.ColumnHeadersHeight = 29;
            this.gridRDV.Location = new System.Drawing.Point(375, 16);
            this.gridRDV.Name = "gridRDV";
            this.gridRDV.RowHeadersWidth = 51;
            this.gridRDV.Size = new System.Drawing.Size(292, 243);
            this.gridRDV.TabIndex = 13;
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.label38);
            this.tabPage4.Controls.Add(this.label37);
            this.tabPage4.Controls.Add(this.btnAddFacture);
            this.tabPage4.Controls.Add(this.btnLoadFacture);
            this.tabPage4.Controls.Add(this.txtMontant);
            this.tabPage4.Controls.Add(this.txtIdPro);
            this.tabPage4.Controls.Add(this.montant);
            this.tabPage4.Controls.Add(this.label20);
            this.tabPage4.Controls.Add(this.gridFacture);
            this.tabPage4.Location = new System.Drawing.Point(4, 25);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Size = new System.Drawing.Size(686, 329);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "FACTURES";
            // 
            // btnAddFacture
            // 
            this.btnAddFacture.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddFacture.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnAddFacture.Location = new System.Drawing.Point(318, 255);
            this.btnAddFacture.Name = "btnAddFacture";
            this.btnAddFacture.Size = new System.Drawing.Size(114, 34);
            this.btnAddFacture.TabIndex = 0;
            this.btnAddFacture.Text = "ajouter";
            this.btnAddFacture.Click += new System.EventHandler(this.btnAddFacture_Click);
            // 
            // btnLoadFacture
            // 
            this.btnLoadFacture.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoadFacture.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnLoadFacture.Location = new System.Drawing.Point(468, 255);
            this.btnLoadFacture.Name = "btnLoadFacture";
            this.btnLoadFacture.Size = new System.Drawing.Size(114, 34);
            this.btnLoadFacture.TabIndex = 1;
            this.btnLoadFacture.Text = "afficher";
            this.btnLoadFacture.Click += new System.EventHandler(this.btnLoadFacture_Click);
            // 
            // txtMontant
            // 
            this.txtMontant.Location = new System.Drawing.Point(136, 65);
            this.txtMontant.Name = "txtMontant";
            this.txtMontant.Size = new System.Drawing.Size(100, 22);
            this.txtMontant.TabIndex = 2;
            // 
            // txtIdPro
            // 
            this.txtIdPro.Location = new System.Drawing.Point(173, 150);
            this.txtIdPro.Name = "txtIdPro";
            this.txtIdPro.Size = new System.Drawing.Size(100, 22);
            this.txtIdPro.TabIndex = 3;
            // 
            // montant
            // 
            this.montant.Location = new System.Drawing.Point(0, 0);
            this.montant.Name = "montant";
            this.montant.Size = new System.Drawing.Size(100, 23);
            this.montant.TabIndex = 4;
            // 
            // label20
            // 
            this.label20.Location = new System.Drawing.Point(0, 0);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(100, 23);
            this.label20.TabIndex = 5;
            // 
            // gridFacture
            // 
            this.gridFacture.ColumnHeadersHeight = 29;
            this.gridFacture.Location = new System.Drawing.Point(318, 18);
            this.gridFacture.Name = "gridFacture";
            this.gridFacture.RowHeadersWidth = 51;
            this.gridFacture.Size = new System.Drawing.Size(335, 203);
            this.gridFacture.TabIndex = 6;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(220, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(276, 39);
            this.label1.TabIndex = 0;
            this.label1.Text = "Page Secrétaire";
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnLogout.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.Location = new System.Drawing.Point(625, 426);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(115, 36);
            this.btnLogout.TabIndex = 2;
            this.btnLogout.Text = "Déconnexion";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.label19.Location = new System.Drawing.Point(38, 23);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(44, 18);
            this.label19.TabIndex = 15;
            this.label19.Text = "Nom";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.label21.Location = new System.Drawing.Point(38, 66);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(67, 18);
            this.label21.TabIndex = 16;
            this.label21.Text = "Prenom";
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label22.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.label22.Location = new System.Drawing.Point(38, 123);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(86, 18);
            this.label22.TabIndex = 17;
            this.label22.Text = "Telephone";
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label23.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.label23.Location = new System.Drawing.Point(38, 177);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(50, 18);
            this.label23.TabIndex = 18;
            this.label23.Text = "Email";
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label24.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.label24.Location = new System.Drawing.Point(38, 227);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(69, 18);
            this.label24.TabIndex = 19;
            this.label24.Text = "Adresse";
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label25.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.label25.Location = new System.Drawing.Point(31, 294);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(101, 18);
            this.label25.TabIndex = 24;
            this.label25.Text = "ID prioritaire";
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label26.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.label26.Location = new System.Drawing.Point(31, 249);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(51, 18);
            this.label26.TabIndex = 23;
            this.label26.Text = "Poids";
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label27.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.label27.Location = new System.Drawing.Point(36, 164);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(45, 18);
            this.label27.TabIndex = 22;
            this.label27.Text = "Sexe";
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label28.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.label28.Location = new System.Drawing.Point(30, 72);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(64, 18);
            this.label28.TabIndex = 21;
            this.label28.Text = "Espece";
            // 
            // label29
            // 
            this.label29.AutoSize = true;
            this.label29.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label29.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.label29.Location = new System.Drawing.Point(30, 29);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(98, 18);
            this.label29.TabIndex = 20;
            this.label29.Text = "Nom animal";
            // 
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label30.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.label30.Location = new System.Drawing.Point(36, 122);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(47, 18);
            this.label30.TabIndex = 25;
            this.label30.Text = "Race";
            // 
            // label31
            // 
            this.label31.AutoSize = true;
            this.label31.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label31.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.label31.Location = new System.Drawing.Point(2, 207);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(147, 18);
            this.label31.TabIndex = 26;
            this.label31.Text = "Date de naissance";
            this.label31.Click += new System.EventHandler(this.label31_Click);
            // 
            // label32
            // 
            this.label32.AutoSize = true;
            this.label32.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label32.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.label32.Location = new System.Drawing.Point(32, 35);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(43, 18);
            this.label32.TabIndex = 23;
            this.label32.Text = "Date";
            // 
            // label33
            // 
            this.label33.AutoSize = true;
            this.label33.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label33.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.label33.Location = new System.Drawing.Point(32, 81);
            this.label33.Name = "label33";
            this.label33.Size = new System.Drawing.Size(53, 18);
            this.label33.TabIndex = 24;
            this.label33.Text = "Heure";
            // 
            // label34
            // 
            this.label34.AutoSize = true;
            this.label34.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label34.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.label34.Location = new System.Drawing.Point(32, 141);
            this.label34.Name = "label34";
            this.label34.Size = new System.Drawing.Size(56, 18);
            this.label34.TabIndex = 25;
            this.label34.Text = "Statue";
            this.label34.Click += new System.EventHandler(this.label34_Click);
            // 
            // label35
            // 
            this.label35.AutoSize = true;
            this.label35.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label35.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.label35.Location = new System.Drawing.Point(32, 200);
            this.label35.Name = "label35";
            this.label35.Size = new System.Drawing.Size(78, 18);
            this.label35.TabIndex = 26;
            this.label35.Text = "ID animal";
            // 
            // label36
            // 
            this.label36.AutoSize = true;
            this.label36.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label36.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.label36.Location = new System.Drawing.Point(22, 254);
            this.label36.Name = "label36";
            this.label36.Size = new System.Drawing.Size(107, 18);
            this.label36.TabIndex = 27;
            this.label36.Text = "ID veterinaire";
            // 
            // label37
            // 
            this.label37.AutoSize = true;
            this.label37.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label37.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.label37.Location = new System.Drawing.Point(41, 66);
            this.label37.Name = "label37";
            this.label37.Size = new System.Drawing.Size(69, 18);
            this.label37.TabIndex = 23;
            this.label37.Text = "Montant";
            // 
            // label38
            // 
            this.label38.AutoSize = true;
            this.label38.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label38.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.label38.Location = new System.Drawing.Point(41, 150);
            this.label38.Name = "label38";
            this.label38.Size = new System.Drawing.Size(106, 18);
            this.label38.TabIndex = 24;
            this.label38.Text = "ID propritaire";
            // 
            // tabPage5
            // 
            this.tabPage5.Controls.Add(this.btnRechercheMulti);
            this.tabPage5.Controls.Add(this.label41);
            this.tabPage5.Controls.Add(this.label40);
            this.tabPage5.Controls.Add(this.label39);
            this.tabPage5.Controls.Add(this.txtDateRDV);
            this.tabPage5.Controls.Add(this.txtNomAnima);
            this.tabPage5.Controls.Add(this.txtNomProprietaire);
            this.tabPage5.Controls.Add(this.gridRecherche);
            this.tabPage5.Location = new System.Drawing.Point(4, 25);
            this.tabPage5.Name = "tabPage5";
            this.tabPage5.Size = new System.Drawing.Size(686, 329);
            this.tabPage5.TabIndex = 4;
            this.tabPage5.Text = "RECHERCHE";
            this.tabPage5.UseVisualStyleBackColor = true;
            // 
            // gridRecherche
            // 
            this.gridRecherche.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridRecherche.Location = new System.Drawing.Point(319, 24);
            this.gridRecherche.Name = "gridRecherche";
            this.gridRecherche.RowHeadersWidth = 51;
            this.gridRecherche.RowTemplate.Height = 24;
            this.gridRecherche.Size = new System.Drawing.Size(337, 181);
            this.gridRecherche.TabIndex = 0;
            // 
            // txtNomProprietaire
            // 
            this.txtNomProprietaire.Location = new System.Drawing.Point(152, 24);
            this.txtNomProprietaire.Name = "txtNomProprietaire";
            this.txtNomProprietaire.Size = new System.Drawing.Size(100, 22);
            this.txtNomProprietaire.TabIndex = 1;
            // 
            // txtNomAnima
            // 
            this.txtNomAnima.Location = new System.Drawing.Point(152, 96);
            this.txtNomAnima.Name = "txtNomAnima";
            this.txtNomAnima.Size = new System.Drawing.Size(100, 22);
            this.txtNomAnima.TabIndex = 2;
            // 
            // txtDateRDV
            // 
            this.txtDateRDV.Location = new System.Drawing.Point(173, 183);
            this.txtDateRDV.Name = "txtDateRDV";
            this.txtDateRDV.Size = new System.Drawing.Size(100, 22);
            this.txtDateRDV.TabIndex = 3;
            // 
            // label39
            // 
            this.label39.AutoSize = true;
            this.label39.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label39.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.label39.Location = new System.Drawing.Point(6, 26);
            this.label39.Name = "label39";
            this.label39.Size = new System.Drawing.Size(140, 20);
            this.label39.TabIndex = 4;
            this.label39.Text = "Nom propritaire";
            // 
            // label40
            // 
            this.label40.AutoSize = true;
            this.label40.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label40.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.label40.Location = new System.Drawing.Point(6, 98);
            this.label40.Name = "label40";
            this.label40.Size = new System.Drawing.Size(108, 20);
            this.label40.TabIndex = 5;
            this.label40.Text = "Nom animal";
            // 
            // label41
            // 
            this.label41.AutoSize = true;
            this.label41.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label41.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.label41.Location = new System.Drawing.Point(6, 183);
            this.label41.Name = "label41";
            this.label41.Size = new System.Drawing.Size(158, 20);
            this.label41.TabIndex = 6;
            this.label41.Text = "Date rendez-vous";
            // 
            // btnRechercheMulti
            // 
            this.btnRechercheMulti.BackColor = System.Drawing.Color.LightGray;
            this.btnRechercheMulti.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRechercheMulti.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnRechercheMulti.Location = new System.Drawing.Point(282, 258);
            this.btnRechercheMulti.Name = "btnRechercheMulti";
            this.btnRechercheMulti.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnRechercheMulti.Size = new System.Drawing.Size(125, 41);
            this.btnRechercheMulti.TabIndex = 7;
            this.btnRechercheMulti.Text = "Chercher";
            this.btnRechercheMulti.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage;
            this.btnRechercheMulti.UseVisualStyleBackColor = false;
            this.btnRechercheMulti.Click += new System.EventHandler(this.btnRechercheMulti_Click);
            // 
            // FormSecretaire
            // 
            this.BackgroundImage = global::frame.Properties.Resources.job562_nunoon_10;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(805, 474);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tabControl1);
            this.Name = "FormSecretaire";
            this.Text = "FormSecretaire";
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridProp)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridAnimal)).EndInit();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridRDV)).EndInit();
            this.tabPage4.ResumeLayout(false);
            this.tabPage4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridFacture)).EndInit();
            this.tabPage5.ResumeLayout(false);
            this.tabPage5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridRecherche)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;

        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.TabPage tabPage4;

        private System.Windows.Forms.Label label1;

        // PROPRIETAIRE
        private System.Windows.Forms.Button btnAddProp;
        private System.Windows.Forms.Button btnLoadProp;
        private System.Windows.Forms.Button btnUpdateProp;
        private System.Windows.Forms.Button btnDeleteProp;

        private System.Windows.Forms.TextBox txtNom;
        private System.Windows.Forms.TextBox txtPrenom;
        private System.Windows.Forms.TextBox txtTel;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtAdresse;

        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;

        private System.Windows.Forms.DataGridView gridProp;

        // ANIMAL
        private System.Windows.Forms.Button btnAddAnimal;
        private System.Windows.Forms.Button btnLoadAnimal;
        private System.Windows.Forms.Button btnDeleteAnimal;

        private System.Windows.Forms.TextBox txtNomAnimal;
        private System.Windows.Forms.TextBox txtEspece;
        private System.Windows.Forms.TextBox txtRace;
        private System.Windows.Forms.TextBox txtSexe;
        private System.Windows.Forms.DateTimePicker dtNaissance;
        private System.Windows.Forms.TextBox txtPoids;
        private System.Windows.Forms.TextBox txtIdProp;

        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;

        private System.Windows.Forms.DataGridView gridAnimal;

        // RDV
        private System.Windows.Forms.Button btnAddRDV;
        private System.Windows.Forms.Button btnLoadRDV;
        private System.Windows.Forms.Button btnDeleteRDV;

        private System.Windows.Forms.DateTimePicker dtDate;
        private System.Windows.Forms.TextBox txtHeure;
        private System.Windows.Forms.TextBox txtMotif;
        private System.Windows.Forms.TextBox txtIdAnimal;
        private System.Windows.Forms.TextBox txtIdVet;

        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label18;

        private System.Windows.Forms.DataGridView gridRDV;





        // FACTURE
        private System.Windows.Forms.Button btnAddFacture;
        private System.Windows.Forms.Button btnLoadFacture;

        private System.Windows.Forms.TextBox txtMontant;
        private System.Windows.Forms.TextBox txtIdPro;

        private System.Windows.Forms.Label montant;
        private System.Windows.Forms.Label label20;

        private System.Windows.Forms.DataGridView gridFacture;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label31;
        private System.Windows.Forms.Label label30;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.Label label29;
        private System.Windows.Forms.Label label36;
        private System.Windows.Forms.Label label35;
        private System.Windows.Forms.Label label34;
        private System.Windows.Forms.Label label33;
        private System.Windows.Forms.Label label32;
        private System.Windows.Forms.Label label37;
        private System.Windows.Forms.Label label38;
        private System.Windows.Forms.TabPage tabPage5;
        private System.Windows.Forms.TextBox txtDateRDV;
        private System.Windows.Forms.TextBox txtNomAnima;
        private System.Windows.Forms.TextBox txtNomProprietaire;
        private System.Windows.Forms.DataGridView gridRecherche;
        private System.Windows.Forms.Button btnRechercheMulti;
        private System.Windows.Forms.Label label41;
        private System.Windows.Forms.Label label40;
        private System.Windows.Forms.Label label39;
    }
}