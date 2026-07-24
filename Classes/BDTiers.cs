using System;
using System.IO;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.Odbc;
using System.Data.SQLite;
using System.Windows.Forms;

namespace Xaryp.Classes
{
    public class BDTiers
    {
        private static bool _DEJACREE = false;

        private static BDTiers _INSTANCE = null;

        private static bool _UTILISABLE = true;

        public static void SETUTILISABLE(bool toggle)
        {
            BDTiers._UTILISABLE = toggle;
        }
        public static BDTiers OBTENIRINSTANCE()
        {
            if (BDTiers._UTILISABLE)
            {
                if (!BDTiers._DEJACREE)
                {
                    BDTiers._INSTANCE = new BDTiers();
                    BDTiers._DEJACREE = true;
                }
                return BDTiers._INSTANCE;
            }
            else
            {
                System.Windows.Forms.MessageBox.Show("Une mise à jour de la base est en cours ! Toute requête est impossible");
                Application.Exit();
                return null;
            }
        }

        private bool _estDispo = false;
        private BDTiers()
        {
            //Tentative de connection
            String executablePath = Application.ExecutablePath.Replace('/', '\\');
            String path = executablePath.Substring(0, executablePath.LastIndexOf('\\'));
            String filePath = path + "\\Tiers.sqlite";
            if (File.Exists(filePath))
            {
                String connectionString = @"Data Source=" + filePath + ";version=3;";

                this._connection = new SQLiteConnection(connectionString);
                //this._nbConnections = 0;
                this._estDispo = true;
            }
        }

        private SQLiteConnection _connection;
        //private OdbcConnection _connection;
        //private int _nbConnections;
        private bool _isConnected = false;

        private bool OuvrirConnection()
        {
            if (!this._estDispo) return false;

            while (_isConnected)
            {
            }
            this._isConnected = true;
            this._connection.Open();

            return true;
        }

        private void FermerConnection()
        {
            this._connection.Close();
            this._isConnected = false;
        }

        public IDbCommand FastRequest(String sql)
        {
            IDbCommand idConnect = null;
            if (this.OuvrirConnection())
            {
                idConnect = this._connection.CreateCommand();

                idConnect.CommandText = sql;
            }
            return idConnect;

        }
        public void closeFastRequest(IDbCommand idConnect)
        {
            idConnect.Dispose();
            this.FermerConnection();
        }

        public int getBDDVersion()
        {
            int result = 1000;
            IDbCommand idConnect;
            IDataReader reader;
            if (this.OuvrirConnection())
            {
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
            }

            return result;
        }

        public Lignee getLignee(String nomLignee)
        {
            List<Lignee> result = this.getLignees(nomLignee);
            if (result.Count > 0) return result[0];
            return null;
        }
        public List<Lignee> getLignees()
        {
            return this.getLignees("");
        }
        public List<Lignee> getLignees(String nomLignee)
        {
            List<Lignee> result = new List<Lignee>();

            IDbCommand idConnect;
            IDataReader reader;
            this.OuvrirConnection();
            idConnect = this._connection.CreateCommand();

            String sql = "SELECT l.id, l.nom, l.ecole, l.progressive FROM Lignee l " + (nomLignee.Equals("")?"":"WHERE l.nom = '" + nomLignee + "'") + "ORDER BY ecole ASC";

            idConnect.CommandText = sql;
            reader = idConnect.ExecuteReader();
            while (reader.Read())
            {
                Lignee tmpLignee = new Lignee();
                tmpLignee.Id = reader.GetInt16(0);
                tmpLignee.Nom = reader.GetString(1);
                tmpLignee.Ecole = reader.GetString(2);
                tmpLignee.Progressive = (reader.GetInt16(3) == 1);
                result.Add(tmpLignee);
            }

            reader.Close();
            idConnect.Dispose();
            this.FermerConnection();

            return result;
        }

        public List<Tier> getTiersByLignee(Lignee laLignee, bool jouable)
        {
            int intJouable = 0;
            if (jouable) intJouable = 1;
            int idLignee = laLignee.Id;

            List<Tier> result = new List<Tier>();

            IDbCommand idConnect;
            IDataReader reader;
            this.OuvrirConnection();
            idConnect = this._connection.CreateCommand();

            String sql = "SELECT t.id, t.nom, t.sigle, t.ordre, t.jouable FROM Tiers t WHERE t.idLignee = " + idLignee.ToString() + " AND t.jouable >= " + intJouable.ToString() + " ORDER BY t.ordre ASC";

            idConnect.CommandText = sql;
            reader = idConnect.ExecuteReader();
            while (reader.Read())
            {
                Tier tmpTiers = new Tier();
                tmpTiers.Id = reader.GetInt16(0);
                tmpTiers.Nom = reader.GetString(1);
                tmpTiers.Sigle = reader.GetString(2);
                tmpTiers.Ordre = reader.GetInt16(3);
                tmpTiers.Jouable = (reader.GetInt16(4) == 1);
                tmpTiers.Lignee = laLignee;
                result.Add(tmpTiers);
            }

            reader.Close();
            idConnect.Dispose();
            this.FermerConnection();

            return result;
        }

        public List<int> getFormesByTier(Tier leTier, bool inferieur ,bool superieur)
        {
            List<int> result = new List<int>();

            IDbCommand idConnect;
            IDataReader reader;
            this.OuvrirConnection();
            idConnect = this._connection.CreateCommand();

            String sql = "SELECT fl.idForme FROM Forme_Lignee fl WHERE fl.idLignee = " + leTier.Lignee.Id.ToString() + " AND fl.ordre ";
            if (!inferieur && !superieur) sql += "= " + leTier.Ordre.ToString();
            if (inferieur && !superieur) sql += ">= " + leTier.Ordre.ToString();
            if (!inferieur && superieur) sql += "<= " + leTier.Ordre.ToString();
            if (inferieur && superieur) sql += "= fl.ordre";
            idConnect.CommandText = sql;
            reader = idConnect.ExecuteReader();
            while (reader.Read())
            {
                result.Add(reader.GetInt16(0));
            }

            reader.Close();
            idConnect.Dispose();
            this.FermerConnection();

            return result;
        }

        public List<Pokemon> getTiersForFormesByLignee(List<Pokemon> lesPk, int idLignee)
        {
            List<Pokemon> result = new List<Pokemon>();
            Dictionary<int, Pokemon> tmpDic = new Dictionary<int, Pokemon>();
            String listeIN = "(";
            foreach(Pokemon itPk in lesPk)
            {
                tmpDic.Add(itPk.IdForme, itPk);
                if (listeIN.Length > 1) listeIN += ",";
                listeIN += itPk.IdForme.ToString();
            }
            listeIN += ")";

            IDbCommand idConnect;
            IDataReader reader;
            this.OuvrirConnection();
            idConnect = this._connection.CreateCommand();

            String sql = "SELECT fl.idForme, fl.ordre, t.sigle, t.nom, t.jouable FROM Forme_Lignee fl, Tiers t WHERE t.idLignee = fl.idLignee AND t.ordre = fl.ordre AND fl.idForme IN " + listeIN + " AND fl.idLignee = " + idLignee.ToString();
            idConnect.CommandText = sql;
            reader = idConnect.ExecuteReader();
            while (reader.Read())
            {
                Pokemon tmpPk = tmpDic[reader.GetInt32(0)];
                Tier tmpTier = new Tier();
                tmpTier.Ordre = reader.GetInt32(1);
                tmpTier.Sigle = reader.GetString(2);
                tmpTier.Nom = reader.GetString(3);
                tmpTier.Jouable = (reader.GetInt16(4) == 1);
                tmpPk.setTiersForLignee(tmpTier,idLignee);
            }

            reader.Close();
            idConnect.Dispose();
            this.FermerConnection();

            foreach(Pokemon itPk in tmpDic.Values)
            {
                result.Add(itPk);
            }

            return result;
        }
        public List<Dictionary<String, String>> getTiersForFormesByLignee(List<Dictionary<String, String>> lesPk, int idLignee)
        {
            List<Dictionary<String, String>> result = new List<Dictionary<string, string>>();

            //Parcourir les pokémon pour construire les ID
            String lstId = "(";
            bool first = true;
            foreach (Dictionary<String, String> infoPk in lesPk)
            {
                if (!first) lstId = lstId + ",";
                lstId = lstId + infoPk["idForme"];
                first = false;
            }
            lstId = lstId + ")";
            if (lstId.Equals("")) lstId = "(0)";

            //Aller chercher l'ordre pour chaque IdForme
            IDbCommand idConnect;
            IDataReader reader;
            this.OuvrirConnection();
            idConnect = this._connection.CreateCommand();

            Dictionary<int, int> idFormeOrdre = new Dictionary<int, int>();
            Dictionary<int, String> idOrdreSigle = new Dictionary<int, string>();
            String sql = "SELECT fl.idForme, fl.ordre, t.sigle FROM Forme_Lignee fl, Tiers t WHERE t.idLignee = fl.idLignee AND t.ordre = fl.ordre AND fl.idForme IN " + lstId + " AND fl.idLignee = " + idLignee.ToString();
            idConnect.CommandText = sql;
            reader = idConnect.ExecuteReader();
            while (reader.Read())
            {
                int ordre = reader.GetInt16(1);
                idFormeOrdre.Add(reader.GetInt16(0), ordre);
                if (!idOrdreSigle.ContainsKey(ordre)) idOrdreSigle.Add(ordre, reader.GetString(2));
            }
            reader.Close();
            idConnect.Dispose();
            this.FermerConnection();

            //Compléter les infos des pk
            foreach (Dictionary<String, String> infoPk in lesPk)
            {
                int ordre = idFormeOrdre[Int16.Parse(infoPk["idForme"])];
                infoPk.Add("tiersInt", ordre.ToString());
                infoPk.Add("tiersStr", idOrdreSigle[ordre]);
                result.Add(infoPk);
            }

            return result;
        }

        public Dictionary<String, String> getTiersForFormeByLignee(int idForme, int idLignee)
        {
            Dictionary<String, String> result = new Dictionary<string, string>();

            IDbCommand idConnect;
            IDataReader reader;
            this.OuvrirConnection();
            idConnect = this._connection.CreateCommand();

            String sql = "SELECT t.nom, t.sigle, t.ordre, t.jouable FROM Tiers t, Forme_Lignee fl WHERE fl.idLignee = t.idLignee AND fl.ordre = t.ordre AND fl.idLignee = " + idLignee.ToString() + " AND fl.idForme = " + idForme.ToString();
            idConnect.CommandText = sql;
            reader = idConnect.ExecuteReader();
            if (reader.Read())
            {
                result.Add("nom", reader.GetString(0));
                result.Add("sigle", reader.GetString(1));
                result.Add("ordre", reader.GetInt16(2).ToString());
                result.Add("jouable", reader.GetInt16(3).ToString());
            }
            else
            {
                result = null;
            }

            reader.Close();
            idConnect.Dispose();
            this.FermerConnection();

            return result;
        }

    }
}
