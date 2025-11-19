using Org.BouncyCastle.Asn1;

namespace Autho_Email.Models
{    
    public class EmailConfiguration
    {

        public string From { get; set; } = null;

        public string SwtServer { get; set; } = null;

        public int Port { get; set; }

        public string Username { get; set; } = null;

        public string Password { get; set; } = null;

    }
}
