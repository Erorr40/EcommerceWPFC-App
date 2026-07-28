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
using System.Windows.Shapes;

namespace ECommerceSystem.Properties
{
    /// <summary>
    /// Interaction logic for Role.xaml
    /// </summary>
    public partial class Role : Page
    {
        public Role()
        {
            InitializeComponent();
        }

        private void myrole(object sender, RoutedEventArgs e)
        {
            if (raguest.IsChecked == true)
            {
                NavigationService.Navigate(new Guest());
            }
            else if (racustomer.IsChecked == true)
            {
                NavigationService.Navigate(new Signup());
            }
            else
            {
                MessageBox.Show("Please select a role.");
            }
        }

        private void loginclick(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Login());
        }
    }
}
