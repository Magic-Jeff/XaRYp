using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using System.Drawing;
using Xaryp.Classes;

namespace Xaryp
{
    public interface intModule
    {
        int getVersion();
        String getNom();
        String getDescription();
        String getUrl();
        String getCopyright();
        Bitmap getImage();
        String getMAJXml();
        String getMAJChangelog();
        String getMAJDll();
        List<String> getOngletsFichePokemon();
        Bitmap getImageOngletFichePokemon(String nomOnglet);
        Panel getPanelOngletFichePokemon(String nomOnglet, Pokemon infoPokemon);
        List<String> getOngletsFicheEquipe();
        Bitmap getImageOngletFicheEquipe(String nomOnglet);
        Panel getPanelOngletFicheEquipe(String nomOnglet, Equipe infoEquipe);
        void refreshPanelOngletFicheEquipe(String nomOnglet, Equipe infoEquipe);
        List<String> getItemsMenuPrincipal();
        Bitmap getImageItemMenuPrincipal(String nomItem);
        intFrmXaryp getFormItemMenuPrincipal(String nomItem);
        List<intPiece> getNewPieces(int mode);
    }
}
