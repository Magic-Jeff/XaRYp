namespace Xaryp.Interfaces
{
    partial class frmRechercheAvancee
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
            this.tbcPrincipal = new System.Windows.Forms.TabControl();
            this.tabPieces = new System.Windows.Forms.TabPage();
            this.tabResults = new System.Windows.Forms.TabPage();
            this.listePkmns1 = new Xaryp.Composants.listePkmns();
            this.pnlPieces = new System.Windows.Forms.Panel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.btnSearch = new System.Windows.Forms.Button();
            this.pnlMiniature = new System.Windows.Forms.Panel();
            this.lblMiniature2 = new System.Windows.Forms.Label();
            this.imgMiniature = new System.Windows.Forms.PictureBox();
            this.lblMiniature1 = new System.Windows.Forms.Label();
            this.tbcPrincipal.SuspendLayout();
            this.tabResults.SuspendLayout();
            this.pnlMiniature.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imgMiniature)).BeginInit();
            this.SuspendLayout();
            // 
            // tbcPrincipal
            // 
            this.tbcPrincipal.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tbcPrincipal.Appearance = System.Windows.Forms.TabAppearance.FlatButtons;
            this.tbcPrincipal.Controls.Add(this.tabPieces);
            this.tbcPrincipal.Controls.Add(this.tabResults);
            this.tbcPrincipal.Location = new System.Drawing.Point(0, 237);
            this.tbcPrincipal.Name = "tbcPrincipal";
            this.tbcPrincipal.SelectedIndex = 0;
            this.tbcPrincipal.Size = new System.Drawing.Size(976, 305);
            this.tbcPrincipal.TabIndex = 0;
            // 
            // tabPieces
            // 
            this.tabPieces.AutoScroll = true;
            this.tabPieces.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.tabPieces.Location = new System.Drawing.Point(4, 25);
            this.tabPieces.Name = "tabPieces";
            this.tabPieces.Padding = new System.Windows.Forms.Padding(3);
            this.tabPieces.Size = new System.Drawing.Size(968, 276);
            this.tabPieces.TabIndex = 0;
            this.tabPieces.Text = "Pieces";
            // 
            // tabResults
            // 
            this.tabResults.Controls.Add(this.listePkmns1);
            this.tabResults.Location = new System.Drawing.Point(4, 25);
            this.tabResults.Name = "tabResults";
            this.tabResults.Padding = new System.Windows.Forms.Padding(3);
            this.tabResults.Size = new System.Drawing.Size(968, 276);
            this.tabResults.TabIndex = 1;
            this.tabResults.Text = "Resultat";
            this.tabResults.UseVisualStyleBackColor = true;
            // 
            // listePkmns1
            // 
            this.listePkmns1.ChampsAffiches = true;
            this.listePkmns1.ChampsModifiables = true;
            this.listePkmns1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listePkmns1.Location = new System.Drawing.Point(3, 3);
            this.listePkmns1.Name = "listePkmns1";
            this.listePkmns1.Pagination = true;
            this.listePkmns1.Size = new System.Drawing.Size(962, 270);
            this.listePkmns1.TabIndex = 0;
            // 
            // pnlPieces
            // 
            this.pnlPieces.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlPieces.AutoScroll = true;
            this.pnlPieces.Location = new System.Drawing.Point(4, 25);
            this.pnlPieces.Name = "pnlPieces";
            this.pnlPieces.Size = new System.Drawing.Size(968, 206);
            this.pnlPieces.TabIndex = 1;
            this.pnlPieces.MouseHover += new System.EventHandler(this.pnlPieces_MouseHover);
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(4, 6);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(436, 13);
            this.lblSearch.TabIndex = 2;
            this.lblSearch.Text = "Glissez-déposez des éléments de recherche pour affiner votre recherche et ensuite" +
    " cliquez ";
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(437, 1);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(179, 23);
            this.btnSearch.TabIndex = 3;
            this.btnSearch.Text = "Rechercher !";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // pnlMiniature
            // 
            this.pnlMiniature.Controls.Add(this.lblMiniature2);
            this.pnlMiniature.Controls.Add(this.imgMiniature);
            this.pnlMiniature.Controls.Add(this.lblMiniature1);
            this.pnlMiniature.Location = new System.Drawing.Point(786, 0);
            this.pnlMiniature.Name = "pnlMiniature";
            this.pnlMiniature.Size = new System.Drawing.Size(72, 30);
            this.pnlMiniature.TabIndex = 4;
            // 
            // lblMiniature2
            // 
            this.lblMiniature2.AutoSize = true;
            this.lblMiniature2.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMiniature2.Location = new System.Drawing.Point(21, 13);
            this.lblMiniature2.Name = "lblMiniature2";
            this.lblMiniature2.Size = new System.Drawing.Size(50, 12);
            this.lblMiniature2.TabIndex = 2;
            this.lblMiniature2.Text = "Recherche";
            // 
            // imgMiniature
            // 
            this.imgMiniature.Image = global::Xaryp.ImagesMeta.menu_recherche;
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
            this.lblMiniature1.Location = new System.Drawing.Point(21, 2);
            this.lblMiniature1.Name = "lblMiniature1";
            this.lblMiniature1.Size = new System.Drawing.Size(50, 12);
            this.lblMiniature1.TabIndex = 0;
            this.lblMiniature1.Text = "Recherche";
            // 
            // frmRechercheAvancee
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(976, 542);
            this.Controls.Add(this.pnlMiniature);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.pnlPieces);
            this.Controls.Add(this.tbcPrincipal);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmRechercheAvancee";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Recherche avancée de Pokémon";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmRecherchePk_FormClosed);
            this.tbcPrincipal.ResumeLayout(false);
            this.tabResults.ResumeLayout(false);
            this.pnlMiniature.ResumeLayout(false);
            this.pnlMiniature.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imgMiniature)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tbcPrincipal;
        private System.Windows.Forms.TabPage tabPieces;
        private System.Windows.Forms.TabPage tabResults;
        private System.Windows.Forms.Panel pnlPieces;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.Button btnSearch;
        private Composants.listePkmns listePkmns1;
        private System.Windows.Forms.Panel pnlMiniature;
        private System.Windows.Forms.Label lblMiniature1;
        private System.Windows.Forms.Label lblMiniature2;
        private System.Windows.Forms.PictureBox imgMiniature;
    }
}