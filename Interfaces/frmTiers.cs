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
    public partial class frmTiers : Form, intFrmXaryp
    {
        public frmTiers()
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

        private void addLog(String log, TextBox laTexteBox)
        {
            laTexteBox.Text += "";
            Application.DoEvents();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            String changementsChangelog = "Changelog\r\n\r\n";
            String changementsBDD = "BDD\r\n\r\n";
            txtChangelog.Text = "";
            txtBDD.Text = "";

            //on va chercher la liste des NU
            this.addLog("Récupération du pokédex SD...", txtChangelog);
            String listeNU = Outils.obtenirDocUrl("http://play.pokemonshowdown.com/data/pokedex.js");
            this.addLog("Pokédex SD récupéré !", txtChangelog);

            //On découpe par species
            Dictionary<String, String> listSpeciesTiers = new Dictionary<string, string>();

            int posSpecies = listeNU.IndexOf("species:");

            while (posSpecies != -1)
            {
                int posNomSpecies = posSpecies + 9;
                String nom = listeNU.Substring(posNomSpecies, listeNU.IndexOf("\"", posNomSpecies) - posNomSpecies);
                int posTiers = listeNU.IndexOf("tier:", posNomSpecies);
                String tier = "NOTFOUND";
                if (posTiers < listeNU.IndexOf("species:", posSpecies + 1))
                {
                    int posNomTiers = posTiers + 6;
                    tier = listeNU.Substring(posNomTiers, listeNU.IndexOf("\"", posNomTiers) - posNomTiers);
                }
                listSpeciesTiers.Add(nom, tier);
                posSpecies = listeNU.IndexOf("species:", posSpecies + 1);
            }
            this.addLog("Pokédex SD traité !", txtChangelog);

            Dictionary<String, int> lignee1 = new Dictionary<string, int>();
            lignee1.Add("PU", 12);
            lignee1.Add("BL4", 11);
            lignee1.Add("NU", 10);
            lignee1.Add("BL3", 9);
            lignee1.Add("RU", 8);
            lignee1.Add("BL2", 7);
            lignee1.Add("UU", 6);
            lignee1.Add("BL", 5);
            lignee1.Add("OU", 4);
            lignee1.Add("Uber", 3);
            lignee1.Add("AG", 2);
            Dictionary<String, string> lignee1str = new Dictionary<string, string>();
            lignee1str.Add("PU", "Poorly Used");
            lignee1str.Add("BL4", "Border Line 4");
            lignee1str.Add("NU", "Never Used");
            lignee1str.Add("BL3", "Border Line 3");
            lignee1str.Add("RU", "Rarely Used");
            lignee1str.Add("BL2", "Border Line 2");
            lignee1str.Add("UU", "Under Used");
            lignee1str.Add("BL", "Border Line");
            lignee1str.Add("OU", "Over Used");
            lignee1str.Add("Uber", "Ubers");
            lignee1str.Add("AG", "Anything Goes");
            foreach (String itPk in listSpeciesTiers.Keys)
            {
                this.addLog("Pokémon en cours : " + itPk, txtChangelog);

                String tier = listSpeciesTiers[itPk];
                if (lignee1.ContainsKey(tier))
                {
                    List<Dictionary<String, String>> pkmResults = BDPkmn.OBTENIRINSTANCE().getPokemonsSearch2(18, " AND f.NomSD = '" + itPk.Replace("'", "''") + "'", "", "", new List<string>(), "", new Dictionary<int, string>(), "", "");
                    if (pkmResults.Count == 1)
                    {
                        int idForme = Int32.Parse(pkmResults[0]["idForme"]);
                        Dictionary<String, String> tierResults = BDTiers.OBTENIRINSTANCE().getTiersForFormeByLignee(idForme, 1);
                        String tierInBase = tierResults["sigle"];
                        if (!tierInBase.Equals(tier))
                        {
                            changementsChangelog += "<li><b>[</b><i>" + tier + "</i><b>]</b> " + pkmResults[0]["nomForme"] + " passe " + lignee1str[tier] + "</li>\r\n";
                            changementsBDD += "UPDATE Forme_Lignee SET ordre = " + lignee1[tier] + " WHERE idForme = " + idForme + " AND idLignee = 1;\r\n";
                        }
                    }
                }
            }

            txtChangelog.Text = changementsChangelog;
            txtBDD.Text = changementsBDD;
        }
    }
}