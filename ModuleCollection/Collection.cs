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
using ModuleCollection;

namespace ModuleCollection
{
    public class Collection : intModule
    {
        public string getCopyright()
        {
            return "Megasoft 2020";
        }

        public string getDescription()
        {
            return "Gestion de collection et des restes d'élevage";
        }

        public intFrmXaryp getFormItemMenuPrincipal(string nomItem)
        {
            return null;
        }

        public Bitmap getImage()
        {
            return ImagesCollection.Menu;
        }

        public Bitmap getImageItemMenuPrincipal(string nomItem)
        {
            if ("Collection".Equals(nomItem)) return ImagesCollection.Menu;
            if ("Restes".Equals(nomItem)) return ImagesCollection.Menu2;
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
            List<string> result = new List<string>();
            result.Add("Collection");
            result.Add("Restes");
            return result;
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
            return result;
        }

        public string getNom()
        {
            return "Collection";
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
            return "";
        }

        public int getVersion()
        {
            return 1000;
        }

        public void refreshPanelOngletFicheEquipe(string nomOnglet, Equipe infoEquipe)
        {
            
        }
    }
}
