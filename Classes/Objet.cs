using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;

namespace Xaryp.Classes
{
    public class Objet
    {
        public class Champ
        {
            public static String getStr(int id)
            {
                switch (id)
                {
                    case Nom: return "Nom";
                    case Categorie: return "Catégorie";
                    case Description: return "Description";
                }
                return "";
            }
            public static int getTaille(int id)
            {
                switch (id)
                {
                    case Nom: return 180;
                    case Categorie: return 160;
                    case Description: return 340;
                }
                return 0;
            }

            public const int Nom = 0;
            public const int Categorie = 1;
            public const int Description = 2;
            public const int maxId = 2;
        }

        private int _id;
        public int Id { get { return this._id; } set { this._id = value; } }

        private String _nom;
        public String Nom { get { return this._nom; } set { this._nom = value; } }

        private String _nomSD;
        public String NomSD { get { return this._nomSD; } set { this._nomSD = value; } }

        private String _image;
        public String Image { get { return this._image; } set { this._image = value; } }
        public Bitmap ImageBmp { get { return Outils.getBitmapFromString(this._image, ImagesObjets.ResourceManager); } }

        private String _categories;
        public String Categories { get { return this._categories; } set { this._categories = value; } }

        private String _description;
        public String Description { get { return this._description; } set { this._description = value; } }

        public override string ToString()
        {
            return this.Nom;
        }
        public class Tri : Comparer<Objet>
        {
            List<KeyValuePair<int, bool>> _sesTris = new List<KeyValuePair<int, bool>>();
            public void setTris(List<KeyValuePair<int, bool>> lesTris)
            {
                this._sesTris = lesTris;
            }
            public override int Compare(Objet x, Objet y)
            {
                int retour = 0;

                foreach (KeyValuePair<int, bool> itTri in this._sesTris)
                {
                    switch (itTri.Key)
                    {
                        case Objet.Champ.Nom:
                            {
                                retour = x.Nom.CompareTo(y.Nom);
                                break;
                            }
                        case Objet.Champ.Categorie:
                            {
                                retour = x.Categories.CompareTo(y.Categories);
                                break;
                            }
                        case Objet.Champ.Description:
                            {
                                retour = x.Description.CompareTo(y.Description);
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
