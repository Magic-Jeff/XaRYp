namespace Xaryp.Composants
{
    partial class cmpObjetLigne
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
            this.components = new System.ComponentModel.Container();
            this.lblNom = new System.Windows.Forms.Label();
            this.pnlNom = new System.Windows.Forms.Panel();
            this.imgObjet = new System.Windows.Forms.PictureBox();
            this.pnlDescription = new System.Windows.Forms.Panel();
            this.lblDescription = new System.Windows.Forms.Label();
            this.leToolTip = new System.Windows.Forms.ToolTip(this.components);
            this.pnlCategories = new System.Windows.Forms.Panel();
            this.lblCategories = new System.Windows.Forms.Label();
            this.pnlNom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imgObjet)).BeginInit();
            this.pnlDescription.SuspendLayout();
            this.pnlCategories.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblNom
            // 
            this.lblNom.AutoSize = true;
            this.lblNom.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNom.Location = new System.Drawing.Point(27, 6);
            this.lblNom.Name = "lblNom";
            this.lblNom.Size = new System.Drawing.Size(91, 18);
            this.lblNom.TabIndex = 1;
            this.lblNom.Text = "Améliorateur";
            this.lblNom.Click += new System.EventHandler(this.cmpObjetAff_Click);
            this.lblNom.MouseEnter += new System.EventHandler(this.cmpObjetAff_MouseEnter);
            this.lblNom.MouseLeave += new System.EventHandler(this.cmpObjetAff_MouseLeave);
            // 
            // pnlNom
            // 
            this.pnlNom.Controls.Add(this.imgObjet);
            this.pnlNom.Controls.Add(this.lblNom);
            this.pnlNom.Location = new System.Drawing.Point(0, 0);
            this.pnlNom.Name = "pnlNom";
            this.pnlNom.Size = new System.Drawing.Size(180, 30);
            this.pnlNom.TabIndex = 43;
            this.pnlNom.Click += new System.EventHandler(this.cmpObjetAff_Click);
            this.pnlNom.MouseEnter += new System.EventHandler(this.cmpObjetAff_MouseEnter);
            this.pnlNom.MouseLeave += new System.EventHandler(this.cmpObjetAff_MouseLeave);
            // 
            // imgObjet
            // 
            this.imgObjet.Location = new System.Drawing.Point(1, 3);
            this.imgObjet.Name = "imgObjet";
            this.imgObjet.Size = new System.Drawing.Size(24, 24);
            this.imgObjet.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.imgObjet.TabIndex = 2;
            this.imgObjet.TabStop = false;
            this.imgObjet.Click += new System.EventHandler(this.cmpObjetAff_Click);
            this.imgObjet.MouseDown += new System.Windows.Forms.MouseEventHandler(this.imgObjet_MouseDown);
            this.imgObjet.MouseEnter += new System.EventHandler(this.cmpObjetAff_MouseEnter);
            this.imgObjet.MouseLeave += new System.EventHandler(this.cmpObjetAff_MouseLeave);
            // 
            // pnlDescription
            // 
            this.pnlDescription.Controls.Add(this.lblDescription);
            this.pnlDescription.Location = new System.Drawing.Point(340, 0);
            this.pnlDescription.Name = "pnlDescription";
            this.pnlDescription.Size = new System.Drawing.Size(450, 30);
            this.pnlDescription.TabIndex = 48;
            this.pnlDescription.Click += new System.EventHandler(this.cmpObjetAff_Click);
            this.pnlDescription.MouseEnter += new System.EventHandler(this.cmpObjetAff_MouseEnter);
            this.pnlDescription.MouseLeave += new System.EventHandler(this.cmpObjetAff_MouseLeave);
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescription.Location = new System.Drawing.Point(4, 7);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(140, 16);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Text = "Prismillon soleil levant";
            this.lblDescription.Click += new System.EventHandler(this.cmpObjetAff_Click);
            this.lblDescription.MouseEnter += new System.EventHandler(this.cmpObjetAff_MouseEnter);
            this.lblDescription.MouseLeave += new System.EventHandler(this.cmpObjetAff_MouseLeave);
            // 
            // pnlCategories
            // 
            this.pnlCategories.Controls.Add(this.lblCategories);
            this.pnlCategories.Location = new System.Drawing.Point(180, 0);
            this.pnlCategories.Name = "pnlCategories";
            this.pnlCategories.Size = new System.Drawing.Size(160, 30);
            this.pnlCategories.TabIndex = 49;
            this.pnlCategories.Click += new System.EventHandler(this.cmpObjetAff_Click);
            this.pnlCategories.MouseEnter += new System.EventHandler(this.cmpObjetAff_MouseEnter);
            this.pnlCategories.MouseLeave += new System.EventHandler(this.cmpObjetAff_MouseLeave);
            // 
            // lblCategories
            // 
            this.lblCategories.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCategories.Location = new System.Drawing.Point(6, 3);
            this.lblCategories.Name = "lblCategories";
            this.lblCategories.Size = new System.Drawing.Size(151, 24);
            this.lblCategories.TabIndex = 1;
            this.lblCategories.Text = "Améliorateur\r\nCoin";
            this.lblCategories.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCategories.Click += new System.EventHandler(this.cmpObjetAff_Click);
            this.lblCategories.MouseEnter += new System.EventHandler(this.cmpObjetAff_MouseEnter);
            this.lblCategories.MouseLeave += new System.EventHandler(this.cmpObjetAff_MouseLeave);
            // 
            // cmpObjetLigne
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlCategories);
            this.Controls.Add(this.pnlDescription);
            this.Controls.Add(this.pnlNom);
            this.Name = "cmpObjetLigne";
            this.Size = new System.Drawing.Size(892, 30);
            this.Click += new System.EventHandler(this.cmpObjetAff_Click);
            this.MouseEnter += new System.EventHandler(this.cmpObjetAff_MouseEnter);
            this.MouseLeave += new System.EventHandler(this.cmpObjetAff_MouseLeave);
            this.pnlNom.ResumeLayout(false);
            this.pnlNom.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imgObjet)).EndInit();
            this.pnlDescription.ResumeLayout(false);
            this.pnlDescription.PerformLayout();
            this.pnlCategories.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label lblNom;
        private System.Windows.Forms.Panel pnlNom;
        private System.Windows.Forms.Panel pnlDescription;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.ToolTip leToolTip;
        private System.Windows.Forms.PictureBox imgObjet;
        private System.Windows.Forms.Panel pnlCategories;
        private System.Windows.Forms.Label lblCategories;
    }
}
