namespace Xaryp.Interfaces
{
    partial class frmStem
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

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmStem));
            this.button1 = new System.Windows.Forms.Button();
            this.lstRegles = new System.Windows.Forms.ListBox();
            this.lstBDD = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(10, 12);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(324, 23);
            this.button1.TabIndex = 3;
            this.button1.Text = "GO !";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // lstRegles
            // 
            this.lstRegles.FormattingEnabled = true;
            this.lstRegles.Location = new System.Drawing.Point(10, 38);
            this.lstRegles.Name = "lstRegles";
            this.lstRegles.Size = new System.Drawing.Size(90, 602);
            this.lstRegles.TabIndex = 6;
            // 
            // lstBDD
            // 
            this.lstBDD.FormattingEnabled = true;
            this.lstBDD.Location = new System.Drawing.Point(106, 38);
            this.lstBDD.Name = "lstBDD";
            this.lstBDD.Size = new System.Drawing.Size(228, 602);
            this.lstBDD.TabIndex = 7;
            // 
            // frmStem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(348, 652);
            this.Controls.Add(this.lstBDD);
            this.Controls.Add(this.lstRegles);
            this.Controls.Add(this.button1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmStem";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Mise à jour des STEM en base";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmAbout_FormClosed);
            this.ResumeLayout(false);

        }

        #endregion

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ListBox lstRegles;
        private System.Windows.Forms.ListBox lstBDD;
    }
}