using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using System.IO;
using System.Diagnostics;
using System.Security.Permissions;
using System.Security;
using Xaryp.Classes;

namespace Xaryp.Interfaces
{
    public partial class frmSerebii : Form, intFrmXaryp
    {
        public frmSerebii()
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
            tmpLabel.Text = "Serebii";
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

        private Dictionary<String, int> _cacheCapa = new Dictionary<string, int>();
        private List<int> idCapas = new List<int>();

        private void btnGO_Click(object sender, EventArgs e)
        {
            //Aller chercher les idFormes
            int idSerie = 17;
            List<int> lesIds = BDPkmn.OBTENIRINSTANCE().getAllFormeIds(idSerie);
            this.idCapas = BDPkmn.OBTENIRINSTANCE().getAllCapaciteIds(idSerie);

            //Reinitialiser les capa LGPE
            IDbCommand request = BDPkmn.OBTENIRINSTANCE().FastRequest("DELETE FROM Forme_Attaque WHERE idSerie=" + idSerie + ";");
            request.ExecuteScalar();
            BDPkmn.OBTENIRINSTANCE().closeFastRequest(request);

            //Aller chercher toutes les capacités
            List<Capacite> lesCapa = BDPkmn.OBTENIRINSTANCE().getCapacitesInfos(BDPkmn.OBTENIRINSTANCE().getAllCapaciteIds(idSerie),idSerie);
            this._cacheCapa.Clear();
            foreach(Capacite itCapa in lesCapa)
            {
                this._cacheCapa.Add(itCapa.NomSD.ToLower().Replace(" ",""), itCapa.Id);
            }

            //Préparer la barre de progression
            int nbr = 0;
            this.prgAvancement.Maximum = lesIds.Count;
            this.lstRequetes.Items.Clear();
            this.txtNewId.Text = "";
            bool itsOK = false;

            foreach (int itId in lesIds)
            {
                this.prgAvancement.Value = ++nbr;
                if (itId > 1000) continue;
                this.lblPrc.Text = Outils.intToStr(itId, 3, "0");
                Pokemon lePk = BDPkmn.OBTENIRINSTANCE().getFormeInfos(itId, idSerie);
                this.lblComm.Text = lePk.IdNational.ToString() + " - " + lePk.NomForme;
                this.lstRequetes.Items.Insert(0, this.lblComm.Text);
                Application.DoEvents();

                //Aller chercher l'html de serebii
                String leDoc = Outils.obtenirDocUrl("http://www.serebii.net/pokedex-sm/" + Outils.intToStr(itId, 3, "0") + ".shtml");
                if (leDoc.IndexOf("Eevee!\"><a name=\"attacks\">") < 0) continue;
                leDoc = leDoc.Substring(leDoc.IndexOf("Eevee!\"><a name=\"attacks\">"));
                //leDoc = leDoc.Substring(0, leDoc.IndexOf("<td colspan=\"8\" class=\"fooevo\"><h2>Stats</h2></td></tr><tr>"));

                int secu = 0;
                while(leDoc.IndexOf("class=\"fooevo\"") > -1)
                {
                    //Découper le doc
                    leDoc = leDoc.Substring(leDoc.IndexOf("<table"));
                    String tmpDoc = leDoc.Substring(0, leDoc.IndexOf("</table>"));

                    //Obtenir l'intitulé de tableau
                    String categorie = this.decoupe(tmpDoc, "<tr >", "</tr>").Trim();
                    int numCategorie = 0;
                    if (categorie.Contains("Level Up")) numCategorie = 1;
                    if (categorie.Contains("HM Attacks")) numCategorie = 4;
                    if (categorie.Contains("Egg Moves"))
                    {
                        List<Evolution> tmpEvols = BDPkmn.OBTENIRINSTANCE().getEvolutions(itId, false, 1);
                        if (tmpEvols.Count == 0) numCategorie = 2;
                    }
                    Application.DoEvents();

                    if (numCategorie != 0)
                    {
                        while (tmpDoc.IndexOf("</th></tr>") > -1) tmpDoc = tmpDoc.Substring(tmpDoc.IndexOf("</th></tr>") + 10);

                        while (tmpDoc.IndexOf("<tr>") > -1)
                        {
                            secu++;

                            String nomCapa = "";
                            String infoPlus = "";
                            if (numCategorie == 4)
                            {
                                infoPlus = this.decoupe(tmpDoc, ".shtml\">", "<");
                                tmpDoc = tmpDoc.Substring(tmpDoc.IndexOf("</a></td>"));
                                nomCapa = this.decoupe(tmpDoc, ".shtml\">", "<");
                            }
                            else
                            {
                                nomCapa = this.decoupe(tmpDoc, ".shtml\">", "<");
                                infoPlus = this.decoupe(tmpDoc, "class=\"fooinfo\">", "<");
                            }

                            if (infoPlus.Equals("&#8212;")) infoPlus = "1";
                            infoPlus = infoPlus.Replace("TM", "CT ");
                            infoPlus = infoPlus.Replace("HM", "CS ");
                            infoPlus = infoPlus.Replace("TR", "CR ");
                            if (numCategorie == 1)
                            {
                                if (infoPlus.Equals("Evolve"))
                                {
                                    numCategorie = 10;
                                    infoPlus = "Evolution";
                                }
                                else
                                {
                                    infoPlus = "Nv" + Outils.intToStr(Int16.Parse(infoPlus), 3, " ");
                                }
                            }
                            if (numCategorie == 2) infoPlus = "EggMove";

                            bool take = true;

                            if (numCategorie == 2 && this.decoupe(tmpDoc, ".shtml", "</td>").Contains("</i>")) take = false;
                            if (take)
                            {
                                int idCapa = this.getIdForCapa(nomCapa);
                                String sql = "INSERT INTO Forme_Attaque VALUES (" + itId.ToString() + ",17," + idCapa.ToString() + "," + numCategorie.ToString() + ",\'" + infoPlus + "\');";
                                if (numCategorie == 10) numCategorie = 1;
                                request = BDPkmn.OBTENIRINSTANCE().FastRequest(sql);
                                request.ExecuteScalar();
                                BDPkmn.OBTENIRINSTANCE().closeFastRequest(request);
                                //this.lstRequetes.Items.Add(sql);
                                this.lstRequetes.Items.Insert(0,infoPlus + " - " + nomCapa + " (" + idCapa.ToString() + ")");
                                Application.DoEvents();
                            }

                            int indexFin = tmpDoc.IndexOf("</tr><tr>") + 5;
                            if (indexFin == 4) indexFin = tmpDoc.Length - 1;
                            tmpDoc = tmpDoc.Substring(indexFin);

                            if (secu > 150) break;
                        }
                    }
                    leDoc = leDoc.Substring(leDoc.IndexOf("</tr>"));

                    secu++;
                    if (secu > 100) break;
                }

                this.lblDemande.Text = "Pause syndicale"; Application.DoEvents();
                Thread.Sleep(3000);
                this.lblDemande.Text = "En cours"; Application.DoEvents();
                //if (itId == 6) break;
            }
            this.lblDemande.Text = "TERMINE !!";
        }

        private String decoupe(String leDoc, String avant, String apres)
        {
            String result = "";

            String tmpDoc = leDoc.Substring(leDoc.IndexOf(avant) + avant.Length);
            result = tmpDoc.Substring(0, tmpDoc.IndexOf(apres));

            return result;
        }

        private int getIdForCapa(String nomCapa)
        {
            String nomCapaPropre = nomCapa.ToLower().Replace(" ", "");
            int result = 0;
            if (this._cacheCapa.ContainsKey(nomCapaPropre)) result = this._cacheCapa[nomCapaPropre];

            if (result == 0)
            {
                //Demander l'id de la capa
                this.btnAdd.Visible = true;
                this.txtID.Visible = true;
                this.txtID.Text = "";
                this.lblDemande.Text = "ID de " + nomCapa + " ?";
                this._demandeOK = false;
                while (!this._demandeOK) Application.DoEvents();
                result = Int32.Parse(this.txtID.Text);
                this.btnAdd.Visible = false;
                this.txtID.Visible = false;
                this.lblDemande.Text = nomCapa + " = " + result.ToString();
                this._cacheCapa.Add(nomCapaPropre, result);
            }

            if (!this.idCapas.Contains(result)) this.txtNewId.Text = this.txtNewId.Text + result.ToString() + " ";

            return result;
        }

        private bool _demandeOK = false;
        private void btnAdd_Click(object sender, EventArgs e)
        {
            this._demandeOK = true;
        }
    }
}