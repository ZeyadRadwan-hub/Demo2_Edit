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

namespace Demo2_Edit
{
    /// <summary>
    /// Interaction logic for Page1.xaml
    /// </summary>
    public partial class Page1 : Page
    {
        User1 us = new User1();

        public Page1()
        {
            InitializeComponent();
        }

        private void Login_Button_Click(object sender, RoutedEventArgs e)
        {
            using (TaskManagementEntities Ts = new TaskManagementEntities())
            {
                us.Name = UserName_input.Text;
                us.Password = PassWord_Input.Password;
                if (Ts.User1.Any(x => x.Name == us.Name && x.Password == us.Password))
                {
                    if (us.Role == "Employee")
                    {
                        MessageBox.Show("Login Successful");
                        NavigationService.Navigate(new Page2());
                    }
                    else if (us.Role == "Manager")
                    {
                        MessageBox.Show("Login Successful");
                        NavigationService.Navigate(new Page2());
                    }
                }
                else
                {
                    MessageBox.Show("Login Failed");
                }
            }
        }
    }
}
