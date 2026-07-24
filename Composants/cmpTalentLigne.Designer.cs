namespace Xaryp.Composants
{
    partial class cmpTalentLigne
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
            this.leToolTip = new System.Windows.Forms.ToolTip(this.components);
            this.pnlNom.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblNom
            // 
            this.lblNom.AutoSize = true;
            this.lblNom.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNom.Location = new System.Drawing.Point(5, 5);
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
            this.pnlNom.Controls.Add(this.lblNom);
            this.pnlNom.Location = new System.Drawing.Point(0, 0);
            this.pnlNom.Name = "pnlNom";
            this.pnlNom.Size = new System.Drawing.Size(180, 28);
            this.pnlNom.TabIndex = 43;
            this.pnlNom.Click += new System.EventHandler(this.cmpObjetAff_Click);
            this.pnlNom.MouseEnter += new System.EventHandler(this.cmpObjetAff_MouseEnter);
            this.pnlNom.MouseLeave += new System.EventHandler(this.cmpObjetAff_MouseLeave);
            // 
            // cmpTalentLigne
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlNom);
            this.Name = "cmpTalentLigne";
            this.Size = new System.Drawing.Size(892, 28);
            this.Click += new System.EventHandler(this.cmpObjetAff_Click);
            this.MouseEnter += new System.EventHandler(this.cmpObjetAff_MouseEnter);
            this.MouseLeave += new System.EventHandler(this.cmpObjetAff_MouseLeave);
            this.pnlNom.ResumeLayout(false);
            this.pnlNom.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label lblNom;
        private System.Windows.Forms.Panel pnlNom;
        private System.Windows.Forms.ToolTip leToolTip;
    }
}
