using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Xaryp.Classes
{
    public class MethodeApparition
    {
        private int _id;
        public int Id { get { return this._id; } set { this._id = value; } }

        private String _nom;
        public String Nom { get { return this._nom; } set { this._nom = value; } }

        private String _image;
        public String Image { get { return this._image; } set { this._image = value; } }

    }
}
