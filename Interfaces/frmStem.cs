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
    public partial class frmStem : Form, intFrmXaryp
    {
        public frmStem()
        {
            InitializeComponent();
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
            tmpLabel.Text = "Tiers";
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

        private void addLog(String log, ListBox laListBox)
        {
            laListBox.Items.Insert(0,log);
            Application.DoEvents();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //On va chercher les règles pour les afficher
            Dictionary<String, String> lesStems = Outils.LESSTEMS;

            foreach(String itKey in lesStems.Keys)
            {
                this.addLog(itKey + " > " + lesStems[itKey], this.lstRegles);
            }
            this.addLog("", this.lstRegles);
            this.addLog("Règles", this.lstRegles);

            //On va chercher tous les noms des formes
            IDbCommand tmpSQL = BDPkmn.OBTENIRINSTANCE().FastRequest("SELECT DISTINCT Nom FROM Forme");
            IDataReader reader = tmpSQL.ExecuteReader();
            List<String> listeDesNomsFormes = new List<String>();
            while (reader.Read())
            {
                listeDesNomsFormes.Add(reader.GetString(0));
            }
            reader.Close();
            BDPkmn.OBTENIRINSTANCE().closeFastRequest(tmpSQL);

            //Pour chaque nom, on renseigne la colonne Stem
            foreach(String itNom in listeDesNomsFormes)
            {
                String nomStem = Outils.stemString(itNom);
                tmpSQL = BDPkmn.OBTENIRINSTANCE().FastRequest("UPDATE Forme SET NomStem='" + nomStem + "' WHERE Nom='" + itNom.Replace("'","''") + "'");
                tmpSQL.ExecuteScalar();
                BDPkmn.OBTENIRINSTANCE().closeFastRequest(tmpSQL);
                this.addLog(itNom + " > " + nomStem,this.lstBDD);
            }

        }
    }
}