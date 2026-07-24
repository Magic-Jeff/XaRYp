using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Xaryp;
using Xaryp.Classes;
using ModuleAntresDynamax;
using System.IO;

namespace ModuleAntresDynamax
{
    public class AntresDynamax : intModule
    {
        public AntresDynamax()
        {
            String path = Outils.getExecutablePath();
            //Vérifier que la base Antres.sqlite existe
            if (File.Exists(path + "/Antres.sqlite"))
            {
                //La supprimer
                File.Delete(path + "/Antres.sqlite");
            }

            //Extraire la base des ressources
            File.WriteAllBytes(path + "/Antres.sqlite", Resources.Antres);
        }

        public string getCopyright()
        {
            return "Megasoft 2020";
        }

        public string getDescription()
        {
            return "Carte des antres dynamax et leur contenu";
        }

        public intFrmXaryp getFormItemMenuPrincipal(string nomItem)
        {
            return new frmAntres();
        }

        public Bitmap getImage()
        {
            return ImagesAntresDynamax.Menu;
        }

        public Bitmap getImageItemMenuPrincipal(string nomItem)
        {
            return ImagesAntresDynamax.Menu;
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
            result.Add("Antres Dynamax");
            return result;
        }

        public string getMAJChangelog()
        {
            return "http://res.xn--pokdex-dva.fr/majs/mod/Antres/Changelog.php";
        }

        public string getMAJDll()
        {
            return "http://res.xn--pokdex-dva.fr/majs/mod/Antres/XaRYpModuleAntresDynamax.dll";
        }

        public string getMAJXml()
        {
            return "http://res.xn--pokdex-dva.fr/majs/mod/Antres/VersionsAntres.xml";
        }

        public List<intPiece> getNewPieces(int mode)
        {
            List<intPiece> result = new List<intPiece>();
            return result;
        }

        public string getNom()
        {
            return "AntresDynamax";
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
            return "http://res.xn--pokdex-dva.fr/majs/Modules.php";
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
