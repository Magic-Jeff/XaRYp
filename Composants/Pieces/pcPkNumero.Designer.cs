namespace Xaryp.Composants.Pieces
{
    partial class pcPkNumero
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
            this.cmbDex = new System.Windows.Forms.ComboBox();
            this.updNumero = new System.Windows.Forms.NumericUpDown();
            this.rdbNum = new System.Windows.Forms.RadioButton();
            this.rdbPresent = new System.Windows.Forms.RadioButton();
            ((System.ComponentModel.ISupportInitialize)(this.imgCoin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.updNumero)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTrait1
            // 
            this.lblTrait1.BackColor = System.Drawing.Color.DarkOrange;
            this.lblTrait1.Location = new System.Drawing.Point(0, 0);
            this.lblTrait1.Name = "lblTrait1";
            this.lblTrait1.Size = new System.Drawing.Size(200, 2);
            this.lblTrait1.TabIndex = 0;
            // 
            // lblTrait2
            // 
            this.lblTrait2.BackColor = System.Drawing.Color.DarkOrange;
            this.lblTrait2.Location = new System.Drawing.Point(0, 148);
            this.lblTrait2.Name = "lblTrait2";
            this.lblTrait2.Size = new System.Drawing.Size(200, 2);
            this.lblTrait2.TabIndex = 1;
            // 
            // lblTrait3
            // 
            this.lblTrait3.BackColor = System.Drawing.Color.DarkOrange;
            this.lblTrait3.Location = new System.Drawing.Point(0, 0);
            this.lblTrait3.Name = "lblTrait3";
            this.lblTrait3.Size = new System.Drawing.Size(2, 150);
            this.lblTrait3.TabIndex = 2;
            // 
            // lblTrait4
            // 
            this.lblTrait4.BackColor = System.Drawing.Color.DarkOrange;
            this.lblTrait4.Location = new System.Drawing.Point(198, 0);
            this.lblTrait4.Name = "lblTrait4";
            this.lblTrait4.Size = new System.Drawing.Size(2, 150);
            this.lblTrait4.TabIndex = 3;
            // 
            // lblTrait6
            // 
            this.lblTrait6.BackColor = System.Drawing.Color.DarkOrange;
            this.lblTrait6.Location = new System.Drawing.Point(170, 30);
            this.lblTrait6.Name = "lblTrait6";
            this.lblTrait6.Size = new System.Drawing.Size(30, 2);
            this.lblTrait6.TabIndex = 4;
            // 
            // lblTrait5
            // 
            this.lblTrait5.BackColor = System.Drawing.Color.DarkOrange;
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
            this.label1.Size = new System.Drawing.Size(106, 13);
            this.label1.TabIndex = 6;
            this.label1.Text = "Qui, pour le Pokédex";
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
            // cmbDex
            // 
            this.cmbDex.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDex.FormattingEnabled = true;
            this.cmbDex.Location = new System.Drawing.Point(8, 51);
            this.cmbDex.Name = "cmbDex";
            this.cmbDex.Size = new System.Drawing.Size(184, 21);
            this.cmbDex.TabIndex = 10;
            this.cmbDex.SelectedIndexChanged += new System.EventHandler(this.cmbDex_SelectedIndexChanged);
            // 
            // updNumero
            // 
            this.updNumero.Location = new System.Drawing.Point(95, 90);
            this.updNumero.Maximum = new decimal(new int[] {
            890,
            0,
            0,
            0});
            this.updNumero.Name = "updNumero";
            this.updNumero.Size = new System.Drawing.Size(97, 20);
            this.updNumero.TabIndex = 12;
            this.updNumero.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.updNumero.ValueChanged += new System.EventHandler(this.updNumero_ValueChanged);
            // 
            // rdbNum
            // 
            this.rdbNum.AutoSize = true;
            this.rdbNum.Location = new System.Drawing.Point(6, 90);
            this.rdbNum.Name = "rdbNum";
            this.rdbNum.Size = new System.Drawing.Size(88, 17);
            this.rdbNum.TabIndex = 13;
            this.rdbNum.Text = "est le numéro";
            this.rdbNum.UseVisualStyleBackColor = true;
            this.rdbNum.CheckedChanged += new System.EventHandler(this.rdbs_CheckedChanged);
            // 
            // rdbPresent
            // 
            this.rdbPresent.AutoSize = true;
            this.rdbPresent.Checked = true;
            this.rdbPresent.Location = new System.Drawing.Point(6, 114);
            this.rdbPresent.Name = "rdbPresent";
            this.rdbPresent.Size = new System.Drawing.Size(77, 17);
            this.rdbPresent.TabIndex = 14;
            this.rdbPresent.TabStop = true;
            this.rdbPresent.Text = "est présent";
            this.rdbPresent.UseVisualStyleBackColor = true;
            this.rdbPresent.CheckedChanged += new System.EventHandler(this.rdbs_CheckedChanged);
            // 
            // pcPkNumero
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.rdbPresent);
            this.Controls.Add(this.rdbNum);
            this.Controls.Add(this.updNumero);
            this.Controls.Add(this.cmbDex);
            this.Controls.Add(this.imgCoin);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblTrait5);
            this.Controls.Add(this.lblTrait6);
            this.Controls.Add(this.lblTrait4);
            this.Controls.Add(this.lblTrait3);
            this.Controls.Add(this.lblTrait2);
            this.Controls.Add(this.lblTrait1);
            this.Name = "pcPkNumero";
            this.Size = new System.Drawing.Size(200, 150);
            ((System.ComponentModel.ISupportInitialize)(this.imgCoin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.updNumero)).EndInit();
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
        private System.Windows.Forms.ComboBox cmbDex;
        private System.Windows.Forms.NumericUpDown updNumero;
        private System.Windows.Forms.RadioButton rdbNum;
        private System.Windows.Forms.RadioButton rdbPresent;
    }
}
