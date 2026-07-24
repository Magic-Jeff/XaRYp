using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Xaryp;
using Xaryp.Classes;
using Xaryp.Composants.Pieces;

namespace ModulePuzzle
{
    public class Puzzle : intModule
    {
        public string getCopyright()
        {
            return "Megasoft 2016-2019";
        }

        public string getDescription()
        {
            return "Rajoute des pièces de recherches";
        }

        public intFrmXaryp getFormItemMenuPrincipal(string nomItem)
        {
            return null;
        }

        public Bitmap getImage()
        {
            return null;
        }

        public Bitmap getImageItemMenuPrincipal(string nomItem)
        {
            return null;
        }

        public Bitmap getImageOngletFicheEquipe(string nomOnglet)
        {
            return null;
        }

        public Bitmap getImageOngletFichePokemon(string nomOnglet)
        {
            return null;
        }

        public List<string> getItemsMenuPrincipal()
        {
            return new List<string>();
        }

        public string getMAJChangelog()
        {
            return "";
        }

        public string getMAJDll()
        {
            return "";
        }

        public string getMAJXml()
        {
            return "";
        }

        public List<intPiece> getNewPieces(int mode)
        {
            List<intPiece> result = new List<intPiece>();
            if (mode == XarypApp.ModePiece.Pokemon) result.Add(new pcPkAlola());
            return result;
        }

        public string getNom()
        {
            return "Puzzle";
        }

        public List<string> getOngletsFicheEquipe()
        {
            return new List<string>();
        }

        public List<string> getOngletsFichePokemon()
        {
            return new List<string>();
        }

        public Panel getPanelOngletFicheEquipe(string nomOnglet, Equipe infoEquipe)
        {
            return null;
        }

        public Panel getPanelOngletFichePokemon(string nomOnglet, Pokemon infoPokemon)
        {
            return null;
        }

        public string getUrl()
        {
            return null;
        }

        public int getVersion()
        {
            return 1001;
        }

        public void refreshPanelOngletFicheEquipe(string nomOnglet, Equipe infoEquipe)
        {
            
        }
    }
}
