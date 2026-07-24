namespace Xaryp.Composants.Pieces
{
    partial class pcPkTier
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
            this.lblTrait1 = new System.Windows.Forms.Label();
            this.lblTrait2 = new System.Windows.Forms.Label();
            this.lblTrait3 = new System.Windows.Forms.Label();
            this.lblTrait4 = new System.Windows.Forms.Label();
            this.lblTrait6 = new System.Windows.Forms.Label();
            this.lblTrait5 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.imgCoin = new System.Windows.Forms.PictureBox();
            this.cmbLignee = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbTiers = new System.Windows.Forms.ComboBox();
            this.chkInferieur = new System.Windows.Forms.CheckBox();
            this.chkSuperieur = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.imgCoin)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTrait1
            // 
            this.lblTrait1.BackColor = System.Drawing.Color.Orchid;
            this.lblTrait1.Location = new System.Drawing.Point(0, 0);
            this.lblTrait1.Name = "lblTrait1";
            this.lblTrait1.Size = new System.Drawing.Size(200, 2);
            this.lblTrait1.TabIndex = 0;
            // 
            // lblTrait2
            // 
            this.lblTrait2.BackColor = System.Drawing.Color.Orchid;
            this.lblTrait2.Location = new System.Drawing.Point(0, 148);
            this.lblTrait2.Name = "lblTrait2";
            this.lblTrait2.Size = new System.Drawing.Size(200, 2);
            this.lblTrait2.TabIndex = 1;
            // 
            // lblTrait3
            // 
            this.lblTrait3.BackColor = System.Drawing.Color.Orchid;
            this.lblTrait3.Location = new System.Drawing.Point(0, 0);
            this.lblTrait3.Name = "lblTrait3";
            this.lblTrait3.Size = new System.Drawing.Size(2, 150);
            this.lblTrait3.TabIndex = 2;
            // 
            // lblTrait4
            // 
            this.lblTrait4.BackColor = System.Drawing.Color.Orchid;
            this.lblTrait4.Location = new System.Drawing.Point(198, 0);
            this.lblTrait4.Name = "lblTrait4";
            this.lblTrait4.Size = new System.Drawing.Size(2, 150);
            this.lblTrait4.TabIndex = 3;
            // 
            // lblTrait6
            // 
            this.lblTrait6.BackColor = System.Drawing.Color.Orchid;
            this.lblTrait6.Location = new System.Drawing.Point(170, 30);
            this.lblTrait6.Name = "lblTrait6";
            this.lblTrait6.Size = new System.Drawing.Size(30, 2);
            this.lblTrait6.TabIndex = 4;
            // 
            // lblTrait5
            // 
            this.lblTrait5.BackColor = System.Drawing.Color.Orchid;
            this.lblTrait5.Location = new System.Drawing.Point(170, 0);
            this.lblTrait5.Name = "lblTrait5";
            this.lblTrait5.Size = new System.Drawing.Size(2, 30);
            this.lblTrait5.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(99, 13);
            this.label1.TabIndex = 6;
            this.label1.Text = "Qui, pour le format :";
            // 
            // imgCoin
            // 
            this.imgCoin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.imgCoin.Image = global::Xaryp.ImagesMeta.piece_suppr;
            this.imgCoin.Location = new System.Drawing.Point(172, 2);
            this.imgCoin.Name = "imgCoin";
            this.imgCoin.Size = new System.Drawing.Size(26, 28);
            this.imgCoin.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.imgCoin.TabIndex = 9;
            this.imgCoin.TabStop = false;
            this.imgCoin.Click += new System.EventHandler(this.imgCoin_Click);
            this.imgCoin.MouseDown += new System.Windows.Forms.MouseEventHandler(this.imgCoin_MouseDown);
            // 
            // cmbLignee
            // 
            this.cmbLignee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLignee.FormattingEnabled = true;
            this.cmbLignee.Location = new System.Drawing.Point(9, 35);
            this.cmbLignee.Name = "cmbLignee";
            this.cmbLignee.Size = new System.Drawing.Size(183, 21);
            this.cmbLignee.TabIndex = 10;
            this.cmbLignee.SelectedIndexChanged += new System.EventHandler(this.cmbLignee_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 62);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(64, 13);
            this.label2.TabIndex = 11;
            this.label2.Text = "est du tiers :";
            // 
            // cmbTiers
            // 
            this.cmbTiers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTiers.FormattingEnabled = true;
            this.cmbTiers.Location = new System.Drawing.Point(9, 82);
            this.cmbTiers.Name = "cmbTiers";
            this.cmbTiers.Size = new System.Drawing.Size(183, 21);
            this.cmbTiers.TabIndex = 12;
            this.cmbTiers.SelectedIndexChanged += new System.EventHandler(this.cmbTiers_SelectedIndexChanged);
            // 
            // chkInferieur
            // 
            this.chkInferieur.AutoSize = true;
            this.chkInferieur.Location = new System.Drawing.Point(9, 108);
            this.chkInferieur.Name = "chkInferieur";
            this.chkInferieur.Size = new System.Drawing.Size(118, 17);
            this.chkInferieur.TabIndex = 13;
            this.chkInferieur.Text = "ou d\'un tier inférieur";
            this.chkInferieur.UseVisualStyleBackColor = true;
            this.chkInferieur.CheckedChanged += new System.EventHandler(this.chkInferieur_CheckedChanged);
            // 
            // chkSuperieur
            // 
            this.chkSuperieur.AutoSize = true;
            this.chkSuperieur.Location = new System.Drawing.Point(9, 127);
            this.chkSuperieur.Name = "chkSuperieur";
            this.chkSuperieur.Size = new System.Drawing.Size(124, 17);
            this.chkSuperieur.TabIndex = 14;
            this.chkSuperieur.Text = "ou d\'un tier supérieur";
            this.chkSuperieur.UseVisualStyleBackColor = true;
            this.chkSuperieur.CheckedChanged += new System.EventHandler(this.chkInferieur_CheckedChanged);
            // 
            // pcPkTier
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.chkSuperieur);
            this.Controls.Add(this.chkInferieur);
            this.Controls.Add(this.cmbTiers);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cmbLignee);
            this.Controls.Add(this.imgCoin);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblTrait5);
            this.Controls.Add(this.lblTrait6);
            this.Controls.Add(this.lblTrait4);
            this.Controls.Add(this.lblTrait3);
            this.Controls.Add(this.lblTrait2);
            this.Controls.Add(this.lblTrait1);
            this.Name = "pcPkTier";
            this.Size = new System.Drawing.Size(200, 150);
            ((System.ComponentModel.ISupportInitialize)(this.imgCoin)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTrait1;
        private System.Windows.Forms.Label lblTrait2;
        private System.Windows.Forms.Label lblTrait3;
        private System.Windows.Forms.Label lblTrait4;
        private System.Windows.Forms.Label lblTrait6;
        private System.Windows.Forms.Label lblTrait5;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox imgCoin;
        private System.Windows.Forms.ComboBox cmbLignee;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbTiers;
        private System.Windows.Forms.CheckBox chkInferieur;
        private System.Windows.Forms.CheckBox chkSuperieur;
    }
}
