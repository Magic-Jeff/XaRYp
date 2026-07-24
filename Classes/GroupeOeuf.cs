using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Xaryp.Classes
{
    public class GroupeOeuf
    {
        private int _id;
        public int Id { get { return this._id; } set { this._id = value; } }

        private String _nom;
        public String Nom { get { return this._nom; } set { this._nom = value; } }

        public override string ToString()
        {
            return this.Nom;
        }
    }
}
