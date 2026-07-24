namespace Xaryp.Interfaces
{
    partial class frmSerebii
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSerebii));
            this.lblDemande = new System.Windows.Forms.Label();
            this.lblPrc = new System.Windows.Forms.Label();
            this.prgAvancement = new System.Windows.Forms.ProgressBar();
            this.lblComm = new System.Windows.Forms.Label();
            this.lstRequetes = new System.Windows.Forms.ListBox();
            this.btnGO = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.txtID = new System.Windows.Forms.TextBox();
            this.txtNewId = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lblDemande
            // 
            this.lblDemande.AutoSize = true;
            this.lblDemande.Location = new System.Drawing.Point(13, 13);
            this.lblDemande.Name = "lblDemande";
            this.lblDemande.Size = new System.Drawing.Size(35, 13);
            this.lblDemande.TabIndex = 0;
            this.lblDemande.Text = "label1";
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
            this.lstRequetes.Size = new System.Drawing.Size(802, 433);
            this.lstRequetes.TabIndex = 4;
            // 
            // btnGO
            // 
            this.btnGO.Location = new System.Drawing.Point(743, 13);
            this.btnGO.Name = "btnGO";
            this.btnGO.Size = new System.Drawing.Size(75, 23);
            this.btnGO.TabIndex = 5;
            this.btnGO.Text = "GO !";
            this.btnGO.UseVisualStyleBackColor = true;
            this.btnGO.Click += new System.EventHandler(this.btnGO_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(345, 13);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(75, 23);
            this.btnAdd.TabIndex = 6;
            this.btnAdd.Text = "Ajouter";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Visible = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(298, 12);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(41, 20);
            this.txtID.TabIndex = 7;
            this.txtID.Visible = false;
            // 
            // txtNewId
            // 
            this.txtNewId.Location = new System.Drawing.Point(16, 545);
            this.txtNewId.Name = "txtNewId";
            this.txtNewId.Size = new System.Drawing.Size(802, 20);
            this.txtNewId.TabIndex = 8;
            // 
            // frm4G
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(830, 580);
            this.Controls.Add(this.txtNewId);
            this.Controls.Add(this.txtID);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnGO);
            this.Controls.Add(this.lstRequetes);
            this.Controls.Add(this.lblComm);
            this.Controls.Add(this.prgAvancement);
            this.Controls.Add(this.lblPrc);
            this.Controls.Add(this.lblDemande);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frm4G";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Aspirer les Capacités de Serebii";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmAbout_FormClosed);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        private System.Windows.Forms.Label lblDemande;
        private System.Windows.Forms.Label lblPrc;
        private System.Windows.Forms.ProgressBar prgAvancement;
        private System.Windows.Forms.Label lblComm;
        private System.Windows.Forms.ListBox lstRequetes;
        private System.Windows.Forms.Button btnGO;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.TextBox txtNewId;
    }
}