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
    /// Interaction logic for UCAdministracion.xaml
    /// </summary>
    public partial class UCAdministracion : UserControl
    {
        private UCArbolEspacios _ucArbolEspacios;
        private UCArbolDepartamentos _ucArbolDepartamentos;
        public UCAdministracion(UCArbolEspacios uCArbolEspacios, UCArbolDepartamentos uCArbolDepartamentos)
        {
            InitializeComponent();
            _ucArbolEspacios = uCArbolEspacios;
            _ucArbolDepartamentos = uCArbolDepartamentos;
        }

        private void btnArbolEspacios_Click(object sender, RoutedEventArgs e)
        {
            panelCentral.Children.Clear();
            panelCentral.Children.Add(_ucArbolEspacios);
        }

        private void btnAddEspacios_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnArbolDepartamentos_Click(object sender, RoutedEventArgs e)
        {
            panelCentral.Children.Clear();
            panelCentral.Children.Add(_ucArbolDepartamentos);
        }
    }
}
