namespace Xaryp.Composants
{
    partial class cmpCapaciteLigne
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
            this.imgDrag = new System.Windows.Forms.PictureBox();
            this.pnlType = new System.Windows.Forms.Panel();
            this.imgType = new System.Windows.Forms.PictureBox();
            this.pnlGenre = new System.Windows.Forms.Panel();
            this.imgGenre = new System.Windows.Forms.PictureBox();
            this.pnlPuissance = new System.Windows.Forms.Panel();
            this.lblPuissance = new System.Windows.Forms.Label();
            this.pnlPrecision = new System.Windows.Forms.Panel();
            this.lblPrecision = new System.Windows.Forms.Label();
            this.pnlDescription = new System.Windows.Forms.Panel();
            this.lblDescription = new System.Windows.Forms.Label();
            this.leToolTip = new System.Windows.Forms.ToolTip(this.components);
            this.pnlApprentissage = new System.Windows.Forms.Panel();
            this.imgSSEvo = new System.Windows.Forms.PictureBox();
            this.lblSousEvol = new System.Windows.Forms.Label();
            this.lblApprentissage = new System.Windows.Forms.Label();
            this.pnlSTAB = new System.Windows.Forms.Panel();
            this.lblSTAB = new System.Windows.Forms.Label();
            this.pnlPriorité = new System.Windows.Forms.Panel();
            this.lblPriorite = new System.Windows.Forms.Label();
            this.pnlNom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imgDrag)).BeginInit();
            this.pnlType.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imgType)).BeginInit();
            this.pnlGenre.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imgGenre)).BeginInit();
            this.pnlPuissance.SuspendLayout();
            this.pnlPrecision.SuspendLayout();
            this.pnlDescription.SuspendLayout();
            this.pnlApprentissage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imgSSEvo)).BeginInit();
            this.pnlSTAB.SuspendLayout();
            this.pnlPriorité.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblNom
            // 
            this.lblNom.AutoSize = true;
            this.lblNom.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNom.Location = new System.Drawing.Point(4, 4);
            this.lblNom.Name = "lblNom";
            this.lblNom.Size = new System.Drawing.Size(153, 18);
            this.lblNom.TabIndex = 1;
            this.lblNom.Text = "Prismillon soleil levant";
            this.lblNom.Click += new System.EventHandler(this.cmpCapaciteAff_Click);
            this.lblNom.MouseEnter += new System.EventHandler(this.cmpCapaciteAff_MouseEnter);
            this.lblNom.MouseLeave += new System.EventHandler(this.cmpCapaciteAff_MouseLeave);
            // 
            // pnlNom
            // 
            this.pnlNom.Controls.Add(this.imgDrag);
            this.pnlNom.Controls.Add(this.lblNom);
            this.pnlNom.Location = new System.Drawing.Point(0, 0);
            this.pnlNom.Name = "pnlNom";
            this.pnlNom.Size = new System.Drawing.Size(180, 26);
            this.pnlNom.TabIndex = 43;
            this.pnlNom.Click += new System.EventHandler(this.cmpCapaciteAff_Click);
            this.pnlNom.MouseEnter += new System.EventHandler(this.cmpCapaciteAff_MouseEnter);
            this.pnlNom.MouseLeave += new System.EventHandler(this.cmpCapaciteAff_MouseLeave);
            // 
            // imgDrag
            // 
            this.imgDrag.Location = new System.Drawing.Point(155, 1);
            this.imgDrag.Name = "imgDrag";
            this.imgDrag.Size = new System.Drawing.Size(24, 24);
            this.imgDrag.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.imgDrag.TabIndex = 50;
            this.imgDrag.TabStop = false;
            this.imgDrag.MouseDown += new System.Windows.Forms.MouseEventHandler(this.lblNom_MouseDown);
            this.imgDrag.MouseEnter += new System.EventHandler(this.cmpCapaciteAff_MouseEnter);
            this.imgDrag.MouseLeave += new System.EventHandler(this.cmpCapaciteAff_MouseLeave);
            // 
            // pnlType
            // 
            this.pnlType.Controls.Add(this.imgType);
            this.pnlType.Location = new System.Drawing.Point(180, 0);
            this.pnlType.Name = "pnlType";
            this.pnlType.Size = new System.Drawing.Size(40, 26);
            this.pnlType.TabIndex = 44;
            this.pnlType.Click += new System.EventHandler(this.cmpCapaciteAff_Click);
            this.pnlType.MouseEnter += new System.EventHandler(this.cmpCapaciteAff_MouseEnter);
            this.pnlType.MouseLeave += new System.EventHandler(this.cmpCapaciteAff_MouseLeave);
            // 
            // imgType
            // 
            this.imgType.Image = global::Xaryp.ImagesMeta.type_roche;
            this.imgType.Location = new System.Drawing.Point(4, 6);
            this.imgType.Name = "imgType";
            this.imgType.Size = new System.Drawing.Size(32, 14);
            this.imgType.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.imgType.TabIndex = 42;
            this.imgType.TabStop = false;
            this.imgType.Tag = "14";
            this.imgType.Click += new System.EventHandler(this.cmpCapaciteAff_Click);
            this.imgType.MouseEnter += new System.EventHandler(this.cmpCapaciteAff_MouseEnter);
            this.imgType.MouseLeave += new System.EventHandler(this.cmpCapaciteAff_MouseLeave);
            // 
            // pnlGenre
            // 
            this.pnlGenre.Controls.Add(this.imgGenre);
            this.pnlGenre.Location = new System.Drawing.Point(220, 0);
            this.pnlGenre.Name = "pnlGenre";
            this.pnlGenre.Size = new System.Drawing.Size(40, 26);
            this.pnlGenre.TabIndex = 45;
            this.pnlGenre.Click += new System.EventHandler(this.cmpCapaciteAff_Click);
            this.pnlGenre.MouseEnter += new System.EventHandler(this.cmpCapaciteAff_MouseEnter);
            this.pnlGenre.MouseLeave += new System.EventHandler(this.cmpCapaciteAff_MouseLeave);
            // 
            // imgGenre
            // 
            this.imgGenre.Image = global::Xaryp.ImagesMeta.type_roche;
            this.imgGenre.Location = new System.Drawing.Point(4, 6);
            this.imgGenre.Name = "imgGenre";
            this.imgGenre.Size = new System.Drawing.Size(32, 14);
            this.imgGenre.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.imgGenre.TabIndex = 42;
            this.imgGenre.TabStop = false;
            this.imgGenre.Tag = "14";
            this.imgGenre.Click += new System.EventHandler(this.cmpCapaciteAff_Click);
            this.imgGenre.MouseEnter += new System.EventHandler(this.cmpCapaciteAff_MouseEnter);
            this.imgGenre.MouseLeave += new System.EventHandler(this.cmpCapaciteAff_MouseLeave);
            // 
            // pnlPuissance
            // 
            this.pnlPuissance.Controls.Add(this.lblPuissance);
            this.pnlPuissance.Location = new System.Drawing.Point(260, 0);
            this.pnlPuissance.Name = "pnlPuissance";
            this.pnlPuissance.Size = new System.Drawing.Size(50, 26);
            this.pnlPuissance.TabIndex = 46;
            this.pnlPuissance.Click += new System.EventHandler(this.cmpCapaciteAff_Click);
            this.pnlPuissance.MouseEnter += new System.EventHandler(this.cmpCapaciteAff_MouseEnter);
            this.pnlPuissance.MouseLeave += new System.EventHandler(this.cmpCapaciteAff_MouseLeave);
            // 
            // lblPuissance
            // 
            this.lblPuissance.AutoSize = true;
            this.lblPuissance.Font = new System.Drawing.Font("OCR A Extended", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPuissance.Location = new System.Drawing.Point(8, 4);
            this.lblPuissance.Name = "lblPuissance";
            this.lblPuissance.Size = new System.Drawing.Size(35, 17);
            this.lblPuissance.TabIndex = 3;
            this.lblPuissance.Text = "001";
            this.lblPuissance.Click += new System.EventHandler(this.cmpCapaciteAff_Click);
            this.lblPuissance.MouseEnter += new System.EventHandler(this.cmpCapaciteAff_MouseEnter);
            this.lblPuissance.MouseLeave += new System.EventHandler(this.cmpCapaciteAff_MouseLeave);
            // 
            // pnlPrecision
            // 
            this.pnlPrecision.Controls.Add(this.lblPrecision);
            this.pnlPrecision.Location = new System.Drawing.Point(310, 0);
            this.pnlPrecision.Name = "pnlPrecision";
            this.pnlPrecision.Size = new System.Drawing.Size(50, 26);
            this.pnlPrecision.TabIndex = 47;
            this.pnlPrecision.Click += new System.EventHandler(this.cmpCapaciteAff_Click);
            this.pnlPrecision.MouseEnter += new System.EventHandler(this.cmpCapaciteAff_MouseEnter);
            this.pnlPrecision.MouseLeave += new System.EventHandler(this.cmpCapaciteAff_MouseLeave);
            // 
            // lblPrecision
            // 
            this.lblPrecision.AutoSize = true;
            this.lblPrecision.Font = new System.Drawing.Font("OCR A Extended", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrecision.Location = new System.Drawing.Point(4, 4);
            this.lblPrecision.Name = "lblPrecision";
            this.lblPrecision.Size = new System.Drawing.Size(44, 17);
            this.lblPrecision.TabIndex = 3;
            this.lblPrecision.Text = "100%";
            this.lblPrecision.Click += new System.EventHandler(this.cmpCapaciteAff_Click);
            this.lblPrecision.MouseEnter += new System.EventHandler(this.cmpCapaciteAff_MouseEnter);
            this.lblPrecision.MouseLeave += new System.EventHandler(this.cmpCapaciteAff_MouseLeave);
            // 
            // pnlDescription
            // 
            this.pnlDescription.Controls.Add(this.lblDescription);
            this.pnlDescription.Location = new System.Drawing.Point(360, 0);
            this.pnlDescription.Name = "pnlDescription";
            this.pnlDescription.Size = new System.Drawing.Size(450, 26);
            this.pnlDescription.TabIndex = 48;
            this.pnlDescription.Click += new System.EventHandler(this.cmpCapaciteAff_Click);
            this.pnlDescription.MouseEnter += new System.EventHandler(this.cmpCapaciteAff_MouseEnter);
            this.pnlDescription.MouseLeave += new System.EventHandler(this.cmpCapaciteAff_MouseLeave);
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescription.Location = new System.Drawing.Point(4, 5);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(140, 16);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Text = "Prismillon soleil levant";
            this.lblDescription.Click += new System.EventHandler(this.cmpCapaciteAff_Click);
            this.lblDescription.MouseEnter += new System.EventHandler(this.cmpCapaciteAff_MouseEnter);
            this.lblDescription.MouseLeave += new System.EventHandler(this.cmpCapaciteAff_MouseLeave);
            // 
            // pnlApprentissage
            // 
            this.pnlApprentissage.Controls.Add(this.imgSSEvo);
            this.pnlApprentissage.Controls.Add(this.lblSousEvol);
            this.pnlApprentissage.Controls.Add(this.lblApprentissage);
            this.pnlApprentissage.Location = new System.Drawing.Point(810, 0);
            this.pnlApprentissage.Name = "pnlApprentissage";
            this.pnlApprentissage.Size = new System.Drawing.Size(120, 26);
            this.pnlApprentissage.TabIndex = 49;
            this.pnlApprentissage.MouseEnter += new System.EventHandler(this.cmpCapaciteAff_MouseEnter);
            this.pnlApprentissage.MouseLeave += new System.EventHandler(this.cmpCapaciteAff_MouseLeave);
            // 
            // imgSSEvo
            // 
            this.imgSSEvo.Location = new System.Drawing.Point(1, 3);
            this.imgSSEvo.Name = "imgSSEvo";
            this.imgSSEvo.Size = new System.Drawing.Size(20, 20);
            this.imgSSEvo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.imgSSEvo.TabIndex = 51;
            this.imgSSEvo.TabStop = false;
            this.imgSSEvo.Visible = false;
            this.imgSSEvo.Click += new System.EventHandler(this.lblSousEvol_Click);
            this.imgSSEvo.MouseEnter += new System.EventHandler(this.lblSousEvol_MouseEnter);
            this.imgSSEvo.MouseLeave += new System.EventHandler(this.lblSousEvol_MouseLeave);
            // 
            // lblSousEvol
            // 
            this.lblSousEvol.AutoSize = true;
            this.lblSousEvol.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSousEvol.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblSousEvol.Location = new System.Drawing.Point(22, 15);
            this.lblSousEvol.Name = "lblSousEvol";
            this.lblSousEvol.Size = new System.Drawing.Size(61, 12);
            this.lblSousEvol.TabIndex = 2;
            this.lblSousEvol.Text = "par Bulbizarre";
            this.lblSousEvol.Visible = false;
            this.lblSousEvol.Click += new System.EventHandler(this.lblSousEvol_Click);
            this.lblSousEvol.MouseEnter += new System.EventHandler(this.lblSousEvol_MouseEnter);
            this.lblSousEvol.MouseLeave += new System.EventHandler(this.lblSousEvol_MouseLeave);
            // 
            // lblApprentissage
            // 
            this.lblApprentissage.AutoSize = true;
            this.lblApprentissage.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApprentissage.Location = new System.Drawing.Point(4, 7);
            this.lblApprentissage.Name = "lblApprentissage";
            this.lblApprentissage.Size = new System.Drawing.Size(36, 13);
            this.lblApprentissage.TabIndex = 1;
            this.lblApprentissage.Text = "Blabla";
            this.lblApprentissage.MouseEnter += new System.EventHandler(this.cmpCapaciteAff_MouseEnter);
            this.lblApprentissage.MouseLeave += new System.EventHandler(this.cmpCapaciteAff_MouseLeave);
            // 
            // pnlSTAB
            // 
            this.pnlSTAB.Controls.Add(this.lblSTAB);
            this.pnlSTAB.Location = new System.Drawing.Point(930, 0);
            this.pnlSTAB.Name = "pnlSTAB";
            this.pnlSTAB.Size = new System.Drawing.Size(50, 26);
            this.pnlSTAB.TabIndex = 50;
            this.pnlSTAB.MouseEnter += new System.EventHandler(this.cmpCapaciteAff_MouseEnter);
            this.pnlSTAB.MouseLeave += new System.EventHandler(this.cmpCapaciteAff_MouseLeave);
            // 
            // lblSTAB
            // 
            this.lblSTAB.AutoSize = true;
            this.lblSTAB.Font = new System.Drawing.Font("OCR A Extended", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSTAB.Location = new System.Drawing.Point(6, 4);
            this.lblSTAB.Name = "lblSTAB";
            this.lblSTAB.Size = new System.Drawing.Size(38, 17);
            this.lblSTAB.TabIndex = 3;
            this.lblSTAB.Text = "001";
            this.lblSTAB.MouseEnter += new System.EventHandler(this.cmpCapaciteAff_MouseEnter);
            this.lblSTAB.MouseLeave += new System.EventHandler(this.cmpCapaciteAff_MouseLeave);
            // 
            // pnlPriorité
            // 
            this.pnlPriorité.Controls.Add(this.lblPriorite);
            this.pnlPriorité.Location = new System.Drawing.Point(979, 0);
            this.pnlPriorité.Name = "pnlPriorité";
            this.pnlPriorité.Size = new System.Drawing.Size(50, 26);
            this.pnlPriorité.TabIndex = 51;
            // 
            // lblPriorite
            // 
            this.lblPriorite.AutoSize = true;
            this.lblPriorite.Font = new System.Drawing.Font("OCR A Extended", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPriorite.Location = new System.Drawing.Point(8, 4);
            this.lblPriorite.Name = "lblPriorite";
            this.lblPriorite.Size = new System.Drawing.Size(35, 17);
            this.lblPriorite.TabIndex = 3;
            this.lblPriorite.Text = "001";
            // 
            // cmpCapaciteLigne
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlPriorité);
            this.Controls.Add(this.pnlSTAB);
            this.Controls.Add(this.pnlApprentissage);
            this.Controls.Add(this.pnlDescription);
            this.Controls.Add(this.pnlPrecision);
            this.Controls.Add(this.pnlPuissance);
            this.Controls.Add(this.pnlGenre);
            this.Controls.Add(this.pnlType);
            this.Controls.Add(this.pnlNom);
            this.Name = "cmpCapaciteLigne";
            this.Size = new System.Drawing.Size(1107, 26);
            this.Click += new System.EventHandler(this.cmpCapaciteAff_Click);
            this.MouseEnter += new System.EventHandler(this.cmpCapaciteAff_MouseEnter);
            this.MouseLeave += new System.EventHandler(this.cmpCapaciteAff_MouseLeave);
            this.pnlNom.ResumeLayout(false);
            this.pnlNom.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imgDrag)).EndInit();
            this.pnlType.ResumeLayout(false);
            this.pnlType.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imgType)).EndInit();
            this.pnlGenre.ResumeLayout(false);
            this.pnlGenre.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imgGenre)).EndInit();
            this.pnlPuissance.ResumeLayout(false);
            this.pnlPuissance.PerformLayout();
            this.pnlPrecision.ResumeLayout(false);
            this.pnlPrecision.PerformLayout();
            this.pnlDescription.ResumeLayout(false);
            this.pnlDescription.PerformLayout();
            this.pnlApprentissage.ResumeLayout(false);
            this.pnlApprentissage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imgSSEvo)).EndInit();
            this.pnlSTAB.ResumeLayout(false);
            this.pnlSTAB.PerformLayout();
            this.pnlPriorité.ResumeLayout(false);
            this.pnlPriorité.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label lblNom;
        private System.Windows.Forms.Panel pnlNom;
        private System.Windows.Forms.Panel pnlType;
        private System.Windows.Forms.PictureBox imgType;
        private System.Windows.Forms.Panel pnlGenre;
        private System.Windows.Forms.PictureBox imgGenre;
        private System.Windows.Forms.Panel pnlPuissance;
        private System.Windows.Forms.Label lblPuissance;
        private System.Windows.Forms.Panel pnlPrecision;
        private System.Windows.Forms.Label lblPrecision;
        private System.Windows.Forms.Panel pnlDescription;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.ToolTip leToolTip;
        private System.Windows.Forms.Panel pnlApprentissage;
        private System.Windows.Forms.Label lblApprentissage;
        private System.Windows.Forms.Label lblSousEvol;
        private System.Windows.Forms.PictureBox imgDrag;
        private System.Windows.Forms.Panel pnlSTAB;
        private System.Windows.Forms.Label lblSTAB;
        private System.Windows.Forms.PictureBox imgSSEvo;
        private System.Windows.Forms.Panel pnlPriorité;
        private System.Windows.Forms.Label lblPriorite;
    }
}
