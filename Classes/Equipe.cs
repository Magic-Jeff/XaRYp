using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Xaryp.Classes
{
    public class Equipe
    {

        #region Initialisation
        public Equipe()
        {
            this._sesPoke = new List<PkmEquipe>();
        }

        public void reinitialiser()
        {
            this._sesPoke.Clear();
            this.launchChange(true);
        }

        #endregion

        #region Gestion des Pokémon

        private List<PkmEquipe> _sesPoke;
        public List<PkmEquipe> Pokemons { get { return this._sesPoke; } }

        public bool ajouterPoke(Pokemon lePoke)
        {
            bool result = false;

            if (this._sesPoke.Count < 6)
            {
                PkmEquipe tmpPk = new PkmEquipe(lePoke);
                tmpPk.HardChange += this.unDesPk_HardChange;
                tmpPk.SoftChange += this.unDesPk_SoftChange;
                this._sesPoke.Add(tmpPk);
                this.launchChange(true);
            }

            return result;
        }

        private bool ajouterPoke(PkmEquipe lePoke)
        {
            bool result = false;

            if (this._sesPoke.Count < 6)
            {
                lePoke.HardChange += this.unDesPk_HardChange;
                lePoke.SoftChange += this.unDesPk_SoftChange;
                this._sesPoke.Add(lePoke);
                this.launchChange(true);
            }

            return result;
        }

        public bool supprimerPoke(Pokemon lePoke)
        {
            bool result = false;

            int position = -1;
            for(int it = 0; it< this._sesPoke.Count; it++)
            {
                if (this._sesPoke[it].Pokemon.IdForme == lePoke.IdForme)
                {
                    position = it;break;
                }
            }
            if (position != -1)
            {
                this._sesPoke.RemoveAt(position);
                this.launchChange(true);
                result = true;
            }

            return result;
        }

        #endregion

        #region Evènements

        private void unDesPk_SoftChange(object sender, EventArgs e)
        {
            this.launchChange();
        }

        private void unDesPk_HardChange(object sender, EventArgs e)
        {
            this.launchChange(true);
        }

        private void launchChange()
        {
            this.launchChange(false);
        }
        private void launchChange(bool hard)
        {
            if (this.SoftChange != null) this.SoftChange(this, null);
            if (hard && this.HardChange != null) this.HardChange(this, null);
        }

        public event EventHandler SoftChange;
        public event EventHandler HardChange;

        #endregion

        #region Série de jeu associée

        private int _idSerie;
        public int IdSerie { get { return this._idSerie; } set { this._idSerie = value; } }

        private void synchroniseSerieJeu()
        {
            if (XarypApp.getApp().SelectedSerieJeu != this.IdSerie)
            {
                Jeu trouve = null;
                foreach (Jeu itJeu in BDPkmn.OBTENIRINSTANCE().getJeux())
                {
                    if (itJeu.idSerie == this.IdSerie) trouve = itJeu;
                }
                XarypApp.getApp().SelectedJeu = trouve;
            }

        }

        #endregion

        #region Sauvegarde / Ouverture

        public List<String> toStringsRY2()
        {
            List<String> result = new List<string>();

            //En-tête
            String entete = "<ery version='2'>";
            entete += "<t iS='" + this.IdSerie + "'>";
            result.Add(entete);

            //Chaque pokémon
            foreach(PkmEquipe itPkE in this.Pokemons)
            {
                result.Add(itPkE.toERY2());
            }

            //Pied de page
            String piedpage = "</t></ery>";
            result.Add(piedpage);


            return result;
        }

        public List<String> toStringSD()
        {
            List<String> result = new List<string>();

            foreach (PkmEquipe itPk in this.Pokemons)
            {
                //Nom du pokémon
                String premiereLigne = "";
                bool aUnSurnom = (itPk.Surnom.Equals(itPk.Pokemon.NomForme));
                if (aUnSurnom) premiereLigne += itPk.Surnom + " (";
                premiereLigne += itPk.Pokemon.NomSD;
                if (aUnSurnom) premiereLigne += ")";
                if (itPk.Objet != null) premiereLigne += " @ " + itPk.Objet.NomSD;
                result.Add(premiereLigne);

                //Le talent
                result.Add("Ability: " + itPk.Talent.NomSD);

                //Le niveau
                result.Add("Level: " + itPk.Niveau);

                //Les EV
                String tmpEVsSD = "EVs: ";
                tmpEVsSD += itPk.EV[PkmEquipe.Statistiques.PointsDeVie] + " HP / ";
                tmpEVsSD += itPk.EV[PkmEquipe.Statistiques.Attaque] + " Atk / ";
                tmpEVsSD += itPk.EV[PkmEquipe.Statistiques.Defense] + " Def / ";
                tmpEVsSD += itPk.EV[PkmEquipe.Statistiques.AttaqueSpeciale] + " SpA / ";
                tmpEVsSD += itPk.EV[PkmEquipe.Statistiques.DefenseSpeciale] + " SpD / ";
                tmpEVsSD += itPk.EV[PkmEquipe.Statistiques.Vitesse] + " Spe";
                result.Add(tmpEVsSD);

                //La nature
                result.Add(itPk.Nature.NomEN + " Nature");

                //Les IV
                String tmpIVsSD = "IVs: ";
                tmpIVsSD += itPk.IV[PkmEquipe.Statistiques.PointsDeVie] + " HP / ";
                tmpIVsSD += itPk.IV[PkmEquipe.Statistiques.Attaque] + " Atk / ";
                tmpIVsSD += itPk.IV[PkmEquipe.Statistiques.Defense] + " Def / ";
                tmpIVsSD += itPk.IV[PkmEquipe.Statistiques.AttaqueSpeciale] + " SpA / ";
                tmpIVsSD += itPk.IV[PkmEquipe.Statistiques.DefenseSpeciale] + " SpD / ";
                tmpIVsSD += itPk.IV[PkmEquipe.Statistiques.Vitesse] + " Spe";
                result.Add(tmpIVsSD);

                //Les attaques
                foreach (Capacite itCapa in itPk.Capacites)
                {
                        result.Add("- " + itCapa.NomSD);
                }

                //Saut de ligne
                result.Add("");
            }
            return result;
        }

        public void fromStringRY(List<String> datas)
        {
            this.fromStringRY(datas, false);
        }
        public void fromStringRY(List<String> datas, bool lectureRapide)
        {
            //Déterminer s'il s'agit d'un format ERY1 ou ERY2
            if (datas[0].Contains("<"))
            {
                this.fromStringRY2(datas,lectureRapide);
            }
            else
            {
                this.fromStringRY1(datas,lectureRapide);
            }
        }
        public void fromStringRY1(List<String> datas)
        {
            this.fromStringRY1(datas, false);
        }
        public void fromStringRY1(List<String> datas, bool lectureRapide)
        {
            this.reinitialiser();
            this.IdSerie = 14;

            this.synchroniseSerieJeu();

            //Les formes
            int itPk = 1;
            List<PkmEquipe> lesPkm = new List<PkmEquipe>();
            for (int it = 1; it < 8; it++) lesPkm.Add(null);
            foreach (String idPkm in datas[0].Split(';'))
            {
                if (!"".Equals(idPkm))
                {
                    Pokemon tmpInfosBD = BDPkmn.OBTENIRINSTANCE().getFormeInfos(Int16.Parse(idPkm));
                    if (tmpInfosBD != null)
                    {
                        lesPkm[itPk] = new PkmEquipe(tmpInfosBD);
                    }
                }
                itPk++;
            }

            //Les talents
            itPk = 1;
            foreach (String idTalent in datas[2].Split(';'))
            {
                if (!"".Equals(idTalent) && !lectureRapide)
                {
                    Talent tmpInfosBD = BDPkmn.OBTENIRINSTANCE().getTalentInfos(Int16.Parse(idTalent));
                    if (tmpInfosBD != null)
                    {
                        lesPkm[itPk].Talent = tmpInfosBD;
                    }
                }
                itPk++;
            }

            //Les EV
            itPk = 1;
            foreach (String idEV in datas[3].Split(';'))
            {
                if (!"".Equals(idEV))
                {
                    String[] evSplit = idEV.Split(',');
                    for(int it=0;it<6;it++)
                    {
                        lesPkm[itPk].setEV(Int16.Parse(evSplit[it]), it);
                    }
                }
                itPk++;
            }

            //Les IV
            itPk = 1;
            foreach (String idIV in datas[4].Split(';'))
            {
                if (!"".Equals(idIV))
                {
                    String[] ivSplit = idIV.Split(',');
                    for (int it = 0; it < 6; it++)
                    {
                        lesPkm[itPk].setIV(Int16.Parse(ivSplit[it]), it);
                    }
                }
                itPk++;
            }

            //Les natures
            itPk = 1;
            foreach (String idNature in datas[5].Split(';'))
            {
                if (!"".Equals(idNature))
                {
                    foreach (Nature itNature in Nature.getAllNatures())
                    {
                        if (itNature.Id.ToString().Equals(idNature)) lesPkm[itPk].Nature = itNature;
                    }
                }
                itPk++;
            }


            //Les attaques
            itPk = 1;
            foreach (String idsCapa in datas[6].Split(';'))
            {
                if (!"".Equals(idsCapa) && !lectureRapide)
                {
                    foreach (String idCapa in idsCapa.Split(','))
                    {
                        if (!"".Equals(idCapa))
                        {
                            Capacite tmpInfosBD = BDPkmn.OBTENIRINSTANCE().getCapaciteInfos(Int16.Parse(idCapa));
                            if (tmpInfosBD != null)
                            {
                                lesPkm[itPk].ajouterCapacite(tmpInfosBD);
                            }
                        }
                    }
                }
                itPk++;
            }



            //Les objets
            itPk = 1;
            foreach (String idObjet in datas[7].Split(';'))
            {
                if (!"".Equals(idObjet) && !lectureRapide)
                {
                    Objet tmpInfosBD = BDPkmn.OBTENIRINSTANCE().getObjetInfos(Int16.Parse(idObjet));
                    if (tmpInfosBD != null)
                    {
                        lesPkm[itPk].Objet = tmpInfosBD;
                    }
                }
                itPk++;
            }

            foreach(PkmEquipe itPkmE in lesPkm)
            {
                if (itPkmE != null) this.ajouterPoke(itPkmE);
            }

        }

        public void fromStringRY2(List<String> datas)
        {
            this.fromStringRY2(datas, false);
        }
        public void fromStringRY2(List<String> datas, bool lectureRapide)
        {
            this.reinitialiser();

            String leXml = String.Join("", datas.ToArray());

            XmlDocument newDoc = new XmlDocument();
            newDoc.LoadXml(leXml);
            if (newDoc.DocumentElement.Name.Equals("ery"))
            {
                XmlNode laTeam = newDoc.DocumentElement.FirstChild;
                this.IdSerie = Int16.Parse(laTeam.Attributes["iS"].Value);

                this.synchroniseSerieJeu();

                foreach (XmlNode itPoke in laTeam.ChildNodes)
                {
                    if (itPoke.Name.Equals("p"))
                    {
                        int idForme = Int16.Parse(itPoke.Attributes["i"].Value);
                        Pokemon tmpPk = BDPkmn.OBTENIRINSTANCE().getFormeInfos(idForme);
                        if (tmpPk != null)
                        {
                            PkmEquipe tmpPkE = new PkmEquipe(tmpPk);

                            foreach(XmlNode itNode in itPoke.ChildNodes)
                            {
                                //Capacites
                                if (itNode.Name.Equals("c") && !lectureRapide)
                                {
                                    int idCapa = Int16.Parse(itNode.Attributes["i"].Value);
                                    Capacite tmpCapa = BDPkmn.OBTENIRINSTANCE().getCapaciteInfos(idCapa);
                                    tmpPkE.ajouterCapacite(tmpCapa);
                                }

                                //Talent
                                if (itNode.Name.Equals("t") && !lectureRapide)
                                {
                                    int idTalent = Int16.Parse(itNode.Attributes["i"].Value);
                                    Talent tmpTalent = BDPkmn.OBTENIRINSTANCE().getTalentInfos(idTalent);
                                    tmpPkE.Talent = tmpTalent;
                                }

                                //Objet
                                if (itNode.Name.Equals("o") && !lectureRapide)
                                {
                                    int idObjet = Int16.Parse(itNode.Attributes["i"].Value);
                                    Objet tmpObjet = BDPkmn.OBTENIRINSTANCE().getObjetInfos(idObjet);
                                    tmpPkE.Objet = tmpObjet;
                                }

                                //Nature
                                if (itNode.Name.Equals("n"))
                                {
                                    int idNature = Int16.Parse(itNode.Attributes["i"].Value);
                                    foreach (Nature itNature in Nature.getAllNatures())
                                    {
                                        if (itNature.Id == idNature) tmpPkE.Nature = itNature;
                                    }
                                }

                                //Niveau
                                if (itNode.Name.Equals("l"))
                                {
                                    int niveau = Int16.Parse(itNode.InnerXml);
                                    tmpPkE.Niveau = niveau;
                                }

                                //Surnom
                                if (itNode.Name.Equals("s"))
                                {
                                    String surnom = itNode.InnerText;
                                    tmpPkE.Surnom = surnom;
                                }

                                //IV
                                if (itNode.Name.Equals("iv"))
                                {
                                    String[] ivSplit = itNode.InnerText.Split(',');
                                    for (int it = 0; it < 6; it++)
                                    {
                                        tmpPkE.setIV(Int16.Parse(ivSplit[it]), it);
                                    }
                                }

                                //EV
                                if (itNode.Name.Equals("ev"))
                                {
                                    String[] evSplit = itNode.InnerText.Split(',');
                                    for (int it = 0; it < 6; it++)
                                    {
                                        tmpPkE.setEV(Int16.Parse(evSplit[it]), it);
                                    }
                                }
                            }

                            this.ajouterPoke(tmpPkE);
                        }
                    }
                }
            }
        }

        public void fromStringSD(List<String> datas)
        {
            this.fromStringSD(datas, false);
        }
        public void fromStringSD(List<String> datas, bool mustSync)
        {
            this.reinitialiser();
            int serieJeuDefaut = 18;
            this.IdSerie = 18;

            if (mustSync) this.synchroniseSerieJeu();

            int nbrLine = 0;
            PkmEquipe tmpPkE = null;
            foreach (String itLine in datas)
            {
                if ("".Equals(itLine.Trim()))
                {
                    if (tmpPkE != null) this.ajouterPoke(tmpPkE);
                    if (this.Pokemons.Count == 6) break;
                    nbrLine = 0;
                    tmpPkE = null;
                }
                else
                {
                    nbrLine++;
                    //Identifier de quel type de ligne il s'agit
                    if (nbrLine == 1)
                    {
                        //Nom du pokémon
                        String tmpLine = itLine.Replace(" (M)", "").Replace(" (F)", "") + " ";
                        String nomPkm = tmpLine.Substring(0, tmpLine.IndexOf(" "));
                        String surnomPkm = "";
                        if (tmpLine.Contains("("))
                        {
                            surnomPkm = nomPkm;
                            nomPkm = tmpLine.Substring(tmpLine.IndexOf("(") + 1, tmpLine.IndexOf(")") - tmpLine.IndexOf("(") - 1);
                        }

                        //Interroger la base pour avoir ce pokémon
                        List<int> resultBD = BDPkmn.OBTENIRINSTANCE().getPokemonsSearch3(BDPkmn.OBTENIRINSTANCE().getAllFormeIds(), "t.NomSD = '" + nomPkm + "'", BDPkmn.tables.Forme);
                        if (resultBD.Count > 0)
                        {
                            //Ajouter le pokémon
                            Pokemon tmpPkm = BDPkmn.OBTENIRINSTANCE().getFormeInfos(resultBD[0]);
                            tmpPkE = new PkmEquipe(tmpPkm);
                            if (!"".Equals(surnomPkm)) tmpPkE.Surnom = surnomPkm;
                        }

                        if (itLine.Contains("@") && tmpPkE != null)
                        {
                            String nomObj = itLine.Substring(itLine.IndexOf("@") + 1).Trim();
                            List<int> resultBD2 = BDPkmn.OBTENIRINSTANCE().getObjetsSearch3(BDPkmn.OBTENIRINSTANCE().getAllObjetIds(), "t.nomSD = '" + nomObj.Replace("'","''") + "'", serieJeuDefaut);
                            if (resultBD2.Count > 0)
                            {
                                //Ajouter l'objet
                                tmpPkE.Objet = BDPkmn.OBTENIRINSTANCE().getObjetInfos(resultBD2[0]);
                            }
                        }
                    }
                    else if (tmpPkE != null)
                    {
                        //Autres lignes
                        if (itLine.StartsWith("- "))
                        {
                            //C'est une attaque
                            String nomAttaque = itLine.Substring(2).Trim();

                            //Interroger la base pour avoir cette attaque
                            List<int> resultBD = BDPkmn.OBTENIRINSTANCE().getCapacitesSearch3(BDPkmn.OBTENIRINSTANCE().getAllCapaciteIds(), "t.nomSD = '" + nomAttaque + "'");
                            if (resultBD.Count > 0)
                            {
                                //Ajouter l'attaque
                                tmpPkE.ajouterCapacite(BDPkmn.OBTENIRINSTANCE().getCapaciteInfos(resultBD[0]));
                            }
                        }

                        //Les iv
                        if (itLine.StartsWith("IVs:"))
                        {
                            String tmpStrIVs = itLine.Replace("IVs: ", "").Replace(" / ", "/");
                            String[] tmpIVs = "31,31,31,31,31,31".Split(',');
                            foreach (String itIV in tmpStrIVs.Split('/'))
                            {
                                String[] splitItIV = itIV.Split(' ');
                                if ("HP".Equals(splitItIV[1])) tmpIVs[0] = splitItIV[0];
                                if ("Atk".Equals(splitItIV[1])) tmpIVs[1] = splitItIV[0];
                                if ("Def".Equals(splitItIV[1])) tmpIVs[2] = splitItIV[0];
                                if ("SpA".Equals(splitItIV[1])) tmpIVs[3] = splitItIV[0];
                                if ("SpD".Equals(splitItIV[1])) tmpIVs[4] = splitItIV[0];
                                if ("Spe".Equals(splitItIV[1])) tmpIVs[5] = splitItIV[0];
                            }
                            for (int it = 0; it < 6; it++)
                            {
                                tmpPkE.setIV(Int16.Parse(tmpIVs[it]), it);
                            }
                        }

                        //Les ev
                        if (itLine.StartsWith("EVs:"))
                        {
                            String tmpStrEVs = itLine.Replace("EVs: ", "").Replace(" / ", "/");
                            String[] tmpEVs = "0,0,0,0,0,0".Split(',');
                            foreach (String itEV in tmpStrEVs.Split('/'))
                            {
                                String[] splitItEV = itEV.Split(' ');
                                if ("HP".Equals(splitItEV[1])) tmpEVs[0] = splitItEV[0];
                                if ("Atk".Equals(splitItEV[1])) tmpEVs[1] = splitItEV[0];
                                if ("Def".Equals(splitItEV[1])) tmpEVs[2] = splitItEV[0];
                                if ("SpA".Equals(splitItEV[1])) tmpEVs[3] = splitItEV[0];
                                if ("SpD".Equals(splitItEV[1])) tmpEVs[4] = splitItEV[0];
                                if ("Spe".Equals(splitItEV[1])) tmpEVs[5] = splitItEV[0];
                            }
                            for (int it = 0; it < 6; it++)
                            {
                                tmpPkE.setEV(Int16.Parse(tmpEVs[it]), it);
                            }
                        }

                        //La nature
                        if (itLine.Trim().EndsWith(" Nature"))
                        {
                            String strNature = itLine.Replace(" Nature", "").Trim();
                            Nature laNature = Nature.getNatureDefaut();
                            foreach (Nature itNature in Nature.getAllNatures())
                            {
                                if (itNature.NomEN.Equals(strNature)) laNature = itNature;
                            }
                            tmpPkE.Nature = laNature;
                        }

                        //Le talent
                        if (itLine.StartsWith("Ability: "))
                        {
                            String strTalent = itLine.Replace("Ability: ", "").Trim();
                            if (tmpPkE.Pokemon.Talent1.NomSD.Equals(strTalent)) tmpPkE.Talent = tmpPkE.Pokemon.Talent1;
                            if (tmpPkE.Pokemon.Talent2 != null && tmpPkE.Pokemon.Talent2.NomSD.Equals(strTalent)) tmpPkE.Talent = tmpPkE.Pokemon.Talent2;
                            if (tmpPkE.Pokemon.TalentC != null && tmpPkE.Pokemon.TalentC.NomSD.Equals(strTalent)) tmpPkE.Talent = tmpPkE.Pokemon.TalentC;
                        }

                        //Le niveau
                        if (itLine.StartsWith("Level: "))
                        {
                            int level = Int16.Parse(itLine.Replace("Level: ", "").Trim());
                            tmpPkE.Niveau = level;
                        }
                    }
                }
            }

        }

        #endregion
    }
}
