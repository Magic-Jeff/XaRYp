namespace Xaryp.Interfaces
{
    partial class frmEquipe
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
            this.tabNoEquipe = new System.Windows.Forms.TabPage();
            this.lblPasInfo = new System.Windows.Forms.Label();
            this.tabPkmns = new System.Windows.Forms.TabPage();
            this.tabCouverture = new System.Windows.Forms.TabPage();
            this.rdoPkmns = new System.Windows.Forms.RadioButton();
            this.rdoInfos = new System.Windows.Forms.RadioButton();
            this.lblTraitH1 = new System.Windows.Forms.Label();
            this.lblTraitH2 = new System.Windows.Forms.Label();
            this.lblTraitV1 = new System.Windows.Forms.Label();
            this.pnlMiniature.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imgMiniature)).BeginInit();
            this.tbcPrincipal.SuspendLayout();
            this.tabNoEquipe.SuspendLayout();
            this.tabCouverture.SuspendLayout();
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
            this.lblMiniature2.Size = new System.Drawing.Size(39, 12);
            this.lblMiniature2.TabIndex = 2;
            this.lblMiniature2.Text = "d\'équipe";
            // 
            // imgMiniature
            // 
            this.imgMiniature.Image = global::Xaryp.ImagesMeta.menu_equipe;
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
            this.lblMiniature1.Size = new System.Drawing.Size(34, 12);
            this.lblMiniature1.TabIndex = 0;
            this.lblMiniature1.Text = "Editeur";
            // 
            // tbcPrincipal
            // 
            this.tbcPrincipal.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tbcPrincipal.Appearance = System.Windows.Forms.TabAppearance.FlatButtons;
            this.tbcPrincipal.Controls.Add(this.tabNoEquipe);
            this.tbcPrincipal.Controls.Add(this.tabPkmns);
            this.tbcPrincipal.Controls.Add(this.tabCouverture);
            this.tbcPrincipal.Location = new System.Drawing.Point(-2, 54);
            this.tbcPrincipal.Name = "tbcPrincipal";
            this.tbcPrincipal.SelectedIndex = 0;
            this.tbcPrincipal.Size = new System.Drawing.Size(1028, 579);
            this.tbcPrincipal.TabIndex = 6;
            this.tbcPrincipal.TabStop = false;
            // 
            // tabNoEquipe
            // 
            this.tabNoEquipe.Controls.Add(this.lblPasInfo);
            this.tabNoEquipe.Location = new System.Drawing.Point(4, 25);
            this.tabNoEquipe.Name = "tabNoEquipe";
            this.tabNoEquipe.Padding = new System.Windows.Forms.Padding(3);
            this.tabNoEquipe.Size = new System.Drawing.Size(1020, 550);
            this.tabNoEquipe.TabIndex = 0;
            this.tabNoEquipe.Text = "Pas d\'équipe";
            this.tabNoEquipe.UseVisualStyleBackColor = true;
            // 
            // lblPasInfo
            // 
            this.lblPasInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPasInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPasInfo.Location = new System.Drawing.Point(3, 3);
            this.lblPasInfo.Name = "lblPasInfo";
            this.lblPasInfo.Size = new System.Drawing.Size(1014, 18);
            this.lblPasInfo.TabIndex = 0;
            this.lblPasInfo.Text = "Aucune équipe définie";
            this.lblPasInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tabPkmns
            // 
            this.tabPkmns.AutoScroll = true;
            this.tabPkmns.Location = new System.Drawing.Point(4, 25);
            this.tabPkmns.Name = "tabPkmns";
            this.tabPkmns.Padding = new System.Windows.Forms.Padding(3);
            this.tabPkmns.Size = new System.Drawing.Size(1020, 550);
            this.tabPkmns.TabIndex = 1;
            this.tabPkmns.Text = "Pokémons";
            this.tabPkmns.UseVisualStyleBackColor = true;
            // 
            // tabCouverture
            // 
            this.tabCouverture.AutoScroll = true;
            this.tabCouverture.Controls.Add(this.lblTraitV1);
            this.tabCouverture.Controls.Add(this.lblTraitH2);
            this.tabCouverture.Controls.Add(this.lblTraitH1);
            this.tabCouverture.Location = new System.Drawing.Point(4, 25);
            this.tabCouverture.Name = "tabCouverture";
            this.tabCouverture.Size = new System.Drawing.Size(1020, 550);
            this.tabCouverture.TabIndex = 2;
            this.tabCouverture.Text = "Couverture";
            this.tabCouverture.UseVisualStyleBackColor = true;
            // 
            // rdoPkmns
            // 
            this.rdoPkmns.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdoPkmns.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoPkmns.FlatAppearance.BorderSize = 0;
            this.rdoPkmns.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdoPkmns.Image = global::Xaryp.ImagesMeta.detail_fiche_capacites;
            this.rdoPkmns.Location = new System.Drawing.Point(100, 0);
            this.rdoPkmns.Name = "rdoPkmns";
            this.rdoPkmns.Size = new System.Drawing.Size(100, 50);
            this.rdoPkmns.TabIndex = 8;
            this.rdoPkmns.Tag = "2";
            this.rdoPkmns.Text = "Couverture";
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
            this.rdoInfos.Image = global::Xaryp.ImagesMeta.detail_equipe_pokemons;
            this.rdoInfos.Location = new System.Drawing.Point(0, 0);
            this.rdoInfos.Name = "rdoInfos";
            this.rdoInfos.Size = new System.Drawing.Size(100, 50);
            this.rdoInfos.TabIndex = 7;
            this.rdoInfos.TabStop = true;
            this.rdoInfos.Tag = "1";
            this.rdoInfos.Text = "Les Pokémon";
            this.rdoInfos.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.rdoInfos.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.rdoInfos.UseVisualStyleBackColor = true;
            this.rdoInfos.CheckedChanged += new System.EventHandler(this.rdos_CheckedChanged);
            // 
            // lblTraitH1
            // 
            this.lblTraitH1.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.lblTraitH1.Location = new System.Drawing.Point(82, 52);
            this.lblTraitH1.Name = "lblTraitH1";
            this.lblTraitH1.Size = new System.Drawing.Size(100, 2);
            this.lblTraitH1.TabIndex = 0;
            // 
            // lblTraitH2
            // 
            this.lblTraitH2.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.lblTraitH2.Location = new System.Drawing.Point(82, 100);
            this.lblTraitH2.Name = "lblTraitH2";
            this.lblTraitH2.Size = new System.Drawing.Size(100, 2);
            this.lblTraitH2.TabIndex = 1;
            // 
            // lblTraitV1
            // 
            this.lblTraitV1.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.lblTraitV1.Location = new System.Drawing.Point(82, 52);
            this.lblTraitV1.Name = "lblTraitV1";
            this.lblTraitV1.Size = new System.Drawing.Size(2, 100);
            this.lblTraitV1.TabIndex = 2;
            // 
            // frmEquipe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1023, 630);
            this.Controls.Add(this.rdoPkmns);
            this.Controls.Add(this.rdoInfos);
            this.Controls.Add(this.tbcPrincipal);
            this.Controls.Add(this.pnlMiniature);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmEquipe";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Editeur d\'équipe avancé";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmEquipe_FormClosed);
            this.pnlMiniature.ResumeLayout(false);
            this.pnlMiniature.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imgMiniature)).EndInit();
            this.tbcPrincipal.ResumeLayout(false);
            this.tabNoEquipe.ResumeLayout(false);
            this.tabCouverture.ResumeLayout(false);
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
        private System.Windows.Forms.TabPage tabNoEquipe;
        private System.Windows.Forms.TabPage tabPkmns;
        private System.Windows.Forms.RadioButton rdoInfos;
        private System.Windows.Forms.RadioButton rdoPkmns;
        private System.Windows.Forms.TabPage tabCouverture;
        private System.Windows.Forms.Label lblPasInfo;
        private System.Windows.Forms.Label lblTraitH1;
        private System.Windows.Forms.Label lblTraitH2;
        private System.Windows.Forms.Label lblTraitV1;
    }
}