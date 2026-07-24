using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Xaryp.Classes
{
    public interface intFrmXaryp
    {
        void gameChanged();
        void optimalSize();
        Panel getMiniature();
        bool isUnique();
    }
}
