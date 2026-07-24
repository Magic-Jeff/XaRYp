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
using ModuleEmnoria;

namespace ModulePuzzle
{
    public class Emnoria : intModule
    {
        private static string _frmPrincipale = "TEST?";

        public string getCopyright()
        {
            return "Megasoft 2019";
        }

        public string getDescription()
        {
            return "Jeu en ligne Emnoria";
        }

        public intFrmXaryp getFormItemMenuPrincipal(string nomItem)
        {
            if (nomItem == Emnoria._frmPrincipale) return new ModuleEmnoria.Forms.FrmEmnoria();
            return null;
        }

        public Bitmap getImage()
        {
            return ImagesEmnoria.menu_emnoria;
        }

        public Bitmap getImageItemMenuPrincipal(string nomItem)
        {
            if (nomItem == Emnoria._frmPrincipale) return ImagesEmnoria.menu_emnoria;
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
            List<String> laListe = new List<string>();
            laListe.Add(Emnoria._frmPrincipale);
            return laListe;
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
            return "Emnoria";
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
            return "www.rescyou.fr";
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
