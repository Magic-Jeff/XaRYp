namespace Xaryp.Interfaces
{
    partial class frmDossiersEquipe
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
            this.lblMiniature1 = new System.Windows.Forms.Label();
            this.imgMiniature = new System.Windows.Forms.PictureBox();
            this.lblMiniature2 = new System.Windows.Forms.Label();
            this.pnlMiniature = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.lstDossierCourant = new System.Windows.Forms.ListView();
            this.lblDossierCourant = new System.Windows.Forms.Label();
            this.lblDossierParent = new System.Windows.Forms.Button();
            this.pnlEquipes = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.imgMiniature)).BeginInit();
            this.pnlMiniature.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblMiniature1
            // 
            this.lblMiniature1.AutoSize = true;
            this.lblMiniature1.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMiniature1.ForeColor = System.Drawing.Color.ForestGreen;
            this.lblMiniature1.Location = new System.Drawing.Point(21, 2);
            this.lblMiniature1.Name = "lblMiniature1";
            this.lblMiniature1.Size = new System.Drawing.Size(31, 12);
            this.lblMiniature1.TabIndex = 0;
            this.lblMiniature1.Text = "Ouvrir";
            // 
            // imgMiniature
            // 
            this.imgMiniature.Image = global::Xaryp.ImagesMeta.detail_equipe_ouvrir;
            this.imgMiniature.Location = new System.Drawing.Point(1, 4);
            this.imgMiniature.Name = "imgMiniature";
            this.imgMiniature.Size = new System.Drawing.Size(20, 20);
            this.imgMiniature.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.imgMiniature.TabIndex = 1;
            this.imgMiniature.TabStop = false;
            // 
            // lblMiniature2
            // 
            this.lblMiniature2.AutoSize = true;
            this.lblMiniature2.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMiniature2.ForeColor = System.Drawing.Color.ForestGreen;
            this.lblMiniature2.Location = new System.Drawing.Point(21, 13);
            this.lblMiniature2.Name = "lblMiniature2";
            this.lblMiniature2.Size = new System.Drawing.Size(38, 12);
            this.lblMiniature2.TabIndex = 2;
            this.lblMiniature2.Text = "Equipes";
            // 
            // pnlMiniature
            // 
            this.pnlMiniature.Controls.Add(this.lblMiniature2);
            this.pnlMiniature.Controls.Add(this.imgMiniature);
            this.pnlMiniature.Controls.Add(this.lblMiniature1);
            this.pnlMiniature.Location = new System.Drawing.Point(843, 5);
            this.pnlMiniature.Name = "pnlMiniature";
            this.pnlMiniature.Size = new System.Drawing.Size(72, 30);
            this.pnlMiniature.TabIndex = 5;
            // 
            // button1
            // 
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button1.Location = new System.Drawing.Point(897, 12);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 6;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // lstDossierCourant
            // 
            this.lstDossierCourant.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lstDossierCourant.AutoArrange = false;
            this.lstDossierCourant.Location = new System.Drawing.Point(12, 38);
            this.lstDossierCourant.MultiSelect = false;
            this.lstDossierCourant.Name = "lstDossierCourant";
            this.lstDossierCourant.Size = new System.Drawing.Size(960, 170);
            this.lstDossierCourant.TabIndex = 7;
            this.lstDossierCourant.UseCompatibleStateImageBehavior = false;
            this.lstDossierCourant.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lstDossierCourant_MouseDoubleClick);
            // 
            // lblDossierCourant
            // 
            this.lblDossierCourant.AutoSize = true;
            this.lblDossierCourant.Location = new System.Drawing.Point(93, 17);
            this.lblDossierCourant.Name = "lblDossierCourant";
            this.lblDossierCourant.Size = new System.Drawing.Size(35, 13);
            this.lblDossierCourant.TabIndex = 8;
            this.lblDossierCourant.Text = "label1";
            // 
            // lblDossierParent
            // 
            this.lblDossierParent.Location = new System.Drawing.Point(12, 12);
            this.lblDossierParent.Name = "lblDossierParent";
            this.lblDossierParent.Size = new System.Drawing.Size(75, 23);
            this.lblDossierParent.TabIndex = 9;
            this.lblDossierParent.Text = "Parent";
            this.lblDossierParent.UseVisualStyleBackColor = true;
            this.lblDossierParent.Click += new System.EventHandler(this.lblDossierParent_Click);
            // 
            // pnlEquipes
            // 
            this.pnlEquipes.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlEquipes.AutoScroll = true;
            this.pnlEquipes.Location = new System.Drawing.Point(158, 214);
            this.pnlEquipes.Name = "pnlEquipes";
            this.pnlEquipes.Size = new System.Drawing.Size(814, 358);
            this.pnlEquipes.TabIndex = 10;
            // 
            // frmDossiersEquipe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 584);
            this.Controls.Add(this.pnlEquipes);
            this.Controls.Add(this.lblDossierParent);
            this.Controls.Add(this.lblDossierCourant);
            this.Controls.Add(this.lstDossierCourant);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.pnlMiniature);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmDossiersEquipe";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Ouvrir une équipe";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmShiny_FormClosed);
            ((System.ComponentModel.ISupportInitialize)(this.imgMiniature)).EndInit();
            this.pnlMiniature.ResumeLayout(false);
            this.pnlMiniature.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        private System.Windows.Forms.Label lblMiniature1;
        private System.Windows.Forms.PictureBox imgMiniature;
        private System.Windows.Forms.Label lblMiniature2;
        private System.Windows.Forms.Panel pnlMiniature;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ListView lstDossierCourant;
        private System.Windows.Forms.Label lblDossierCourant;
        private System.Windows.Forms.Button lblDossierParent;
        private System.Windows.Forms.Panel pnlEquipes;
    }
}