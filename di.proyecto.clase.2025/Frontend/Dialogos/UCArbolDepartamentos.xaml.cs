using di.proyecto.clase._2025.MVVM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace di.proyecto.clase._2025.Frontend.Dialogos
{
    /// <summary>
    /// Interaction logic for UCArbolDepartamentos.xaml
    /// </summary>
    public partial class UCArbolDepartamentos : UserControl
    {
        private MVDepartamentos _mvDepartamentos;
        public UCArbolDepartamentos(MVDepartamentos mVDepartamentos)
        {
            InitializeComponent();
            _mvDepartamentos = mVDepartamentos;
        }
        private async void UCArbolDepartamentos_Loaded(object sender, RoutedEventArgs e)
        {
            await _mvDepartamentos.Inicializa();
            DataContext = _mvDepartamentos;
        }
    }
}
