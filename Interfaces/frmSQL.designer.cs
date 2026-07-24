namespace Xaryp.Interfaces
{
    partial class frmSQL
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSQL));
            this.lblFichier = new System.Windows.Forms.Label();
            this.lblPrc = new System.Windows.Forms.Label();
            this.prgAvancement = new System.Windows.Forms.ProgressBar();
            this.lblComm = new System.Windows.Forms.Label();
            this.lstRequetes = new System.Windows.Forms.ListBox();
            this.timLaunch = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // lblFichier
            // 
            this.lblFichier.AutoSize = true;
            this.lblFichier.Location = new System.Drawing.Point(13, 13);
            this.lblFichier.Name = "lblFichier";
            this.lblFichier.Size = new System.Drawing.Size(35, 13);
            this.lblFichier.TabIndex = 0;
            this.lblFichier.Text = "label1";
            // 
            // lblPrc
            // 
            this.lblPrc.AutoSize = true;
            this.lblPrc.Location = new System.Drawing.Point(13, 57);
            this.lblPrc.Name = "lblPrc";
            this.lblPrc.Size = new System.Drawing.Size(30, 13);
            this.lblPrc.TabIndex = 1;
            this.lblPrc.Text = "0 / 0";
            // 
            // prgAvancement
            // 
            this.prgAvancement.Location = new System.Drawing.Point(16, 76);
            this.prgAvancement.Name = "prgAvancement";
            this.prgAvancement.Size = new System.Drawing.Size(802, 23);
            this.prgAvancement.TabIndex = 2;
            // 
            // lblComm
            // 
            this.lblComm.AutoSize = true;
            this.lblComm.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblComm.Location = new System.Drawing.Point(97, 52);
            this.lblComm.Name = "lblComm";
            this.lblComm.Size = new System.Drawing.Size(115, 20);
            this.lblComm.TabIndex = 3;
            this.lblComm.Text = "Commentaire";
            // 
            // lstRequetes
            // 
            this.lstRequetes.FormattingEnabled = true;
            this.lstRequetes.Location = new System.Drawing.Point(16, 105);
            this.lstRequetes.Name = "lstRequetes";
            this.lstRequetes.Size = new System.Drawing.Size(802, 212);
            this.lstRequetes.TabIndex = 4;
            // 
            // timLaunch
            // 
            this.timLaunch.Enabled = true;
            this.timLaunch.Interval = 3000;
            this.timLaunch.Tick += new System.EventHandler(this.timLaunch_Tick);
            // 
            // frmSQL
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(830, 323);
            this.Controls.Add(this.lstRequetes);
            this.Controls.Add(this.lblComm);
            this.Controls.Add(this.prgAvancement);
            this.Controls.Add(this.lblPrc);
            this.Controls.Add(this.lblFichier);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmSQL";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Lire un patch SQL";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmAbout_FormClosed);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        private System.Windows.Forms.Label lblFichier;
        private System.Windows.Forms.Label lblPrc;
        private System.Windows.Forms.ProgressBar prgAvancement;
        private System.Windows.Forms.Label lblComm;
        private System.Windows.Forms.ListBox lstRequetes;
        private System.Windows.Forms.Timer timLaunch;
    }
}