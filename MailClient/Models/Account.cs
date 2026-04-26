using System.Text;

namespace MailClient.Models
{
    public class Account
    {
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";

        public string Encrypt()
        {
            return Convert.ToBase64String(
                Encoding.UTF8.GetBytes(Email + "|" + Password));
        }

        public static Account Decrypt(string data)
        {
            var d = Encoding.UTF8.GetString(Convert.FromBase64String(data)).Split('|');

            return new Account
            {
                Email = d[0],
                Password = d[1]
            };
        }
    }
}