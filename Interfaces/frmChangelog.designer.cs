namespace Xaryp.Interfaces
{
    partial class frmChangelog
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmChangelog));
            this.lblInfo = new System.Windows.Forms.Label();
            this.webChangelog = new System.Windows.Forms.WebBrowser();
            this.SuspendLayout();
            // 
            // lblInfo
            // 
            this.lblInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInfo.Location = new System.Drawing.Point(0, 0);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(1349, 23);
            this.lblInfo.TabIndex = 0;
            this.lblInfo.Text = "label1";
            this.lblInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblInfo.Visible = false;
            // 
            // webChangelog
            // 
            this.webChangelog.AllowNavigation = false;
            this.webChangelog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.webChangelog.IsWebBrowserContextMenuEnabled = false;
            this.webChangelog.Location = new System.Drawing.Point(0, 23);
            this.webChangelog.MinimumSize = new System.Drawing.Size(20, 20);
            this.webChangelog.Name = "webChangelog";
            this.webChangelog.ScriptErrorsSuppressed = true;
            this.webChangelog.Size = new System.Drawing.Size(1349, 688);
            this.webChangelog.TabIndex = 8;
            this.webChangelog.WebBrowserShortcutsEnabled = false;
            // 
            // frmChangelog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1349, 711);
            this.Controls.Add(this.webChangelog);
            this.Controls.Add(this.lblInfo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmChangelog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Nouvelle mise à jour de XaRYp";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmChangelog_FormClosed);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.WebBrowser webChangelog;


    }
}