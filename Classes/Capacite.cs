using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Xaryp.Classes
{
    public class Capacite
    {
        public class Champ
        {
            public static String getStr(int id)
            {
                switch (id)
                {
                    case STAB: return "STAB";
                    case Apprentissage: return "Apprentissage";
                    case Nom: return "Nom";
                    case Type: return "Type";
                    case Genre: return "Genre";
                    case Puissance: return "Puis.";
                    case Precision: return "Préc.";
                    case Description: return "Description";
                    case Priorité: return "Priorité";
                }
                return "";
            }
            public static int getTaille(int id)
            {
                switch (id)
                {
                    case STAB: return 50;
                    case Apprentissage: return 120;
                    case Nom: return 180;
                    case Type: return 40;
                    case Genre: return 40;
                    case Puissance: return 50;
                    case Precision: return 50;
                    case Description: return 450;
                    case Priorité: return 50;
                }
                return 0;
            }

            public const int STAB = -2;
            public const int Apprentissage = -1;
            public const int Nom = 0;
            public const int Type = 1;
            public const int Genre = 2;
            public const int Puissance = 3;
            public const int Precision = 4;
            public const int Description = 5;
            public const int Priorité = 6;
            public const int maxId = 6;
        }

        private int _id;
        public int Id { get { return this._id; } set { this._id = value; } }

        private int _type;
        public int Type { get { return this._type; } set { this._type = value; } }

        private int _genre;
        public int Genre { get { return this._genre; } set { this._genre = value; } }

        private int _puissance;
        public int Puissance { get { return this._puissance; } set { this._puissance = value; } }

        public int STAB
        {
            get
            {
                if (this.PkmAssocie == null || this.Puissance == 0) return this.Puissance;
                bool is_stab = (this.Type == this.PkmAssocie.Type1 || this.Type == this.PkmAssocie.Type2);
                if (!is_stab) return this.Puissance;
                return Convert.ToInt32(this.Puissance * 1.5);
            }
        }

        private int _precision;
        public int Precision { get { return this._precision; } set { this._precision = value; } }

        private int _pp;
        public int PP { get { return this._pp; } set { this._pp = value; } }
        public int PPMax { get { return (this._pp == 1 ? 1 : this._pp / 5 * 8); } }

        private int _priorite;
        public int Priorite { get { return this._priorite; } set { this._priorite = value; } }

        private List<int> _effetSup = new List<int>();
        public List<int> EffetSup { get { return this._effetSup; } }
        public void ajouterEffetSup(int id)
        {
            this._effetSup.Add(id);
        }

        private List<int> _effets = new List<int>();
        public List<int> Effets { get { return this._effets; } }
        public void ajouterEffet(int id)
        {
            this._effets.Add(id);
        }

        private int _chanceEffetSup;
        public int ChanceEffetSup { get { return this._chanceEffetSup; } set { this._chanceEffetSup = value; } }

        private String _nom;
        public String Nom { get { return this._nom; } set { this._nom = value; } }

        private String _nomSD;
        public String NomSD { get { return this._nomSD; } set { this._nomSD = value; } }

        private String _description;
        public String Description { get { return this._description; } set { this._description = value; } }

        private String _descriptionLongue;
        public String DescriptionLongue { get { return this._descriptionLongue; } set { this._descriptionLongue = value; } }

        private String _categorie;
        public String Categorie { get { return this._categorie; } set { this._categorie = value; } }

        private int _typeApprentissage = 0;
        public int TypeApprentissage { get { return this._typeApprentissage; } set { this._typeApprentissage = value; } }

        private String _dataApprentissage = "";
        private int _dataApprentissageSSEvo = 0;
        private int _dataApprentissageSSerie = 0;
        public String DataApprentissage { get { return this._dataApprentissage; } set { this.fillDataApprentissage(value); } }
        public int DataApprentissageSSEvo { get { return this._dataApprentissageSSEvo; } }
        public int DataApprentissageSSerie { get { return this._dataApprentissageSSerie; } }

        private Pokemon _pkmAssocie = null;
        public Pokemon PkmAssocie { get { return this._pkmAssocie; } set { this._pkmAssocie = value; } }

        private List<CapaciteZ> _sesCapaZ = new List<CapaciteZ>();
        public List<CapaciteZ> CapacitesZ { get { return this._sesCapaZ; } set { this._sesCapaZ = value; } }
        public void associerCapaZ(CapaciteZ laCapa)
        {
            laCapa.Capacite = this;
            this._sesCapaZ.Add(laCapa);
        }

        public override string ToString()
        {
            return this.Nom;
        }

        private void fillDataApprentissage(String datas)
        {
            int pospipe = datas.IndexOf('|');
            int possc = datas.IndexOf(';');

            if (pospipe != -1 && possc != -1 && pospipe > possc)
            {
                String[] itSplit1 = datas.Split('|');
                String[] itSplit2 = itSplit1[0].Split(';');
                datas = itSplit2[1] + "|" + itSplit2[0] + ";" + itSplit1[1];
            }

            if (pospipe != -1)
            {
                String[] itSplit = datas.Split('|');
                this._dataApprentissageSSerie = Int16.Parse(itSplit[0]);
                datas = itSplit[1];
            }

            if (possc != -1)
            {
                String[] itSplit = datas.Split(';');
                this._dataApprentissageSSEvo = Int16.Parse(itSplit[0]);
                datas = itSplit[1];
            }

            this._dataApprentissage = datas;
        }

        public class Tri : Comparer<Capacite>
        {
            List<KeyValuePair<int, bool>> _sesTris = new List<KeyValuePair<int, bool>>();
            public void setTris(List<KeyValuePair<int, bool>> lesTris)
            {
                this._sesTris = lesTris;
            }
            public override int Compare(Capacite x, Capacite y)
            {
                int retour = 0;

                foreach (KeyValuePair<int, bool> itTri in this._sesTris)
                {
                    switch (itTri.Key)
                    {
                        case Capacite.Champ.Nom:
                            {
                                retour = x.Nom.CompareTo(y.Nom);
                                break;
                            }
                        case Capacite.Champ.Type:
                            {
                                retour = x.Type - y.Type;
                                break;
                            }
                        case Capacite.Champ.Genre:
                            {
                                retour = x.Genre - y.Genre;
                                break;
                            }
                        case Capacite.Champ.Puissance:
                            {
                                retour = x.Puissance - y.Puissance;
                                break;
                            }
                        case Capacite.Champ.STAB:
                            {
                                retour = x.STAB - y.STAB;
                                break;
                            }
                        case Capacite.Champ.Precision:
                            {
                                retour = x.Precision - y.Precision;
                                break;
                            }
                        case Capacite.Champ.Description:
                            {
                                retour = x.Description.CompareTo(y.Description);
                                break;
                            }
                        case Capacite.Champ.Apprentissage:
                            {
                                retour = x.TypeApprentissage - y.TypeApprentissage;
                                if (retour == 0) retour = x.DataApprentissage.CompareTo(y.DataApprentissage);
                                break;
                            }
                        case Capacite.Champ.Priorité:
                            {
                                retour = x.Priorite - y.Priorite;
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

    public class CapaciteZ
    {
        private Capacite _saCapa = null;
        public Capacite Capacite { get { return this._saCapa; } set { this._saCapa = value; } }

        private int _idObjet;
        public int IdObjet { get { return this._idObjet; } set { this._idObjet = value; } }
        public Objet Objet { get { return BDPkmn.OBTENIRINSTANCE().getObjetInfos(this._idObjet); } set { this._idObjet = value.Id; } }

        private String _nom;
        public String Nom { get { return this._nom; } set { this._nom = value; } }

        private int _puissance;
        public int Puissance { get { return this._puissance; } set { this._puissance = value; } }

        private String _effet;
        public String Effet { get { return this._effet; } set { this._effet = value; } }
    }

    public class CapaciteEffet
    {
        private int _id;
        public int Id {  get { return this._id; } set { this._id = value; } }

        private String _nom;
        public String Nom { get { return this._nom; } set { this._nom = value; } }

        private int _ordre;
        public int Ordre { get { return this._ordre; } set { this._ordre = value; } }

        private List<int> _sousEffets = new List<int>();
        public void AddSousEffet(CapaciteEffet lEffet)
        {
            this.AddSousEffet(lEffet.Id);
        }

        public void AddSousEffet(int idEffet)
        {
            this._sousEffets.Add(idEffet);
        }

        public bool APourSousEffet(CapaciteEffet lEffet)
        {
            return this.APourSousEffet(lEffet.Id);
        }

        public bool APourSousEffet(int idEffet)
        {
            return this._sousEffets.Contains(idEffet);
        }

        public override string ToString()
        {
            return this.Nom;
        }
    }
}

