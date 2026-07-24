namespace Xaryp.Interfaces
{
    partial class frmCartographie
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
            this.components = new System.ComponentModel.Container();
            this.pnlMiniature = new System.Windows.Forms.Panel();
            this.lblMiniature2 = new System.Windows.Forms.Label();
            this.imgMiniature = new System.Windows.Forms.PictureBox();
            this.lblMiniature1 = new System.Windows.Forms.Label();
            this.grpLieux = new System.Windows.Forms.GroupBox();
            this.lstLieux = new System.Windows.Forms.ListBox();
            this.grpPkms = new System.Windows.Forms.GroupBox();
            this.pnlPkmResult = new System.Windows.Forms.Panel();
            this.btnPageP = new System.Windows.Forms.Button();
            this.btnPageM = new System.Windows.Forms.Button();
            this.lblPage = new System.Windows.Forms.Label();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtNomPk = new System.Windows.Forms.TextBox();
            this.grpPkmGauche = new System.Windows.Forms.GroupBox();
            this.pkmMiniSelGauche = new Xaryp.Composants.cmpPokemonMini();
            this.lblPasDeLoc = new System.Windows.Forms.Label();
            this.rdbTrouverTC = new System.Windows.Forms.RadioButton();
            this.rdbLocaliser = new System.Windows.Forms.RadioButton();
            this.lblFermerPkGauche = new System.Windows.Forms.Label();
            this.grpPkmDroite = new System.Windows.Forms.GroupBox();
            this.pkmMiniSelDroite = new Xaryp.Composants.cmpPokemonMini();
            this.pnlPkSelDroite = new System.Windows.Forms.Panel();
            this.lblFermerPkDroite = new System.Windows.Forms.Label();
            this.lblTrait = new System.Windows.Forms.Label();
            this.grpLieu = new System.Windows.Forms.GroupBox();
            this.rdbSsLieuAll = new System.Windows.Forms.RadioButton();
            this.pnlPkmnsLoca = new System.Windows.Forms.Panel();
            this.lblFermerLieu = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblNomLieu = new System.Windows.Forms.Label();
            this.updHeight = new System.Windows.Forms.NumericUpDown();
            this.updWidth = new System.Windows.Forms.NumericUpDown();
            this.updTop = new System.Windows.Forms.NumericUpDown();
            this.updLeft = new System.Windows.Forms.NumericUpDown();
            this.btnModifierZone = new System.Windows.Forms.Button();
            this.txtPolygone = new System.Windows.Forms.TextBox();
            this.time_clignote = new System.Windows.Forms.Timer(this.components);
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.grpTemps = new System.Windows.Forms.GroupBox();
            this.lblPasDispo = new System.Windows.Forms.Label();
            this.pnlMilieuBas = new System.Windows.Forms.Panel();
            this.pnlMilieuMilieu = new System.Windows.Forms.Panel();
            this.imgCarte = new System.Windows.Forms.PictureBox();
            this.pnlMiniature.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imgMiniature)).BeginInit();
            this.grpLieux.SuspendLayout();
            this.grpPkms.SuspendLayout();
            this.grpPkmGauche.SuspendLayout();
            this.grpPkmDroite.SuspendLayout();
            this.grpLieu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.updHeight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.updWidth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.updTop)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.updLeft)).BeginInit();
            this.pnlMilieuBas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imgCarte)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlMiniature
            // 
            this.pnlMiniature.Controls.Add(this.lblMiniature2);
            this.pnlMiniature.Controls.Add(this.imgMiniature);
            this.pnlMiniature.Controls.Add(this.lblMiniature1);
            this.pnlMiniature.Location = new System.Drawing.Point(444, 12);
            this.pnlMiniature.Name = "pnlMiniature";
            this.pnlMiniature.Size = new System.Drawing.Size(72, 30);
            this.pnlMiniature.TabIndex = 5;
            // 
            // lblMiniature2
            // 
            this.lblMiniature2.AutoSize = true;
            this.lblMiniature2.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMiniature2.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblMiniature2.Location = new System.Drawing.Point(21, 13);
            this.lblMiniature2.Name = "lblMiniature2";
            this.lblMiniature2.Size = new System.Drawing.Size(35, 12);
            this.lblMiniature2.TabIndex = 2;
            this.lblMiniature2.Text = "graphie";
            // 
            // imgMiniature
            // 
            this.imgMiniature.Image = global::Xaryp.ImagesMeta.menu_carto;
            this.imgMiniature.Location = new System.Drawing.Point(1, 4);
            this.imgMiniature.Name = "imgMiniature";
            this.imgMiniature.Size = new System.Drawing.Size(20, 20);
            this.imgMiniature.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.imgMiniature.TabIndex = 1;
            this.imgMiniature.TabStop = false;
            // 
            // lblMiniature1
            // 
            this.lblMiniature1.AutoSize = true;
            this.lblMiniature1.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMiniature1.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblMiniature1.Location = new System.Drawing.Point(21, 2);
            this.lblMiniature1.Name = "lblMiniature1";
            this.lblMiniature1.Size = new System.Drawing.Size(28, 12);
            this.lblMiniature1.TabIndex = 0;
            this.lblMiniature1.Text = "Carto";
            // 
            // grpLieux
            // 
            this.grpLieux.Controls.Add(this.lstLieux);
            this.grpLieux.Location = new System.Drawing.Point(3, 4);
            this.grpLieux.Name = "grpLieux";
            this.grpLieux.Size = new System.Drawing.Size(200, 141);
            this.grpLieux.TabIndex = 6;
            this.grpLieux.TabStop = false;
            this.grpLieux.Text = "Lieux de cette région";
            // 
            // lstLieux
            // 
            this.lstLieux.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstLieux.FormattingEnabled = true;
            this.lstLieux.Location = new System.Drawing.Point(3, 16);
            this.lstLieux.Name = "lstLieux";
            this.lstLieux.Size = new System.Drawing.Size(194, 122);
            this.lstLieux.TabIndex = 1;
            this.lstLieux.SelectedIndexChanged += new System.EventHandler(this.lstLieux_SelectedIndexChanged);
            // 
            // grpPkms
            // 
            this.grpPkms.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.grpPkms.Controls.Add(this.pnlPkmResult);
            this.grpPkms.Controls.Add(this.btnPageP);
            this.grpPkms.Controls.Add(this.btnPageM);
            this.grpPkms.Controls.Add(this.lblPage);
            this.grpPkms.Controls.Add(this.btnSearch);
            this.grpPkms.Controls.Add(this.txtNomPk);
            this.grpPkms.Location = new System.Drawing.Point(3, 233);
            this.grpPkms.Name = "grpPkms";
            this.grpPkms.Size = new System.Drawing.Size(200, 566);
            this.grpPkms.TabIndex = 8;
            this.grpPkms.TabStop = false;
            this.grpPkms.Text = "Pokémon de cette région";
            // 
            // pnlPkmResult
            // 
            this.pnlPkmResult.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlPkmResult.Location = new System.Drawing.Point(3, 74);
            this.pnlPkmResult.Name = "pnlPkmResult";
            this.pnlPkmResult.Size = new System.Drawing.Size(194, 489);
            this.pnlPkmResult.TabIndex = 6;
            // 
            // btnPageP
            // 
            this.btnPageP.Location = new System.Drawing.Point(171, 48);
            this.btnPageP.Name = "btnPageP";
            this.btnPageP.Size = new System.Drawing.Size(23, 23);
            this.btnPageP.TabIndex = 5;
            this.btnPageP.Text = ">";
            this.btnPageP.UseVisualStyleBackColor = true;
            this.btnPageP.Click += new System.EventHandler(this.btnPageP_Click);
            // 
            // btnPageM
            // 
            this.btnPageM.Location = new System.Drawing.Point(9, 48);
            this.btnPageM.Name = "btnPageM";
            this.btnPageM.Size = new System.Drawing.Size(24, 23);
            this.btnPageM.TabIndex = 4;
            this.btnPageM.Text = "<";
            this.btnPageM.UseVisualStyleBackColor = true;
            this.btnPageM.Click += new System.EventHandler(this.btnPageM_Click);
            // 
            // lblPage
            // 
            this.lblPage.Location = new System.Drawing.Point(39, 48);
            this.lblPage.Name = "lblPage";
            this.lblPage.Size = new System.Drawing.Size(125, 23);
            this.lblPage.TabIndex = 3;
            this.lblPage.Text = "page 0 / 4";
            this.lblPage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(118, 20);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(75, 21);
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Text = "Chercher !";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtNomPk
            // 
            this.txtNomPk.Location = new System.Drawing.Point(10, 20);
            this.txtNomPk.Name = "txtNomPk";
            this.txtNomPk.Size = new System.Drawing.Size(100, 20);
            this.txtNomPk.TabIndex = 1;
            this.txtNomPk.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.labels_KeyPress);
            // 
            // grpPkmGauche
            // 
            this.grpPkmGauche.Controls.Add(this.pkmMiniSelGauche);
            this.grpPkmGauche.Controls.Add(this.lblPasDeLoc);
            this.grpPkmGauche.Controls.Add(this.rdbTrouverTC);
            this.grpPkmGauche.Controls.Add(this.rdbLocaliser);
            this.grpPkmGauche.Controls.Add(this.lblFermerPkGauche);
            this.grpPkmGauche.Location = new System.Drawing.Point(3, 29);
            this.grpPkmGauche.Name = "grpPkmGauche";
            this.grpPkmGauche.Size = new System.Drawing.Size(295, 257);
            this.grpPkmGauche.TabIndex = 10;
            this.grpPkmGauche.TabStop = false;
            this.grpPkmGauche.Text = "Pokémon sélectionné";
            this.grpPkmGauche.Visible = false;
            // 
            // pkmMiniSelGauche
            // 
            this.pkmMiniSelGauche.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pkmMiniSelGauche.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pkmMiniSelGauche.Location = new System.Drawing.Point(53, 17);
            this.pkmMiniSelGauche.Name = "pkmMiniSelGauche";
            this.pkmMiniSelGauche.Pokemon = null;
            this.pkmMiniSelGauche.Size = new System.Drawing.Size(220, 45);
            this.pkmMiniSelGauche.TabIndex = 8;
            // 
            // lblPasDeLoc
            // 
            this.lblPasDeLoc.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblPasDeLoc.Location = new System.Drawing.Point(20, 231);
            this.lblPasDeLoc.Name = "lblPasDeLoc";
            this.lblPasDeLoc.Size = new System.Drawing.Size(272, 23);
            this.lblPasDeLoc.TabIndex = 7;
            this.lblPasDeLoc.Text = "Pas de localisation à afficher !";
            this.lblPasDeLoc.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblPasDeLoc.Visible = false;
            // 
            // rdbTrouverTC
            // 
            this.rdbTrouverTC.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdbTrouverTC.Location = new System.Drawing.Point(26, 116);
            this.rdbTrouverTC.Name = "rdbTrouverTC";
            this.rdbTrouverTC.Size = new System.Drawing.Size(267, 42);
            this.rdbTrouverTC.TabIndex = 6;
            this.rdbTrouverTC.Text = "Trouver le talent caché";
            this.rdbTrouverTC.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdbTrouverTC.UseVisualStyleBackColor = true;
            // 
            // rdbLocaliser
            // 
            this.rdbLocaliser.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdbLocaliser.Checked = true;
            this.rdbLocaliser.Location = new System.Drawing.Point(26, 70);
            this.rdbLocaliser.Name = "rdbLocaliser";
            this.rdbLocaliser.Size = new System.Drawing.Size(267, 42);
            this.rdbLocaliser.TabIndex = 5;
            this.rdbLocaliser.TabStop = true;
            this.rdbLocaliser.Text = "Localiser";
            this.rdbLocaliser.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdbLocaliser.UseVisualStyleBackColor = true;
            this.rdbLocaliser.CheckedChanged += new System.EventHandler(this.btnLocaliser_Click);
            // 
            // lblFermerPkGauche
            // 
            this.lblFermerPkGauche.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblFermerPkGauche.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblFermerPkGauche.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblFermerPkGauche.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFermerPkGauche.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblFermerPkGauche.Location = new System.Drawing.Point(3, 16);
            this.lblFermerPkGauche.Name = "lblFermerPkGauche";
            this.lblFermerPkGauche.Size = new System.Drawing.Size(17, 238);
            this.lblFermerPkGauche.TabIndex = 0;
            this.lblFermerPkGauche.Text = "<";
            this.lblFermerPkGauche.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblFermerPkGauche.Click += new System.EventHandler(this.lblFermerPkGauche_Click);
            // 
            // grpPkmDroite
            // 
            this.grpPkmDroite.Controls.Add(this.pkmMiniSelDroite);
            this.grpPkmDroite.Controls.Add(this.pnlPkSelDroite);
            this.grpPkmDroite.Controls.Add(this.lblFermerPkDroite);
            this.grpPkmDroite.Location = new System.Drawing.Point(308, 29);
            this.grpPkmDroite.Name = "grpPkmDroite";
            this.grpPkmDroite.Size = new System.Drawing.Size(295, 257);
            this.grpPkmDroite.TabIndex = 11;
            this.grpPkmDroite.TabStop = false;
            this.grpPkmDroite.Text = "Pokémon sélectionné";
            this.grpPkmDroite.Visible = false;
            // 
            // pkmMiniSelDroite
            // 
            this.pkmMiniSelDroite.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pkmMiniSelDroite.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pkmMiniSelDroite.Location = new System.Drawing.Point(28, 17);
            this.pkmMiniSelDroite.Name = "pkmMiniSelDroite";
            this.pkmMiniSelDroite.Pokemon = null;
            this.pkmMiniSelDroite.Size = new System.Drawing.Size(220, 45);
            this.pkmMiniSelDroite.TabIndex = 3;
            // 
            // pnlPkSelDroite
            // 
            this.pnlPkSelDroite.AutoScroll = true;
            this.pnlPkSelDroite.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlPkSelDroite.Location = new System.Drawing.Point(3, 70);
            this.pnlPkSelDroite.Name = "pnlPkSelDroite";
            this.pnlPkSelDroite.Size = new System.Drawing.Size(272, 184);
            this.pnlPkSelDroite.TabIndex = 2;
            // 
            // lblFermerPkDroite
            // 
            this.lblFermerPkDroite.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblFermerPkDroite.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblFermerPkDroite.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblFermerPkDroite.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFermerPkDroite.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblFermerPkDroite.Location = new System.Drawing.Point(275, 16);
            this.lblFermerPkDroite.Name = "lblFermerPkDroite";
            this.lblFermerPkDroite.Size = new System.Drawing.Size(17, 238);
            this.lblFermerPkDroite.TabIndex = 0;
            this.lblFermerPkDroite.Text = ">";
            this.lblFermerPkDroite.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblFermerPkDroite.Click += new System.EventHandler(this.lblFermerPkDroite_Click);
            // 
            // lblTrait
            // 
            this.lblTrait.BackColor = System.Drawing.Color.Black;
            this.lblTrait.Location = new System.Drawing.Point(302, 35);
            this.lblTrait.Name = "lblTrait";
            this.lblTrait.Size = new System.Drawing.Size(2, 251);
            this.lblTrait.TabIndex = 12;
            this.lblTrait.Text = "label6";
            // 
            // grpLieu
            // 
            this.grpLieu.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.grpLieu.Controls.Add(this.rdbSsLieuAll);
            this.grpLieu.Controls.Add(this.pnlPkmnsLoca);
            this.grpLieu.Controls.Add(this.lblFermerLieu);
            this.grpLieu.Controls.Add(this.label1);
            this.grpLieu.Controls.Add(this.lblNomLieu);
            this.grpLieu.Location = new System.Drawing.Point(815, 4);
            this.grpLieu.Name = "grpLieu";
            this.grpLieu.Size = new System.Drawing.Size(522, 795);
            this.grpLieu.TabIndex = 13;
            this.grpLieu.TabStop = false;
            this.grpLieu.Text = "Lieu sélectionné";
            // 
            // rdbSsLieuAll
            // 
            this.rdbSsLieuAll.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdbSsLieuAll.BackColor = System.Drawing.SystemColors.ControlDark;
            this.rdbSsLieuAll.Checked = true;
            this.rdbSsLieuAll.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.rdbSsLieuAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbSsLieuAll.Location = new System.Drawing.Point(28, 51);
            this.rdbSsLieuAll.Name = "rdbSsLieuAll";
            this.rdbSsLieuAll.Size = new System.Drawing.Size(80, 23);
            this.rdbSsLieuAll.TabIndex = 7;
            this.rdbSsLieuAll.TabStop = true;
            this.rdbSsLieuAll.Tag = "0";
            this.rdbSsLieuAll.Text = "Tout afficher";
            this.rdbSsLieuAll.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdbSsLieuAll.UseVisualStyleBackColor = false;
            this.rdbSsLieuAll.CheckedChanged += new System.EventHandler(this.rdbSsLieuAll_CheckedChanged);
            // 
            // pnlPkmnsLoca
            // 
            this.pnlPkmnsLoca.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlPkmnsLoca.AutoScroll = true;
            this.pnlPkmnsLoca.Location = new System.Drawing.Point(3, 96);
            this.pnlPkmnsLoca.Name = "pnlPkmnsLoca";
            this.pnlPkmnsLoca.Size = new System.Drawing.Size(516, 696);
            this.pnlPkmnsLoca.TabIndex = 6;
            // 
            // lblFermerLieu
            // 
            this.lblFermerLieu.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblFermerLieu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblFermerLieu.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFermerLieu.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblFermerLieu.Location = new System.Drawing.Point(6, 16);
            this.lblFermerLieu.Name = "lblFermerLieu";
            this.lblFermerLieu.Size = new System.Drawing.Size(16, 77);
            this.lblFermerLieu.TabIndex = 5;
            this.lblFermerLieu.Text = "<";
            this.lblFermerLieu.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblFermerLieu.Click += new System.EventHandler(this.lblFermerLieu_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(32, 78);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(132, 16);
            this.label1.TabIndex = 4;
            this.label1.Text = "Pokémon trouvables";
            // 
            // lblNomLieu
            // 
            this.lblNomLieu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblNomLieu.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNomLieu.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblNomLieu.Location = new System.Drawing.Point(28, 16);
            this.lblNomLieu.Name = "lblNomLieu";
            this.lblNomLieu.Size = new System.Drawing.Size(488, 30);
            this.lblNomLieu.TabIndex = 3;
            this.lblNomLieu.Text = "Nom du lieu";
            this.lblNomLieu.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // updHeight
            // 
            this.updHeight.Location = new System.Drawing.Point(464, 3);
            this.updHeight.Maximum = new decimal(new int[] {
            600,
            0,
            0,
            0});
            this.updHeight.Name = "updHeight";
            this.updHeight.Size = new System.Drawing.Size(56, 20);
            this.updHeight.TabIndex = 20;
            this.updHeight.Visible = false;
            // 
            // updWidth
            // 
            this.updWidth.Location = new System.Drawing.Point(402, 3);
            this.updWidth.Maximum = new decimal(new int[] {
            600,
            0,
            0,
            0});
            this.updWidth.Name = "updWidth";
            this.updWidth.Size = new System.Drawing.Size(56, 20);
            this.updWidth.TabIndex = 19;
            this.updWidth.Visible = false;
            // 
            // updTop
            // 
            this.updTop.Location = new System.Drawing.Point(340, 3);
            this.updTop.Maximum = new decimal(new int[] {
            600,
            0,
            0,
            0});
            this.updTop.Name = "updTop";
            this.updTop.Size = new System.Drawing.Size(56, 20);
            this.updTop.TabIndex = 18;
            this.updTop.Visible = false;
            // 
            // updLeft
            // 
            this.updLeft.Location = new System.Drawing.Point(278, 3);
            this.updLeft.Maximum = new decimal(new int[] {
            600,
            0,
            0,
            0});
            this.updLeft.Name = "updLeft";
            this.updLeft.Size = new System.Drawing.Size(56, 20);
            this.updLeft.TabIndex = 17;
            this.updLeft.Visible = false;
            // 
            // btnModifierZone
            // 
            this.btnModifierZone.Location = new System.Drawing.Point(528, 2);
            this.btnModifierZone.Name = "btnModifierZone";
            this.btnModifierZone.Size = new System.Drawing.Size(75, 22);
            this.btnModifierZone.TabIndex = 16;
            this.btnModifierZone.Text = "Modifier";
            this.btnModifierZone.UseVisualStyleBackColor = true;
            this.btnModifierZone.Visible = false;
            this.btnModifierZone.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtPolygone
            // 
            this.txtPolygone.Location = new System.Drawing.Point(3, 3);
            this.txtPolygone.Name = "txtPolygone";
            this.txtPolygone.Size = new System.Drawing.Size(269, 20);
            this.txtPolygone.TabIndex = 15;
            this.txtPolygone.Text = "10,10;20,20;10,20";
            this.txtPolygone.Visible = false;
            // 
            // time_clignote
            // 
            this.time_clignote.Interval = 800;
            this.time_clignote.Tick += new System.EventHandler(this.time_clignote_Tick);
            // 
            // grpTemps
            // 
            this.grpTemps.Location = new System.Drawing.Point(3, 148);
            this.grpTemps.Name = "grpTemps";
            this.grpTemps.Size = new System.Drawing.Size(200, 79);
            this.grpTemps.TabIndex = 21;
            this.grpTemps.TabStop = false;
            this.grpTemps.Text = "Temporalité";
            // 
            // lblPasDispo
            // 
            this.lblPasDispo.AutoSize = true;
            this.lblPasDispo.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPasDispo.Location = new System.Drawing.Point(222, 188);
            this.lblPasDispo.Name = "lblPasDispo";
            this.lblPasDispo.Size = new System.Drawing.Size(575, 24);
            this.lblPasDispo.TabIndex = 22;
            this.lblPasDispo.Text = "La cartographie n\'est pas disponible pour cette série de jeux";
            this.lblPasDispo.Visible = false;
            // 
            // pnlMilieuBas
            // 
            this.pnlMilieuBas.Controls.Add(this.txtPolygone);
            this.pnlMilieuBas.Controls.Add(this.btnModifierZone);
            this.pnlMilieuBas.Controls.Add(this.updLeft);
            this.pnlMilieuBas.Controls.Add(this.updTop);
            this.pnlMilieuBas.Controls.Add(this.updHeight);
            this.pnlMilieuBas.Controls.Add(this.lblTrait);
            this.pnlMilieuBas.Controls.Add(this.updWidth);
            this.pnlMilieuBas.Controls.Add(this.grpPkmDroite);
            this.pnlMilieuBas.Controls.Add(this.grpPkmGauche);
            this.pnlMilieuBas.Location = new System.Drawing.Point(206, 513);
            this.pnlMilieuBas.Name = "pnlMilieuBas";
            this.pnlMilieuBas.Size = new System.Drawing.Size(606, 291);
            this.pnlMilieuBas.TabIndex = 23;
            // 
            // pnlMilieuMilieu
            // 
            this.pnlMilieuMilieu.Location = new System.Drawing.Point(206, 412);
            this.pnlMilieuMilieu.Name = "pnlMilieuMilieu";
            this.pnlMilieuMilieu.Size = new System.Drawing.Size(606, 102);
            this.pnlMilieuMilieu.TabIndex = 24;
            // 
            // imgCarte
            // 
            this.imgCarte.Location = new System.Drawing.Point(209, 10);
            this.imgCarte.Name = "imgCarte";
            this.imgCarte.Size = new System.Drawing.Size(600, 400);
            this.imgCarte.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.imgCarte.TabIndex = 7;
            this.imgCarte.TabStop = false;
            // 
            // frmCartographie
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1339, 794);
            this.Controls.Add(this.pnlMilieuMilieu);
            this.Controls.Add(this.pnlMilieuBas);
            this.Controls.Add(this.lblPasDispo);
            this.Controls.Add(this.grpTemps);
            this.Controls.Add(this.grpLieu);
            this.Controls.Add(this.grpPkms);
            this.Controls.Add(this.grpLieux);
            this.Controls.Add(this.pnlMiniature);
            this.Controls.Add(this.imgCarte);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmCartographie";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Cartographie";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmCartographie_FormClosed);
            this.pnlMiniature.ResumeLayout(false);
            this.pnlMiniature.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imgMiniature)).EndInit();
            this.grpLieux.ResumeLayout(false);
            this.grpPkms.ResumeLayout(false);
            this.grpPkms.PerformLayout();
            this.grpPkmGauche.ResumeLayout(false);
            this.grpPkmDroite.ResumeLayout(false);
            this.grpLieu.ResumeLayout(false);
            this.grpLieu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.updHeight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.updWidth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.updTop)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.updLeft)).EndInit();
            this.pnlMilieuBas.ResumeLayout(false);
            this.pnlMilieuBas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imgCarte)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlMiniature;
        private System.Windows.Forms.Label lblMiniature2;
        private System.Windows.Forms.PictureBox imgMiniature;
        private System.Windows.Forms.Label lblMiniature1;

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        private System.Windows.Forms.GroupBox grpLieux;
        private System.Windows.Forms.ListBox lstLieux;
        private System.Windows.Forms.PictureBox imgCarte;
        private System.Windows.Forms.GroupBox grpPkms;
        private System.Windows.Forms.Panel pnlPkmResult;
        private System.Windows.Forms.Button btnPageP;
        private System.Windows.Forms.Button btnPageM;
        private System.Windows.Forms.Label lblPage;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TextBox txtNomPk;
        private System.Windows.Forms.GroupBox grpPkmGauche;
        private System.Windows.Forms.Label lblPasDeLoc;
        private System.Windows.Forms.RadioButton rdbTrouverTC;
        private System.Windows.Forms.RadioButton rdbLocaliser;
        private System.Windows.Forms.Label lblFermerPkGauche;
        private System.Windows.Forms.GroupBox grpPkmDroite;
        private System.Windows.Forms.Panel pnlPkSelDroite;
        private System.Windows.Forms.Label lblFermerPkDroite;
        private System.Windows.Forms.Label lblTrait;
        private System.Windows.Forms.GroupBox grpLieu;
        private System.Windows.Forms.RadioButton rdbSsLieuAll;
        private System.Windows.Forms.Panel pnlPkmnsLoca;
        private System.Windows.Forms.Label lblFermerLieu;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblNomLieu;
        private System.Windows.Forms.NumericUpDown updHeight;
        private System.Windows.Forms.NumericUpDown updWidth;
        private System.Windows.Forms.NumericUpDown updTop;
        private System.Windows.Forms.NumericUpDown updLeft;
        private System.Windows.Forms.Button btnModifierZone;
        private System.Windows.Forms.TextBox txtPolygone;
        private System.Windows.Forms.Timer time_clignote;
        private System.Windows.Forms.ToolTip toolTip;
        private Composants.cmpPokemonMini pkmMiniSelGauche;
        private Composants.cmpPokemonMini pkmMiniSelDroite;
        private System.Windows.Forms.GroupBox grpTemps;
        private System.Windows.Forms.Label lblPasDispo;
        private System.Windows.Forms.Panel pnlMilieuBas;
        private System.Windows.Forms.Panel pnlMilieuMilieu;
    }
}