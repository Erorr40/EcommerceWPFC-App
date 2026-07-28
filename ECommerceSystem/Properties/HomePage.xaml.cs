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
using System.Data.Entity;
using System.Windows.Navigation;
namespace ECommerceSystem.Properties
{
    /// <summary>
    /// Interaction logic for HomePage.xaml
    /// </summary>
    public partial class HomePage : Page
    {
        ECommerceDBEntities context = new ECommerceDBEntities();
        Product selectedproduct;
        public HomePage()
        {
            InitializeComponent();
            loadproducts();
        }



        private void loadproducts()
        {
            dgproducts.ItemsSource = context.Products.ToList();
        }
        private void searchclick(object sender, RoutedEventArgs e)
        {
            dgproducts.ItemsSource=context.Products.Where(s=>s.Name.Contains(txtSearch.Text)).ToList();

        }

        private void Viewdetailsclick(object sender, RoutedEventArgs e)
        {
            selectedproduct = dgproducts.SelectedItem as Product;

            if (selectedproduct == null)
            {
                MessageBox.Show("Select a product first");
                return;
            }

            NavigationService.Navigate(new viewDetails(selectedproduct));
        }

        private void dgproducts_selection(object sender, SelectionChangedEventArgs e)
        {
            if (dgproducts.SelectedItem == null)
            {
                return;
            }
            selectedproduct= dgproducts.SelectedItem as Product;
            txtID.Text = selectedproduct.Id.ToString();
            
        }



        private void removeclick(object sender, RoutedEventArgs e)
        {
            if (selectedproduct == null)
            {
                return;
            }
            context.Products.Remove(selectedproduct);
            context.SaveChanges();
            loadproducts();
            MessageBox.Show("deleted");

        }
    }
}
