using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SenacStore.UI.Navigation
{
    public interface ICrudNavigator
    {
        void Abrir(UserControl controle);
        void Voltar();
    }
}
