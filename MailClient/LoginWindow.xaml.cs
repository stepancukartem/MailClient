using System.IO;
using System.Windows;

namespace MailClient
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(emailTb.Text))
            {
                MessageBox.Show("Enter email");
                return;
            }

            File.WriteAllText("acc.txt", emailTb.Text + "|" + passTb.Password);

            new MainWindow().Show();
            Close();
        }
    }
}