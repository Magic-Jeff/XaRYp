using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Xaryp.Classes;
using Xaryp.Composants;
using Xaryp.Composants.Pieces;

namespace Xaryp.Interfaces
{
    public partial class frmModules : Form, intFrmXaryp
    {

        public frmModules()
        {
            InitializeComponent();

            #if DEBUG
            #endif

            lblMessage.Text = "";
            List<intModule> lesModules = XarypApp.getApp().getModules();

            int top = 200;
            int left = 10;
            foreach (intModule itModule in lesModules)
            {
                //Image
                PictureBox tmpPicture = new PictureBox();
                tmpPicture.Width = 64; tmpPicture.Height = 64;
                tmpPicture.SizeMode = PictureBoxSizeMode.StretchImage;
                tmpPicture.Left = left;
                tmpPicture.Top = top;
                if (itModule.getImage() != null)
                {
                    tmpPicture.Image = itModule.getImage();
                }
                else
                {
                    tmpPicture.Image = ImagesMeta.menu_module;
                }
                tmpPicture.Parent = this;
                //Nom
                Label tmpLabel = new Label();
                tmpLabel.AutoSize = true;
                tmpLabel.Text = itModule.getNom();
                tmpLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                tmpLabel.Left = left + 114;
                tmpLabel.Top = top;
                tmpLabel.Parent = this;
                //Version
                tmpLabel = new Label();
                tmpLabel.Text = "v" + Outils.intVersionToStr(itModule.getVersion());
                tmpLabel.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
                tmpLabel.Left = left + 68;
                tmpLabel.Top = top + 2;
                tmpLabel.Parent = this;
                //Copyright
                tmpLabel = new Label();
                tmpLabel.AutoSize = true;
                tmpLabel.Text = itModule.getCopyright();
                tmpLabel.Left = left + 68;
                tmpLabel.Top = top + 26;
                tmpLabel.Parent = this;
                //Description
                tmpLabel = new Label();
                tmpLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
                tmpLabel.Left = left;
                tmpLabel.Top = top + 65;
                tmpLabel.AutoSize = false;
                tmpLabel.Width = 259;
                tmpLabel.Height = 63;
                tmpLabel.Text = itModule.getDescription();
                tmpLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
                tmpLabel.Parent = this;
                //Site web
                if (!"".Equals(itModule.getUrl()))
                {
                    LinkLabel tmpLLabel = new LinkLabel();
                    tmpLLabel.Left = left + 68;
                    tmpLLabel.Top = top + 48;
                    tmpLLabel.Text = "Visiter le site web";
                    tmpLLabel.Tag = itModule.getUrl();
                    tmpLLabel.LinkClicked += new LinkLabelLinkClickedEventHandler(linkLabels_LinkClicked);
                    tmpLLabel.Parent = this;
                }
                //Bouton désinstaller
                Button tmpButton = new Button();
                tmpButton.Text = "Désinstaller";
                tmpButton.Left = left;
                tmpButton.Top = top + 128;
                tmpButton.Width = 259;
                tmpButton.Height = 20;
                tmpButton.Click += new EventHandler(btnDelModule_Click);
                tmpButton.Tag = itModule.getNom();
                tmpButton.Parent = this;

                //Iteration+;
                left += 266;
                if (left == 10 + 266 * 5)
                {
                    top += 158;
                    left = 10;
                }
            }
        }

        public void gameChanged()
        {
        }

        public Panel getMiniature()
        {
            this.pnlMiniature.Tag = this;
            return this.pnlMiniature;
        }

        public bool isUnique()
        {
            return true;
        }
        public override bool Equals(object obj)
        {
            if (obj.GetType().Equals(this.GetType())) return true;
            return base.Equals(obj);
        }

        public void optimalSize()
        {
            int optimalHeight = this.ParentForm.Height - 43;
            if (optimalHeight < 580) optimalHeight = 580;
            this.Height = optimalHeight;

            int optimalWidth = this.ParentForm.Width - 111;
            if (optimalWidth < 300) optimalWidth = 300;
            this.Width = optimalWidth;

            Application.DoEvents();
        }

        private void frmEquipe_FormClosed(object sender, FormClosedEventArgs e)
        {
            XarypApp.getApp().fenetre.retirerFenetre(this);
        }

        private void linkLabels_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            LinkLabel tmpll = sender as LinkLabel;
            String url = tmpll.Tag.ToString();
            Process.Start(url);
        }

        private void btnDelModule_Click(object sender, EventArgs e)
        {
            Button tmpBtn = sender as Button;
            String nomModule = tmpBtn.Tag.ToString();
            String pathDll = XarypApp.getApp().getPathModule(nomModule);
            if (File.Exists(pathDll))
            {
                //Creation d'un fichier témoin
                File.CreateText(pathDll + ".del");
            }
            lblMessage.Text = "Le module " + nomModule + " sera désinstallé au prochain démarrage de XaRYp";
        }

        private void btnAddModule_Click(object sender, EventArgs e)
        {
            //Modifier le fichier app.config si nécessaire
            String executablePath = Application.ExecutablePath.Replace('/', '\\');
            String basePath = executablePath.Substring(0, executablePath.LastIndexOf('\\')) + "\\";
            String exeConfig = basePath + "Xaryp.exe.config";
            if (File.Exists(exeConfig))
            {
                String textExeConfig = File.ReadAllText(exeConfig);
                if (!textExeConfig.Contains("<runtime>") && !textExeConfig.Contains("loadFromRemoteSources"))
                {
                    textExeConfig = textExeConfig.Replace("</configuration>", "<runtime><loadFromRemoteSources enabled = \"true\"/></runtime></configuration>");
                }
                File.WriteAllText(exeConfig, textExeConfig);
            }


            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            openFileDialog.Filter = "Module pour XaRYp|XaRYpModule*.dll";
            if (openFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                string fileName = openFileDialog.FileName;
                String fileOnly = fileName.Substring(fileName.LastIndexOf('\\') + 1);
                String destFile = basePath + fileOnly;
                if (File.Exists(destFile))
                {
                    lblMessage.Text = "Ce module est déjà installé !";
                }
                else
                {
                    File.Copy(fileName, destFile);
                    lblMessage.Text = "Le module " + fileOnly + " sera actif au prochain démarrage de XaRYp";
                }
            }
        }
    }
}
