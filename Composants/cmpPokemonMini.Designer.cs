namespace Xaryp.Composants
{
    partial class cmpPokemonMini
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
            this.lblNomForme = new System.Windows.Forms.Label();
            this.lblNum = new System.Windows.Forms.Label();
            this.imgType2 = new System.Windows.Forms.PictureBox();
            this.imgType1 = new System.Windows.Forms.PictureBox();
            this.imgForme = new System.Windows.Forms.PictureBox();
            this.imgDrag = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.imgType2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.imgType1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.imgForme)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.imgDrag)).BeginInit();
            this.SuspendLayout();
            // 
            // lblNomForme
            // 
            this.lblNomForme.AutoSize = true;
            this.lblNomForme.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNomForme.Location = new System.Drawing.Point(49, 23);
            this.lblNomForme.Name = "lblNomForme";
            this.lblNomForme.Size = new System.Drawing.Size(70, 18);
            this.lblNomForme.TabIndex = 1;
            this.lblNomForme.Text = "Brindibou";
            this.lblNomForme.Click += new System.EventHandler(this.cmpPokemonAff_Click);
            this.lblNomForme.MouseEnter += new System.EventHandler(this.cmpPokemonAff_MouseEnter);
            this.lblNomForme.MouseLeave += new System.EventHandler(this.cmpPokemonAff_MouseLeave);
            // 
            // lblNum
            // 
            this.lblNum.AutoSize = true;
            this.lblNum.Font = new System.Drawing.Font("OCR A Extended", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNum.Location = new System.Drawing.Point(48, 4);
            this.lblNum.Name = "lblNum";
            this.lblNum.Size = new System.Drawing.Size(35, 17);
            this.lblNum.TabIndex = 2;
            this.lblNum.Text = "001";
            this.lblNum.Click += new System.EventHandler(this.cmpPokemonAff_Click);
            this.lblNum.MouseEnter += new System.EventHandler(this.cmpPokemonAff_MouseEnter);
            this.lblNum.MouseLeave += new System.EventHandler(this.cmpPokemonAff_MouseLeave);
            // 
            // imgType2
            // 
            this.imgType2.Image = global::Xaryp.ImagesMeta.type_roche;
            this.imgType2.Location = new System.Drawing.Point(125, 6);
            this.imgType2.Name = "imgType2";
            this.imgType2.Size = new System.Drawing.Size(32, 14);
            this.imgType2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.imgType2.TabIndex = 42;
            this.imgType2.TabStop = false;
            this.imgType2.Tag = "14";
            this.imgType2.Click += new System.EventHandler(this.cmpPokemonAff_Click);
            this.imgType2.MouseEnter += new System.EventHandler(this.cmpPokemonAff_MouseEnter);
            this.imgType2.MouseLeave += new System.EventHandler(this.cmpPokemonAff_MouseLeave);
            // 
            // imgType1
            // 
            this.imgType1.Image = global::Xaryp.ImagesMeta.type_roche;
            this.imgType1.Location = new System.Drawing.Point(87, 6);
            this.imgType1.Name = "imgType1";
            this.imgType1.Size = new System.Drawing.Size(32, 14);
            this.imgType1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.imgType1.TabIndex = 41;
            this.imgType1.TabStop = false;
            this.imgType1.Tag = "14";
            this.imgType1.Click += new System.EventHandler(this.cmpPokemonAff_Click);
            this.imgType1.MouseEnter += new System.EventHandler(this.cmpPokemonAff_MouseEnter);
            this.imgType1.MouseLeave += new System.EventHandler(this.cmpPokemonAff_MouseLeave);
            // 
            // imgForme
            // 
            this.imgForme.Location = new System.Drawing.Point(0, 0);
            this.imgForme.Name = "imgForme";
            this.imgForme.Size = new System.Drawing.Size(45, 45);
            this.imgForme.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.imgForme.TabIndex = 0;
            this.imgForme.TabStop = false;
            this.imgForme.Click += new System.EventHandler(this.cmpPokemonAff_Click);
            this.imgForme.MouseEnter += new System.EventHandler(this.cmpPokemonAff_MouseEnter);
            this.imgForme.MouseLeave += new System.EventHandler(this.cmpPokemonAff_MouseLeave);
            // 
            // imgDrag
            // 
            this.imgDrag.Location = new System.Drawing.Point(195, 1);
            this.imgDrag.Name = "imgDrag";
            this.imgDrag.Size = new System.Drawing.Size(24, 24);
            this.imgDrag.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.imgDrag.TabIndex = 51;
            this.imgDrag.TabStop = false;
            this.imgDrag.MouseDown += new System.Windows.Forms.MouseEventHandler(this.imgDrag_MouseDown);
            this.imgDrag.MouseEnter += new System.EventHandler(this.cmpPokemonAff_MouseEnter);
            this.imgDrag.MouseLeave += new System.EventHandler(this.cmpPokemonAff_MouseLeave);
            // 
            // cmpPokemonMini
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.imgDrag);
            this.Controls.Add(this.imgType2);
            this.Controls.Add(this.imgType1);
            this.Controls.Add(this.lblNum);
            this.Controls.Add(this.lblNomForme);
            this.Controls.Add(this.imgForme);
            this.Name = "cmpPokemonMini";
            this.Size = new System.Drawing.Size(220, 45);
            this.Click += new System.EventHandler(this.cmpPokemonAff_Click);
            this.MouseEnter += new System.EventHandler(this.cmpPokemonAff_MouseEnter);
            this.MouseLeave += new System.EventHandler(this.cmpPokemonAff_MouseLeave);
            ((System.ComponentModel.ISupportInitialize)(this.imgType2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.imgType1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.imgForme)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.imgDrag)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox imgForme;
        private System.Windows.Forms.Label lblNomForme;
        private System.Windows.Forms.Label lblNum;
        private System.Windows.Forms.PictureBox imgType1;
        private System.Windows.Forms.PictureBox imgType2;
        private System.Windows.Forms.PictureBox imgDrag;
    }
}
