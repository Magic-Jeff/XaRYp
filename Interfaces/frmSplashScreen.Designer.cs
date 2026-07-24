namespace Xaryp.Interfaces
{
    partial class frmSplashScreen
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSplashScreen));
            this.barAvancement = new System.Windows.Forms.ProgressBar();
            this.lblVersion = new System.Windows.Forms.Label();
            this.imgLogo = new System.Windows.Forms.PictureBox();
            this.imgIcone = new System.Windows.Forms.PictureBox();
            this.lstInfos = new System.Windows.Forms.ListBox();
            this.lblTrait1 = new System.Windows.Forms.Label();
            this.lblTrait2 = new System.Windows.Forms.Label();
            this.lblTrait3 = new System.Windows.Forms.Label();
            this.lblTrait4 = new System.Windows.Forms.Label();
            this.lblTrait5 = new System.Windows.Forms.Label();
            this.lblTrait6 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.imgLogo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.imgIcone)).BeginInit();
            this.SuspendLayout();
            // 
            // barAvancement
            // 
            this.barAvancement.Location = new System.Drawing.Point(12, 525);
            this.barAvancement.Name = "barAvancement";
            this.barAvancement.Size = new System.Drawing.Size(450, 23);
            this.barAvancement.TabIndex = 2;
            // 
            // lblVersion
            // 
            this.lblVersion.AutoSize = true;
            this.lblVersion.Location = new System.Drawing.Point(168, 147);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new System.Drawing.Size(41, 13);
            this.lblVersion.TabIndex = 3;
            this.lblVersion.Text = "version";
            // 
            // imgLogo
            // 
            this.imgLogo.Image = global::Xaryp.ImagesMeta.logo;
            this.imgLogo.Location = new System.Drawing.Point(168, 12);
            this.imgLogo.Name = "imgLogo";
            this.imgLogo.Size = new System.Drawing.Size(294, 132);
            this.imgLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.imgLogo.TabIndex = 1;
            this.imgLogo.TabStop = false;
            // 
            // imgIcone
            // 
            this.imgIcone.Image = global::Xaryp.ImagesMeta.icone;
            this.imgIcone.Location = new System.Drawing.Point(12, 12);
            this.imgIcone.Name = "imgIcone";
            this.imgIcone.Size = new System.Drawing.Size(150, 148);
            this.imgIcone.TabIndex = 0;
            this.imgIcone.TabStop = false;
            // 
            // lstInfos
            // 
            this.lstInfos.BackColor = System.Drawing.SystemColors.Control;
            this.lstInfos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstInfos.FormattingEnabled = true;
            this.lstInfos.Location = new System.Drawing.Point(12, 166);
            this.lstInfos.Name = "lstInfos";
            this.lstInfos.Size = new System.Drawing.Size(450, 351);
            this.lstInfos.TabIndex = 4;
            // 
            // lblTrait1
            // 
            this.lblTrait1.BackColor = System.Drawing.Color.DarkOrange;
            this.lblTrait1.Location = new System.Drawing.Point(0, 0);
            this.lblTrait1.Name = "lblTrait1";
            this.lblTrait1.Size = new System.Drawing.Size(474, 3);
            this.lblTrait1.TabIndex = 5;
            // 
            // lblTrait2
            // 
            this.lblTrait2.BackColor = System.Drawing.Color.DarkOrange;
            this.lblTrait2.Location = new System.Drawing.Point(0, 0);
            this.lblTrait2.Name = "lblTrait2";
            this.lblTrait2.Size = new System.Drawing.Size(3, 420);
            this.lblTrait2.TabIndex = 6;
            // 
            // lblTrait3
            // 
            this.lblTrait3.BackColor = System.Drawing.Color.DarkOrange;
            this.lblTrait3.Location = new System.Drawing.Point(471, 0);
            this.lblTrait3.Name = "lblTrait3";
            this.lblTrait3.Size = new System.Drawing.Size(3, 140);
            this.lblTrait3.TabIndex = 7;
            // 
            // lblTrait4
            // 
            this.lblTrait4.BackColor = System.Drawing.Color.ForestGreen;
            this.lblTrait4.Location = new System.Drawing.Point(0, 420);
            this.lblTrait4.Name = "lblTrait4";
            this.lblTrait4.Size = new System.Drawing.Size(3, 140);
            this.lblTrait4.TabIndex = 8;
            // 
            // lblTrait5
            // 
            this.lblTrait5.BackColor = System.Drawing.Color.ForestGreen;
            this.lblTrait5.Location = new System.Drawing.Point(471, 140);
            this.lblTrait5.Name = "lblTrait5";
            this.lblTrait5.Size = new System.Drawing.Size(3, 420);
            this.lblTrait5.TabIndex = 9;
            // 
            // lblTrait6
            // 
            this.lblTrait6.BackColor = System.Drawing.Color.ForestGreen;
            this.lblTrait6.Location = new System.Drawing.Point(0, 557);
            this.lblTrait6.Name = "lblTrait6";
            this.lblTrait6.Size = new System.Drawing.Size(474, 3);
            this.lblTrait6.TabIndex = 10;
            // 
            // frmSplashScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(474, 560);
            this.Controls.Add(this.lblTrait6);
            this.Controls.Add(this.lblTrait5);
            this.Controls.Add(this.lblTrait4);
            this.Controls.Add(this.lblTrait3);
            this.Controls.Add(this.lblTrait2);
            this.Controls.Add(this.lblTrait1);
            this.Controls.Add(this.lstInfos);
            this.Controls.Add(this.lblVersion);
            this.Controls.Add(this.barAvancement);
            this.Controls.Add(this.imgLogo);
            this.Controls.Add(this.imgIcone);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmSplashScreen";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Démarrage de XaRYp...";
            ((System.ComponentModel.ISupportInitialize)(this.imgLogo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.imgIcone)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox imgIcone;
        private System.Windows.Forms.PictureBox imgLogo;
        private System.Windows.Forms.ProgressBar barAvancement;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.ListBox lstInfos;
        private System.Windows.Forms.Label lblTrait1;
        private System.Windows.Forms.Label lblTrait2;
        private System.Windows.Forms.Label lblTrait3;
        private System.Windows.Forms.Label lblTrait4;
        private System.Windows.Forms.Label lblTrait5;
        private System.Windows.Forms.Label lblTrait6;
    }
}