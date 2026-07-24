using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Xaryp.Classes
{
    public class Pokedex
    {
        private int _idPokedex = 0;
        public int Id { get { return this._idPokedex; } set { this._idPokedex = value; } }

        private String _nomPokedex = "National";
        public String Nom { get { return this._nomPokedex; } set { this._nomPokedex = value; } }

        public override string ToString()
        {
            return this.Nom;
        }
    }
}
