namespace Xaryp.Composants
{
    partial class cmpEvolution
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
            this.pkmCible = new Xaryp.Composants.cmpPokemonMini();
            this.imgTrait = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.imgTrait)).BeginInit();
            this.SuspendLayout();
            // 
            // pkmCible
            // 
            this.pkmCible.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pkmCible.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pkmCible.Location = new System.Drawing.Point(170, 3);
            this.pkmCible.Name = "pkmCible";
            this.pkmCible.Pokemon = null;
            this.pkmCible.Size = new System.Drawing.Size(220, 45);
            this.pkmCible.TabIndex = 0;
            // 
            // imgTrait
            // 
            this.imgTrait.Image = global::Xaryp.ImagesMeta.evolution;
            this.imgTrait.Location = new System.Drawing.Point(0, 13);
            this.imgTrait.Name = "imgTrait";
            this.imgTrait.Size = new System.Drawing.Size(170, 25);
            this.imgTrait.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.imgTrait.TabIndex = 1;
            this.imgTrait.TabStop = false;
            // 
            // cmpEvolution
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pkmCible);
            this.Controls.Add(this.imgTrait);
            this.Name = "cmpEvolution";
            this.Size = new System.Drawing.Size(390, 51);
            ((System.ComponentModel.ISupportInitialize)(this.imgTrait)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private cmpPokemonMini pkmCible;
        private System.Windows.Forms.PictureBox imgTrait;
    }
}
