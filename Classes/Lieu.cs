using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Xaryp.Classes
{
    public class Lieu
    {
        private int _id;
        public int IdLieu { get { return this._id; } set { this._id = value; } }

        private String _nom;
        public String Nom { get { return this._nom; } set { this._nom = value; } }

        private String _polygone;
        public String Polygone { get { return this._polygone; } set { this._polygone = value; } }

        private String _emplacement;
        public String Emplacement { get { return this._emplacement; } set { this._emplacement = value; } }

        private bool _selection = false;
        public bool Selection { get { return this._selection; } set { this._selection = value; } }

        private bool _localiser = false;
        public bool Localiser { get { return this._localiser; } set { this._localiser = value; } }

        private Label _labelLie = null;
        public Label LabelLie { get { return this._labelLie; } set { this._labelLie = value; } }

        private int _ordreAffichage;
        public int OrdreAffichage { get { return this._ordreAffichage; } set { this._ordreAffichage = value; } }

        private int _prioriteAffichage;
        public int PrioriteAffichage { get { return this._prioriteAffichage; } set { this._prioriteAffichage = value; } }

        private int _zone;
        public int Zone { get { return this._zone; } set { this._zone = value; } }

        public override string ToString()
        {
            String result = this.Nom;
            #if DEBUG
                result = this.IdLieu.ToString() + " - " + this.OrdreAffichage.ToString() + " - " + this.Nom;
            #endif
            return result;
        }

        public class tri : Comparer<Lieu>
        {
            #region IComparer<objPokemon> Membres

            public override int Compare(Lieu x, Lieu y)
            {
                int result = 0;
                result = x.OrdreAffichage - y.OrdreAffichage;
                if (result == 0) result = x.Nom.CompareTo(y.Nom);
                return result;
            }

            #endregion
        }

        public class triPriorite : Comparer<Lieu>
        {
            #region IComparer<objPokemon> Membres

            public override int Compare(Lieu x, Lieu y)
            {
                int result = 0;
                result = x.PrioriteAffichage - y.PrioriteAffichage;
                if (result == 0) result = x.Nom.CompareTo(y.Nom);
                return result;
            }

            #endregion
        }
    }
}
