using MailClient.Services;
using MailKit;
using MimeKit;
using System.IO;
using System.Windows;

namespace MailClient
{
    public partial class MainWindow : Window
    {
        MailClient.Services.MailService service = new();
        List<IMailFolder> foldersList = new();
        List<MimeMessage> messagesList = new();

        string email;
        string password;

        public MainWindow()
        {
            InitializeComponent();

            var data = File.ReadAllText("acc.txt").Split('|');
            email = data[0];
            password = data[1];

            service.Connect(email, password);

            foldersList = service.GetFolders();
            folders.ItemsSource = foldersList.Select(f => f.Name);
        }

        private void Folders_Changed(object sender, RoutedEventArgs e)
        {
            if (folders.SelectedIndex < 0) return;

            messagesList = service.GetMessages(foldersList[folders.SelectedIndex]);
            messages.ItemsSource = messagesList.Select(m => m.Subject);
        }

        private void Messages_Changed(object sender, RoutedEventArgs e)
        {
            if (messages.SelectedIndex < 0) return;

            var m = messagesList[messages.SelectedIndex];

            contentBox.Text =
                $"From: {m.From}\n" +
                $"Subject: {m.Subject}\n\n" +
                m.TextBody;
        }

        private void Send_Click(object sender, RoutedEventArgs e)
        {
            service.Send(email, password,
                "test@gmail.com",
                "Test",
                "Hello from app");

            MessageBox.Show("Sent");
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (folders.SelectedIndex < 0) return;

            service.DeleteLast(foldersList[folders.SelectedIndex]);
            MessageBox.Show("Deleted last message");
        }
    }
}