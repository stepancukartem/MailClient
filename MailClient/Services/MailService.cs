using MailKit.Net.Imap;
using MailKit.Net.Smtp;
using MailKit;
using MailKit.Search;
using MimeKit;

namespace MailClient.Services
{
    public class MailService
    {
        private readonly ImapClient imap = new();

        public void Connect(string email, string password)
        {
            imap.Connect("imap.gmail.com", 993, true);
            imap.Authenticate(email, password);
        }

        public List<IMailFolder> GetFolders()
        {
            return imap.GetFolders(imap.PersonalNamespaces[0]).ToList();
        }

        public List<MimeMessage> GetMessages(IMailFolder folder)
        {
            folder.Open(FolderAccess.ReadOnly);

            return folder.Search(SearchQuery.All)
                .TakeLast(10)
                .Select(id => folder.GetMessage(id))
                .ToList();
        }

        public void Send(string email, string password, string to, string subject, string text)
        {
            var msg = new MimeMessage();
            msg.From.Add(new MailboxAddress(email, email));
            msg.To.Add(new MailboxAddress(to, to));
            msg.Subject = subject;
            msg.Body = new TextPart("plain") { Text = text };

            using var smtp = new SmtpClient();
            smtp.Connect("smtp.gmail.com", 465, true);
            smtp.Authenticate(email, password);
            smtp.Send(msg);
            smtp.Disconnect(true);
        }

        public void DeleteLast(IMailFolder folder)
        {
            folder.Open(FolderAccess.ReadWrite);

            var ids = folder.Search(SearchQuery.All);
            if (ids.Count == 0) return;

            var id = ids.Last();
            folder.AddFlags(id, MessageFlags.Deleted, true);
            folder.Expunge();
        }
    }
}