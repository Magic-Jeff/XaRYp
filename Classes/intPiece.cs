using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Xaryp.Classes
{
    public interface intPiece
    {
        String getCategory();
        int getId();
        void toggleHaut();
        void toggleBas();
        List<int> applySql(List<int> laListe);
        void gameChanged();

        String saveToString();

        void loadFromString(String save, int version);

        intPiece duplicate();
        event EventHandler CrossClick;
        event EventHandler Change;
    }
}
