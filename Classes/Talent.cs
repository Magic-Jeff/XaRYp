using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Xaryp.Classes
{
    public class Talent
    {
        public class Champ
        {
            public static String getStr(int id)
            {
                switch (id)
                {
                    case Nom: return "Nom";
                    case Description: return "Description";
                    case Terrain: return "Effet hors combat";
                    case Immunite: return "Effet sur types";
                }
                return "";
            }
            public static int getTaille(int id)
            {
                switch (id)
                {
                    case Nom: return 180;
                    case Description: return 150;
                    case Terrain: return 150;
                    case Immunite: return 150;
                }
                return 0;
            }

            public const int Nom = 0;
            public const int Description = 1;
            public const int Terrain = 2;
            public const int Immunite = 3;
            public const int maxId = 3;
        }

        private int _id;
        public int Id { get { return this._id; } set { this._id = value; } }

        private String _nom;
        public String Nom { get { return this._nom; } set { this._nom = value; } }

        private String _nomSD;
        public String NomSD { get { return this._nomSD; } set { this._nomSD = value; } }

        private String _description;
        public String Description { get { return this._description; } set { this._description = value; } }

        private String _astuce;
        public String Astuce { get { return this._astuce; } set { this._astuce = value; } }

        private String _terrain;
        public String Terrain { get { return this._terrain; } set { this._terrain = value; } }

        private String _immunite;
        public String Immunite { get { return this._immunite; } set { this._immunite = value; } }

        public override string ToString()
        {
            return this.Nom;
        }
        public class Tri : Comparer<Talent>
        {
            List<KeyValuePair<int, bool>> _sesTris = new List<KeyValuePair<int, bool>>();
            public void setTris(List<KeyValuePair<int, bool>> lesTris)
            {
                this._sesTris = lesTris;
            }
            public override int Compare(Talent x, Talent y)
            {
                int retour = 0;

                foreach (KeyValuePair<int, bool> itTri in this._sesTris)
                {
                    switch (itTri.Key)
                    {
                        case Talent.Champ.Nom:
                        {
                            retour = x.Nom.CompareTo(y.Nom);
                            break;
                        }
                        case Talent.Champ.Description:
                        {
                            retour = x.Description.CompareTo(y.Description);
                            break;
                        }
                        case Talent.Champ.Terrain:
                        {
                            retour = x.Terrain.CompareTo(y.Terrain);
                            break;
                        }
                        case Talent.Champ.Immunite:
                        {
                            retour = x.Immunite.CompareTo(y.Immunite);
                            break;
                        }
                    }

                    if (itTri.Value) retour = -retour;
                    if (retour != 0) break;
                }

                return retour;
            }
        }
    }
}
