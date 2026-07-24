namespace Xaryp.Composants
{
    partial class listePkmns
    {
        /// <summary> 
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur de composants

        /// <summary> 
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas 
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTrait1 = new System.Windows.Forms.Label();
            this.lblTrait2 = new System.Windows.Forms.Label();
            this.pnlResultats = new System.Windows.Forms.Panel();
            this.btnPagePrecedente = new System.Windows.Forms.Button();
            this.btnPageA = new System.Windows.Forms.Button();
            this.btnPageB = new System.Windows.Forms.Button();
            this.btnPageC = new System.Windows.Forms.Button();
            this.btnPageD = new System.Windows.Forms.Button();
            this.btnPageE = new System.Windows.Forms.Button();
            this.btnPageSuivante = new System.Windows.Forms.Button();
            this.rdbMode2 = new System.Windows.Forms.RadioButton();
            this.cmbChamps = new System.Windows.Forms.ComboBox();
            this.rdbMode1 = new System.Windows.Forms.RadioButton();
            this.rdbMode0 = new System.Windows.Forms.RadioButton();
            this.pnlPagination = new System.Windows.Forms.Panel();
            this.pnlChamps = new System.Windows.Forms.Panel();
            this.lblNbrDetails = new System.Windows.Forms.Label();
            this.pnlPagination.SuspendLayout();
            this.pnlChamps.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTrait1
            // 
            this.lblTrait1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTrait1.BackColor = System.Drawing.Color.Gray;
            this.lblTrait1.Location = new System.Drawing.Point(3, 30);
            this.lblTrait1.Name = "lblTrait1";
            this.lblTrait1.Size = new System.Drawing.Size(730, 2);
            this.lblTrait1.TabIndex = 1;
            // 
            // lblTrait2
            // 
            this.lblTrait2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTrait2.BackColor = System.Drawing.Color.Gray;
            this.lblTrait2.Location = new System.Drawing.Point(3, 318);
            this.lblTrait2.Name = "lblTrait2";
            this.lblTrait2.Size = new System.Drawing.Size(730, 2);
            this.lblTrait2.TabIndex = 2;
            // 
            // pnlResultats
            // 
            this.pnlResultats.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlResultats.AutoScroll = true;
            this.pnlResultats.Location = new System.Drawing.Point(2, 33);
            this.pnlResultats.Name = "pnlResultats";
            this.pnlResultats.Size = new System.Drawing.Size(732, 284);
            this.pnlResultats.TabIndex = 3;
            this.pnlResultats.MouseHover += new System.EventHandler(this.pnlResultats_MouseHover);
            // 
            // btnPagePrecedente
            // 
            this.btnPagePrecedente.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnPagePrecedente.Location = new System.Drawing.Point(97, 4);
            this.btnPagePrecedente.Name = "btnPagePrecedente";
            this.btnPagePrecedente.Size = new System.Drawing.Size(122, 24);
            this.btnPagePrecedente.TabIndex = 4;
            this.btnPagePrecedente.Text = "<<< Première page";
            this.btnPagePrecedente.UseVisualStyleBackColor = true;
            this.btnPagePrecedente.Click += new System.EventHandler(this.listePkmns_btnPagesClick);
            // 
            // btnPageA
            // 
            this.btnPageA.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnPageA.Location = new System.Drawing.Point(226, 4);
            this.btnPageA.Name = "btnPageA";
            this.btnPageA.Size = new System.Drawing.Size(30, 24);
            this.btnPageA.TabIndex = 5;
            this.btnPageA.Text = "99";
            this.btnPageA.UseVisualStyleBackColor = true;
            this.btnPageA.Click += new System.EventHandler(this.listePkmns_btnPagesClick);
            // 
            // btnPageB
            // 
            this.btnPageB.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnPageB.Location = new System.Drawing.Point(262, 4);
            this.btnPageB.Name = "btnPageB";
            this.btnPageB.Size = new System.Drawing.Size(30, 24);
            this.btnPageB.TabIndex = 6;
            this.btnPageB.Text = "99";
            this.btnPageB.UseVisualStyleBackColor = true;
            this.btnPageB.Click += new System.EventHandler(this.listePkmns_btnPagesClick);
            // 
            // btnPageC
            // 
            this.btnPageC.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnPageC.Enabled = false;
            this.btnPageC.Location = new System.Drawing.Point(298, 4);
            this.btnPageC.Name = "btnPageC";
            this.btnPageC.Size = new System.Drawing.Size(30, 24);
            this.btnPageC.TabIndex = 7;
            this.btnPageC.Text = "99";
            this.btnPageC.UseVisualStyleBackColor = true;
            this.btnPageC.Click += new System.EventHandler(this.listePkmns_btnPagesClick);
            // 
            // btnPageD
            // 
            this.btnPageD.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnPageD.Location = new System.Drawing.Point(334, 4);
            this.btnPageD.Name = "btnPageD";
            this.btnPageD.Size = new System.Drawing.Size(30, 24);
            this.btnPageD.TabIndex = 8;
            this.btnPageD.Text = "99";
            this.btnPageD.UseVisualStyleBackColor = true;
            this.btnPageD.Click += new System.EventHandler(this.listePkmns_btnPagesClick);
            // 
            // btnPageE
            // 
            this.btnPageE.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnPageE.Location = new System.Drawing.Point(370, 4);
            this.btnPageE.Name = "btnPageE";
            this.btnPageE.Size = new System.Drawing.Size(30, 24);
            this.btnPageE.TabIndex = 9;
            this.btnPageE.Text = "99";
            this.btnPageE.UseVisualStyleBackColor = true;
            this.btnPageE.Click += new System.EventHandler(this.listePkmns_btnPagesClick);
            // 
            // btnPageSuivante
            // 
            this.btnPageSuivante.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnPageSuivante.Location = new System.Drawing.Point(406, 4);
            this.btnPageSuivante.Name = "btnPageSuivante";
            this.btnPageSuivante.Size = new System.Drawing.Size(122, 24);
            this.btnPageSuivante.TabIndex = 10;
            this.btnPageSuivante.Text = "Dernière page >>>";
            this.btnPageSuivante.UseVisualStyleBackColor = true;
            this.btnPageSuivante.Click += new System.EventHandler(this.listePkmns_btnPagesClick);
            // 
            // rdbMode2
            // 
            this.rdbMode2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.rdbMode2.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdbMode2.Checked = true;
            this.rdbMode2.Image = global::Xaryp.ImagesMeta.liste_aff_aff;
            this.rdbMode2.Location = new System.Drawing.Point(61, 1);
            this.rdbMode2.Name = "rdbMode2";
            this.rdbMode2.Size = new System.Drawing.Size(30, 30);
            this.rdbMode2.TabIndex = 13;
            this.rdbMode2.TabStop = true;
            this.rdbMode2.Tag = "2";
            this.rdbMode2.UseVisualStyleBackColor = true;
            this.rdbMode2.Click += new System.EventHandler(this.listePkmns_rdbModesClick);
            // 
            // cmbChamps
            // 
            this.cmbChamps.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbChamps.FormattingEnabled = true;
            this.cmbChamps.Location = new System.Drawing.Point(5, 5);
            this.cmbChamps.Name = "cmbChamps";
            this.cmbChamps.Size = new System.Drawing.Size(121, 21);
            this.cmbChamps.TabIndex = 14;
            this.cmbChamps.SelectedIndexChanged += new System.EventHandler(this.cmbChamps_SelectedIndexChanged);
            // 
            // rdbMode1
            // 
            this.rdbMode1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.rdbMode1.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdbMode1.Image = global::Xaryp.ImagesMeta.liste_aff_mini;
            this.rdbMode1.Location = new System.Drawing.Point(32, 1);
            this.rdbMode1.Name = "rdbMode1";
            this.rdbMode1.Size = new System.Drawing.Size(30, 30);
            this.rdbMode1.TabIndex = 12;
            this.rdbMode1.Tag = "1";
            this.rdbMode1.UseVisualStyleBackColor = true;
            this.rdbMode1.Click += new System.EventHandler(this.listePkmns_rdbModesClick);
            // 
            // rdbMode0
            // 
            this.rdbMode0.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.rdbMode0.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdbMode0.Image = global::Xaryp.ImagesMeta.liste_aff_ligne;
            this.rdbMode0.Location = new System.Drawing.Point(3, 1);
            this.rdbMode0.Name = "rdbMode0";
            this.rdbMode0.Size = new System.Drawing.Size(30, 30);
            this.rdbMode0.TabIndex = 11;
            this.rdbMode0.Tag = "0";
            this.rdbMode0.UseVisualStyleBackColor = true;
            this.rdbMode0.Click += new System.EventHandler(this.listePkmns_rdbModesClick);
            // 
            // pnlPagination
            // 
            this.pnlPagination.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlPagination.Controls.Add(this.lblNbrDetails);
            this.pnlPagination.Controls.Add(this.rdbMode0);
            this.pnlPagination.Controls.Add(this.btnPagePrecedente);
            this.pnlPagination.Controls.Add(this.rdbMode2);
            this.pnlPagination.Controls.Add(this.btnPageA);
            this.pnlPagination.Controls.Add(this.rdbMode1);
            this.pnlPagination.Controls.Add(this.btnPageB);
            this.pnlPagination.Controls.Add(this.btnPageC);
            this.pnlPagination.Controls.Add(this.btnPageSuivante);
            this.pnlPagination.Controls.Add(this.btnPageD);
            this.pnlPagination.Controls.Add(this.btnPageE);
            this.pnlPagination.Location = new System.Drawing.Point(0, 320);
            this.pnlPagination.Name = "pnlPagination";
            this.pnlPagination.Size = new System.Drawing.Size(736, 30);
            this.pnlPagination.TabIndex = 15;
            // 
            // pnlChamps
            // 
            this.pnlChamps.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlChamps.Controls.Add(this.cmbChamps);
            this.pnlChamps.Location = new System.Drawing.Point(0, 0);
            this.pnlChamps.Name = "pnlChamps";
            this.pnlChamps.Size = new System.Drawing.Size(736, 30);
            this.pnlChamps.TabIndex = 16;
            // 
            // lblNbrDetails
            // 
            this.lblNbrDetails.AutoSize = true;
            this.lblNbrDetails.Location = new System.Drawing.Point(534, 10);
            this.lblNbrDetails.Name = "lblNbrDetails";
            this.lblNbrDetails.Size = new System.Drawing.Size(35, 13);
            this.lblNbrDetails.TabIndex = 14;
            this.lblNbrDetails.Text = "label1";
            // 
            // listePkmns
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlChamps);
            this.Controls.Add(this.pnlPagination);
            this.Controls.Add(this.pnlResultats);
            this.Controls.Add(this.lblTrait2);
            this.Controls.Add(this.lblTrait1);
            this.Name = "listePkmns";
            this.Size = new System.Drawing.Size(736, 350);
            this.pnlPagination.ResumeLayout(false);
            this.pnlPagination.PerformLayout();
            this.pnlChamps.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label lblTrait1;
        private System.Windows.Forms.Label lblTrait2;
        private System.Windows.Forms.Panel pnlResultats;
        private System.Windows.Forms.Button btnPagePrecedente;
        private System.Windows.Forms.Button btnPageA;
        private System.Windows.Forms.Button btnPageB;
        private System.Windows.Forms.Button btnPageC;
        private System.Windows.Forms.Button btnPageD;
        private System.Windows.Forms.Button btnPageE;
        private System.Windows.Forms.Button btnPageSuivante;
        private System.Windows.Forms.RadioButton rdbMode0;
        private System.Windows.Forms.RadioButton rdbMode1;
        private System.Windows.Forms.RadioButton rdbMode2;
        private System.Windows.Forms.ComboBox cmbChamps;
        private System.Windows.Forms.Panel pnlPagination;
        private System.Windows.Forms.Panel pnlChamps;
        private System.Windows.Forms.Label lblNbrDetails;
    }
}
