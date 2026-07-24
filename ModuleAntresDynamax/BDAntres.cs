using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using Xaryp;
using Xaryp.Classes;

namespace ModuleAntresDynamax
{
    class BDAntres
    {
        #region Singleton

        private static BDAntres _INSTANCE = null;

        public static BDAntres OBTENIRINSTANCE()
        {
            if (BDAntres._INSTANCE == null)
            {
                try
                {
                    BDAntres._INSTANCE = new BDAntres();
                }
                finally { }
            }
            return BDAntres._INSTANCE;
        }

        private BDAntres()
        {
            //Tentative de connection
            String connectionString = @"Data Source=" + Outils.getExecutablePath() + "\\Antres.sqlite;version=3;";
            this._connection = new SQLiteConnection(connectionString);

        }
        #endregion

        #region Connection

        private SQLiteConnection _connection;

        private bool _isConnected = false;

        private void OuvrirConnection()
        {
            while (_isConnected)
            {
            }
            this._isConnected = true;
            this._connection.Open();
        }

        private void FermerConnection()
        {
            this._connection.Close();
            this._isConnected = false;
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

        #region Antres

        public Antre getAntre(int id)
        {
            Antre result = null;

            List<int> lesIds = new List<int>();
            lesIds.Add(id);

            List<Antre> lesAntres = this.getAntres(lesIds);

            if (lesAntres.Count == 1)
            {
                result = lesAntres[0];
            }

            return result;
        }
        public List<Antre> getAntres()
        {
            return this.getAntres(null);
        }

        public List<Antre> getAntres(List<int> lesIds)
        {
            List<Antre> result = new List<Antre>();

            String sql = "SELECT id,idLocalisation,phrase,position FROM Antres";
            if (lesIds != null)
            {
                sql += " WHERE id IN (" + String.Join(",",lesIds.ToArray()) + ")";
            }

            IDbCommand idConnect;
            IDataReader reader;
            this.OuvrirConnection();
            idConnect = this._connection.CreateCommand();

            idConnect.CommandText = sql;
            reader = idConnect.ExecuteReader();
            while (reader.Read())
            {
                Antre itAntre = new Antre();
                itAntre.id = reader.GetInt32(0);
                itAntre.idLocalisation = reader.GetInt32(1);
                itAntre.phraseLocalisation = reader.GetString(2);
                itAntre.position = reader.GetString(3);
                result.Add(itAntre);
            }

            reader.Close();
            idConnect.Dispose();
            this.FermerConnection();

            return result;
        }

        public Dictionary<int,int> getEtoilesForBadge(int id)
        {
            Dictionary<int, int> result = new Dictionary<int, int>();

            String sql = "SELECT etoile,prc FROM Badges_Etoiles WHERE badge=" + id + " ORDER BY etoile DESC";
            

            IDbCommand idConnect;
            IDataReader reader;
            this.OuvrirConnection();
            idConnect = this._connection.CreateCommand();

            idConnect.CommandText = sql;
            reader = idConnect.ExecuteReader();
            while (reader.Read())
            {
                result.Add(reader.GetInt32(0),reader.GetInt32(1));
            }

            reader.Close();
            idConnect.Dispose();
            this.FermerConnection();

            return result;
        }

        #endregion

    }

    class Antre
    {
        public int id;
        public int idLocalisation;
        public String phraseLocalisation;
        public String position;

        public int getX() { return int.Parse(position.Split(';')[0]); }
        public int getY() { return int.Parse(position.Split(';')[1]); }
        public Bitmap getImage() { return Outils.getBitmapFromString("_" + idLocalisation + "_" + id,ImagesAntresDynamax.ResourceManager); }
    }
}
