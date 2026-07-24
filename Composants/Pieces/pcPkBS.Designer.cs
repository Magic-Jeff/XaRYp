namespace Xaryp.Composants.Pieces
{
    partial class pcPkBS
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
            this.cmbBS = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbOperateur = new System.Windows.Forms.ComboBox();
            this.updBS = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.imgCoin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.updBS)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTrait1
            // 
            this.lblTrait1.BackColor = System.Drawing.Color.DarkViolet;
            this.lblTrait1.Location = new System.Drawing.Point(0, 0);
            this.lblTrait1.Name = "lblTrait1";
            this.lblTrait1.Size = new System.Drawing.Size(200, 2);
            this.lblTrait1.TabIndex = 0;
            // 
            // lblTrait2
            // 
            this.lblTrait2.BackColor = System.Drawing.Color.DarkViolet;
            this.lblTrait2.Location = new System.Drawing.Point(0, 148);
            this.lblTrait2.Name = "lblTrait2";
            this.lblTrait2.Size = new System.Drawing.Size(200, 2);
            this.lblTrait2.TabIndex = 1;
            // 
            // lblTrait3
            // 
            this.lblTrait3.BackColor = System.Drawing.Color.DarkViolet;
            this.lblTrait3.Location = new System.Drawing.Point(0, 0);
            this.lblTrait3.Name = "lblTrait3";
            this.lblTrait3.Size = new System.Drawing.Size(2, 150);
            this.lblTrait3.TabIndex = 2;
            // 
            // lblTrait4
            // 
            this.lblTrait4.BackColor = System.Drawing.Color.DarkViolet;
            this.lblTrait4.Location = new System.Drawing.Point(198, 0);
            this.lblTrait4.Name = "lblTrait4";
            this.lblTrait4.Size = new System.Drawing.Size(2, 150);
            this.lblTrait4.TabIndex = 3;
            // 
            // lblTrait6
            // 
            this.lblTrait6.BackColor = System.Drawing.Color.DarkViolet;
            this.lblTrait6.Location = new System.Drawing.Point(170, 30);
            this.lblTrait6.Name = "lblTrait6";
            this.lblTrait6.Size = new System.Drawing.Size(30, 2);
            this.lblTrait6.TabIndex = 4;
            // 
            // lblTrait5
            // 
            this.lblTrait5.BackColor = System.Drawing.Color.DarkViolet;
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
            this.label1.Size = new System.Drawing.Size(91, 13);
            this.label1.TabIndex = 6;
            this.label1.Text = "Dont la statistique";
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
            // cmbBS
            // 
            this.cmbBS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBS.FormattingEnabled = true;
            this.cmbBS.Location = new System.Drawing.Point(9, 42);
            this.cmbBS.Name = "cmbBS";
            this.cmbBS.Size = new System.Drawing.Size(183, 21);
            this.cmbBS.TabIndex = 10;
            this.cmbBS.SelectedIndexChanged += new System.EventHandler(this.cmbBS_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 77);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(21, 13);
            this.label2.TabIndex = 11;
            this.label2.Text = "est";
            // 
            // cmbOperateur
            // 
            this.cmbOperateur.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOperateur.FormattingEnabled = true;
            this.cmbOperateur.Items.AddRange(new object[] {
            "inférieure",
            "inférieure ou égale",
            "égale",
            "supérieure ou égale",
            "supérieure"});
            this.cmbOperateur.Location = new System.Drawing.Point(33, 74);
            this.cmbOperateur.Name = "cmbOperateur";
            this.cmbOperateur.Size = new System.Drawing.Size(160, 21);
            this.cmbOperateur.TabIndex = 12;
            this.cmbOperateur.SelectedIndexChanged += new System.EventHandler(this.cmbOperateur_SelectedIndexChanged);
            // 
            // updBS
            // 
            this.updBS.Location = new System.Drawing.Point(33, 107);
            this.updBS.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.updBS.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.updBS.Name = "updBS";
            this.updBS.Size = new System.Drawing.Size(64, 20);
            this.updBS.TabIndex = 13;
            this.updBS.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.updBS.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.updBS.ValueChanged += new System.EventHandler(this.updBS_ValueChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 109);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(13, 13);
            this.label3.TabIndex = 14;
            this.label3.Text = "à";
            // 
            // pcPkBS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.label3);
            this.Controls.Add(this.updBS);
            this.Controls.Add(this.cmbOperateur);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cmbBS);
            this.Controls.Add(this.imgCoin);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblTrait5);
            this.Controls.Add(this.lblTrait6);
            this.Controls.Add(this.lblTrait4);
            this.Controls.Add(this.lblTrait3);
            this.Controls.Add(this.lblTrait2);
            this.Controls.Add(this.lblTrait1);
            this.Name = "pcPkBS";
            this.Size = new System.Drawing.Size(200, 150);
            ((System.ComponentModel.ISupportInitialize)(this.imgCoin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.updBS)).EndInit();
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
        private System.Windows.Forms.ComboBox cmbBS;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbOperateur;
        private System.Windows.Forms.NumericUpDown updBS;
        private System.Windows.Forms.Label label3;
    }
}
