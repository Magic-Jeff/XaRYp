namespace Xaryp.Interfaces
{
    partial class frmTalent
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
            this.pnlMiniature = new System.Windows.Forms.Panel();
            this.lblMiniature2 = new System.Windows.Forms.Label();
            this.imgMiniature = new System.Windows.Forms.PictureBox();
            this.lblMiniature1 = new System.Windows.Forms.Label();
            this.tbcPrincipal = new System.Windows.Forms.TabControl();
            this.tabNoPk = new System.Windows.Forms.TabPage();
            this.lblPasInfo = new System.Windows.Forms.Label();
            this.tabInfos = new System.Windows.Forms.TabPage();
            this.grpDescription = new System.Windows.Forms.GroupBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblIdTalent = new System.Windows.Forms.Label();
            this.grpDescriptionLongue = new System.Windows.Forms.GroupBox();
            this.webDescription = new System.Windows.Forms.WebBrowser();
            this.grpTerrain = new System.Windows.Forms.GroupBox();
            this.lblTerrain = new System.Windows.Forms.Label();
            this.lblNomTalent = new System.Windows.Forms.Label();
            this.tabPkmns = new System.Windows.Forms.TabPage();
            this.grpRecherche = new System.Windows.Forms.GroupBox();
            this.chkTalentCache = new System.Windows.Forms.CheckBox();
            this.chkTalentPasCache = new System.Windows.Forms.CheckBox();
            this.lstPkmn = new Xaryp.Composants.listePkmns();
            this.lblPkApprendTalent = new System.Windows.Forms.Label();
            this.rdoPkmns = new System.Windows.Forms.RadioButton();
            this.rdoInfos = new System.Windows.Forms.RadioButton();
            this.cmpTalentMini = new Xaryp.Composants.cmpTalentLigne();
            this.pnlMiniature.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imgMiniature)).BeginInit();
            this.tbcPrincipal.SuspendLayout();
            this.tabNoPk.SuspendLayout();
            this.tabInfos.SuspendLayout();
            this.grpDescription.SuspendLayout();
            this.grpDescriptionLongue.SuspendLayout();
            this.grpTerrain.SuspendLayout();
            this.tabPkmns.SuspendLayout();
            this.grpRecherche.SuspendLayout();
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
            this.lblMiniature2.Size = new System.Drawing.Size(50, 12);
            this.lblMiniature2.TabIndex = 2;
            this.lblMiniature2.Text = "Recherche";
            // 
            // imgMiniature
            // 
            this.imgMiniature.Image = global::Xaryp.ImagesObjets._17_05_pilule_talent;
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
            this.lblMiniature1.Size = new System.Drawing.Size(50, 12);
            this.lblMiniature1.TabIndex = 0;
            this.lblMiniature1.Text = "Recherche";
            // 
            // tbcPrincipal
            // 
            this.tbcPrincipal.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tbcPrincipal.Appearance = System.Windows.Forms.TabAppearance.FlatButtons;
            this.tbcPrincipal.Controls.Add(this.tabNoPk);
            this.tbcPrincipal.Controls.Add(this.tabInfos);
            this.tbcPrincipal.Controls.Add(this.tabPkmns);
            this.tbcPrincipal.Location = new System.Drawing.Point(-2, 54);
            this.tbcPrincipal.Name = "tbcPrincipal";
            this.tbcPrincipal.SelectedIndex = 0;
            this.tbcPrincipal.Size = new System.Drawing.Size(1028, 579);
            this.tbcPrincipal.TabIndex = 6;
            this.tbcPrincipal.TabStop = false;
            // 
            // tabNoPk
            // 
            this.tabNoPk.Controls.Add(this.lblPasInfo);
            this.tabNoPk.Location = new System.Drawing.Point(4, 25);
            this.tabNoPk.Name = "tabNoPk";
            this.tabNoPk.Padding = new System.Windows.Forms.Padding(3);
            this.tabNoPk.Size = new System.Drawing.Size(1020, 550);
            this.tabNoPk.TabIndex = 0;
            this.tabNoPk.Text = "Pas d\'infos";
            this.tabNoPk.UseVisualStyleBackColor = true;
            // 
            // lblPasInfo
            // 
            this.lblPasInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPasInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPasInfo.Location = new System.Drawing.Point(3, 3);
            this.lblPasInfo.Name = "lblPasInfo";
            this.lblPasInfo.Size = new System.Drawing.Size(1014, 18);
            this.lblPasInfo.TabIndex = 0;
            this.lblPasInfo.Text = "Ce talent n\'existe pas dans le jeu sélectionné";
            this.lblPasInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tabInfos
            // 
            this.tabInfos.Controls.Add(this.grpDescription);
            this.tabInfos.Controls.Add(this.lblIdTalent);
            this.tabInfos.Controls.Add(this.grpDescriptionLongue);
            this.tabInfos.Controls.Add(this.grpTerrain);
            this.tabInfos.Controls.Add(this.lblNomTalent);
            this.tabInfos.Location = new System.Drawing.Point(4, 25);
            this.tabInfos.Name = "tabInfos";
            this.tabInfos.Padding = new System.Windows.Forms.Padding(3);
            this.tabInfos.Size = new System.Drawing.Size(1020, 550);
            this.tabInfos.TabIndex = 1;
            this.tabInfos.Text = "Informations";
            this.tabInfos.UseVisualStyleBackColor = true;
            // 
            // grpDescription
            // 
            this.grpDescription.Controls.Add(this.lblDescription);
            this.grpDescription.Location = new System.Drawing.Point(10, 91);
            this.grpDescription.Name = "grpDescription";
            this.grpDescription.Size = new System.Drawing.Size(1001, 51);
            this.grpDescription.TabIndex = 20;
            this.grpDescription.TabStop = false;
            this.grpDescription.Text = "Description courte";
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Location = new System.Drawing.Point(11, 23);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(35, 13);
            this.lblDescription.TabIndex = 0;
            this.lblDescription.Text = "label2";
            // 
            // lblIdTalent
            // 
            this.lblIdTalent.AutoSize = true;
            this.lblIdTalent.Font = new System.Drawing.Font("OCR A Extended", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIdTalent.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.lblIdTalent.Location = new System.Drawing.Point(6, 15);
            this.lblIdTalent.Name = "lblIdTalent";
            this.lblIdTalent.Size = new System.Drawing.Size(49, 13);
            this.lblIdTalent.TabIndex = 21;
            this.lblIdTalent.Text = "(0001)";
            this.lblIdTalent.Visible = false;
            // 
            // grpDescriptionLongue
            // 
            this.grpDescriptionLongue.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpDescriptionLongue.Controls.Add(this.webDescription);
            this.grpDescriptionLongue.Location = new System.Drawing.Point(10, 148);
            this.grpDescriptionLongue.Name = "grpDescriptionLongue";
            this.grpDescriptionLongue.Size = new System.Drawing.Size(1001, 396);
            this.grpDescriptionLongue.TabIndex = 20;
            this.grpDescriptionLongue.TabStop = false;
            this.grpDescriptionLongue.Text = "Description détaillée";
            // 
            // webDescription
            // 
            this.webDescription.AllowNavigation = false;
            this.webDescription.AllowWebBrowserDrop = false;
            this.webDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.webDescription.Location = new System.Drawing.Point(3, 16);
            this.webDescription.MinimumSize = new System.Drawing.Size(20, 20);
            this.webDescription.Name = "webDescription";
            this.webDescription.Size = new System.Drawing.Size(995, 377);
            this.webDescription.TabIndex = 16;
            // 
            // grpTerrain
            // 
            this.grpTerrain.Controls.Add(this.lblTerrain);
            this.grpTerrain.Location = new System.Drawing.Point(10, 34);
            this.grpTerrain.Name = "grpTerrain";
            this.grpTerrain.Size = new System.Drawing.Size(1001, 51);
            this.grpTerrain.TabIndex = 19;
            this.grpTerrain.TabStop = false;
            this.grpTerrain.Text = "Effet sur le terrain";
            // 
            // lblTerrain
            // 
            this.lblTerrain.AutoSize = true;
            this.lblTerrain.Location = new System.Drawing.Point(11, 23);
            this.lblTerrain.Name = "lblTerrain";
            this.lblTerrain.Size = new System.Drawing.Size(35, 13);
            this.lblTerrain.TabIndex = 0;
            this.lblTerrain.Text = "label2";
            // 
            // lblNomTalent
            // 
            this.lblNomTalent.AutoSize = true;
            this.lblNomTalent.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNomTalent.Location = new System.Drawing.Point(61, 7);
            this.lblNomTalent.Name = "lblNomTalent";
            this.lblNomTalent.Size = new System.Drawing.Size(64, 24);
            this.lblNomTalent.TabIndex = 18;
            this.lblNomTalent.Text = "Pouet";
            // 
            // tabPkmns
            // 
            this.tabPkmns.Controls.Add(this.grpRecherche);
            this.tabPkmns.Controls.Add(this.lstPkmn);
            this.tabPkmns.Controls.Add(this.lblPkApprendTalent);
            this.tabPkmns.Location = new System.Drawing.Point(4, 25);
            this.tabPkmns.Name = "tabPkmns";
            this.tabPkmns.Size = new System.Drawing.Size(1020, 550);
            this.tabPkmns.TabIndex = 2;
            this.tabPkmns.Text = "Pokémon";
            this.tabPkmns.UseVisualStyleBackColor = true;
            // 
            // grpRecherche
            // 
            this.grpRecherche.Controls.Add(this.chkTalentCache);
            this.grpRecherche.Controls.Add(this.chkTalentPasCache);
            this.grpRecherche.Location = new System.Drawing.Point(10, 34);
            this.grpRecherche.Name = "grpRecherche";
            this.grpRecherche.Size = new System.Drawing.Size(291, 88);
            this.grpRecherche.TabIndex = 20;
            this.grpRecherche.TabStop = false;
            this.grpRecherche.Text = "Critères supplémentaires";
            // 
            // chkTalentCache
            // 
            this.chkTalentCache.AutoSize = true;
            this.chkTalentCache.Checked = true;
            this.chkTalentCache.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkTalentCache.Location = new System.Drawing.Point(11, 55);
            this.chkTalentCache.Name = "chkTalentCache";
            this.chkTalentCache.Size = new System.Drawing.Size(242, 17);
            this.chkTalentCache.TabIndex = 1;
            this.chkTalentCache.Text = "Afficher les Pokémon qui l\'ont en talent caché";
            this.chkTalentCache.UseVisualStyleBackColor = true;
            this.chkTalentCache.CheckedChanged += new System.EventHandler(this.chkTalents_CheckedChanged);
            // 
            // chkTalentPasCache
            // 
            this.chkTalentPasCache.AutoSize = true;
            this.chkTalentPasCache.Checked = true;
            this.chkTalentPasCache.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkTalentPasCache.Location = new System.Drawing.Point(11, 27);
            this.chkTalentPasCache.Name = "chkTalentPasCache";
            this.chkTalentPasCache.Size = new System.Drawing.Size(277, 17);
            this.chkTalentPasCache.TabIndex = 0;
            this.chkTalentPasCache.Text = "Afficher les Pokémon qui ne l\'ont pas en talent caché";
            this.chkTalentPasCache.UseVisualStyleBackColor = true;
            this.chkTalentPasCache.CheckedChanged += new System.EventHandler(this.chkTalents_CheckedChanged);
            // 
            // lstPkmn
            // 
            this.lstPkmn.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lstPkmn.ChampsAffiches = true;
            this.lstPkmn.ChampsModifiables = true;
            this.lstPkmn.Location = new System.Drawing.Point(0, 126);
            this.lstPkmn.Name = "lstPkmn";
            this.lstPkmn.Pagination = true;
            this.lstPkmn.Separations = false;
            this.lstPkmn.Size = new System.Drawing.Size(1020, 422);
            this.lstPkmn.TabIndex = 19;
            // 
            // lblPkApprendTalent
            // 
            this.lblPkApprendTalent.AutoSize = true;
            this.lblPkApprendTalent.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPkApprendTalent.Location = new System.Drawing.Point(61, 7);
            this.lblPkApprendTalent.Name = "lblPkApprendTalent";
            this.lblPkApprendTalent.Size = new System.Drawing.Size(292, 24);
            this.lblPkApprendTalent.TabIndex = 17;
            this.lblPkApprendTalent.Text = "Pokémon ayant le talent Pouet";
            // 
            // rdoPkmns
            // 
            this.rdoPkmns.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdoPkmns.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoPkmns.FlatAppearance.BorderSize = 0;
            this.rdoPkmns.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdoPkmns.Image = global::Xaryp.ImagesMeta.detail_equipe_pokemons;
            this.rdoPkmns.Location = new System.Drawing.Point(100, 0);
            this.rdoPkmns.Name = "rdoPkmns";
            this.rdoPkmns.Size = new System.Drawing.Size(100, 50);
            this.rdoPkmns.TabIndex = 8;
            this.rdoPkmns.Tag = "2";
            this.rdoPkmns.Text = "Pokémon";
            this.rdoPkmns.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.rdoPkmns.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.rdoPkmns.UseVisualStyleBackColor = true;
            this.rdoPkmns.CheckedChanged += new System.EventHandler(this.rdos_CheckedChanged);
            // 
            // rdoInfos
            // 
            this.rdoInfos.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdoInfos.Checked = true;
            this.rdoInfos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoInfos.FlatAppearance.BorderSize = 0;
            this.rdoInfos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdoInfos.Image = global::Xaryp.ImagesMeta.detail_fiche_resume;
            this.rdoInfos.Location = new System.Drawing.Point(0, 0);
            this.rdoInfos.Name = "rdoInfos";
            this.rdoInfos.Size = new System.Drawing.Size(100, 50);
            this.rdoInfos.TabIndex = 7;
            this.rdoInfos.TabStop = true;
            this.rdoInfos.Tag = "1";
            this.rdoInfos.Text = "Informations";
            this.rdoInfos.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.rdoInfos.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.rdoInfos.UseVisualStyleBackColor = true;
            this.rdoInfos.CheckedChanged += new System.EventHandler(this.rdos_CheckedChanged);
            // 
            // cmpTalentMini
            // 
            this.cmpTalentMini.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cmpTalentMini.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cmpTalentMini.Location = new System.Drawing.Point(812, 8);
            this.cmpTalentMini.Name = "cmpTalentMini";
            this.cmpTalentMini.Size = new System.Drawing.Size(204, 28);
            this.cmpTalentMini.TabIndex = 9;
            this.cmpTalentMini.Talent = null;
            // 
            // frmTalent
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1023, 630);
            this.Controls.Add(this.cmpTalentMini);
            this.Controls.Add(this.rdoPkmns);
            this.Controls.Add(this.rdoInfos);
            this.Controls.Add(this.tbcPrincipal);
            this.Controls.Add(this.pnlMiniature);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmTalent";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "frmTalent";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmPokemon_FormClosed);
            this.pnlMiniature.ResumeLayout(false);
            this.pnlMiniature.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imgMiniature)).EndInit();
            this.tbcPrincipal.ResumeLayout(false);
            this.tabNoPk.ResumeLayout(false);
            this.tabInfos.ResumeLayout(false);
            this.tabInfos.PerformLayout();
            this.grpDescription.ResumeLayout(false);
            this.grpDescription.PerformLayout();
            this.grpDescriptionLongue.ResumeLayout(false);
            this.grpTerrain.ResumeLayout(false);
            this.grpTerrain.PerformLayout();
            this.tabPkmns.ResumeLayout(false);
            this.tabPkmns.PerformLayout();
            this.grpRecherche.ResumeLayout(false);
            this.grpRecherche.PerformLayout();
            this.ResumeLayout(false);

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

        private System.Windows.Forms.TabControl tbcPrincipal;
        private System.Windows.Forms.TabPage tabNoPk;
        private System.Windows.Forms.TabPage tabInfos;
        private System.Windows.Forms.RadioButton rdoInfos;
        private System.Windows.Forms.RadioButton rdoPkmns;
        private System.Windows.Forms.TabPage tabPkmns;
        private System.Windows.Forms.Label lblPasInfo;
        private Composants.cmpTalentLigne cmpTalentMini;
        private System.Windows.Forms.Label lblPkApprendTalent;
        private Composants.listePkmns lstPkmn;
        private System.Windows.Forms.GroupBox grpRecherche;
        private System.Windows.Forms.CheckBox chkTalentCache;
        private System.Windows.Forms.CheckBox chkTalentPasCache;
        private System.Windows.Forms.GroupBox grpTerrain;
        private System.Windows.Forms.Label lblNomTalent;
        private System.Windows.Forms.GroupBox grpDescriptionLongue;
        private System.Windows.Forms.WebBrowser webDescription;
        private System.Windows.Forms.Label lblTerrain;
        private System.Windows.Forms.Label lblIdTalent;
        private System.Windows.Forms.GroupBox grpDescription;
        private System.Windows.Forms.Label lblDescription;
    }
}