namespace Xaryp.Composants
{
    partial class cmpTalentAff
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
            this.lblNom = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblTerrain = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblNom
            // 
            this.lblNom.AutoSize = true;
            this.lblNom.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNom.Location = new System.Drawing.Point(3, 3);
            this.lblNom.Name = "lblNom";
            this.lblNom.Size = new System.Drawing.Size(70, 18);
            this.lblNom.TabIndex = 1;
            this.lblNom.Text = "Brindibou";
            this.lblNom.Click += new System.EventHandler(this.cmpTalentAff_Click);
            this.lblNom.MouseEnter += new System.EventHandler(this.cmpTalentAff_MouseEnter);
            this.lblNom.MouseLeave += new System.EventHandler(this.cmpTalentAff_MouseLeave);
            // 
            // lblDescription
            // 
            this.lblDescription.Location = new System.Drawing.Point(5, 25);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(190, 60);
            this.lblDescription.TabIndex = 2;
            this.lblDescription.Text = "label1";
            this.lblDescription.Click += new System.EventHandler(this.cmpTalentAff_Click);
            this.lblDescription.MouseEnter += new System.EventHandler(this.cmpTalentAff_MouseEnter);
            this.lblDescription.MouseLeave += new System.EventHandler(this.cmpTalentAff_MouseLeave);
            // 
            // lblTerrain
            // 
            this.lblTerrain.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTerrain.Location = new System.Drawing.Point(5, 88);
            this.lblTerrain.Name = "lblTerrain";
            this.lblTerrain.Size = new System.Drawing.Size(190, 60);
            this.lblTerrain.TabIndex = 3;
            this.lblTerrain.Text = "label1";
            this.lblTerrain.Click += new System.EventHandler(this.cmpTalentAff_Click);
            this.lblTerrain.MouseEnter += new System.EventHandler(this.cmpTalentAff_MouseEnter);
            this.lblTerrain.MouseLeave += new System.EventHandler(this.cmpTalentAff_MouseLeave);
            // 
            // cmpTalentAff
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.lblTerrain);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.lblNom);
            this.Name = "cmpTalentAff";
            this.Size = new System.Drawing.Size(200, 150);
            this.Click += new System.EventHandler(this.cmpTalentAff_Click);
            this.MouseEnter += new System.EventHandler(this.cmpTalentAff_MouseEnter);
            this.MouseLeave += new System.EventHandler(this.cmpTalentAff_MouseLeave);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblNom;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblTerrain;
    }
}
