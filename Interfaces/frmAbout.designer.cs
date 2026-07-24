namespace Xaryp.Interfaces
{
    partial class frmAbout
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAbout));
            this.lblCoreVersion = new System.Windows.Forms.Label();
            this.lblBDDVersion = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.label4 = new System.Windows.Forms.Label();
            this.lblModuleHTTP = new System.Windows.Forms.Label();
            this.lblCoreMaj = new System.Windows.Forms.Label();
            this.lblBDDMaj = new System.Windows.Forms.Label();
            this.tmrMaj = new System.Windows.Forms.Timer(this.components);
            this.lblTiersVersion = new System.Windows.Forms.Label();
            this.lblTiersMaj = new System.Windows.Forms.Label();
            this.lblErreurMAJ = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lblErreurHttp = new System.Windows.Forms.Label();
            this.lblCoreVersionName = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblCoreVersion
            // 
            this.lblCoreVersion.AutoSize = true;
            this.lblCoreVersion.Location = new System.Drawing.Point(157, 42);
            this.lblCoreVersion.Name = "lblCoreVersion";
            this.lblCoreVersion.Size = new System.Drawing.Size(108, 13);
            this.lblCoreVersion.TabIndex = 0;
            this.lblCoreVersion.Text = "XaRYp version 1.000";
            // 
            // lblBDDVersion
            // 
            this.lblBDDVersion.AutoSize = true;
            this.lblBDDVersion.Location = new System.Drawing.Point(157, 84);
            this.lblBDDVersion.Name = "lblBDDVersion";
            this.lblBDDVersion.Size = new System.Drawing.Size(130, 13);
            this.lblBDDVersion.TabIndex = 1;
            this.lblBDDVersion.Text = "Version de la base : 1.000";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(158, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(313, 18);
            this.label1.TabIndex = 3;
            this.label1.Text = "eXtrem Acknowledge Resc\'You Pokedex";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 252);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(292, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Ce logiciel vous est fourni gratuitement par la team Resc\'You";
            // 
            // linkLabel1
            // 
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.Location = new System.Drawing.Point(12, 272);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(140, 13);
            this.linkLabel1.TabIndex = 5;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "Visiter le site de la Resc\'You";
            this.linkLabel1.Visible = false;
            this.linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Location = new System.Drawing.Point(357, 271);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(107, 15);
            this.label4.TabIndex = 7;
            this.label4.Text = "Megasoft 2014-2020";
            // 
            // lblModuleHTTP
            // 
            this.lblModuleHTTP.AutoSize = true;
            this.lblModuleHTTP.Location = new System.Drawing.Point(12, 196);
            this.lblModuleHTTP.Name = "lblModuleHTTP";
            this.lblModuleHTTP.Size = new System.Drawing.Size(166, 13);
            this.lblModuleHTTP.TabIndex = 8;
            this.lblModuleHTTP.Text = "Le module HTTP est opérationnel";
            this.lblModuleHTTP.Visible = false;
            // 
            // lblCoreMaj
            // 
            this.lblCoreMaj.AutoSize = true;
            this.lblCoreMaj.Location = new System.Drawing.Point(339, 42);
            this.lblCoreMaj.Name = "lblCoreMaj";
            this.lblCoreMaj.Size = new System.Drawing.Size(97, 13);
            this.lblCoreMaj.TabIndex = 9;
            this.lblCoreMaj.Text = "Aucune mise à jour";
            // 
            // lblBDDMaj
            // 
            this.lblBDDMaj.AutoSize = true;
            this.lblBDDMaj.Location = new System.Drawing.Point(339, 84);
            this.lblBDDMaj.Name = "lblBDDMaj";
            this.lblBDDMaj.Size = new System.Drawing.Size(97, 13);
            this.lblBDDMaj.TabIndex = 9;
            this.lblBDDMaj.Text = "Aucune mise à jour";
            // 
            // tmrMaj
            // 
            this.tmrMaj.Enabled = true;
            this.tmrMaj.Interval = 1000;
            this.tmrMaj.Tick += new System.EventHandler(this.tmrMaj_Tick);
            // 
            // lblTiersVersion
            // 
            this.lblTiersVersion.AutoSize = true;
            this.lblTiersVersion.Location = new System.Drawing.Point(157, 111);
            this.lblTiersVersion.Name = "lblTiersVersion";
            this.lblTiersVersion.Size = new System.Drawing.Size(109, 13);
            this.lblTiersVersion.TabIndex = 1;
            this.lblTiersVersion.Text = "Base des tiers : 1.000";
            // 
            // lblTiersMaj
            // 
            this.lblTiersMaj.AutoSize = true;
            this.lblTiersMaj.Location = new System.Drawing.Point(339, 111);
            this.lblTiersMaj.Name = "lblTiersMaj";
            this.lblTiersMaj.Size = new System.Drawing.Size(97, 13);
            this.lblTiersMaj.TabIndex = 9;
            this.lblTiersMaj.Text = "Aucune mise à jour";
            // 
            // lblErreurMAJ
            // 
            this.lblErreurMAJ.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblErreurMAJ.Location = new System.Drawing.Point(12, 156);
            this.lblErreurMAJ.Name = "lblErreurMAJ";
            this.lblErreurMAJ.Size = new System.Drawing.Size(452, 29);
            this.lblErreurMAJ.TabIndex = 10;
            this.lblErreurMAJ.Text = "Le module Mise à jour est désactivé. Pour l\'activer, vérifiez que XaRYp a bien le" +
    "s droits administrateur, et n\'est pas bloqué par un pare-feu.";
            this.lblErreurMAJ.Visible = false;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.label5.Location = new System.Drawing.Point(6, 188);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(460, 2);
            this.label5.TabIndex = 11;
            this.label5.Text = "label5";
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.label6.Location = new System.Drawing.Point(6, 245);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(460, 2);
            this.label6.TabIndex = 13;
            this.label6.Text = "label6";
            // 
            // lblErreurHttp
            // 
            this.lblErreurHttp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblErreurHttp.Location = new System.Drawing.Point(12, 213);
            this.lblErreurHttp.Name = "lblErreurHttp";
            this.lblErreurHttp.Size = new System.Drawing.Size(452, 29);
            this.lblErreurHttp.TabIndex = 12;
            this.lblErreurHttp.Text = "Le module HTTP est désactivé. Pour l\'activer, vérifiez que XaRYp a bien les droit" +
    "s administrateur, et qu\'un autre XaRYp n\'est pas lancé.";
            this.lblErreurHttp.Visible = false;
            // 
            // lblCoreVersionName
            // 
            this.lblCoreVersionName.AutoSize = true;
            this.lblCoreVersionName.Location = new System.Drawing.Point(157, 59);
            this.lblCoreVersionName.Name = "lblCoreVersionName";
            this.lblCoreVersionName.Size = new System.Drawing.Size(90, 13);
            this.lblCoreVersionName.TabIndex = 14;
            this.lblCoreVersionName.Text = "nom de la version";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Xaryp.ImagesMeta.icone;
            this.pictureBox1.Location = new System.Drawing.Point(1, 1);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(150, 150);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // frmAbout
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(472, 296);
            this.Controls.Add(this.lblCoreVersionName);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.lblErreurHttp);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lblErreurMAJ);
            this.Controls.Add(this.lblTiersMaj);
            this.Controls.Add(this.lblBDDMaj);
            this.Controls.Add(this.lblCoreMaj);
            this.Controls.Add(this.lblModuleHTTP);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.linkLabel1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lblTiersVersion);
            this.Controls.Add(this.lblBDDVersion);
            this.Controls.Add(this.lblCoreVersion);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmAbout";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "A propos de XaRYp";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmAbout_FormClosed);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCoreVersion;
        private System.Windows.Forms.Label lblBDDVersion;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.LinkLabel linkLabel1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblModuleHTTP;
        private System.Windows.Forms.Label lblCoreMaj;
        private System.Windows.Forms.Label lblBDDMaj;
        private System.Windows.Forms.Timer tmrMaj;
        private System.Windows.Forms.Label lblTiersVersion;
        private System.Windows.Forms.Label lblTiersMaj;
        private System.Windows.Forms.Label lblErreurMAJ;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblErreurHttp;
        private System.Windows.Forms.Label lblCoreVersionName;

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }
    }
}