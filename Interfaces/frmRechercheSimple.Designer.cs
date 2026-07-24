namespace Xaryp.Interfaces
{
    partial class frmRechercheSimple
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlMiniature = new System.Windows.Forms.Panel();
            this.lblMiniature2 = new System.Windows.Forms.Label();
            this.imgMiniature = new System.Windows.Forms.PictureBox();
            this.lblMiniature1 = new System.Windows.Forms.Label();
            this.listePkm = new Xaryp.Composants.listePkmns();
            this.listeTalent = new Xaryp.Composants.listePkmns();
            this.listeCapa = new Xaryp.Composants.listePkmns();
            this.listeObj = new Xaryp.Composants.listePkmns();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblNoObjet = new System.Windows.Forms.Label();
            this.lblNoPkm = new System.Windows.Forms.Label();
            this.lblNoCapa = new System.Windows.Forms.Label();
            this.lblNoTalent = new System.Windows.Forms.Label();
            this.pnlMiniature.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imgMiniature)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlMiniature
            // 
            this.pnlMiniature.Controls.Add(this.lblMiniature2);
            this.pnlMiniature.Controls.Add(this.imgMiniature);
            this.pnlMiniature.Controls.Add(this.lblMiniature1);
            this.pnlMiniature.Location = new System.Drawing.Point(28, 12);
            this.pnlMiniature.Name = "pnlMiniature";
            this.pnlMiniature.Size = new System.Drawing.Size(72, 30);
            this.pnlMiniature.TabIndex = 4;
            // 
            // lblMiniature2
            // 
            this.lblMiniature2.AutoSize = true;
            this.lblMiniature2.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMiniature2.Location = new System.Drawing.Point(21, 13);
            this.lblMiniature2.Name = "lblMiniature2";
            this.lblMiniature2.Size = new System.Drawing.Size(30, 12);
            this.lblMiniature2.TabIndex = 2;
            this.lblMiniature2.Text = "rapide";
            // 
            // imgMiniature
            // 
            this.imgMiniature.Image = global::Xaryp.ImagesMeta.menu_recherche;
            this.imgMiniature.Location = new System.Drawing.Point(1, 4);
            this.imgMiniature.Name = "imgMiniature";
            this.imgMiniature.Size = new System.Drawing.Size(20, 20);
            this.imgMiniature.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.imgMiniature.TabIndex = 1;
            this.imgMiniature.TabStop = false;
            // 
            // lblMiniature1
            // 
            this.lblMiniature1.AutoSize = true;
            this.lblMiniature1.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMiniature1.Location = new System.Drawing.Point(21, 2);
            this.lblMiniature1.Name = "lblMiniature1";
            this.lblMiniature1.Size = new System.Drawing.Size(50, 12);
            this.lblMiniature1.TabIndex = 0;
            this.lblMiniature1.Text = "Recherche";
            // 
            // listePkm
            // 
            this.listePkm.ChampsAffiches = true;
            this.listePkm.ChampsModifiables = false;
            this.listePkm.Location = new System.Drawing.Point(0, -30);
            this.listePkm.Name = "listePkm";
            this.listePkm.Pagination = true;
            this.listePkm.Size = new System.Drawing.Size(370, 226);
            this.listePkm.TabIndex = 5;
            // 
            // listeTalent
            // 
            this.listeTalent.ChampsAffiches = true;
            this.listeTalent.ChampsModifiables = false;
            this.listeTalent.Location = new System.Drawing.Point(0, 166);
            this.listeTalent.Name = "listeTalent";
            this.listeTalent.Pagination = true;
            this.listeTalent.Size = new System.Drawing.Size(370, 226);
            this.listeTalent.TabIndex = 6;
            // 
            // listeCapa
            // 
            this.listeCapa.ChampsAffiches = true;
            this.listeCapa.ChampsModifiables = false;
            this.listeCapa.Location = new System.Drawing.Point(370, -30);
            this.listeCapa.Name = "listeCapa";
            this.listeCapa.Pagination = true;
            this.listeCapa.Size = new System.Drawing.Size(370, 226);
            this.listeCapa.TabIndex = 7;
            // 
            // listeObj
            // 
            this.listeObj.ChampsAffiches = true;
            this.listeObj.ChampsModifiables = false;
            this.listeObj.Location = new System.Drawing.Point(370, 166);
            this.listeObj.Name = "listeObj";
            this.listeObj.Pagination = true;
            this.listeObj.Size = new System.Drawing.Size(370, 226);
            this.listeObj.TabIndex = 8;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(675, 170);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(62, 23);
            this.btnClose.TabIndex = 9;
            this.btnClose.Text = "Fermer";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblNoObjet
            // 
            this.lblNoObjet.AutoSize = true;
            this.lblNoObjet.Location = new System.Drawing.Point(496, 273);
            this.lblNoObjet.Name = "lblNoObjet";
            this.lblNoObjet.Size = new System.Drawing.Size(105, 13);
            this.lblNoObjet.TabIndex = 10;
            this.lblNoObjet.Text = "Aucun Objet trouvé !";
            // 
            // lblNoPkm
            // 
            this.lblNoPkm.AutoSize = true;
            this.lblNoPkm.Location = new System.Drawing.Point(126, 79);
            this.lblNoPkm.Name = "lblNoPkm";
            this.lblNoPkm.Size = new System.Drawing.Size(125, 13);
            this.lblNoPkm.TabIndex = 11;
            this.lblNoPkm.Text = "Aucun Pokémon trouvé !";
            // 
            // lblNoCapa
            // 
            this.lblNoCapa.AutoSize = true;
            this.lblNoCapa.Location = new System.Drawing.Point(478, 79);
            this.lblNoCapa.Name = "lblNoCapa";
            this.lblNoCapa.Size = new System.Drawing.Size(134, 13);
            this.lblNoCapa.TabIndex = 12;
            this.lblNoCapa.Text = "Aucune Capacité trouvée !";
            // 
            // lblNoTalent
            // 
            this.lblNoTalent.AutoSize = true;
            this.lblNoTalent.Location = new System.Drawing.Point(133, 273);
            this.lblNoTalent.Name = "lblNoTalent";
            this.lblNoTalent.Size = new System.Drawing.Size(110, 13);
            this.lblNoTalent.TabIndex = 13;
            this.lblNoTalent.Text = "Aucun Talent trouvé !";
            // 
            // frmRechercheSimple
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(740, 364);
            this.Controls.Add(this.lblNoTalent);
            this.Controls.Add(this.lblNoCapa);
            this.Controls.Add(this.lblNoPkm);
            this.Controls.Add(this.lblNoObjet);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.listeObj);
            this.Controls.Add(this.pnlMiniature);
            this.Controls.Add(this.listeCapa);
            this.Controls.Add(this.listeTalent);
            this.Controls.Add(this.listePkm);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmRechercheSimple";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Recherche avancée de Pokémon";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmRecherchePk_FormClosed);
            this.pnlMiniature.ResumeLayout(false);
            this.pnlMiniature.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imgMiniature)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Panel pnlMiniature;
        private System.Windows.Forms.Label lblMiniature1;
        private System.Windows.Forms.Label lblMiniature2;
        private System.Windows.Forms.PictureBox imgMiniature;
        private Composants.listePkmns listePkm;
        private Composants.listePkmns listeTalent;
        private Composants.listePkmns listeCapa;
        private Composants.listePkmns listeObj;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblNoObjet;
        private System.Windows.Forms.Label lblNoPkm;
        private System.Windows.Forms.Label lblNoCapa;
        private System.Windows.Forms.Label lblNoTalent;
    }
}