using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics;
using System.Security.Permissions;
using System.Security;
using Xaryp.Classes;

namespace Xaryp.Interfaces
{
    public partial class frmSQL : Form, intFrmXaryp
    {
        private String _pathFile;

        public frmSQL(String fileName)
        {
            InitializeComponent();

            this._pathFile = fileName;
            this.lblFichier.Text = "Fichier à traiter : " + this._pathFile;
        }

        public void gameChanged()
        {
            
        }

        public void optimalSize()
        {
            
        }

        public Panel getMiniature()
        {
            Panel result = new Panel();

            Label tmpLabel = new Label();
            tmpLabel.Top = 7;
            tmpLabel.Left = 2;
            tmpLabel.Text = "Lire SQL";
            tmpLabel.ForeColor = Color.Brown;
            tmpLabel.Parent = result;

            result.Tag = this;
            return result;
        }

        public bool isUnique()
        {
            return true;
        }

        private void frmAbout_FormClosed(object sender, FormClosedEventArgs e)
        {
            XarypApp.getApp().fenetre.retirerFenetre(this);
        }

        public override bool Equals(object obj)
        {
            if (obj.GetType().Equals(this.GetType())) return true;
            return base.Equals(obj);
        }

        private void LireFichierSql()
        {
            string[] lines = System.IO.File.ReadAllLines(this._pathFile);
            int max = lines.Length;
            this.prgAvancement.Maximum = max;
            int nbr = 0;
            this.prgAvancement.Value = 0;
            string comm = "Lecture du fichier";
            foreach (String line in lines)
            {
                if (!line.StartsWith("//"))
                {
                    this.lstRequetes.Items.Insert(0, line);
                    IDbCommand tmpSQL = BDPkmn.OBTENIRINSTANCE().FastRequest(line);
                    tmpSQL.ExecuteScalar();
                    BDPkmn.OBTENIRINSTANCE().closeFastRequest(tmpSQL);
                }
                else
                {
                    comm = line;
                }
                nbr++;
                this.lblPrc.Text = nbr.ToString() + " / " + max.ToString();
                this.lblComm.Text = comm.Replace("//", "");
                this.prgAvancement.Value = nbr;
                Application.DoEvents();
            }

            this.lblComm.Text = "Fichier lu";
        }

        private void timLaunch_Tick(object sender, EventArgs e)
        {
            this.timLaunch.Enabled = false;
            this.LireFichierSql();
        }
    }
}