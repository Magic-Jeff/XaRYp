using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Xaryp.Classes
{
    public class Jeu
    {
        public int id;
        public int idSerie;
        public int idGeneration;
        public String nom;
        public String image;

        public static Jeu getById(int unId)
        {
            List<Jeu> resultBD = BDPkmn.OBTENIRINSTANCE().getJeux(unId);
            if (resultBD.Count == 1) return resultBD[0];
            return null;
        }

        public override string ToString()
        {
            String result = nom.Replace("Pokémon ", "");
            result = result.Replace("version ", "");
            return result;
        }
    }

    public class SerieJeu
    {
        private int _id;
        public int Id { get { return this._id; } set { this._id = value; } }

        private String _nom;
        public String Nom { get { return this._nom; } set { this._nom = value; } }

        private int _idGeneration;
        public int IdGeneration { get { return this._idGeneration; } set { this._idGeneration = value; } }

        private String _carte;
        private Boolean _carteOk;
        private String[] _zones;
        public String Carte
        {
            get
            {
                return this._carte;
            }
            set
            {
                this._carte = value;
                this._zones = value.Split(';');
                this._carteOk = (this._zones[0].Equals("1"));
                #if DEBUG
                    this._carteOk = true;
                #endif
            }
        }
        public Boolean CarteOK { get { return this._carteOk; } }

        private String _nomRegion;
        public String NomRegion { get { return this._nomRegion; } set { this._nomRegion = value; } }

        private String _sigle;
        public String Sigle { get { return this._sigle; } set { this._sigle = value; } }

        public String getZoneImg(int numero)
        {
            if (numero < 1 || numero >= _zones.Length) numero = 1;

            String result = this._zones[numero];

            if (result.Contains("|")) result = result.Split('|')[0];

            return result;
        }

        public String getZoneNom(int numero)
        {
            if (numero < 1 || numero >= _zones.Length) numero = 1;

            String result = this._zones[numero];

            if (result.Contains("|")) result = result.Split('|')[1];

            return result;
        }

        public int getNbZones()
        {
            return _zones.Length - 1;
        }
    }
}
