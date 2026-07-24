using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace Xaryp.Classes
{
    public class BDPkmn
    {

        #region Utilisable

        private static bool _UTILISABLE = true;

        public static void SETUTILISABLE(bool toggle)
        {
            BDPkmn._UTILISABLE = toggle;
        }

        #endregion

        #region Singleton

        private static BDPkmn _INSTANCE = null;

        public static BDPkmn OBTENIRINSTANCE()
        {
            if (BDPkmn._UTILISABLE)
            {
                if (BDPkmn._INSTANCE == null)
                {
                    try
                    {
                        BDPkmn._INSTANCE = new BDPkmn();
                    }
                    finally { }
                }
                return BDPkmn._INSTANCE;
            }
            else
            {
                System.Windows.Forms.MessageBox.Show("Une mise à jour de la base est en cours ! Toute requête est impossible");
                Application.Exit();
                return null;
            }
        }

        private BDPkmn()
        {
            //Tentative de connection
            String connectionString = @"Data Source=" + Outils.getExecutablePath() + "\\XaRYp.sqlite;version=3;";
            this._connection = new SQLiteConnection(connectionString);

            this.hardCache();
        }

        #endregion

        #region Connection

        private SQLiteConnection _connection;

        private bool _isConnected = false;

        private void OuvrirConnection()
        {
            /*this._nbConnections++;
            if (this._nbConnections == 1)
            {
                this._connection.Open();
            }
             * */
            while (_isConnected)
            {
            }
            this._isConnected = true;
            this._connection.Open();
        }

        private void FermerConnection()
        {
            /*this._nbConnections--;
            if (this._nbConnections == 0)
            {
                this._connection.Close();
            }
             * */
            this._connection.Close();
            this._isConnected = false;
        }

        #endregion

        #region Fast Request

        public IDbCommand FastRequest(String sql)
        {
            IDbCommand idConnect;
            this.OuvrirConnection();
            idConnect = this._connection.CreateCommand();

            idConnect.CommandText = sql;

            return idConnect;

        }
        public void closeFastRequest(IDbCommand idConnect)
        {
            idConnect.Dispose();
            this.FermerConnection();
        }

        #endregion

        #region Méthodes calculées

        public static String getStringFromIdGenre(int id)
        {
            if (id == 1) return "att_phy";
            if (id == 2) return "att_spe";
            if (id == 3) return "att_stt";
            return "";
        }

        public static String getStringFromIdType(int id)
        {
            if (id == 1) return "type_acier";
            if (id == 2) return "type_combat";
            if (id == 3) return "type_dragon";
            if (id == 4) return "type_eau";
            if (id == 5) return "type_electrik";
            if (id == 6) return "type_fee";
            if (id == 7) return "type_feu";
            if (id == 8) return "type_glace";
            if (id == 9) return "type_insecte";
            if (id == 10) return "type_normal";
            if (id == 11) return "type_plante";
            if (id == 12) return "type_poison";
            if (id == 13) return "type_psy";
            if (id == 14) return "type_roche";
            if (id == 15) return "type_sol";
            if (id == 16) return "type_spectre";
            if (id == 17) return "type_tenebres";
            if (id == 18) return "type_vol";
            return "";
        }

        public static int calculTypePC(int valeurIVPV, int valeurIVAttaque, int valeurIVDefense, int valeurIVAttSpe, int valeurIVDefSpe, int valeurIVVitesse)
        {
            int modPV = valeurIVPV % 2;
            int modAttaque = valeurIVAttaque % 2;
            int modDefense = valeurIVDefense % 2;
            int modAttSpe = valeurIVAttSpe % 2;
            int modDefSpe = valeurIVDefSpe % 2;
            int modVitesse = valeurIVVitesse % 2;

            int totalMods = modPV + (2 * modAttaque) + (4 * modDefense) + (8 * modVitesse) + (16 * modAttSpe) + (32 * modDefSpe);
            totalMods = totalMods * 15;
            totalMods = totalMods / 63;

            if (totalMods == 0) return 2;
            if (totalMods == 1) return 18;
            if (totalMods == 2) return 12;
            if (totalMods == 3) return 15;
            if (totalMods == 4) return 14;
            if (totalMods == 5) return 9;
            if (totalMods == 6) return 16;
            if (totalMods == 7) return 1;
            if (totalMods == 8) return 7;
            if (totalMods == 9) return 4;
            if (totalMods == 10) return 11;
            if (totalMods == 11) return 5;
            if (totalMods == 12) return 13;
            if (totalMods == 13) return 8;
            if (totalMods == 14) return 3;
            if (totalMods == 15) return 17;
            return 10;
        }

        public int calculStat(int valeurIV, int valeurEV, int niveau, int quelleStat, Nature uneNature, int laBS)
        {
            int result = 0;

            int doubleBS = laBS * 2;
            int ajoutEV = Convert.ToInt16(Decimal.Truncate(valeurEV * 0.25M));
            int aTronquer = doubleBS + valeurIV + ajoutEV;
            decimal coefNiveau = niveau * 0.01M;
            int coefStat = 5;
            if (quelleStat == PkmEquipe.Statistiques.PointsDeVie) coefStat = niveau + 10;
            int statSansCoef = Convert.ToInt16(aTronquer * coefNiveau);
            result = statSansCoef + coefStat;

            if (quelleStat != PkmEquipe.Statistiques.PointsDeVie)
            {
                int modif = 0;
                if (quelleStat == PkmEquipe.Statistiques.Attaque) modif = uneNature.ModifAtt;
                if (quelleStat == PkmEquipe.Statistiques.Defense) modif = uneNature.ModifDef;
                if (quelleStat == PkmEquipe.Statistiques.AttaqueSpeciale) modif = uneNature.ModifAtS;
                if (quelleStat == PkmEquipe.Statistiques.DefenseSpeciale) modif = uneNature.ModifDfS;
                if (quelleStat == PkmEquipe.Statistiques.Vitesse) modif = uneNature.ModifVit;
                decimal reelleModif = 1;
                if (modif == 1) reelleModif = 1.1M;
                if (modif == -1) reelleModif = 0.9M;
                decimal newStat = Decimal.Truncate(result * reelleModif);
                result = Convert.ToInt16(newStat);
            }

            return result;
        }

        public String getNomType(int unIdType)
        {
            switch (unIdType)
            {
                case 1: return "Acier";
                case 2: return "Combat";
                case 3: return "Dragon";
                case 4: return "Eau";
                case 5: return "Electrik";
                case 6: return "Fée";
                case 7: return "Feu";
                case 8: return "Glace";
                case 9: return "Insecte";
                case 10: return "Normal";
                case 11: return "Plante";
                case 12: return "Poison";
                case 13: return "Psy";
                case 14: return "Roche";
                case 15: return "Sol";
                case 16: return "Spectre";
                case 17: return "Ténèbres";
                case 18: return "Vol";
            }
            return "???";
        }

        public String getNomGenre(int unIdGenre)
        {
            switch (unIdGenre)
            {
                case 1: return "Physique";
                case 2: return "Spécial";
                case 3: return "Statut";
            }
            return "???";
        }

        public double applySensibilityTalent(int typeAttaque, Talent leTalent, double baseSensibility)
        {
            String tmpResistance = "";
            if (leTalent != null) tmpResistance = leTalent.Immunite;
            return this.applySensibilityTalent(typeAttaque, tmpResistance, baseSensibility);
        }
        public double applySensibilityTalent(int typeAttaque, String resistanceTalent, double baseSensibility)
        {
            double result = baseSensibility;

            //Extraire les immunités du talent
            String[] immun = resistanceTalent.Split(';');

            foreach(String laImu in immun)
            {
                if (!laImu.Equals(""))
                {
                    String[] datasImu = laImu.Split(':');
                    String typeImu = datasImu[0];
                    String dataImu = datasImu[1];
                    double modifieur = Double.Parse(datasImu[2]);

                    if (typeImu.Equals("t"))
                    {
                        int tmpType = Int16.Parse(dataImu);
                        if (tmpType == typeAttaque) result = result * modifieur;
                    }
                }
            }

            return result;
        }

        public double applySensibility(int typeAttaque, int typeCible)
        {
            return this.applySensibility(typeAttaque, typeCible, XarypApp.getApp().SelectedSerieJeu);
        }

        public double applySensibility(int typeAttaque, int typeCible, int idSerie)
        {
            double result = 1;
            //int idSerie = frmPrincipale.GETINSTANCE().getSelectedSerieJeux();
            if (idSerie >= 1 && idSerie <= 10)
            {
                switch (typeCible)
                {
                    case 2:
                        {
                            switch (typeAttaque)
                            {
                                case 9: result = result * 0.5; break;
                                case 13: result = result * 2; break;
                                case 14: result = result * 0.5; break;
                                case 18: result = result * 2; break;
                            }
                            break;
                        }
                    case 3:
                        {
                            switch (typeAttaque)
                            {
                                case 3: result = result * 2; break;
                                case 4: result = result * 0.5; break;
                                case 5: result = result * 0.5; break;
                                case 7: result = result * 0.5; break;
                                case 8: result = result * 2; break;
                                case 11: result = result * 0.5; break;
                            }
                            break;
                        }
                    case 4:
                        {
                            switch (typeAttaque)
                            {
                                case 3: result = result * 0.5; break;
                                case 5: result = result * 2; break;
                                case 7: result = result * 0.5; break;
                                case 8: result = result * 0.5; break;
                                case 11: result = result * 2; break;
                            }
                            break;
                        }
                    case 5:
                        {
                            switch (typeAttaque)
                            {
                                case 5: result = result * 0.5; break;
                                case 15: result = result * 2; break;
                                case 18: result = result * 0.5; break;
                            }
                            break;
                        }
                    case 7:
                        {
                            switch (typeAttaque)
                            {
                                case 4: result = result * 2; break;
                                case 7: result = result * 0.5; break;
                                case 9: result = result * 0.5; break;
                                case 11: result = result * 0.5; break;
                                case 14: result = result * 2; break;
                                case 15: result = result * 2; break;
                            }
                            break;
                        }
                    case 8:
                        {
                            switch (typeAttaque)
                            {
                                case 2: result = result * 2; break;
                                case 7: result = result * 2; break;
                                case 8: result = result * 0.5; break;
                                case 14: result = result * 2; break;
                            }
                            break;
                        }
                    case 9:
                        {
                            switch (typeAttaque)
                            {
                                case 2: result = result * 0.5; break;
                                case 7: result = result * 2; break;
                                case 11: result = result * 0.5; break;
                                case 12: result = result * 2; break;
                                case 14: result = result * 2; break;
                                case 15: result = result * 0.5; break;
                                case 18: result = result * 2; break;
                            }
                            break;
                        }
                    case 10:
                        {
                            switch (typeAttaque)
                            {
                                case 2: result = result * 2; break;
                                case 16: result = result * 0; break;
                            }
                            break;
                        }
                    case 11:
                        {
                            switch (typeAttaque)
                            {
                                case 4: result = result * 0.5; break;
                                case 5: result = result * 0.5; break;
                                case 7: result = result * 0.5; break;
                                case 8: result = result * 2; break;
                                case 9: result = result * 2; break;
                                case 11: result = result * 0.5; break;
                                case 12: result = result * 2; break;
                                case 15: result = result * 0.5; break;
                                case 18: result = result * 2; break;
                            }
                            break;
                        }
                    case 12:
                        {
                            switch (typeAttaque)
                            {
                                case 2: result = result * 0.5; break;
                                case 9: result = result * 2; break;
                                case 11: result = result * 0.5; break;
                                case 12: result = result * 0.5; break;
                                case 13: result = result * 2; break;
                                case 15: result = result * 2; break;
                            }
                            break;
                        }
                    case 13:
                        {
                            switch (typeAttaque)
                            {
                                case 2: result = result * 0.5; break;
                                case 9: result = result * 2; break;
                                case 13: result = result * 0.5; break;
                                case 16: result = result * 0; break;
                            }
                            break;
                        }
                    case 14:
                        {
                            switch (typeAttaque)
                            {
                                case 2: result = result * 2; break;
                                case 4: result = result * 2; break;
                                case 7: result = result * 0.5; break;
                                case 10: result = result * 0.5; break;
                                case 11: result = result * 2; break;
                                case 12: result = result * 0.5; break;
                                case 15: result = result * 2; break;
                                case 18: result = result * 0.5; break;
                            }
                            break;
                        }
                    case 15:
                        {
                            switch (typeAttaque)
                            {
                                case 4: result = result * 2; break;
                                case 5: result = result * 0; break;
                                case 8: result = result * 2; break;
                                case 11: result = result * 2; break;
                                case 12: result = result * 0.5; break;
                                case 14: result = result * 0.5; break;
                            }
                            break;
                        }
                    case 16:
                        {
                            switch (typeAttaque)
                            {
                                case 2: result = result * 0; break;
                                case 9: result = result * 0.5; break;
                                case 10: result = result * 0; break;
                                case 12: result = result * 0.5; break;
                                case 16: result = result * 2; break;
                            }
                            break;
                        }
                    case 18:
                        {
                            switch (typeAttaque)
                            {
                                case 2: result = result * 0.5; break;
                                case 5: result = result * 2; break;
                                case 8: result = result * 2; break;
                                case 9: result = result * 0.5; break;
                                case 11: result = result * 0.5; break;
                                case 14: result = result * 2; break;
                                case 15: result = result * 0; break;
                            }
                            break;
                        }
                }
            }
            else if (idSerie >= 11)
            {
                switch (typeCible)
                {
                    case 1:
                        {
                            switch (typeAttaque)
                            {
                                case 1: result = result * 0.5; break;
                                case 2: result = result * 2; break;
                                case 3: result = result * 0.5; break;
                                case 6: result = result * 0.5; break;
                                case 7: result = result * 2; break;
                                case 8: result = result * 0.5; break;
                                case 9: result = result * 0.5; break;
                                case 10: result = result * 0.5; break;
                                case 11: result = result * 0.5; break;
                                case 12: result = result * 0; break;
                                case 13: result = result * 0.5; break;
                                case 14: result = result * 0.5; break;
                                case 15: result = result * 2; break;
                                case 16: if (idSerie < 13) result = result * 0.5; break;
                                case 17: if (idSerie < 13) result = result * 0.5; break;
                                case 18: result = result * 0.5; break;
                            }
                            break;
                        }
                    case 2:
                        {
                            switch (typeAttaque)
                            {
                                case 6: result = result * 2; break;
                                case 9: result = result * 0.5; break;
                                case 13: result = result * 2; break;
                                case 14: result = result * 0.5; break;
                                case 17: result = result * 0.5; break;
                                case 18: result = result * 2; break;
                            }
                            break;
                        }
                    case 3:
                        {
                            switch (typeAttaque)
                            {
                                case 3: result = result * 2; break;
                                case 4: result = result * 0.5; break;
                                case 5: result = result * 0.5; break;
                                case 6: result = result * 2; break;
                                case 7: result = result * 0.5; break;
                                case 8: result = result * 2; break;
                                case 11: result = result * 0.5; break;
                            }
                            break;
                        }
                    case 4:
                        {
                            switch (typeAttaque)
                            {
                                case 1: result = result * 0.5; break;
                                case 4: result = result * 0.5; break;
                                case 5: result = result * 2; break;
                                case 7: result = result * 0.5; break;
                                case 8: result = result * 0.5; break;
                                case 11: result = result * 2; break;
                            }
                            break;
                        }
                    case 5:
                        {
                            switch (typeAttaque)
                            {
                                case 1: result = result * 0.5; break;
                                case 5: result = result * 0.5; break;
                                case 15: result = result * 2; break;
                                case 18: result = result * 0.5; break;
                            }
                            break;
                        }
                    case 6:
                        {
                            switch (typeAttaque)
                            {
                                case 1: result = result * 2; break;
                                case 2: result = result * 0.5; break;
                                case 3: result = result * 0; break;
                                case 9: result = result * 0.5; break;
                                case 12: result = result * 2; break;
                                case 17: result = result * 0.5; break;
                            }
                            break;
                        }
                    case 7:
                        {
                            switch (typeAttaque)
                            {
                                case 1: result = result * 0.5; break;
                                case 4: result = result * 2; break;
                                case 6: result = result * 0.5; break;
                                case 7: result = result * 0.5; break;
                                case 8: result = result * 0.5; break;
                                case 9: result = result * 0.5; break;
                                case 11: result = result * 0.5; break;
                                case 14: result = result * 2; break;
                                case 15: result = result * 2; break;
                            }
                            break;
                        }
                    case 8:
                        {
                            switch (typeAttaque)
                            {
                                case 1: result = result * 2; break;
                                case 2: result = result * 2; break;
                                case 7: result = result * 2; break;
                                case 8: result = result * 0.5; break;
                                case 14: result = result * 2; break;
                            }
                            break;
                        }
                    case 9:
                        {
                            switch (typeAttaque)
                            {
                                case 2: result = result * 0.5; break;
                                case 7: result = result * 2; break;
                                case 11: result = result * 0.5; break;
                                case 14: result = result * 2; break;
                                case 15: result = result * 0.5; break;
                                case 18: result = result * 2; break;
                            }
                            break;
                        }
                    case 10:
                        {
                            switch (typeAttaque)
                            {
                                case 2: result = result * 2; break;
                                case 16: result = result * 0; break;
                            }
                            break;
                        }
                    case 11:
                        {
                            switch (typeAttaque)
                            {
                                case 4: result = result * 0.5; break;
                                case 5: result = result * 0.5; break;
                                case 7: result = result * 2; break;
                                case 8: result = result * 2; break;
                                case 9: result = result * 2; break;
                                case 11: result = result * 0.5; break;
                                case 12: result = result * 2; break;
                                case 15: result = result * 0.5; break;
                                case 18: result = result * 2; break;
                            }
                            break;
                        }
                    case 12:
                        {
                            switch (typeAttaque)
                            {
                                case 2: result = result * 0.5; break;
                                case 6: result = result * 0.5; break;
                                case 9: result = result * 0.5; break;
                                case 11: result = result * 0.5; break;
                                case 12: result = result * 0.5; break;
                                case 13: result = result * 2; break;
                                case 15: result = result * 2; break;
                            }
                            break;
                        }
                    case 13:
                        {
                            switch (typeAttaque)
                            {
                                case 2: result = result * 0.5; break;
                                case 9: result = result * 2; break;
                                case 13: result = result * 0.5; break;
                                case 16: result = result * 2; break;
                                case 17: result = result * 2; break;
                            }
                            break;
                        }
                    case 14:
                        {
                            switch (typeAttaque)
                            {
                                case 1: result = result * 2; break;
                                case 2: result = result * 2; break;
                                case 4: result = result * 2; break;
                                case 7: result = result * 0.5; break;
                                case 10: result = result * 0.5; break;
                                case 11: result = result * 2; break;
                                case 12: result = result * 0.5; break;
                                case 15: result = result * 2; break;
                                case 18: result = result * 0.5; break;
                            }
                            break;
                        }
                    case 15:
                        {
                            switch (typeAttaque)
                            {
                                case 4: result = result * 2; break;
                                case 5: result = result * 0; break;
                                case 8: result = result * 2; break;
                                case 11: result = result * 2; break;
                                case 12: result = result * 0.5; break;
                                case 14: result = result * 0.5; break;
                            }
                            break;
                        }
                    case 16:
                        {
                            switch (typeAttaque)
                            {
                                case 2: result = result * 0; break;
                                case 9: result = result * 0.5; break;
                                case 10: result = result * 0; break;
                                case 12: result = result * 0.5; break;
                                case 16: result = result * 2; break;
                                case 17: result = result * 2; break;
                            }
                            break;
                        }
                    case 17:
                        {
                            switch (typeAttaque)
                            {
                                case 2: result = result * 2; break;
                                case 6: result = result * 2; break;
                                case 9: result = result * 2; break;
                                case 13: result = result * 0; break;
                                case 16: result = result * 0.5; break;
                                case 17: result = result * 0.5; break;
                            }
                            break;
                        }
                    case 18:
                        {
                            switch (typeAttaque)
                            {
                                case 2: result = result * 0.5; break;
                                case 5: result = result * 2; break;
                                case 8: result = result * 2; break;
                                case 9: result = result * 0.5; break;
                                case 11: result = result * 0.5; break;
                                case 14: result = result * 2; break;
                                case 15: result = result * 0; break;
                            }
                            break;
                        }
                }
            }
            return result;
        }

        #endregion

        #region Version

        public int getBDDVersion()
        {
            int result = 0;
            IDbCommand idConnect;
            IDataReader reader;
            this.OuvrirConnection();
            idConnect = this._connection.CreateCommand();

            String sql = "SELECT version FROM Version";
            idConnect.CommandText = sql;
            reader = idConnect.ExecuteReader();

            if (reader.Read())
            {
                result = reader.GetInt32(0);
            }

            reader.Close();
            idConnect.Dispose();
            this.FermerConnection();

            return result;
        }

        #endregion

        #region Serie de jeu

        public SerieJeu getSerieJeu()
        {
            return this.getSerieJeu(XarypApp.getApp().SelectedSerieJeu);
        }

        public SerieJeu getSerieJeu(int unId)
        {
            List<int> lesIds = new List<int>();
            lesIds.Add(unId);
            List<SerieJeu> resultSJ = this.getSeriesJeu(lesIds);
            if (resultSJ.Count == 1) return resultSJ[0];
            return null;
        }

        public List<SerieJeu> getSeriesJeu()
        {
            return this.getSeriesJeu(null);
        }
        public List<SerieJeu> getSeriesJeu(List<int> lesIds)
        {
            List<SerieJeu> result = new List<SerieJeu>();
            if (lesIds != null && lesIds.Count == 0) return result;

            String listeIN = "";
            if (lesIds != null)
            {
                listeIN = "(" + String.Join(",", lesIds) + ")";
            }

            IDbCommand idConnect;
            IDataReader reader;
            this.OuvrirConnection();
            idConnect = this._connection.CreateCommand();

            String sql = "SELECT nom, idGeneration, carte, nomRegion, sigle, id FROM Serie";
            if (lesIds != null) sql += " WHERE id IN " + listeIN;
            idConnect.CommandText = sql;
            reader = idConnect.ExecuteReader();

            while (reader.Read())
            {
                SerieJeu tmpSerie = new SerieJeu();
                tmpSerie.Id = reader.GetInt32(5);
                tmpSerie.Nom = reader.GetString(0);
                tmpSerie.IdGeneration = reader.GetInt16(1);
                tmpSerie.Carte = reader.GetString(2);
                tmpSerie.NomRegion = reader.GetString(3);
                tmpSerie.Sigle = reader.GetString(4);
                result.Add(tmpSerie);
            }

            reader.Close();
            idConnect.Dispose();
            this.FermerConnection();

            return result;
        }

        public Jeu getJeu(int unId)
        {
            List<Jeu> lesJeux = this.getJeux(unId);
            if (lesJeux.Count > 0) return lesJeux[0];
            return null;
        }

        public List<Jeu> getJeux()
        {
            return this.getJeux(0);
        }

        public List<Jeu> getJeux(int unId)
        {
            List<Jeu> result = new List<Jeu>();
            IDbCommand idConnect;
            IDataReader reader;
            this.OuvrirConnection();
            idConnect = this._connection.CreateCommand();
            String sql = "SELECT j.id, j.Nom, j.idSerie, s.idGeneration, j.image FROM Jeu j, Serie s WHERE" + (unId > 0 ? " j.id = " + unId.ToString() + " AND" : "") + " j.idSerie = s.id  AND j.affichage = 'oui' ORDER BY j.id";
            idConnect.CommandText = sql;
            reader = idConnect.ExecuteReader();
            while (reader.Read())
            {
                Jeu itJeu = new Jeu();
                itJeu.nom = reader.GetString(1);
                itJeu.idSerie = reader.GetInt16(2);
                itJeu.idGeneration = reader.GetInt16(3);
                itJeu.image = reader.GetString(4);
                itJeu.id = reader.GetInt32(0);
                result.Add(itJeu);
            }

            reader.Close();
            idConnect.Dispose();
            this.FermerConnection();

            return result;
        }

        #endregion

        #region Groupes d'Oeuf

        public List<GroupeOeuf> getGroupesOeufByIdForme(int unIdForme)
        {
            return this.getGroupesOeufByIdForme(unIdForme, XarypApp.getApp().SelectedSerieJeu);
        }
        public List<GroupeOeuf> getGroupesOeufByIdForme(int unIdForme, int idSerie)
        {
            List<int> resultInter = new List<int>();
            IDbCommand idConnect;
            IDataReader reader;
            this.OuvrirConnection();
            idConnect = this._connection.CreateCommand();

            //Construction de la requête
            String condition = " AND fg.idSerie <= " + idSerie;
            String sql = "SELECT fg.idGroupe1, fg.idGroupe2 FROM Forme_GroupeOeuf fg WHERE fg.idForme = " + unIdForme + condition + " ORDER BY fg.idSerie DESC";

            idConnect.CommandText = sql;
            reader = idConnect.ExecuteReader();
            if (reader.Read())
            {
                resultInter.Add(reader.GetInt32(0));
                resultInter.Add(reader.GetInt32(1));
            }

            reader.Close();
            idConnect.Dispose();
            this.FermerConnection();

            List<GroupeOeuf> result = this.getGroupesOeufInfos(resultInter, idSerie);

            return result;
        }

        public List<GroupeOeuf> getAllGroupesOeuf()
        {
            return this.getAllGroupesOeuf(XarypApp.getApp().SelectedSerieJeu);
        }
        public List<GroupeOeuf> getAllGroupesOeuf(int idSerie)
        {
            return this.getGroupesOeufInfos(null, idSerie);
        }

        public List<GroupeOeuf> getGroupesOeufInfos(List<int> lesIds)
        {
            return this.getGroupesOeufInfos(lesIds, XarypApp.getApp().SelectedSerieJeu);
        }
        public List<GroupeOeuf> getGroupesOeufInfos(List<int> lesIds, int idSerie)
        {
            List<GroupeOeuf> result = new List<GroupeOeuf>();
            if (lesIds == null || lesIds.Count > 0)
            {
                String listeIN = (lesIds == null ? "" : "(" + String.Join(",", lesIds.ToArray()) + ")");
                IDbCommand idConnect;
                IDataReader reader;
                this.OuvrirConnection();
                idConnect = this._connection.CreateCommand();

                //Construction de la requête
                String sql = "SELECT go.id,go.Nom";
                sql += " FROM GroupeOeuf go";
                sql += " WHERE go.idSerie <= " + idSerie.ToString() + (lesIds == null ? "" : " AND go.id IN " + listeIN);
                sql += " ORDER BY go.nom ASC";
                idConnect.CommandText = sql;
                reader = idConnect.ExecuteReader();
                while (reader.Read())
                {
                    GroupeOeuf itGO = new GroupeOeuf();
                    itGO.Id = reader.GetInt32(0);
                    itGO.Nom = reader.GetString(1);
                    result.Add(itGO);
                }

                reader.Close();
                idConnect.Dispose();
                this.FermerConnection();
            }

            return result;
        }

        #endregion

        #region Localisations

        public Lieu getLieu(int idLieu)
        {
            return this.getLieu(idLieu, XarypApp.getApp().SelectedSerieJeu);
        }

        public Lieu getLieu(int idLieu, int unIdSerie)
        {
            Lieu result = null;

            List<Lieu> results = this.getLieux(idLieu, unIdSerie);
            if (results.Count == 1) result = results[0];

            return result;
        }

        public List<Lieu> getLieux()
        {
            return this.getLieux(-1, XarypApp.getApp().SelectedSerieJeu);
        }

        public List<Lieu> getLieux(int idLieu, int unIdSerie)
        {
            List<Lieu> result = new List<Lieu>();

            IDbCommand idConnect;
            IDataReader reader;
            this.OuvrirConnection();
            idConnect = this._connection.CreateCommand();

            //Construction de la requête
            String condition = "";
            if (idLieu > -1) condition = " AND id=" + idLieu;
            String sql = "SELECT nom, id, polygone, emplacement, affichage,zone, ordre FROM Localisation WHERE idSerie=" + unIdSerie.ToString() + condition + " ORDER BY ordre DESC, id ASC";
            idConnect.CommandText = sql;
            reader = idConnect.ExecuteReader();
            while (reader.Read())
            {
                Lieu itLieu = new Lieu();
                itLieu.Nom = reader.GetString(0);
                itLieu.IdLieu = reader.GetInt32(1);
                itLieu.Polygone = reader.GetString(2);
                itLieu.Emplacement = reader.GetString(3);
                itLieu.OrdreAffichage = reader.GetInt16(4);
                itLieu.Zone = reader.GetInt16(5);
                itLieu.PrioriteAffichage = reader.GetInt16(6);
                result.Add(itLieu);
            }

            reader.Close();
            idConnect.Dispose();
            this.FermerConnection();

            return result;
        }

        public List<MethodeApparition> getMethodesApparitions()
        {
            return this.getMethodesApparitions(XarypApp.getApp().SelectedSerieJeu);
        }

        public List<MethodeApparition> getMethodesApparitions(int unIdSerie)
        {
            List<MethodeApparition> result = new List<MethodeApparition>();
            IDbCommand idConnect;
            IDataReader reader;
            this.OuvrirConnection();
            idConnect = this._connection.CreateCommand();

            //Construction de la requête
            String sql = "SELECT DISTINCT ma.id, ma.image, ma.nom FROM MethodeApparition ma, Forme_Localisation fl, Localisation l WHERE l.idSerie=" + unIdSerie.ToString() + " AND l.id = fl.idLocalisation AND fl.idMethode = ma.id ORDER BY ma.ordre ASC";
            idConnect.CommandText = sql;
            reader = idConnect.ExecuteReader();
            while (reader.Read())
            {
                MethodeApparition itMethode = new MethodeApparition();
                itMethode.Id = reader.GetInt16(0);
                itMethode.Nom = reader.GetString(2);
                itMethode.Image = reader.GetString(1);
                result.Add(itMethode);
            }

            reader.Close();
            idConnect.Dispose();
            this.FermerConnection();

            return result;
        }

        public List<Temporalite> getTemporalites()
        {
            return this.getTemporalites(XarypApp.getApp().SelectedSerieJeu);
        }

        public List<Temporalite> getTemporalites(int unIdSerie)
        {
            List<Temporalite> result = new List<Temporalite>();
            IDbCommand idConnect;
            IDataReader reader;
            this.OuvrirConnection();
            idConnect = this._connection.CreateCommand();

            //Construction de la requête
            String sql = "SELECT t.id, t.image, t.nom FROM Temporalite t WHERE t.id IN (SELECT ts.idTemporalite FROM Temporalite_Serie ts WHERE ts.idSerie=" + unIdSerie.ToString() + ") ORDER BY t.id ASC";
            idConnect.CommandText = sql;
            reader = idConnect.ExecuteReader();
            while (reader.Read())
            {
                Temporalite itTemps = new Temporalite();
                itTemps.Id = reader.GetInt16(0);
                itTemps.Nom = reader.GetString(2);
                itTemps.Image = reader.GetString(1);
                result.Add(itTemps);
            }

            reader.Close();
            idConnect.Dispose();
            this.FermerConnection();

            return result;
        }

        public List<Localisation> getLocalisationsPokemon(int unIdPokemon)
        {
            return this.getLocalisationsPokemon(unIdPokemon, 0, "");
        }
        public List<Localisation> getLocalisationsPokemon(int unIdPokemon, int unIdLieu)
        {
            return this.getLocalisationsPokemon(unIdPokemon, unIdLieu, "");
        }
        public List<Localisation> getLocalisationsPokemon(int unIdPokemon, int unIdLieu, String conditionLoc)
        {
            List<Localisation> result = new List<Localisation>();
            IDbCommand idConnect;
            IDataReader reader;
            this.OuvrirConnection();
            idConnect = this._connection.CreateCommand();

            //Construction de la requête
            int idSerie = XarypApp.getApp().SelectedSerieJeu;
            String sql = "SELECT l.nom, l.id, fl.prc, m.nom, fl.nvMin, fl.nvMax, fl.talentCache, fl.idJeuExclusif, j.nom, fl.commentaire, fl.idForme, fl.idObjet, fl.prcObjet, m.image, fl.SousLoc, sl.Nom, m.id, fl.idsTemporalites FROM Forme_Localisation fl, Localisation l, MethodeApparition m, Jeu j, SousLocalisation sl WHERE ";
            if (unIdLieu > 0)
            {
                sql += "l.id = " + unIdLieu.ToString() + " AND ";
            }
            sql += "fl.idForme = " + unIdPokemon.ToString() + " AND l.idSerie = " + idSerie.ToString() + " AND fl.idLocalisation = l.id AND fl.idMethode = m.id AND fl.idJeuExclusif = j.id AND fl.SousLoc = sl.id" + conditionLoc + " ORDER BY l.id ASC, fl.SousLoc ASC, m.ordre ASC";
            idConnect.CommandText = sql;
            reader = idConnect.ExecuteReader();
            while (reader.Read())
            {
                Localisation itLoc = new Localisation();
                itLoc.NomLieu = reader.GetString(0);
                itLoc.IdLieu = reader.GetInt32(1);
                itLoc.Frequence = reader.GetString(2);
                itLoc.NomMethode = reader.GetString(3);
                itLoc.NvMin = reader.GetInt32(4);
                itLoc.NvMax = reader.GetInt32(5);
                itLoc.TalentCache = reader.GetBoolean(6);
                itLoc.IdJeuExclusif = reader.GetInt32(7);
                itLoc.NomJeuExclusif = reader.GetString(8);
                itLoc.Commentaire = reader.GetString(9);
                itLoc.IdForme = reader.GetInt32(10);
                itLoc.IdObjet = reader.GetInt32(11);
                itLoc.PrcObjet = reader.GetInt16(12);
                itLoc.ImageMethode = reader.GetString(13);
                itLoc.IdSousLieu = reader.GetInt16(14);
                itLoc.IdMethodeApparition = reader.GetInt32(16);
                itLoc.IdsTemporalites = reader.GetString(17);
                result.Add(itLoc);
            }

            reader.Close();
            idConnect.Dispose();
            this.FermerConnection();

            return result;
        }

        #endregion

        #region Evolutions

        public List<Evolution> getEvolutions(int unIdForme, bool siBase, int typeEvolution)
        {
            return this.getEvolutions(unIdForme, siBase, typeEvolution, XarypApp.getApp().SelectedSerieJeu);
        }
        public List<Evolution> getEvolutions(int unIdForme, bool siBase, int typeEvolution, int idSerie)
        {
            List<Evolution> result = new List<Evolution>();
            IDbCommand idConnect;
            IDataReader reader;
            this.OuvrirConnection();
            idConnect = this._connection.CreateCommand();

            //Construction de la requête
            String condition = "AND e.idSerie <= " + idSerie + " AND e.idSerieMax >= " + idSerie;
            String sql = "SELECT e.idForme, e.idEvolution, e.commentaire, e.conditions FROM Evolution e WHERE ";
            if (siBase)
            {
                sql += "e.idForme = " + unIdForme;
            }
            else
            {
                sql += "e.idEvolution = " + unIdForme;
            }
            if (typeEvolution != 0)
            {
                sql += " AND e.type=" + typeEvolution.ToString();
            }
            sql += " " + condition;
            idConnect.CommandText = sql;
            reader = idConnect.ExecuteReader();
            while (reader.Read())
            {
                Evolution itEvol = new Evolution();
                itEvol.IdBase = reader.GetInt32(0);
                itEvol.IdCible = reader.GetInt32(1);
                itEvol.Commentaire = reader.GetString(2);
                itEvol.Conditions = reader.GetString(3);
                result.Add(itEvol);
            }

            reader.Close();
            idConnect.Dispose();
            this.FermerConnection();

            return result;
        }

        #endregion

        #region Objets

        public Objet getObjetInfos(int unId)
        {
            return this.getObjetInfos(unId, XarypApp.getApp().SelectedSerieJeu);
        }

        public Objet getObjetInfos(int unId, int idSerie)
        {
            List<int> tmpList = new List<int>();
            tmpList.Add(unId);
            List<Objet> tmpObjets = this.getObjetsInfos(tmpList, idSerie);
            if (tmpObjets.Count > 0) return tmpObjets[0];
            return null;
        }

        public List<Objet> getObjetsInfos(List<int> lesIds)
        {
            return this.getObjetsInfos(lesIds, XarypApp.getApp().SelectedSerieJeu);
        }

        public List<Objet> getObjetsInfos(List<int> lesIds, int idSerie)
        {
            if (lesIds.Count == 0) return new List<Objet>();
            String condition = "os.idObjet IN (" + String.Join(",", lesIds.ToArray()) + ")";

            List<Objet> result = new List<Objet>();
            IDbCommand idConnect;
            IDataReader reader;
            this.OuvrirConnection();
            idConnect = this._connection.CreateCommand();

            //Construction de la requête
            String sql = "SELECT os.nom,os.image,os.description,os.type,os.idObjet, os.nomSD";
            sql += " FROM Objet_Serie os";
            sql += " INNER JOIN (";
            sql += "SELECT idObjet, MAX(idSerie) AS maxSerie";
            sql += " FROM Objet_Serie";
            sql += " WHERE idSerie <= " + idSerie.ToString();
            sql += " GROUP BY idObjet ) groupeos";
            sql += " ON os.idObjet = groupeos.idObjet AND os.idSerie = groupeos.maxSerie";
            if (!"".Equals(condition))
            {
                sql += " WHERE " + condition;
            }
            sql += " ORDER BY os.nom ASC";
            idConnect.CommandText = sql;
            reader = idConnect.ExecuteReader();
            while (reader.Read())
            {
                Objet itObjet = new Objet();
                itObjet.Nom = reader.GetString(0);
                itObjet.Image = reader.GetString(1);
                itObjet.Description = reader.GetString(2);
                itObjet.Categories = reader.GetString(3);
                itObjet.Id = reader.GetInt32(4);
                itObjet.NomSD = reader.GetString(5);
                result.Add(itObjet);
            }

            reader.Close();
            idConnect.Dispose();
            this.FermerConnection();

            return result;
        }

        #endregion

        #region Capacite

        public Capacite getCapaciteInfos(int unId)
        {
            return this.getCapaciteInfos(unId, XarypApp.getApp().SelectedSerieJeu);
        }

        public Capacite getCapaciteInfos(int unId, int idSerie)
        {
            List<int> tmpList = new List<int>();
            tmpList.Add(unId);
            List<Capacite> retour = this.getCapacitesInfos(tmpList,idSerie);
            if (retour.Count > 0) return retour[0];
            return null;
        }

        public List<Capacite> getCapacitesInfos(List<int> lesIds)
        {
            return this.getCapacitesInfos(lesIds, XarypApp.getApp().SelectedSerieJeu);
        }

        public List<Capacite> getCapacitesInfos(List<int> lesIds, int idSerie)
        {
            //Converstion id en condition sql
            String listeIN  = "(" + String.Join(",", lesIds.ToArray()) + ")";
            
            List<Capacite> result = new List<Capacite>();
            if (lesIds.Count == 0) return result;
            IDbCommand idConnect;
            IDataReader reader;
            this.OuvrirConnection();

            //Construction de la requête pour les infos Z
            Dictionary<int, List<CapaciteZ>> assocIdZ = new Dictionary<int, List<CapaciteZ>>();
            idConnect = this._connection.CreateCommand();
            String sql = "SELECT ts.idAttaque,ts.idObjet,ts.nom,ts.puissance, ts.effet";
            sql += " FROM AttaqueZ_Serie ts";
            sql += " INNER JOIN (";
            sql += "SELECT idAttaque, MAX(idSerie) AS maxSerie";
            sql += " FROM AttaqueZ_Serie";
            sql += " WHERE idSerie <= " + idSerie.ToString();
            sql += " AND idAttaque IN " + listeIN;
            sql += " GROUP BY idAttaque ) groupets";
            sql += " ON ts.idAttaque = groupets.idAttaque AND ts.idSerie = groupets.maxSerie";
            idConnect.CommandText = sql;
            reader = idConnect.ExecuteReader();
            while (reader.Read())
            {
                CapaciteZ itAttaqueZ = new CapaciteZ();
                itAttaqueZ.IdObjet = reader.GetInt32(1);
                itAttaqueZ.Nom = reader.GetString(2);
                itAttaqueZ.Puissance = reader.GetInt32(3);
                itAttaqueZ.Effet = reader.GetString(4);
                int idCapacite = reader.GetInt32(0);

                if (!assocIdZ.ContainsKey(idCapacite)) assocIdZ.Add(idCapacite, new List<CapaciteZ>());
                assocIdZ[idCapacite].Add(itAttaqueZ);
            }
            reader.Close();
            idConnect.Dispose();

            //Construction de la requête principale
            idConnect = this._connection.CreateCommand();
            sql = "SELECT ts.idAttaque,ts.nom,ts.type,ts.genre,ts.puissance, ts.précision,ts.description,ts.idSerie,ts.nomSD,ts.descriptionLongue,ts.categorie,ts.pp,ts.effet2,ts.précision2,ts.effet,ts.priorite";
            sql += " FROM Attaque_Serie ts";
            sql += " INNER JOIN (";
            sql += "SELECT idAttaque, MAX(idSerie) AS maxSerie";
            sql += " FROM Attaque_Serie";
            sql += " WHERE idSerie <= " + idSerie.ToString();
            sql += " GROUP BY idAttaque ) groupets";
            sql += " ON ts.idAttaque = groupets.idAttaque AND ts.idSerie = groupets.maxSerie";
            if (lesIds.Count != 0) sql += " WHERE ts.idAttaque IN " + listeIN;
            sql += " ORDER BY ts.nom ASC";
            idConnect.CommandText = sql;
            reader = idConnect.ExecuteReader();
            while (reader.Read())
            {
                Capacite itAttaque = new Capacite();
                itAttaque.Nom = reader.GetString(1);
                itAttaque.Id = reader.GetInt32(0);
                itAttaque.Type = reader.GetInt16(2);
                itAttaque.Genre = reader.GetInt16(3);
                itAttaque.Puissance = reader.GetInt32(4);
                itAttaque.Precision = reader.GetInt16(5);
                itAttaque.Description = reader.GetString(6);
                itAttaque.NomSD = reader.GetString(8);
                itAttaque.DescriptionLongue = reader.GetString(9);
                itAttaque.Categorie = reader.GetString(10);
                itAttaque.PP = reader.GetInt16(11);
                String effetsSup = reader.GetString(12);
                if (effetsSup!=",")
                {
                    foreach(String itEffet in effetsSup.Replace(',',' ').Trim().Split(' '))
                    {
                        itAttaque.ajouterEffetSup(Int16.Parse(itEffet));
                    }
                }
                itAttaque.ChanceEffetSup = reader.GetInt16(13);
                String effets = reader.GetString(14);
                if (effets != ",")
                {
                    foreach (String itEffet in effets.Replace(',', ' ').Trim().Split(' '))
                    {
                        itAttaque.ajouterEffet(Int16.Parse(itEffet));
                    }
                }
                itAttaque.Priorite = reader.GetInt16(15);

                if (assocIdZ.ContainsKey(itAttaque.Id))
                {
                    foreach (CapaciteZ itCapaZ in assocIdZ[itAttaque.Id]) itAttaque.associerCapaZ(itCapaZ);
                }

                result.Add(itAttaque);
            }

            reader.Close();
            idConnect.Dispose();
            this.FermerConnection();

            return result;
        }

        public List<Capacite> getCapacitesForForme(Pokemon laForme)
        {
            return this.getCapacitesForForme(laForme, 0, null);
        }

        public List<Capacite> getCapacitesForForme(int idSerie, Pokemon laForme)
        {
            return this.getCapacitesForForme(idSerie, laForme, 0, null);
        }

        public List<Capacite> getCapacitesForForme(Pokemon laForme, String nomContient)
        {
            return this.getCapacitesForForme(laForme, 0, nomContient);
        }

        public List<Capacite> getCapacitesForForme(Pokemon laForme, int unTypeApprentissage)
        {
            return this.getCapacitesForForme(laForme, unTypeApprentissage, null);
        }

        public List<Capacite> getCapacitesForForme(Pokemon laForme, int unTypeApprentissage, String nomContient)
        {
            int idSerie = XarypApp.getApp().SelectedSerieJeu;
            return this.getCapacitesForForme(idSerie, laForme, unTypeApprentissage, nomContient);
        }

        public List<Capacite> getCapacitesForForme(int idSerie, Pokemon laForme, int unTypeApprentissage, String nomContient)
        {
            List<Capacite> result = new List<Capacite>();
            IDbCommand idConnect;
            IDataReader reader;
            this.OuvrirConnection();
            idConnect = this._connection.CreateCommand();

            //Construction de la requête
            String sql = "SELECT fa.idSerie, fa.idAttaque, fa.apprentissage, fa.data FROM Forme_Attaque fa WHERE fa.idForme = " + laForme.IdForme;
            if (unTypeApprentissage != 0)
            {
                sql += " AND fa.apprentissage = " + unTypeApprentissage;
            }
            sql += " AND fa.idSerie = " + idSerie + " ORDER BY fa.data ASC";

            idConnect.CommandText = sql;
            reader = idConnect.ExecuteReader();
            List<int> lesIdsCapa = new List<int>();
            while (reader.Read())
            {
                Capacite itAttaque = new Capacite();
                lesIdsCapa.Add(reader.GetInt32(1));
                itAttaque.Id = reader.GetInt32(1);
                itAttaque.TypeApprentissage = reader.GetInt16(2);
                itAttaque.DataApprentissage = reader.GetString(3);
                result.Add(itAttaque);
            }

            reader.Close();
            idConnect.Dispose();
            this.FermerConnection();

            List<Capacite> detailsCapa = this.getCapacitesInfos(lesIdsCapa, idSerie);
            Dictionary<int, Capacite> assocIdCapa = new Dictionary<int, Capacite>();
            foreach (Capacite itAttaque in detailsCapa)
            {
                assocIdCapa.Add(itAttaque.Id, itAttaque);
            }

            List<Capacite> tmpResult = new List<Capacite>();
            foreach (Capacite itAttaque in result)
            {
                Capacite assoc = assocIdCapa[itAttaque.Id];
                itAttaque.Nom = assoc.Nom;
                itAttaque.Description = assoc.Description;
                itAttaque.DescriptionLongue = assoc.DescriptionLongue;
                itAttaque.Genre = assoc.Genre;
                itAttaque.NomSD = assoc.NomSD;
                itAttaque.Precision = assoc.Precision;
                itAttaque.Puissance = assoc.Puissance;
                itAttaque.Type = assoc.Type;
                itAttaque.PkmAssocie = laForme;
                itAttaque.PP = assoc.PP;
                itAttaque.Priorite = assoc.Priorite;
                itAttaque.CapacitesZ = assoc.CapacitesZ;
                if (nomContient == null) tmpResult.Add(itAttaque);
                if (nomContient != null && itAttaque.Nom.ToLower().Contains(nomContient.ToLower())) tmpResult.Add(itAttaque);
            }

            return tmpResult;
        }

        public CapaciteEffet getCapaciteEffet(int idEffet)
        {
            return this.cache_get_effet_capacite(idEffet);
        }

        public List<CapaciteEffet> getCapaciteEffets()
        {
            List<CapaciteEffet> result = new List<CapaciteEffet>();
            result.AddRange(this._cacheEffetCapacite.Values);
            return result;
        }

        #endregion

        #region Pokedex Regionaux

        public List<Pokedex> getPokedexRegionaux()
        {
            int idSerie = XarypApp.getApp().SelectedSerieJeu;
            return this.getPokedexRegionaux(idSerie);
        }

        public List<Pokedex> getPokedexRegionaux(int idSerie)
        {
            List<Pokedex> result = new List<Pokedex>();

            result.Add(new Pokedex());

            IDbCommand idConnect;
            IDataReader reader;
            this.OuvrirConnection();
            idConnect = this._connection.CreateCommand();

            //Construction de la requête
            String sql = "SELECT p.id, p.Nom";
            sql += " FROM Pokedex p";
            sql += " WHERE idSerie = " + idSerie.ToString();
            idConnect.CommandText = sql;
            reader = idConnect.ExecuteReader();
            while (reader.Read())
            {
                Pokedex itPokedex = new Pokedex();
                itPokedex.Id = reader.GetInt32(0);
                itPokedex.Nom = reader.GetString(1);
                result.Add(itPokedex);
            }

            reader.Close();
            idConnect.Dispose();
            this.FermerConnection();

            return result;
        }

        #endregion

        #region Localisations

        public List<Localisation> getLocalisationsLieu(int unIdLieu)
        {
            return this.getLocalisationsLieu(unIdLieu, 0,new List<int>());
        }
        public List<Localisation> getLocalisationsLieu(int unIdLieu, int sousLieu)
        {
            return this.getLocalisationsLieu(unIdLieu, sousLieu, new List<int>());
        }
        public List<Localisation> getLocalisationsLieu(int unIdLieu, List<int> temporalite)
        {
            return this.getLocalisationsLieu(unIdLieu, 0, temporalite);
        }
        public List<Localisation> getLocalisationsLieu(int unIdLieu, int sousLieu,List<int> temporalite)
        {
            List<Localisation> result = new List<Localisation>();
            IDbCommand idConnect;
            IDataReader reader;
            this.OuvrirConnection();
            idConnect = this._connection.CreateCommand();

            //Construction de la requête
            String sqlSsLieu = "";
            if (sousLieu != 0)
            {
                sqlSsLieu = " AND (fl.SousLoc = 0 OR fl.SousLoc = " + sousLieu.ToString() + ")";
            }
            if (temporalite.Count > 0)
            {
                if (!temporalite.Contains(0))
                {
                    sqlSsLieu += " AND (fl.idsTemporalites LIKE '%;0;%'";
                    foreach (int itTemps in temporalite)
                    {
                        sqlSsLieu += " OR fl.idsTemporalites LIKE '%;" + itTemps.ToString() + ";%'";
                    }
                    sqlSsLieu += ")";
                }
            }
            String sql = "SELECT l.nom, l.id, fl.prc, m.nom, fl.nvMin, fl.nvMax, fl.talentCache, fl.idJeuExclusif, j.nom, fl.commentaire, fl.idForme, m.id, m.image, fl.SousLoc,fl.idsTemporalites FROM Forme_Localisation fl, Localisation l, MethodeApparition m, Jeu j WHERE fl.idLocalisation = " + unIdLieu.ToString() + " AND fl.idLocalisation = l.id AND fl.idMethode = m.id AND fl.idJeuExclusif = j.id" + sqlSsLieu + " ORDER BY m.ordre ASC, fl.idForme ASC";
            idConnect.CommandText = sql;
            reader = idConnect.ExecuteReader();
            while (reader.Read())
            {
                Localisation itLoc = new Localisation();
                itLoc.NomLieu = reader.GetString(0);
                itLoc.IdLieu = reader.GetInt32(1);
                itLoc.Frequence = reader.GetString(2);
                itLoc.NomMethode = reader.GetString(3);
                itLoc.NvMin = reader.GetInt32(4);
                itLoc.NvMax = reader.GetInt32(5);
                itLoc.TalentCache = reader.GetBoolean(6);
                itLoc.IdJeuExclusif = reader.GetInt32(7);
                itLoc.NomJeuExclusif = reader.GetString(8);
                itLoc.Commentaire = reader.GetString(9);
                itLoc.IdForme = reader.GetInt32(10);
                itLoc.IdMethodeApparition = reader.GetInt16(11);
                itLoc.ImageMethode = reader.GetString(12);
                itLoc.IdSousLieu = reader.GetInt16(13);
                itLoc.IdsTemporalites = reader.GetString(14);
                result.Add(itLoc);
            }

            reader.Close();
            idConnect.Dispose();
            this.FermerConnection();

            return result;
        }

        public String getNomSousLieu(int unIdSousLieu)
        {
            String result = "";

            IDbCommand idConnect;
            IDataReader reader;
            this.OuvrirConnection();
            idConnect = this._connection.CreateCommand();

            //Construction de la requête
            String sql = "SELECT Nom FROM SousLocalisation WHERE id = " + unIdSousLieu;

            idConnect.CommandText = sql;
            reader = idConnect.ExecuteReader();
            if (reader.Read())
            {
                result = reader.GetString(0);
            }
            reader.Close();
            idConnect.Dispose();
            this.FermerConnection();

            return result;
        }

        #endregion

        #region Talent

        public List<int> getFormeTalents(int unIdForme)
        {
            return this.getFormeTalents(unIdForme, XarypApp.getApp().SelectedSerieJeu);
        }
        public List<int> getFormeTalents(int unIdForme, int idSerie)
        {
            List<int> result = new List<int>();
            IDbCommand idConnect;
            IDataReader reader;
            this.OuvrirConnection();
            idConnect = this._connection.CreateCommand();

            //Construction de la requête
            String sql = "SELECT ft.idTalent1, ft.idTalent2, ft.idTalentS, ft.idTalentI FROM Forme_Talent ft WHERE ft.idForme = " + unIdForme + " AND ft.idSerie <= " + idSerie + " ORDER BY ft.idSerie DESC";

            idConnect.CommandText = sql;
            reader = idConnect.ExecuteReader();
            if (reader.Read())
            {
                result.Add(reader.GetInt32(0));
                result.Add(reader.GetInt32(1));
                result.Add(reader.GetInt32(2));
                result.Add(reader.GetInt32(3));
            }
            else
            {
                result.Add(0);
                result.Add(0);
                result.Add(0);
                result.Add(0);
            }

            reader.Close();
            idConnect.Dispose();
            this.FermerConnection();

            return result;
        }

        public Talent getTalentInfos(int unId)
        {
            return this.getTalentInfos(unId, XarypApp.getApp().SelectedSerieJeu);
        }
        public Talent getTalentInfos(int unId, int idSerie)
        {
            List<int> lesIds = new List<int>();
            lesIds.Add(unId);
            List<Talent> lesTalents = this.getTalentsInfos(lesIds);
            if (lesTalents.Count == 1) return lesTalents[0];
            return null;
        }

        public List<Talent> getTalentsInfos(List<int> lesIds)
        {
            return this.getTalentsInfos(lesIds, XarypApp.getApp().SelectedSerieJeu);
        }
        public List<Talent> getTalentsInfos(List<int> lesIds, int idSerie)
        {
            List<Talent> result = new List<Talent>();
            String listeIN = "(" + String.Join(",", lesIds.ToArray()) + ")";

            IDbCommand idConnect;
            IDataReader reader;
            this.OuvrirConnection();
            idConnect = this._connection.CreateCommand();
            String sql = "SELECT ts.idTalent, ts.nom, ts.description, ts.astuce, ts.terrain, ts.immunite, ts.nomSD";
            sql += " FROM Talent_Serie ts";
            sql += " INNER JOIN (";
            sql += "SELECT idTalent, MAX(idSerie) AS maxSerie";
            sql += " FROM Talent_Serie";
            sql += " WHERE idTalent IN " + listeIN + " AND idSerie <= " + idSerie.ToString();
            sql += " GROUP BY idTalent ) groupets";
            sql += " ON ts.idTalent = groupets.idTalent AND ts.idSerie = groupets.maxSerie";
            sql += " ORDER BY ts.nom ASC";
            idConnect.CommandText = sql;
            reader = idConnect.ExecuteReader();
            while (reader.Read())
            {
                Talent itTalent = new Talent();
                itTalent.Id = reader.GetInt32(0);
                itTalent.Nom = reader.GetString(1);
                itTalent.Description = reader.GetString(2);
                itTalent.Astuce = reader.GetString(3);
                itTalent.Terrain = reader.GetString(4);
                itTalent.Immunite = reader.GetString(5);
                itTalent.NomSD = reader.GetString(6);
                result.Add(itTalent);
            }
            reader.Close();
            idConnect.Dispose();
            this.FermerConnection();

            return result;
        }

        public List<String> getTalentResistances(List<int> lesIds)
        {
            List<String> result = new List<string>();
            foreach (int itId in lesIds)
            {
                String resistance = this.cache_get_resistance_talent(itId);
                if (resistance != "") result.Add(resistance);
            }
            return result;
        }

        #endregion

        #region Forme

        public Pokemon getFormeInfos(int unIdForme)
        {
            return this.getFormeInfos(unIdForme, XarypApp.getApp().SelectedSerieJeu);
        }
        public Pokemon getFormeInfos(int unIdForme, int idSerie)
        {
            //Surcouche Cache
            if (idSerie == XarypApp.getApp().SelectedSerieJeu)
            {
                Pokemon retourCache = this.cache_get_pokemon(unIdForme);
                if (retourCache != null)
                {
                    return retourCache;
                }
            }

            List<int> listeIds = new List<int>();
            listeIds.Add(unIdForme);
            List<Pokemon> lesPk = this.getFormesInfos(listeIds, idSerie);
            if (lesPk.Count == 1)
            {
                //Surcouche Cache
                if (idSerie == XarypApp.getApp().SelectedSerieJeu)
                {
                    this.cache_put_pokemon(lesPk[0]);
                }
                return lesPk[0];
            }
            return null;
        }

        public List<Pokemon> getFormesInfos(List<int> lesIds)
        {
            return this.getFormesInfos(lesIds, XarypApp.getApp().SelectedSerieJeu);
        }
        public List<Pokemon> getFormesInfos(List<int> lesIds, int idSerie)
        {
            List<Pokemon> result = new List<Pokemon>();

            if (lesIds.Count > 0)
            {
                Dictionary<int, Pokemon> tmpDic = new Dictionary<int, Pokemon>();

                //Construire la liste IN des ids
                String listeIN = "(" + String.Join(",", lesIds.ToArray()) + ")";

                //Aller chercher les infos de base des poké
                IDbCommand idConnect;
                IDataReader reader;
                this.OuvrirConnection();
                idConnect = this._connection.CreateCommand();
                //String sql = "SELECT pkm.PokedexNational, pkm.Nom, f.Nom, f.ImageMini, f.id, f.Taille, f.Image, f.Poids, f.Couleur, f.Genre, f.pasEclosion, f.NomSD, f.Denomination FROM Pokemon pkm, Forme f WHERE pkm.PokedexNational=f.idPokemon AND f.idSerie <= " + idSerie + " AND id IN " + listeIN + " ORDER BY pkm.PokedexNational ASC, f.id ASC";
                String sql = "SELECT pkm.PokedexNational, pkm.Nom, f.Nom, f.ImageMini, f.id, f.Taille, f.Image, f.Poids, f.Couleur, f.Genre, f.pasEclosion, f.NomSD, f.Denomination FROM Pokemon pkm, Forme f, Forme_Serie fs WHERE pkm.PokedexNational=f.idPokemon AND f.id = fs.idForme AND fs.idSerieMin <= " + idSerie + " AND fs.idSerieMax >= " + idSerie + " AND id IN " + listeIN + " ORDER BY pkm.PokedexNational ASC, f.id ASC";
                idConnect.CommandText = sql;
                reader = idConnect.ExecuteReader();
                while (reader.Read())
                {
                    Pokemon tmpPokemon = new Pokemon();
                    tmpPokemon.IdForme = reader.GetInt32(4);
                    tmpPokemon.IdNational = reader.GetInt32(0);
                    tmpPokemon.Nom = reader.GetString(1);
                    tmpPokemon.NomForme = reader.GetString(2);
                    tmpPokemon.Image = reader.GetString(6);
                    tmpPokemon.ImageMini = reader.GetString(3);
                    tmpPokemon.Poids = reader.GetDouble(5);
                    tmpPokemon.Taille = reader.GetDouble(7);
                    tmpPokemon.Couleur = reader.GetString(8);
                    tmpPokemon.Genre = reader.GetInt32(9);
                    tmpPokemon.PasAvantEclosion = reader.GetInt32(10);
                    tmpPokemon.NomSD = reader.GetString(11);
                    tmpPokemon.Denomination = reader.GetString(12);
                    tmpDic.Add(tmpPokemon.IdForme, tmpPokemon);
                }
                reader.Close();

                //Aller chercher les types
                sql = "SELECT ft.idForme,ft.idType1,ft.idType2,ft.idSerie";
                sql += " FROM Forme_Type ft";
                sql += " INNER JOIN (";
                sql += "SELECT idForme, MAX(idSerie) AS maxSerie";
                sql += " FROM Forme_Type";
                sql += " WHERE idSerie <= " + idSerie.ToString();
                sql += " AND idForme IN " + listeIN;
                sql += " GROUP BY idForme ) groupeft";
                sql += " ON ft.idForme = groupeft.idForme AND ft.idSerie = groupeft.maxSerie";

                idConnect.CommandText = sql;
                reader = idConnect.ExecuteReader();
                while (reader.Read())
                {
                    if (tmpDic.ContainsKey(reader.GetInt32(0)))
                    {
                        Pokemon tmpPokemon = tmpDic[reader.GetInt32(0)];
                        tmpPokemon.Type1 = reader.GetInt16(1);
                        tmpPokemon.Type2 = reader.GetInt16(2);
                    }
                }
                reader.Close();


                //Aller chercher les BS
                sql = "SELECT fb.idForme,fb.bsPV,fb.bsAttaque,fb.bsDefense,fb.bsAttSpe,fb.bsDefSpe,fb.bsVitesse,fb.evPV,fb.evAttaque,fb.evDefense,fb.evAttSpe,fb.evDefSpe,fb.evVitesse, fb.idSerie";
                sql += " FROM Forme_BS fb";
                sql += " INNER JOIN (";
                sql += "SELECT idForme, MAX(idSerie) AS maxSerie";
                sql += " FROM Forme_BS";
                sql += " WHERE idSerie <= " + idSerie.ToString();
                sql += " AND idForme IN " + listeIN;
                sql += " GROUP BY idForme ) groupefb";
                sql += " ON fb.idForme = groupefb.idForme AND fb.idSerie = groupefb.maxSerie";

                idConnect.CommandText = sql;
                reader = idConnect.ExecuteReader();
                while (reader.Read())
                {
                    if (tmpDic.ContainsKey(reader.GetInt32(0)))
                    {
                        Pokemon tmpPokemon = tmpDic[reader.GetInt32(0)];
                        tmpPokemon.BsPV = reader.GetInt32(1);
                        tmpPokemon.BsAttaque = reader.GetInt32(2);
                        tmpPokemon.BsDefense = reader.GetInt32(3);
                        tmpPokemon.BsAttSpe = reader.GetInt32(4);
                        tmpPokemon.BsDefSpe = reader.GetInt32(5);
                        tmpPokemon.BsVitesse = reader.GetInt32(6);
                        tmpPokemon.EvPV = reader.GetInt32(7);
                        tmpPokemon.EvAttaque = reader.GetInt32(8);
                        tmpPokemon.EvDefense = reader.GetInt32(9);
                        tmpPokemon.EvAttSpe = reader.GetInt32(10);
                        tmpPokemon.EvDefSpe = reader.GetInt32(11);
                        tmpPokemon.EvVitesse = reader.GetInt32(12);
                    }
                }
                reader.Close();
                idConnect.Dispose();
                this.FermerConnection();

                //Constituer la liste résultat
                foreach (Pokemon it in tmpDic.Values)
                {
                    result.Add(it);
                }

                //Aller chercher les Tiers
                result = BDTiers.OBTENIRINSTANCE().getTiersForFormesByLignee(result, 1);
            }
            return result;
        }

        #endregion

        #region moteur de recherche v2

        public List<Dictionary<String, String>> getPokemonsSearch2(int idSerie, String conditionF, String conditionFT, String conditionT, List<String> conditionC, String conditionG, Dictionary<int, String> resistances, String conditionBS, String conditionLoc)
        {
            List<Dictionary<String, String>> result = new List<Dictionary<string, string>>();
            Dictionary<int, Dictionary<String, String>> tmpResult = new Dictionary<int, Dictionary<string, string>>();
            IDbCommand idConnect;
            IDataReader reader;
            this.OuvrirConnection();
            idConnect = this._connection.CreateCommand();
            String sql = "SELECT pkm.PokedexNational, pkm.Nom, f.Nom, f.ImageMini, f.id, f.Taille FROM Pokemon pkm, Forme f WHERE pkm.PokedexNational=f.idPokemon AND f.idSerie <= " + idSerie + conditionF + " ORDER BY pkm.PokedexNational ASC, f.id ASC";
            idConnect.CommandText = sql;
            reader = idConnect.ExecuteReader();
            String tmpStrId = "(";
            bool first = true;
            while (reader.Read())
            {
                Dictionary<String, String> itPokemon = new Dictionary<string, string>();
                itPokemon.Add("numero", reader.GetInt32(0).ToString());
                itPokemon.Add("nom", reader.GetString(1));
                itPokemon.Add("nomForme", reader.GetString(2));
                itPokemon.Add("imgForme", reader.GetString(3));
                itPokemon.Add("type1", "1");
                itPokemon.Add("type2", "0");
                itPokemon.Add("idForme", reader.GetInt16(4).ToString());
                itPokemon.Add("poids", reader.GetDouble(5).ToString());
                tmpResult.Add(reader.GetInt16(4), itPokemon);
                if (!first) tmpStrId = tmpStrId + ",";
                tmpStrId = tmpStrId + reader.GetInt16(4);
                first = false;
            }
            tmpStrId = tmpStrId + ")";
            reader.Close();

            if (tmpStrId != "()")
            {
                sql = "SELECT ft.idForme,ft.idType1,ft.idType2,ft.idSerie";
                sql += " FROM Forme_Type ft";
                sql += " INNER JOIN (";
                sql += "SELECT idForme, MAX(idSerie) AS maxSerie";
                sql += " FROM Forme_Type";
                sql += " WHERE idSerie <= " + idSerie.ToString();
                sql += " AND idForme IN " + tmpStrId;
                sql += " GROUP BY idForme ) groupeft";
                sql += " ON ft.idForme = groupeft.idForme AND ft.idSerie = groupeft.maxSerie" + conditionFT;

                idConnect.CommandText = sql;
                reader = idConnect.ExecuteReader();
                Dictionary<int, Dictionary<string, string>> tmptmpResult = new Dictionary<int, Dictionary<string, string>>();
                while (reader.Read())
                {
                    Dictionary<string, string> itTypes = new Dictionary<string, string>();
                    itTypes.Add("type1", reader.GetInt16(1).ToString());
                    itTypes.Add("type2", reader.GetInt16(2).ToString());
                    tmptmpResult.Add(reader.GetInt32(0), itTypes);
                }
                reader.Close();

                tmpStrId = "(";
                first = true;
                Dictionary<int, Dictionary<String, String>> tmpResult2 = new Dictionary<int, Dictionary<string, string>>();
                foreach (int itKey in tmpResult.Keys)
                {
                    if (tmptmpResult.ContainsKey(itKey))
                    {
                        Dictionary<String, String> itPokemon = tmpResult[itKey];
                        Dictionary<String, String> itTypes = tmptmpResult[itKey];
                        itPokemon["type1"] = itTypes["type1"];
                        itPokemon["type2"] = itTypes["type2"];
                        tmpResult2.Add(itKey, itPokemon);
                        if (!first) tmpStrId = tmpStrId + ",";
                        tmpStrId = tmpStrId + itKey;
                        first = false;
                    }
                }
                tmpStrId = tmpStrId + ")";
                tmpResult = tmpResult2;
            }

            if (tmpStrId != "()" && conditionT != "")
            {
                sql = "SELECT idForme, MAX(idSerie) AS maxSerie";
                sql += " FROM Forme_Talent";
                sql += " WHERE idSerie <= " + idSerie.ToString();
                sql += " AND idForme IN " + tmpStrId + conditionT;
                sql += " GROUP BY idForme";

                idConnect.CommandText = sql;
                reader = idConnect.ExecuteReader();
                Dictionary<int, Dictionary<string, string>> tmptmpResult = new Dictionary<int, Dictionary<string, string>>();
                while (reader.Read())
                {
                    Dictionary<string, string> itTypes = new Dictionary<string, string>();
                    itTypes.Add("présent", "oui");
                    tmptmpResult.Add(reader.GetInt32(0), itTypes);
                }
                reader.Close();

                Dictionary<int, Dictionary<String, String>> tmpResult2 = new Dictionary<int, Dictionary<string, string>>();
                tmpStrId = "(";
                first = true;
                foreach (int itKey in tmpResult.Keys)
                {
                    if (tmptmpResult.ContainsKey(itKey))
                    {
                        Dictionary<String, String> itPokemon = tmpResult[itKey];
                        tmpResult2.Add(itKey, itPokemon);
                        if (!first) tmpStrId = tmpStrId + ",";
                        tmpStrId = tmpStrId + itKey;
                        first = false;
                    }
                }
                tmpStrId = tmpStrId + ")";
                tmpResult = tmpResult2;
            }

            foreach (String itConditionC in conditionC)
            {
                if (tmpStrId != "()")
                {
                    sql = "SELECT DISTINCT idForme";
                    sql += " FROM Forme_Attaque";
                    sql += " WHERE idSerie = " + idSerie.ToString();
                    sql += " AND idForme IN " + tmpStrId + itConditionC;

                    idConnect.CommandText = sql;
                    reader = idConnect.ExecuteReader();
                    Dictionary<int, Dictionary<string, string>> tmptmpResult = new Dictionary<int, Dictionary<string, string>>();
                    while (reader.Read())
                    {
                        Dictionary<string, string> itTypes = new Dictionary<string, string>();
                        itTypes.Add("présent", "oui");
                        tmptmpResult.Add(reader.GetInt32(0), itTypes);
                    }
                    reader.Close();

                    Dictionary<int, Dictionary<String, String>> tmpResult2 = new Dictionary<int, Dictionary<string, string>>();
                    tmpStrId = "(";
                    first = true;
                    foreach (int itKey in tmpResult.Keys)
                    {
                        if (tmptmpResult.ContainsKey(itKey))
                        {
                            Dictionary<String, String> itPokemon = tmpResult[itKey];
                            tmpResult2.Add(itKey, itPokemon);
                            if (!first) tmpStrId = tmpStrId + ",";
                            tmpStrId = tmpStrId + itKey;
                            first = false;
                        }
                    }
                    tmpStrId = tmpStrId + ")";
                    tmpResult = tmpResult2;
                }
            }

            if (tmpStrId != "()" && conditionG != "")
            {
                sql = "SELECT idForme, MAX(idSerie) AS maxSerie";
                sql += " FROM Forme_GroupeOeuf";
                sql += " WHERE idSerie <= " + idSerie.ToString();
                sql += " AND idForme IN " + tmpStrId + conditionG;
                sql += " GROUP BY idForme";

                idConnect.CommandText = sql;
                reader = idConnect.ExecuteReader();
                Dictionary<int, Dictionary<string, string>> tmptmpResult = new Dictionary<int, Dictionary<string, string>>();
                while (reader.Read())
                {
                    Dictionary<string, string> itTypes = new Dictionary<string, string>();
                    itTypes.Add("présent", "oui");
                    tmptmpResult.Add(reader.GetInt32(0), itTypes);
                }
                reader.Close();

                Dictionary<int, Dictionary<String, String>> tmpResult2 = new Dictionary<int, Dictionary<string, string>>();
                tmpStrId = "(";
                first = true;
                foreach (int itKey in tmpResult.Keys)
                {
                    if (tmptmpResult.ContainsKey(itKey))
                    {
                        Dictionary<String, String> itPokemon = tmpResult[itKey];
                        tmpResult2.Add(itKey, itPokemon);
                        if (!first) tmpStrId = tmpStrId + ",";
                        tmpStrId = tmpStrId + itKey;
                        first = false;
                    }
                }
                tmpStrId = tmpStrId + ")";
                tmpResult = tmpResult2;
            }

            if (tmpStrId != "()" && conditionLoc != "")
            {
                sql = "SELECT fl.idForme";
                sql += " FROM Forme_Localisation fl, Localisation l";
                sql += " WHERE fl.idLocalisation = l.id";
                sql += " AND fl.idForme IN " + tmpStrId + conditionLoc;
                sql += " GROUP BY fl.idForme";

                idConnect.CommandText = sql;
                reader = idConnect.ExecuteReader();
                Dictionary<int, Dictionary<string, string>> tmptmpResult = new Dictionary<int, Dictionary<string, string>>();
                while (reader.Read())
                {
                    Dictionary<string, string> itTypes = new Dictionary<string, string>();
                    itTypes.Add("présent", "oui");
                    tmptmpResult.Add(reader.GetInt32(0), itTypes);
                }
                reader.Close();

                Dictionary<int, Dictionary<String, String>> tmpResult2 = new Dictionary<int, Dictionary<string, string>>();
                tmpStrId = "(";
                first = true;
                foreach (int itKey in tmpResult.Keys)
                {
                    if (tmptmpResult.ContainsKey(itKey))
                    {
                        Dictionary<String, String> itPokemon = tmpResult[itKey];
                        tmpResult2.Add(itKey, itPokemon);
                        if (!first) tmpStrId = tmpStrId + ",";
                        tmpStrId = tmpStrId + itKey;
                        first = false;
                    }
                }
                tmpStrId = tmpStrId + ")";
                tmpResult = tmpResult2;
            }

            if (tmpStrId != "()")
            {
                //Aller chercher les BS pour chaque pokemon du resultat (pour les tris)
                sql = "SELECT fb.idForme,fb.bsPV,fb.bsAttaque,fb.bsDefense,fb.bsAttSpe,fb.bsDefSpe,fb.bsVitesse,fb.idSerie";
                sql += " FROM Forme_BS fb";
                sql += " INNER JOIN (";
                sql += "SELECT idForme, MAX(idSerie) AS maxSerie";
                sql += " FROM Forme_BS";
                sql += " WHERE idSerie <= " + idSerie.ToString();
                sql += " AND idForme IN " + tmpStrId;
                sql += " GROUP BY idForme ) groupefb";
                sql += " ON fb.idForme = groupefb.idForme AND fb.idSerie = groupefb.maxSerie" + conditionBS;

                idConnect.CommandText = sql;
                reader = idConnect.ExecuteReader();
                Dictionary<int, Dictionary<string, string>> tmpResultBS = new Dictionary<int, Dictionary<string, string>>();
                while (reader.Read())
                {
                    Dictionary<String, String> itPokemon = tmpResult[reader.GetInt32(0)];
                    itPokemon["bsPV"] = reader.GetInt32(1).ToString();
                    itPokemon["bsAttaque"] = reader.GetInt32(2).ToString();
                    itPokemon["bsDefense"] = reader.GetInt32(3).ToString();
                    itPokemon["bsAttSpe"] = reader.GetInt32(4).ToString();
                    itPokemon["bsDefSpe"] = reader.GetInt32(5).ToString();
                    itPokemon["bsVitesse"] = reader.GetInt32(6).ToString();
                    tmpResultBS.Add(reader.GetInt32(0), itPokemon);
                }
                reader.Close();

                tmpResult = tmpResultBS;
            }

            //Tri sur les résistances
            if (resistances.Count != 0)
            {
                Dictionary<int, Dictionary<string, string>> tmpResultResist = new Dictionary<int, Dictionary<string, string>>();
                foreach (int itKey in tmpResult.Keys)
                {
                    Dictionary<String, String> tmpInfoPkm = tmpResult[itKey];
                    int tmpType1 = Int16.Parse(tmpInfoPkm["type1"]);
                    int tmpType2 = Int16.Parse(tmpInfoPkm["type2"]);

                    bool itsOk = true;
                    foreach (int itType in resistances.Keys)
                    {
                        double effetType = 1;
                        effetType = effetType * BDPkmn.OBTENIRINSTANCE().applySensibility(itType, tmpType1);
                        if (tmpType2 != 0) effetType = effetType * BDPkmn.OBTENIRINSTANCE().applySensibility(itType, tmpType2);

                        if (resistances[itType].Equals("x2")) itsOk = (itsOk && (effetType > 1));
                        if (resistances[itType].Equals("1/2")) itsOk = (itsOk && (effetType < 1));
                        if (resistances[itType].Equals("imu")) itsOk = (itsOk && (effetType == 0));
                    }

                    if (itsOk) tmpResultResist.Add(itKey, tmpInfoPkm);
                }

                tmpResult = tmpResultResist;
            }

            foreach (int itKey in tmpResult.Keys)
            {
                result.Add(tmpResult[itKey]);
            }

            idConnect.Dispose();
            this.FermerConnection();

            return result;
        }

        #endregion

        #region moteur de recherche v3

        public List<int> getAllFormeIds()
        {
            return this.getAllFormeIds(XarypApp.getApp().SelectedSerieJeu);
        }
        public List<int> getAllFormeIds(int idSerie)
        {
            List<int> result = new List<int>();

            IDbCommand idConnect;
            IDataReader reader;
            this.OuvrirConnection();
            idConnect = this._connection.CreateCommand();
            //String sql = "SELECT id FROM Forme WHERE idSerie <= " + idSerie.ToString();
            String sql = "SELECT idForme FROM Forme_Serie WHERE idSerieMin <= " + idSerie.ToString() + " AND idSerieMax >= " + idSerie.ToString();
            idConnect.CommandText = sql;
            reader = idConnect.ExecuteReader();
            while (reader.Read())
            {
                result.Add(reader.GetInt32(0));
            }
            reader.Close();
            idConnect.Dispose();
            this.FermerConnection();

            return result;
        }

        public List<int> getAllCapaciteIds()
        {
            return this.getAllCapaciteIds(XarypApp.getApp().SelectedSerieJeu);
        }
        public List<int> getAllCapaciteIds(int idSerie)
        {
            List<int> result = new List<int>();

            IDbCommand idConnect;
            IDataReader reader;
            this.OuvrirConnection();
            idConnect = this._connection.CreateCommand();
            String sql = "SELECT ts.idAttaque";
            sql += " FROM Attaque_Serie ts";
            sql += " INNER JOIN (";
            sql += "SELECT idAttaque, MAX(idSerie) AS maxSerie";
            sql += " FROM Attaque_Serie";
            sql += " WHERE idSerie <= " + idSerie.ToString();
            sql += " GROUP BY idAttaque ) groupets";
            sql += " ON ts.idAttaque = groupets.idAttaque AND ts.idSerie = groupets.maxSerie";
            idConnect.CommandText = sql;
            reader = idConnect.ExecuteReader();
            while (reader.Read())
            {
                result.Add(reader.GetInt32(0));
            }
            reader.Close();
            idConnect.Dispose();
            this.FermerConnection();

            return result;
        }

        public List<int> getAllTalentIds()
        {
            return this.getAllTalentIds(XarypApp.getApp().SelectedSerieJeu);
        }
        public List<int> getAllTalentIds(int idSerie)
        {
            List<int> result = new List<int>();

            IDbCommand idConnect;
            IDataReader reader;
            this.OuvrirConnection();
            idConnect = this._connection.CreateCommand();
            String sql = "SELECT ts.idTalent";
            sql += " FROM Talent_Serie ts";
            sql += " INNER JOIN (";
            sql += "SELECT idTalent, MAX(idSerie) AS maxSerie";
            sql += " FROM Talent_Serie";
            sql += " WHERE idSerie <= " + idSerie.ToString();
            sql += " GROUP BY idTalent ) groupets";
            sql += " ON ts.idTalent = groupets.idTalent AND ts.idSerie = groupets.maxSerie";
            sql += " ORDER BY ts.nom ASC";
            idConnect.CommandText = sql;
            reader = idConnect.ExecuteReader();
            while (reader.Read())
            {
                result.Add(reader.GetInt32(0));
            }
            reader.Close();
            idConnect.Dispose();
            this.FermerConnection();

            return result;
        }

        public List<int> getAllObjetIds()
        {
            return this.getAllObjetIds(XarypApp.getApp().SelectedSerieJeu);
        }
        public List<int> getAllObjetIds(int idSerie)
        {
            List<int> result = new List<int>();

            IDbCommand idConnect;
            IDataReader reader;
            this.OuvrirConnection();
            idConnect = this._connection.CreateCommand();
            String sql = "SELECT os.idObjet";
            sql += " FROM Objet_Serie os";
            sql += " INNER JOIN (";
            sql += "SELECT idObjet, MAX(idSerie) AS maxSerie";
            sql += " FROM Objet_Serie";
            sql += " WHERE idSerie <= " + idSerie.ToString();
            sql += " GROUP BY idObjet ) groupeos";
            sql += " ON os.idObjet = groupeos.idObjet AND os.idSerie = groupeos.maxSerie";
            sql += " ORDER BY os.nom ASC";
            idConnect.CommandText = sql;
            reader = idConnect.ExecuteReader();
            while (reader.Read())
            {
                result.Add(reader.GetInt32(0));
            }
            reader.Close();
            idConnect.Dispose();
            this.FermerConnection();

            return result;
        }

        public List<int> getObjetsSearch3(List<int> lesIds, string condition)
        {
            return this.getObjetsSearch3(lesIds, condition, XarypApp.getApp().SelectedSerieJeu);
        }
        public List<int> getObjetsSearch3(List<int> lesIds, string condition, int idSerie)
        {
            return this.getObjetsSearch3(lesIds, condition, idSerie, tables.Objet);
        }

        public List<int> getObjetsSearch3(List<int> lesIds, string condition, int idSerie, int table)
        {
            //On construit la liste des Id
            List<int> result = new List<int>();
            String listeIN = "(" + String.Join(",", lesIds.ToArray()) + ")";

            IDbCommand idConnect;
            IDataReader reader;
            this.OuvrirConnection();
            idConnect = this._connection.CreateCommand();
            String sql = "";
            switch(table)
            {
                case tables.Objet:
                {
                    sql = "SELECT t.idObjet";
                    sql += " FROM Objet_Serie t";
                    sql += " INNER JOIN (";
                    sql += "SELECT idObjet, MAX(idSerie) AS maxSerie";
                    sql += " FROM Objet_Serie";
                    sql += " WHERE idObjet IN " + listeIN + " AND idSerie <= " + idSerie.ToString();
                    sql += " GROUP BY idObjet ) groupeos";
                    sql += " ON t.idObjet = groupeos.idObjet AND t.idSerie = groupeos.maxSerie" + (condition.Length > 0 ? " AND " + condition : "");
                    sql += " ORDER BY t.nom ASC";
                    break;
                }
                case tables.Localisation:
                {
                    sql = "SELECT DISTINCT fl.idObjet ";
                    sql += "FROM Forme_Localisation fl, Localisation l ";
                    sql += "WHERE fl.idObjet>0 AND fl.idLocalisation=l.id AND l.idSerie=" + idSerie + (condition.Length > 0 ? " AND (" + condition + ")": "");
                    break;
                }
            }
            idConnect.CommandText = sql;
            reader = idConnect.ExecuteReader();
            while (reader.Read())
            {
                result.Add(reader.GetInt32(0));
            }
            reader.Close();
            idConnect.Dispose();
            this.FermerConnection();

            return result;
        }

        public List<int> getCapacitesSearch3(List<int> lesIds, string condition)
        {
            return this.getCapacitesSearch3(lesIds, condition, XarypApp.getApp().SelectedSerieJeu);
        }
        public List<int> getCapacitesSearch3(List<int> lesIds, string condition, int idSerie)
        {
            //On construit la liste des Id
            List<int> result = new List<int>();
            String listeIN = "(" + String.Join(",", lesIds.ToArray()) + ")";

            IDbCommand idConnect;
            IDataReader reader;
            this.OuvrirConnection();
            idConnect = this._connection.CreateCommand();

            String sql = "SELECT t.idAttaque";
            sql += " FROM Attaque_Serie t";
            sql += " INNER JOIN (";
            sql += "SELECT idAttaque, MAX(idSerie) AS maxSerie";
            sql += " FROM Attaque_Serie";
            sql += " WHERE idAttaque IN " + listeIN + " AND idSerie <= " + idSerie.ToString();
            sql += " GROUP BY idAttaque ) groupets";
            sql += " ON t.idAttaque = groupets.idAttaque AND t.idSerie = groupets.maxSerie" + (condition.Length > 0 ? " AND (" + condition  + ")": "");
            idConnect.CommandText = sql;
            reader = idConnect.ExecuteReader();
            while (reader.Read())
            {
                result.Add(reader.GetInt32(0));
            }
            reader.Close();
            idConnect.Dispose();
            this.FermerConnection();

            return result;
        }

        public List<int> getPokemonsSearch3(List<int> lesIds, string condition)
        {
            return this.getPokemonsSearch3(lesIds, condition, tables.Forme);
        }
        public List<int> getPokemonsSearch3(List<int> lesIds, string condition, int table)
        {
            return this.getPokemonsSearch3(lesIds, condition, table, XarypApp.getApp().SelectedSerieJeu);
        }
        public List<int> getPokemonsSearch3(List<int> lesIds, string condition, int table, int idSerie)
        {
            //On construit la liste des Id
            List<int> result = new List<int>();
            if (lesIds.Count > 0)
            {
                String listeIN = "(" + String.Join(",", lesIds.ToArray()) + ")";

                IDbCommand idConnect;
                IDataReader reader;
                this.OuvrirConnection();
                idConnect = this._connection.CreateCommand();

                //Distinction des cas
                String sql = "";
                switch (table)
                {
                    case tables.Forme:
                    {
                        sql = "SELECT t.id FROM Forme t WHERE t.id IN " + listeIN + (condition.Length > 0 ? " AND " + condition : "");
                        break;
                    }
                    case tables.Type:
                    {
                        sql = "SELECT t.idForme";
                        sql += " FROM Forme_Type t";
                        sql += " INNER JOIN (";
                        sql += "SELECT idForme, MAX(idSerie) AS maxSerie";
                        sql += " FROM Forme_Type";
                        sql += " WHERE idSerie <= " + idSerie.ToString();
                        sql += " AND idForme IN " + listeIN;
                        sql += " GROUP BY idForme ) groupeft";
                        sql += " ON t.idForme = groupeft.idForme AND t.idSerie = groupeft.maxSerie" + (condition.Length > 0 ? " AND " + condition : "");
                        break;
                    }
                    case tables.BS:
                    {
                        sql = "SELECT t.idForme";
                        sql += " FROM Forme_BS t";
                        sql += " INNER JOIN (";
                        sql += "SELECT idForme, MAX(idSerie) AS maxSerie";
                        sql += " FROM Forme_BS";
                        sql += " WHERE idSerie <= " + idSerie.ToString();
                        sql += " AND idForme IN " + listeIN;
                        sql += " GROUP BY idForme ) groupefb";
                        sql += " ON t.idForme = groupefb.idForme AND t.idSerie = groupefb.maxSerie" + (condition.Length > 0 ? " AND " + condition : "");
                        break;
                    }
                    case tables.Capacite:
                    {
                        sql = "SELECT DISTINCT t.idForme";
                        sql += " FROM Forme_Attaque t";
                        sql += " WHERE t.idSerie = " + idSerie.ToString();
                        sql += " AND t.idForme IN " + listeIN + (condition.Length > 0 ? " AND " + condition : "");
                        break;
                    }
                    case tables.Localisation:
                    {
                        sql = "SELECT DISTINCT t.idForme";
                        sql += " FROM Forme_Localisation t, Localisation l";
                        sql += " WHERE t.idLocalisation = l.id";
                        sql += " AND l.idSerie = " + idSerie.ToString() + " AND t.idForme IN " + listeIN + (condition.Length > 0 ? " AND " + condition : "");
                        break;
                    }
                    case tables.Talent:
                    {
                        sql = "SELECT t.idForme, MAX(t.idSerie) AS maxSerie";
                        sql += " FROM Forme_Talent t";
                        sql += " WHERE t.idSerie <= " + idSerie.ToString();
                        sql += " AND t.idForme IN " + listeIN + (condition.Length > 0 ? " AND " + condition : "");
                        sql += " GROUP BY t.idForme";
                        break;
                    }
                    case tables.GroupeOeuf:
                    {
                        sql = "SELECT t.idForme, MAX(t.idSerie) AS maxSerie";
                        sql += " FROM Forme_GroupeOeuf t";
                        sql += " WHERE t.idSerie <= " + idSerie.ToString();
                        sql += " AND t.idForme IN " + listeIN + (condition.Length > 0 ? " AND " + condition : "");
                        sql += " GROUP BY idForme";
                        break;
                    }
                    case tables.Pokedex:
                    {
                        sql = "SELECT f.id";
                        sql += " FROM Pokemon_Pokedex t, Forme f";
                        sql += " WHERE t.idPokemon = f.idPokemon AND f.id IN " + listeIN + (condition.Length > 0 ? " AND " + condition : "");
                        break;
                    }
                }
                idConnect.CommandText = sql;
                reader = idConnect.ExecuteReader();
                while (reader.Read())
                {
                    result.Add(reader.GetInt32(0));
                }
                reader.Close();
                idConnect.Dispose();
                this.FermerConnection();
            }
            return result;
        }

        public static class tables
        {
            public const int Forme = 1;
            public const int Type = 2;
            public const int BS = 3;
            public const int Capacite = 4;
            public const int Localisation = 5;
            public const int Talent = 6;
            public const int GroupeOeuf = 7;
            public const int Pokedex = 8;
            public const int Evolution = 9;
            public const int Objet = 10;
        }

        public List<int> getTalentsSearch3(List<int> lesIds, string condition)
        {
            return this.getTalentsSearch3(lesIds, condition, XarypApp.getApp().SelectedSerieJeu);
        }
        public List<int> getTalentsSearch3(List<int> lesIds, string condition, int idSerie)
        {
            List<int> result = new List<int>();

            IDbCommand idConnect;
            IDataReader reader;
            this.OuvrirConnection();
            idConnect = this._connection.CreateCommand();
            String sql = "SELECT t.idTalent";
            sql += " FROM Talent_Serie t";
            sql += " INNER JOIN (";
            sql += "SELECT idTalent, MAX(idSerie) AS maxSerie";
            sql += " FROM Talent_Serie";
            sql += " WHERE idSerie <= " + idSerie.ToString();
            sql += " GROUP BY idTalent ) groupets";
            sql += " ON t.idTalent = groupets.idTalent AND t.idSerie = groupets.maxSerie" + (condition.Length > 0 ? " AND " + condition : "");
            sql += " ORDER BY t.nom ASC";
            idConnect.CommandText = sql;
            reader = idConnect.ExecuteReader();
            while (reader.Read())
            {
                result.Add(reader.GetInt32(0));
            }
            reader.Close();
            idConnect.Dispose();
            this.FermerConnection();

            return result;
        }
        #endregion

        #region Cache

        static private int max_cache_forme = 9;

        private void hardCache()
        {
            this.cache_fill_effet_capacite();
        }

        public void gameChanged()
        {
            this._cacheForme.Clear();
            this.cache_fill_resistance_talent();
        }

        private Dictionary<int, CapaciteEffet> _cacheEffetCapacite = new Dictionary<int, CapaciteEffet>();
        private void cache_fill_effet_capacite()
        {
            this._cacheEffetCapacite.Clear();
            int idSerie = XarypApp.getApp().SelectedSerieJeu;

            IDbCommand idConnect;
            IDataReader reader;
            this.OuvrirConnection();
            idConnect = this._connection.CreateCommand();
            String sql = "SELECT id,Nom,Ordre,SousEffet FROM Attaque_Effet ORDER BY Ordre ASC";
            idConnect.CommandText = sql;
            reader = idConnect.ExecuteReader();
            while (reader.Read())
            {
                CapaciteEffet tmpEffet = new CapaciteEffet();
                tmpEffet.Id = reader.GetInt16(0);
                tmpEffet.Nom = reader.GetString(1);
                tmpEffet.Ordre = reader.GetInt16(2);
                String tmpSousEffet = reader.GetString(3);
                if (!"".Equals(tmpSousEffet)) foreach (String itSousEffet in tmpSousEffet.Split(';')) tmpEffet.AddSousEffet(Int16.Parse(itSousEffet));

                this._cacheEffetCapacite.Add(reader.GetInt32(0), tmpEffet);
            }
            reader.Close();
            idConnect.Dispose();
            this.FermerConnection();
        }

        private CapaciteEffet cache_get_effet_capacite(int idEffet)
        {
            CapaciteEffet result = null;
            if (this._cacheEffetCapacite.ContainsKey(idEffet)) result = this._cacheEffetCapacite[idEffet];
            return result;
        }

        private Dictionary<int, String> _cacheResistanceTalent = new Dictionary<int, string>();
        private void cache_fill_resistance_talent()
        {
            this._cacheResistanceTalent.Clear();
            int idSerie = XarypApp.getApp().SelectedSerieJeu;

            IDbCommand idConnect;
            IDataReader reader;
            this.OuvrirConnection();
            idConnect = this._connection.CreateCommand();
            String sql = "SELECT ts.idTalent, ts.immunite";
            sql += " FROM Talent_Serie ts";
            sql += " INNER JOIN (";
            sql += "SELECT idTalent, MAX(idSerie) AS maxSerie";
            sql += " FROM Talent_Serie";
            sql += " WHERE idSerie <= " + idSerie.ToString();
            sql += " GROUP BY idTalent ) groupets";
            sql += " ON ts.idTalent = groupets.idTalent AND ts.idSerie = groupets.maxSerie AND ts.immunite != ''";
            idConnect.CommandText = sql;
            reader = idConnect.ExecuteReader();
            while (reader.Read())
            {
                this._cacheResistanceTalent.Add(reader.GetInt32(0), reader.GetString(1));
            }
            reader.Close();
            idConnect.Dispose();
            this.FermerConnection();
        }

        private String cache_get_resistance_talent(int idTalent)
        {
            String result = "";
            if (this._cacheResistanceTalent.ContainsKey(idTalent)) result = this._cacheResistanceTalent[idTalent];
            return result;
        }

        private Dictionary<int, Pokemon> _cacheForme = new Dictionary<int, Pokemon>();
        private void cache_put_pokemon(Pokemon lePoke)
        {
            int idForme = lePoke.IdForme;
            if (this._cacheForme.ContainsKey(idForme)) return;

            if (this._cacheForme.Count > BDPkmn.max_cache_forme) this._cacheForme.Remove(this._cacheForme.Keys.GetEnumerator().Current);

            this._cacheForme.Add(idForme, lePoke);
        }

        private Pokemon cache_get_pokemon(int idForme)
        {
            Pokemon result = null;

            if (this._cacheForme.ContainsKey(idForme)) result = this._cacheForme[idForme];

            return result;
        }

        #endregion
    }
}
