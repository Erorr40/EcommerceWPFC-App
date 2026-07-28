using System;
using System.Collections.Generic;
using System.Data.Entity;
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
    /// Interaction logic for viewDetails.xaml
    /// </summary>
    public partial class viewDetails : Page
    {

        ECommerceDBEntities context1=new ECommerceDBEntities();
        Product selectedproduct;

        public viewDetails(Product product)
        {
            InitializeComponent();
            selectedproduct = product;
            txtprice.Text = selectedproduct.Price.ToString();
            txtQuantity.Text = selectedproduct.Quantity.ToString();
            txtDescription.Text = selectedproduct.Description;
            txtCategory.Text = selectedproduct.Category;
            txtname.Text = selectedproduct.Name;
            txtProductID.Text = selectedproduct.Id.ToString();
        }

        private void Updateclick(object sender, RoutedEventArgs e)
        {
            int id = int.Parse(txtProductID.Text);

            Product p = context1.Products.FirstOrDefault(s => s.Id == id);

            if (p == null)
            {
                MessageBox.Show("Product not found");
                return;
            }

            p.Name = txtname.Text;
            p.Category = txtCategory.Text;
            p.Description = txtDescription.Text;
            p.Quantity = int.Parse(txtQuantity.Text);
            p.Price = decimal.Parse(txtprice.Text);

            context1.SaveChanges();

            MessageBox.Show("Updated");
        }

        private void reloadclick(object sender, RoutedEventArgs e)
        {
            int id = int.Parse(txtProductID.Text);

            selectedproduct = context1.Products.FirstOrDefault(s => s.Id == id);
        }
    }
}
