using di.proyecto.clase._2025.Backend.Modelos;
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
    /// Interaction logic for UCArbolEspacios.xaml
    /// </summary>
    public partial class UCArbolEspacios : UserControl
    {
        private MVEspacios _mvEspacios;
        public UCArbolEspacios(MVEspacios mVEspacios)
        {
            InitializeComponent();
            _mvEspacios = mVEspacios;
        }

        private async void UCArbolEspacios_Loaded(object sender, RoutedEventArgs e)
        {
            await _mvEspacios.Inicializa();
            DataContext = _mvEspacios;
        }

        private void treeEspacios_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (treeEspacios.SelectedItem is Espacio) 
            {
                dgArticulosPorEspacio.ItemsSource = ((Espacio)treeEspacios.SelectedItem).Articulos;
            }
        }
    }
}
