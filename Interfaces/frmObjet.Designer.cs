namespace Xaryp.Interfaces
{
    partial class frmObjet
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
            this.grpCapacites = new System.Windows.Forms.GroupBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.grpCarac = new System.Windows.Forms.GroupBox();
            this.lblCategories = new System.Windows.Forms.Label();
            this.lblTraitSup = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.grpDescription = new System.Windows.Forms.GroupBox();
            this.webDescription = new System.Windows.Forms.WebBrowser();
            this.imgObjet = new System.Windows.Forms.PictureBox();
            this.lblIdObjet = new System.Windows.Forms.Label();
            this.lblNomObjet = new System.Windows.Forms.Label();
            this.tabPokemon = new System.Windows.Forms.TabPage();
            this.rdoInfos = new System.Windows.Forms.RadioButton();
            this.rdoPokemon = new System.Windows.Forms.RadioButton();
            this.grpPorte = new System.Windows.Forms.GroupBox();
            this.cmpObjetMini = new Xaryp.Composants.cmpObjetLigne();
            this.lstPkmPorte = new Xaryp.Composants.listePkmns();
            this.pnlMiniature.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imgMiniature)).BeginInit();
            this.tbcPrincipal.SuspendLayout();
            this.tabNoPk.SuspendLayout();
            this.tabInfos.SuspendLayout();
            this.grpCapacites.SuspendLayout();
            this.grpCarac.SuspendLayout();
            this.grpDescription.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imgObjet)).BeginInit();
            this.tabPokemon.SuspendLayout();
            this.grpPorte.SuspendLayout();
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
            this.imgMiniature.Image = global::Xaryp.ImagesMeta.menu_ct;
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
            this.tbcPrincipal.Controls.Add(this.tabPokemon);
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
            this.lblPasInfo.Text = "Cet objet n\'existe pas dans le jeu sélectionné";
            this.lblPasInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tabInfos
            // 
            this.tabInfos.Controls.Add(this.grpCapacites);
            this.tabInfos.Controls.Add(this.grpCarac);
            this.tabInfos.Controls.Add(this.grpDescription);
            this.tabInfos.Controls.Add(this.imgObjet);
            this.tabInfos.Controls.Add(this.lblIdObjet);
            this.tabInfos.Controls.Add(this.lblNomObjet);
            this.tabInfos.Location = new System.Drawing.Point(4, 25);
            this.tabInfos.Name = "tabInfos";
            this.tabInfos.Padding = new System.Windows.Forms.Padding(3);
            this.tabInfos.Size = new System.Drawing.Size(1020, 550);
            this.tabInfos.TabIndex = 1;
            this.tabInfos.Text = "Informations";
            this.tabInfos.UseVisualStyleBackColor = true;
            // 
            // grpCapacites
            // 
            this.grpCapacites.Controls.Add(this.label10);
            this.grpCapacites.Controls.Add(this.label5);
            this.grpCapacites.Controls.Add(this.label6);
            this.grpCapacites.Controls.Add(this.label7);
            this.grpCapacites.Controls.Add(this.label9);
            this.grpCapacites.Location = new System.Drawing.Point(365, 34);
            this.grpCapacites.Name = "grpCapacites";
            this.grpCapacites.Size = new System.Drawing.Size(349, 169);
            this.grpCapacites.TabIndex = 22;
            this.grpCapacites.TabStop = false;
            this.grpCapacites.Text = "Effets avec Capacités précises";
            this.grpCapacites.Visible = false;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.label10.Location = new System.Drawing.Point(17, 129);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(37, 13);
            this.label10.TabIndex = 50;
            this.label10.Text = "Type :";
            this.label10.Visible = false;
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label5.BackColor = System.Drawing.SystemColors.ControlLight;
            this.label5.Location = new System.Drawing.Point(0, 89);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(349, 1);
            this.label5.TabIndex = 47;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.label6.Location = new System.Drawing.Point(16, 105);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(47, 13);
            this.label6.TabIndex = 5;
            this.label6.Text = "Dégats :";
            this.label6.Visible = false;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.label7.Location = new System.Drawing.Point(5, 60);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(109, 13);
            this.label7.TabIndex = 1;
            this.label7.Text = "Effet supplémentaire :";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.label9.Location = new System.Drawing.Point(12, 30);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(47, 13);
            this.label9.TabIndex = 0;
            this.label9.Text = "Dégats :";
            // 
            // grpCarac
            // 
            this.grpCarac.Controls.Add(this.lblCategories);
            this.grpCarac.Controls.Add(this.lblTraitSup);
            this.grpCarac.Controls.Add(this.label8);
            this.grpCarac.Controls.Add(this.label4);
            this.grpCarac.Controls.Add(this.label3);
            this.grpCarac.Location = new System.Drawing.Point(10, 34);
            this.grpCarac.Name = "grpCarac";
            this.grpCarac.Size = new System.Drawing.Size(349, 169);
            this.grpCarac.TabIndex = 21;
            this.grpCarac.TabStop = false;
            this.grpCarac.Text = "Caractéristiques";
            // 
            // lblCategories
            // 
            this.lblCategories.AutoSize = true;
            this.lblCategories.Location = new System.Drawing.Point(85, 105);
            this.lblCategories.Name = "lblCategories";
            this.lblCategories.Size = new System.Drawing.Size(128, 13);
            this.lblCategories.TabIndex = 49;
            this.lblCategories.Text = "Peut empoisonner la cible";
            // 
            // lblTraitSup
            // 
            this.lblTraitSup.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTraitSup.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblTraitSup.Location = new System.Drawing.Point(0, 89);
            this.lblTraitSup.Name = "lblTraitSup";
            this.lblTraitSup.Size = new System.Drawing.Size(349, 1);
            this.lblTraitSup.TabIndex = 47;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.label8.Location = new System.Drawing.Point(16, 105);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(63, 13);
            this.label8.TabIndex = 5;
            this.label8.Text = "Catégories :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.label4.Location = new System.Drawing.Point(5, 60);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(75, 13);
            this.label4.TabIndex = 1;
            this.label4.Text = "Prix de vente :";
            this.label4.Visible = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.label3.Location = new System.Drawing.Point(12, 30);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(68, 13);
            this.label3.TabIndex = 0;
            this.label3.Text = "Prix d\'achat :";
            this.label3.Visible = false;
            // 
            // grpDescription
            // 
            this.grpDescription.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpDescription.Controls.Add(this.webDescription);
            this.grpDescription.Location = new System.Drawing.Point(10, 209);
            this.grpDescription.Name = "grpDescription";
            this.grpDescription.Size = new System.Drawing.Size(1001, 332);
            this.grpDescription.TabIndex = 20;
            this.grpDescription.TabStop = false;
            this.grpDescription.Text = "Description";
            // 
            // webDescription
            // 
            this.webDescription.AllowNavigation = false;
            this.webDescription.AllowWebBrowserDrop = false;
            this.webDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.webDescription.Location = new System.Drawing.Point(3, 16);
            this.webDescription.MinimumSize = new System.Drawing.Size(20, 20);
            this.webDescription.Name = "webDescription";
            this.webDescription.Size = new System.Drawing.Size(995, 313);
            this.webDescription.TabIndex = 16;
            // 
            // imgObjet
            // 
            this.imgObjet.Location = new System.Drawing.Point(65, 7);
            this.imgObjet.Name = "imgObjet";
            this.imgObjet.Size = new System.Drawing.Size(24, 24);
            this.imgObjet.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.imgObjet.TabIndex = 18;
            this.imgObjet.TabStop = false;
            // 
            // lblIdObjet
            // 
            this.lblIdObjet.AutoSize = true;
            this.lblIdObjet.Font = new System.Drawing.Font("OCR A Extended", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIdObjet.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.lblIdObjet.Location = new System.Drawing.Point(6, 15);
            this.lblIdObjet.Name = "lblIdObjet";
            this.lblIdObjet.Size = new System.Drawing.Size(49, 13);
            this.lblIdObjet.TabIndex = 17;
            this.lblIdObjet.Text = "(0001)";
            this.lblIdObjet.Visible = false;
            // 
            // lblNomObjet
            // 
            this.lblNomObjet.AutoSize = true;
            this.lblNomObjet.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNomObjet.Location = new System.Drawing.Point(88, 7);
            this.lblNomObjet.Name = "lblNomObjet";
            this.lblNomObjet.Size = new System.Drawing.Size(122, 24);
            this.lblNomObjet.TabIndex = 16;
            this.lblNomObjet.Text = "Bomb\'beurk";
            // 
            // tabPokemon
            // 
            this.tabPokemon.Controls.Add(this.grpPorte);
            this.tabPokemon.Location = new System.Drawing.Point(4, 25);
            this.tabPokemon.Name = "tabPokemon";
            this.tabPokemon.Padding = new System.Windows.Forms.Padding(3);
            this.tabPokemon.Size = new System.Drawing.Size(1020, 550);
            this.tabPokemon.TabIndex = 2;
            this.tabPokemon.Text = "Pokémon";
            this.tabPokemon.UseVisualStyleBackColor = true;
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
            this.rdoInfos.Tag = "1";
            this.rdoInfos.Text = "Informations";
            this.rdoInfos.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.rdoInfos.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.rdoInfos.UseVisualStyleBackColor = true;
            this.rdoInfos.CheckedChanged += new System.EventHandler(this.rdos_CheckedChanged);
            // 
            // rdoPokemon
            // 
            this.rdoPokemon.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdoPokemon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoPokemon.FlatAppearance.BorderSize = 0;
            this.rdoPokemon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdoPokemon.Image = global::Xaryp.ImagesMeta.detail_equipe_pokemons;
            this.rdoPokemon.Location = new System.Drawing.Point(100, 0);
            this.rdoPokemon.Name = "rdoPokemon";
            this.rdoPokemon.Size = new System.Drawing.Size(100, 50);
            this.rdoPokemon.TabIndex = 9;
            this.rdoPokemon.Tag = "2";
            this.rdoPokemon.Text = "Pokémon";
            this.rdoPokemon.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.rdoPokemon.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.rdoPokemon.UseVisualStyleBackColor = true;
            this.rdoPokemon.CheckedChanged += new System.EventHandler(this.rdos_CheckedChanged);
            // 
            // grpPorte
            // 
            this.grpPorte.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.grpPorte.Controls.Add(this.lstPkmPorte);
            this.grpPorte.Location = new System.Drawing.Point(10, 6);
            this.grpPorte.Name = "grpPorte";
            this.grpPorte.Size = new System.Drawing.Size(390, 538);
            this.grpPorte.TabIndex = 0;
            this.grpPorte.TabStop = false;
            this.grpPorte.Text = "Les Pokémon qui portent cet objet dans la nature";
            // 
            // cmpObjetMini
            // 
            this.cmpObjetMini.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cmpObjetMini.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cmpObjetMini.Location = new System.Drawing.Point(830, 12);
            this.cmpObjetMini.Name = "cmpObjetMini";
            this.cmpObjetMini.Objet = null;
            this.cmpObjetMini.Size = new System.Drawing.Size(181, 30);
            this.cmpObjetMini.TabIndex = 8;
            // 
            // lstPkmPorte
            // 
            this.lstPkmPorte.ChampsAffiches = false;
            this.lstPkmPorte.ChampsModifiables = false;
            this.lstPkmPorte.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstPkmPorte.Location = new System.Drawing.Point(3, 16);
            this.lstPkmPorte.Name = "lstPkmPorte";
            this.lstPkmPorte.Pagination = false;
            this.lstPkmPorte.Separations = false;
            this.lstPkmPorte.Size = new System.Drawing.Size(384, 519);
            this.lstPkmPorte.TabIndex = 0;
            // 
            // frmObjet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1023, 630);
            this.Controls.Add(this.rdoPokemon);
            this.Controls.Add(this.cmpObjetMini);
            this.Controls.Add(this.rdoInfos);
            this.Controls.Add(this.tbcPrincipal);
            this.Controls.Add(this.pnlMiniature);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmObjet";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "frmObjet";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmObjet_FormClosed);
            this.pnlMiniature.ResumeLayout(false);
            this.pnlMiniature.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imgMiniature)).EndInit();
            this.tbcPrincipal.ResumeLayout(false);
            this.tabNoPk.ResumeLayout(false);
            this.tabInfos.ResumeLayout(false);
            this.tabInfos.PerformLayout();
            this.grpCapacites.ResumeLayout(false);
            this.grpCapacites.PerformLayout();
            this.grpCarac.ResumeLayout(false);
            this.grpCarac.PerformLayout();
            this.grpDescription.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.imgObjet)).EndInit();
            this.tabPokemon.ResumeLayout(false);
            this.grpPorte.ResumeLayout(false);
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
        private System.Windows.Forms.Label lblPasInfo;
        private System.Windows.Forms.Label lblNomObjet;
        private System.Windows.Forms.Label lblIdObjet;
        private Composants.cmpObjetLigne cmpObjetMini;
        private System.Windows.Forms.PictureBox imgObjet;
        private System.Windows.Forms.GroupBox grpDescription;
        private System.Windows.Forms.WebBrowser webDescription;
        private System.Windows.Forms.GroupBox grpCarac;
        private System.Windows.Forms.Label lblCategories;
        private System.Windows.Forms.Label lblTraitSup;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox grpCapacites;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TabPage tabPokemon;
        private System.Windows.Forms.RadioButton rdoPokemon;
        private System.Windows.Forms.GroupBox grpPorte;
        private Composants.listePkmns lstPkmPorte;
    }
}