using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Xaryp.Classes
{
    public class Lignee
    {
        private int _id;
        public int Id { get { return this._id; } set { this._id = value; } }

        private bool _progressive;
        public bool Progressive { get { return this._progressive; } set { this._progressive = value; } }

        private String _nom;
        public String Nom { get { return this._nom; } set { this._nom = value; } }

        private String _ecole;
        public String Ecole { get { return this._ecole; } set { this._ecole = value; } }

        private List<Tier> _tiers = null;
        public List<Tier> Tiers
        {
            get
            {
                if (this._tiers == null)
                {
                    this._tiers = BDTiers.OBTENIRINSTANCE().getTiersByLignee(this, false);
                }
                return this._tiers;
            }
        }

        public override string ToString()
        {
            return this.Nom;
        }
    }

    public class Tier
    {
        private int _id;
        public int Id { get { return this._id; } set { this._id = value; } }

        private String _nom;
        public String Nom { get { return this._nom; } set { this._nom = value; } }

        private String _sigle;
        public String Sigle { get { return this._sigle; } set { this._sigle = value; } }

        private int _ordre;
        public int Ordre { get { return this._ordre; } set { this._ordre = value; } }

        private bool _jouable;
        public bool Jouable { get { return this._jouable; } set { this._jouable = value; } }

        private Lignee _lignee;
        public Lignee Lignee { get { return this._lignee; } set { this._lignee = value; } }

        public override string ToString()
        {
            return this.Nom;
        }
    }
}
