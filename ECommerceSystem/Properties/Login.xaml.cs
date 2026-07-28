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
    /// Interaction logic for Login.xaml
    /// </summary>
    public partial class Login : Page
    {
        ECommerceDBEntities context=new ECommerceDBEntities();
        User user;
        public Login()
        {
            InitializeComponent();
        }

        private void loginupclick(object sender, RoutedEventArgs e)
        {
            string name = txtFullName.Text.Trim();
            string password=txtPassword.Password.Trim();


            if (name == "")
            {
                MessageBox.Show("enter name");
            }
            if (password == "")
            {
                MessageBox.Show("enter password");
            }

            user=context.Users.FirstOrDefault(s=>s.FullName== name&&s.Password==password);

            if (user == null)
            {
                return;
            }

            if(user.Role== "Customer")
            {
                MessageBox.Show("done");
                NavigationService.Navigate(new HomePage());
            }
            else if(user.Role== "Guest")
            {
                MessageBox.Show("done");
                NavigationService.Navigate(new Guest());
            }
        }
    }
}
