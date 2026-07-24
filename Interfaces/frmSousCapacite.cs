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
    public partial class frmSousCapacite : Form, intFrmXaryp
    {

        #region Implémentation intFrmXaryp

        public frmSousCapacite()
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
            tmpLabel.Text = "SSCapa";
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

        #endregion

        #region Par Sous-évolution

        private void button1_Click(object sender, EventArgs e)
        {
            //Aller chercher les séries
            List<Jeu> lesJeux = BDPkmn.OBTENIRINSTANCE().getJeux();
            Dictionary<int, String> lesSeries = new Dictionary<int, string>();
            foreach (Jeu itJeu in lesJeux)
            {
                int itIdSerie = itJeu.idSerie;
                if (!lesSeries.ContainsKey(itIdSerie))
                {
                    String nomSerie = BDPkmn.OBTENIRINSTANCE().getSerieJeu(itIdSerie).Nom;
                    lesSeries.Add(itIdSerie, nomSerie);
                }
            }

            //Pour chaque série...
            int it = 0;
            progressBar1.Maximum = lesSeries.Count;
            foreach (int itSerie in lesSeries.Keys)
            {
                //Afficher la série en cours
                this.label1.Text = lesSeries[itSerie];
                it++;
                progressBar1.Value = it;
                Application.DoEvents();

                //Initialiser les tours
                int nbTours = 0;
                this.supprimerAttaquesParSousEvolution(itSerie);

                //Renseigner les attaques par sous évolution
                int retour = -1;
                while (retour != 0)
                {
                    retour = this.renseignerLesAttaquesParSousEvolution(itSerie);
                    nbTours++;
                    this.label2.Text = "Tour n°" + nbTours.ToString() + " fini";
                    Application.DoEvents();
                }

            }
        }

        private int renseignerLesAttaquesParSousEvolution(int idSerie)
        {
            int result = 0;

            //Aller chercher tous les idForme
            IDbCommand tmpSQL = BDPkmn.OBTENIRINSTANCE().FastRequest("SELECT id FROM Forme WHERE idSerie <= " + idSerie.ToString());
            IDataReader reader = tmpSQL.ExecuteReader();
            List<int> listeDesIdForme = new List<int>();
            while (reader.Read())
            {
                listeDesIdForme.Add(reader.GetInt16(0));
            }
            reader.Close();
            BDPkmn.OBTENIRINSTANCE().closeFastRequest(tmpSQL);

            //Pour chaque Id
            int nb = 0;
            int nbAttaques = 0;
            int it = 0;
            progressBar2.Maximum = listeDesIdForme.Count;
            foreach (int itIdForme in listeDesIdForme)
            {
                nb++;
                this.label3.Text = nb.ToString() + " / " + listeDesIdForme.Count.ToString() + " : " + nbAttaques.ToString() + " attaques ajoutées";
                it++;
                progressBar2.Value = it;
                Application.DoEvents();

                //Aller chercher ses attaques
                tmpSQL = BDPkmn.OBTENIRINSTANCE().FastRequest("SELECT fa.idAttaque, fa.data FROM Forme_Attaque fa WHERE fa.idForme = " + itIdForme.ToString() + " AND fa.idSerie = " + idSerie.ToString());
                reader = tmpSQL.ExecuteReader();
                Dictionary<int, String> listeDesAttaques = new Dictionary<int, String>();
                while (reader.Read())
                {
                    if (!listeDesAttaques.ContainsKey(reader.GetInt16(0)))
                    {
                        listeDesAttaques.Add(reader.GetInt16(0), reader.GetString(1));
                    }
                }
                reader.Close();
                BDPkmn.OBTENIRINSTANCE().closeFastRequest(tmpSQL);

                //Aller chercher la sous évolution
                List<Evolution> lesSSEvolutions = BDPkmn.OBTENIRINSTANCE().getEvolutions(itIdForme, false, 1, idSerie);
                if (lesSSEvolutions.Count > 0)
                {
                    int idSSEvo = lesSSEvolutions[0].IdBase;

                    //Aller chercher les attaques de la sous évo
                    tmpSQL = BDPkmn.OBTENIRINSTANCE().FastRequest("SELECT fa.idAttaque, fa.data FROM Forme_Attaque fa WHERE fa.idForme = " + idSSEvo.ToString() + " AND fa.idSerie = " + idSerie.ToString());
                    reader = tmpSQL.ExecuteReader();
                    Dictionary<int, String> listeDesAttaquesSE = new Dictionary<int, String>();
                    while (reader.Read())
                    {
                        if (!listeDesAttaquesSE.ContainsKey(reader.GetInt16(0)))
                        {
                            listeDesAttaquesSE.Add(reader.GetInt16(0), reader.GetString(1));
                        }
                    }
                    reader.Close();
                    BDPkmn.OBTENIRINSTANCE().closeFastRequest(tmpSQL);

                    //Parcourir chaque attaque de la sous évo
                    foreach (int idAttaque in listeDesAttaquesSE.Keys)
                    {
                        //Si la forme de base l'a pas, l'ajouter en apprentissage 5
                        if (!listeDesAttaques.ContainsKey(idAttaque))
                        {
                            String texteCapa = listeDesAttaquesSE[idAttaque];
                            if (texteCapa.Contains("|")) texteCapa = texteCapa.Substring(texteCapa.IndexOf('|') + 1);
                            if (!texteCapa.Contains(";")) texteCapa = idSSEvo.ToString() + ";" + texteCapa;
                            tmpSQL = BDPkmn.OBTENIRINSTANCE().FastRequest("INSERT INTO Forme_Attaque VALUES (" + itIdForme.ToString() + "," + idSerie.ToString() + "," + idAttaque.ToString() + ",5,'" + texteCapa + "')");
                            tmpSQL.ExecuteScalar();
                            BDPkmn.OBTENIRINSTANCE().closeFastRequest(tmpSQL);
                            nbAttaques++;
                        }
                    }
                }
            }
            result = nbAttaques;
            return result;
        }

        #endregion

        #region Par Méga-évolution

        private void button2_Click(object sender, EventArgs e)
        {
            //Aller chercher les séries
            List<Jeu> lesJeux = BDPkmn.OBTENIRINSTANCE().getJeux();
            Dictionary<int, String> lesSeries = new Dictionary<int, string>();
            foreach (Jeu itJeu in lesJeux)
            {
                int itIdSerie = itJeu.idSerie;
                int idGeneration = itJeu.idGeneration;
                if (!lesSeries.ContainsKey(itIdSerie) && idGeneration > 5)
                {
                    String nomSerie = BDPkmn.OBTENIRINSTANCE().getSerieJeu(itIdSerie).Nom;
                    lesSeries.Add(itIdSerie, nomSerie);
                }
            }

            //Pour chaque série...
            int it = 0;
            progressBar4.Maximum = lesSeries.Count;
            foreach (int itSerie in lesSeries.Keys)
            {
                //Afficher la série en cours
                this.label6.Text = lesSeries[itSerie];
                it++;
                progressBar4.Value = it;
                Application.DoEvents();

                //Renseigner les attaques par sous évolution pour les mégas
                this.label4.Text = "Tour des méga-évolutions";
                this.renseignerLesAttaquesDesMegas(itSerie);
                Application.DoEvents();

            }
        }

        private int renseignerLesAttaquesDesMegas(int idSerie)
        {
            int retour = 0;

            //Aller chercher tous les idForme
            IDbCommand tmpSQL = BDPkmn.OBTENIRINSTANCE().FastRequest("SELECT id FROM Forme WHERE id>2000 AND idSerie <= " + idSerie.ToString());
            IDataReader reader = tmpSQL.ExecuteReader();
            List<int> listeDesIdForme = new List<int>();
            while (reader.Read())
            {
                listeDesIdForme.Add(reader.GetInt16(0));
            }
            reader.Close();
            BDPkmn.OBTENIRINSTANCE().closeFastRequest(tmpSQL);

            //Pour chaque Id
            Dictionary<int, int> listIdFormeIdPrecedent = new Dictionary<int, int>();
            foreach (int itIdForme in listeDesIdForme)
            {
                List<Evolution> bdResult = BDPkmn.OBTENIRINSTANCE().getEvolutions(itIdForme, false, 2, idSerie);
                foreach (Evolution itEvo in bdResult)
                {
                    if (itEvo.getConditions()[0].Key == 2 || itEvo.getConditions()[0].Key == 15)
                    {
                        if (!listIdFormeIdPrecedent.ContainsKey(itIdForme)) listIdFormeIdPrecedent.Add(itIdForme, itEvo.IdBase);
                    }
                }
            }

            //Pour chaque association
            int it = 0;
            progressBar3.Maximum = listIdFormeIdPrecedent.Count;
            foreach (int itIdForme in listIdFormeIdPrecedent.Keys)
            {
                Pokemon pkBase = BDPkmn.OBTENIRINSTANCE().getFormeInfos(itIdForme,idSerie);
                it++;
                progressBar3.Value = it;
                Application.DoEvents();
                if (pkBase == null) continue;
                this.label5.Text = it.ToString() + " / " + listIdFormeIdPrecedent.Count.ToString() + " (" + pkBase.NomForme + ")";
                Application.DoEvents();

                int idPrecedent = listIdFormeIdPrecedent[itIdForme];
                String query = "DELETE FROM Forme_Attaque WHERE idForme=" + itIdForme.ToString() + " AND idSerie=" + idSerie.ToString();
                tmpSQL = BDPkmn.OBTENIRINSTANCE().FastRequest(query);
                tmpSQL.ExecuteScalar();
                BDPkmn.OBTENIRINSTANCE().closeFastRequest(tmpSQL);
                query = "INSERT INTO Forme_Attaque SELECT " + itIdForme.ToString() + ", " + idSerie.ToString() + ", idAttaque, apprentissage,data FROM Forme_Attaque WHERE idSerie=" + idSerie.ToString() + " AND idForme=" + idPrecedent.ToString() + ";";
                tmpSQL = BDPkmn.OBTENIRINSTANCE().FastRequest(query);
                tmpSQL.ExecuteScalar();
                BDPkmn.OBTENIRINSTANCE().closeFastRequest(tmpSQL);
            }

            return retour;
        }

        #endregion

        private void button3_Click(object sender, EventArgs e)
        {
            this.supprimerAttaquesParUnJeuPlusAncien();
            this.supprimerAttaquesParAutreForme();
            button1_Click(sender, e);
            button4_Click(sender, e);
            button5_Click(sender, e);
            button1_Click(sender, e);
            button2_Click(sender, e);
            String query = "UPDATE Forme_Attaque SET apprentissage=9 WHERE data LIKE '%|%'";
            IDbCommand tmpSQL = BDPkmn.OBTENIRINSTANCE().FastRequest(query);
            tmpSQL.ExecuteScalar();
            BDPkmn.OBTENIRINSTANCE().closeFastRequest(tmpSQL);
            MessageBox.Show("Traitement terminé !");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            //Aller chercher les séries
            List<Jeu> lesJeux = BDPkmn.OBTENIRINSTANCE().getJeux();
            Dictionary<int, String> lesSeries = new Dictionary<int, string>();
            foreach (Jeu itJeu in lesJeux)
            {
                int itIdSerie = itJeu.idSerie;
                int idGeneration = itJeu.idGeneration;
                if (!lesSeries.ContainsKey(itIdSerie))
                {
                    String nomSerie = BDPkmn.OBTENIRINSTANCE().getSerieJeu(itIdSerie).Nom;
                    lesSeries.Add(itIdSerie, nomSerie);
                }
            }

            //Pour chaque série...
            int it = 0;
            progressBar6.Maximum = lesSeries.Count;
            this.supprimerAttaquesParAutreForme();
            foreach (int itSerie in lesSeries.Keys)
            {

                //Afficher la série en cours
                this.label9.Text = lesSeries[itSerie];
                it++;
                progressBar6.Value = it;
                Application.DoEvents();

                //Renseigner les attaques par une autre forme
                int nbAjoutes = 1;
                int nbTour = 1;
                while (nbAjoutes != 0)
                {
                    nbAjoutes = this.renseignerLesAttaquesParAutreForme(itSerie);
                    this.label7.Text = "Tour n°" + nbTour + " terminé";
                    nbTour++;
                    Application.DoEvents();
                }
            }
        }

        private int renseignerLesAttaquesParAutreForme(int idSerie)
        {
            int retour = 0;

            //Aller chercher tous les idForme
            List<int> listeDesIdForme = BDPkmn.OBTENIRINSTANCE().getAllFormeIds(idSerie);

            //Pour chaque Id
            List<KeyValuePair<int, int>> listIdFormeIdPrecedent = new List<KeyValuePair<int, int>>();
            foreach (int itIdForme in listeDesIdForme)
            {
                List<Evolution> bdResult = BDPkmn.OBTENIRINSTANCE().getEvolutions(itIdForme, false, 2, idSerie);
                foreach (Evolution itEvo in bdResult)
                {
                    if (itEvo.getConditions()[0].Key != 2 && itEvo.getConditions()[0].Key != 15) listIdFormeIdPrecedent.Add(new KeyValuePair<int, int>(itIdForme, itEvo.IdBase));
                }
            }

            //Pour chaque association
            int it = 0;
            progressBar5.Maximum = listIdFormeIdPrecedent.Count;
            foreach (KeyValuePair<int,int> itPair in listIdFormeIdPrecedent)
            {
                int idForme = itPair.Key;
                int idPrecedent = itPair.Value;
                Pokemon pkBase = BDPkmn.OBTENIRINSTANCE().getFormeInfos(idPrecedent,idSerie);
                Pokemon pkEvol = BDPkmn.OBTENIRINSTANCE().getFormeInfos(idForme,idSerie);

                this.label8.Text = it.ToString() + " / " + listIdFormeIdPrecedent.Count.ToString() + " (" + pkBase.NomForme + " > " + pkEvol.NomForme + ")" + " Attaques ajoutées : " + retour;
                it++;
                progressBar5.Value = it;
                Application.DoEvents();

                //On prend les capacités de la forme évoluée
                List<Capacite> capaEvol = BDPkmn.OBTENIRINSTANCE().getCapacitesForForme(idSerie,pkEvol);

                //On prend les capacités de la forme de base
                List<Capacite> capaBase = BDPkmn.OBTENIRINSTANCE().getCapacitesForForme(idSerie,pkBase);
                List<int> idsCapaBase = new List<int>();
                foreach(Capacite itCapa in capaBase)
                {
                    if (!idsCapaBase.Contains(itCapa.Id)) idsCapaBase.Add(itCapa.Id); 
                }

                foreach(Capacite itCapa in capaEvol)
                {
                    Application.DoEvents();
                    if (!idsCapaBase.Contains(itCapa.Id))
                    {
                        //On ajoute la capacité à la base
                        idsCapaBase.Add(itCapa.Id);

                        String data = itCapa.DataApprentissage;
                        if (itCapa.DataApprentissageSSerie > 0) data = itCapa.DataApprentissageSSerie + "|" + data;
                        if (itCapa.DataApprentissageSSEvo > 0)
                        {
                            data = itCapa.DataApprentissageSSEvo + ";" + data;
                        }
                        else
                        {
                            data = pkEvol.IdForme + ";" + data;
                        }
                        String query = "INSERT INTO Forme_Attaque VALUES (" + pkBase.IdForme + "," + idSerie + "," + itCapa.Id + ",8,'" + data + "');";
                        IDbCommand tmpSQL = BDPkmn.OBTENIRINSTANCE().FastRequest(query);
                        tmpSQL.ExecuteScalar();
                        BDPkmn.OBTENIRINSTANCE().closeFastRequest(tmpSQL);
                        retour++;
                    }
                }
            }

            return retour;
        }


        #region Par un jeu plus ancien

        private void button5_Click(object sender, EventArgs e)
        {
            //Lister les séries
            List<String> lesDoublesSeries = new List<string>();
            lesDoublesSeries.Add("1>2");
            lesDoublesSeries.Add("2>3");
            lesDoublesSeries.Add("11>12");
            lesDoublesSeries.Add("12>13");
            lesDoublesSeries.Add("13>14");
            lesDoublesSeries.Add("14>15");
            lesDoublesSeries.Add("3>15");
            //lesDoublesSeries.Add("15>16");
            lesDoublesSeries.Add("15>18");
            lesDoublesSeries.Add("17>18");

            //Initialiser les tours
            this.supprimerAttaquesParUnJeuPlusAncien();

            //Pour chaque série...
            int it = 0;
            progressBar8.Maximum = lesDoublesSeries.Count;


            foreach (String doubleSerie in lesDoublesSeries)
            {
                //Traitement de la double série
                String[] doubleSerieSplit = doubleSerie.Split('>');
                SerieJeu serieCible = BDPkmn.OBTENIRINSTANCE().getSerieJeu(Int16.Parse(doubleSerieSplit[1]));
                SerieJeu serieDepuis = BDPkmn.OBTENIRINSTANCE().getSerieJeu(Int16.Parse(doubleSerieSplit[0]));

                //Afficher la série en cours
                this.label12.Text = serieCible.Nom;
                it++;
                progressBar8.Value = it;
                this.label10.Text = "Depuis " + serieDepuis.Nom;
                Application.DoEvents();

                //Traitement unique
                this.renseignerLesAttaquesParUnJeuPlusAncien(serieCible.Id, serieDepuis.Id);
            }
        }

        private int renseignerLesAttaquesParUnJeuPlusAncien(int idSerie, int idSeriePrecedente)
        { 
            int result = 0;

            //Aller chercher tous les idForme
            List<int> listeDesIdForme = BDPkmn.OBTENIRINSTANCE().getAllFormeIds(idSerie);


            int nb = 0;
            int nbAttaques = 0;
            int it = 0;
            progressBar7.Maximum = listeDesIdForme.Count;
            //Pour chaque forme
            foreach (int itIdForme in listeDesIdForme)
            {
                nb++;
                this.label11.Text = nb.ToString() + " / " + listeDesIdForme.Count.ToString() + " : " + nbAttaques.ToString() + " attaques ajoutées";
                it++;
                progressBar7.Value = it;
                Application.DoEvents();

                //On va chercher les attaques pour le pokémon pour la série en cours
                IDbCommand tmpSQL = BDPkmn.OBTENIRINSTANCE().FastRequest("SELECT fa.idAttaque, fa.data FROM Forme_Attaque fa WHERE fa.idForme = " + itIdForme.ToString() + " AND fa.idSerie = " + idSerie.ToString());
                IDataReader reader = tmpSQL.ExecuteReader();
                List<int> listeDesAttaques = new List<int>();
                while (reader.Read())
                {
                    if (!listeDesAttaques.Contains(reader.GetInt16(0)))
                    {
                        listeDesAttaques.Add(reader.GetInt16(0));
                    }
                }
                reader.Close();
                BDPkmn.OBTENIRINSTANCE().closeFastRequest(tmpSQL);

                //On parcoure les attaques de la série précédente
                tmpSQL = BDPkmn.OBTENIRINSTANCE().FastRequest("SELECT fa.idAttaque, fa.data FROM Forme_Attaque fa WHERE fa.idForme = " + itIdForme.ToString() + " AND fa.idSerie = " + idSeriePrecedente.ToString());
                reader = tmpSQL.ExecuteReader();
                Dictionary<int, String> listeDesAttaquesToAdd = new Dictionary<int, string>();
                while (reader.Read())
                {
                    if (!listeDesAttaques.Contains(reader.GetInt16(0)) && !listeDesAttaquesToAdd.ContainsKey(reader.GetInt16(0)))
                    {
                        listeDesAttaquesToAdd.Add(reader.GetInt16(0), reader.GetString(1));
                    }
                }
                reader.Close();
                BDPkmn.OBTENIRINSTANCE().closeFastRequest(tmpSQL);

                //Ajouter chaque attaque à la série en cours
                foreach (int idAttaque in listeDesAttaquesToAdd.Keys)
                {
                    String texteCapa = listeDesAttaquesToAdd[idAttaque];
                    if (!texteCapa.Contains("|")) texteCapa = idSeriePrecedente.ToString() + "|" + texteCapa;
                    tmpSQL = BDPkmn.OBTENIRINSTANCE().FastRequest("INSERT INTO Forme_Attaque VALUES (" + itIdForme.ToString() + "," + idSerie.ToString() + "," + idAttaque.ToString() + ",9,'" + texteCapa + "')");
                    tmpSQL.ExecuteScalar();
                    BDPkmn.OBTENIRINSTANCE().closeFastRequest(tmpSQL);
                    nbAttaques++;

                }
            }
            result = nbAttaques;
            return result;
        }

        #endregion

        #region nettoyeurs

        private void supprimerAttaquesParUnJeuPlusAncien()
        {
            IDbCommand tmpSQL = BDPkmn.OBTENIRINSTANCE().FastRequest("DELETE FROM Forme_Attaque WHERE apprentissage=9;");
            tmpSQL.ExecuteScalar();
            BDPkmn.OBTENIRINSTANCE().closeFastRequest(tmpSQL);
            this.label11.Text = "Attaques supprimées";
            Application.DoEvents();
        }

        private void supprimerAttaquesParSousEvolution(int idSerie)
        {
            IDbCommand tmpSQL = BDPkmn.OBTENIRINSTANCE().FastRequest("DELETE FROM Forme_Attaque WHERE apprentissage=5 AND idSerie=" + idSerie.ToString() + ";");
            tmpSQL.ExecuteScalar();
            BDPkmn.OBTENIRINSTANCE().closeFastRequest(tmpSQL);
            this.label2.Text = "Attaques supprimées";
            Application.DoEvents();
        }

        private void supprimerAttaquesParAutreForme()
        {
            IDbCommand tmpSQL = BDPkmn.OBTENIRINSTANCE().FastRequest("DELETE FROM Forme_Attaque WHERE apprentissage=8;");
            tmpSQL.ExecuteScalar();
            BDPkmn.OBTENIRINSTANCE().closeFastRequest(tmpSQL);
            this.label7.Text = "Attaques supprimées";
            Application.DoEvents();
        }

        #endregion

    }
}