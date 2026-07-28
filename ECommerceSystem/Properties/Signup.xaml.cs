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
    /// Interaction logic for Signup.xaml
    /// </summary>
    public partial class Signup : Page
    {
        ECommerceDBEntities context=new ECommerceDBEntities();
        User user=new User();
        public Signup()
        {
            InitializeComponent();
        }

        private void signupclick(object sender, RoutedEventArgs e)
        {
            string username=txtFullName.Text.Trim();
            string password=txtPassword.Password.Trim();
            string confirm=txtConfirm.Password.Trim();
            string email=txtEmail.Text.Trim();


            if (username == "")
            {
                MessageBox.Show("enter usename");
            }

            if (password == "")
            {
                MessageBox.Show("enter password");
            }

            if (confirm == "")
            {
                MessageBox.Show("enter confirm password");
            }
            if (email == "")
            {
                MessageBox.Show("enter email");
            }


            if (user == null)
            {
                return;
            }

            if (password != confirm)
            {
                MessageBox.Show("password not same");

            }
            user.Email = email;
            user.FullName = username;
            user.Password= password;
            user.Role = "Customer";
            

            context.Users.Add(user);
            context.SaveChanges();
            MessageBox.Show("Done");
            NavigationService.Navigate(new HomePage());

        }


        private void loginclick(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Login());
        }
    }
}
