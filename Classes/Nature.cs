using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Xaryp.Classes
{
    public class Nature
    {
        private int _id;
        public int Id { get { return this._id; } }

        private String _nomFR;
        public String NomFR { get { return this._nomFR; } }

        private String _nomEN;
        public String NomEN { get { return this._nomEN; } }

        private int _modifAtt;
        public int ModifAtt { get { return this._modifAtt; } }

        private int _modifDef;
        public int ModifDef { get { return this._modifDef; } }

        private int _modifAtS;
        public int ModifAtS { get { return this._modifAtS; } }

        private int _modifDfS;
        public int ModifDfS { get { return this._modifDfS; } }

        private int _modifVit;
        public int ModifVit { get { return this._modifVit; } }

        public Nature(int unId, String unNomFR, String unNomEN, int att, int def, int ats, int dfs, int vit)
        {
            this._id = unId;
            this._nomFR = unNomFR;
            this._nomEN = unNomEN;
            this._modifAtt = att;
            this._modifDef = def;
            this._modifAtS = ats;
            this._modifDfS = dfs;
            this._modifVit = vit;
        }

        public String getModifiers()
        {
            String modifs = "";
            if (this._modifAtt == 1) modifs += "+Att / ";
            if (this._modifDef == 1) modifs += "+Def / ";
            if (this._modifAtS == 1) modifs += "+AtSp / ";
            if (this._modifDfS == 1) modifs += "+DfSp / ";
            if (this._modifVit == 1) modifs += "+Vit / ";
            if (this._modifAtt == -1) modifs += "-Att";
            if (this._modifDef == -1) modifs += "-Def";
            if (this._modifAtS == -1) modifs += "-AtSp";
            if (this._modifDfS == -1) modifs += "-DfSp";
            if (this._modifVit == -1) modifs += "-Vit";
            return modifs;
        }
        public override string ToString()
        {
            String result = this._nomFR;
            String modifs = this.getModifiers();
            if (!"".Equals(modifs)) result = result + " (" + modifs + ")";
            return result;
        }

        static public Nature getNatureDefaut()
        {
            return new Nature(1, "Assuré", "Bold", -1, 1, 0, 0, 0);
        }

        static public List<Nature> getAllNatures()
        {
            List<Nature> result = new List<Nature>();
            result.Add(Nature.getNatureDefaut());
            result.Add(new Nature(2, "Bizarre", "Quirky", 0, 0, 0, 0, 0));
            result.Add(new Nature(3, "Brave", "Brave", 1, 0, 0, 0, -1));
            result.Add(new Nature(4, "Calme", "Calm", -1, 0, 0, 1, 0));
            result.Add(new Nature(5, "Discret", "Quiet", 0, 0, 1, 0, -1));
            result.Add(new Nature(6, "Docile", "Docile", 0, 0, 0, 0, 0));
            result.Add(new Nature(7, "Doux", "Mild", 0, -1, 1, 0, 0));
            result.Add(new Nature(8, "Foufou", "Rash", 0, 0, 1, -1, 0));
            result.Add(new Nature(9, "Gentil", "Gentle", 0, -1, 0, 1, 0));
            result.Add(new Nature(10, "Hardi", "Hardy", 0, 0, 0, 0, 0));
            result.Add(new Nature(11, "Jovial", "Jolly", 0, 0, -1, 0, 1));
            result.Add(new Nature(12, "Lâche", "Lax", 0, 1, 0, -1, 0));
            result.Add(new Nature(13, "Malin", "Impish", 0, 1, -1, 0, 0));
            result.Add(new Nature(14, "Malpoli", "Sassy", 0, 0, 0, 1, -1));
            result.Add(new Nature(15, "Mauvais", "Naughty", 1, 0, 0, -1, 0));
            result.Add(new Nature(16, "Modeste", "Modest", -1, 0, 1, 0, 0));
            result.Add(new Nature(17, "Naïf", "Naive", 0, 0, 0, -1, 1));
            result.Add(new Nature(18, "Pressé", "Hasty", 0, -1, 0, 0, 1));
            result.Add(new Nature(19, "Prudent", "Careful", 0, 0, -1, 1, 0));
            result.Add(new Nature(20, "Pudique", "Bashful", 0, 0, 0, 0, 0));
            result.Add(new Nature(21, "Relax", "Relaxed", 0, 1, 0, 0, -1));
            result.Add(new Nature(22, "Rigide", "Adamant", 1, 0, -1, 0, 0));
            result.Add(new Nature(23, "Sérieux", "Serious", 0, 0, 0, 0, 0));
            result.Add(new Nature(24, "Solo", "Lonely", 1, -1, 0, 0, 0));
            result.Add(new Nature(25, "Timide", "Timid", -1, 0, 0, 0, 1));
            return result;
        }
    }


}
