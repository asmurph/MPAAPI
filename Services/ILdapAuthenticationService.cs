using System.DirectoryServices.Protocols;
using System.Net;

namespace MPAAPI.Services
{
    public interface ILdapAuthenticationService { bool Validate(string username, string password); }
    public class LdapAuthenticationService(IConfiguration config, ILogger<LdapAuthenticationService> logger) : ILdapAuthenticationService
    {
        public bool Validate(string username, string password)
        {
            var name = username.Trim();
            if (string.IsNullOrWhiteSpace(password) || name.Length is < 1 or > 64 || !name.All(c => char.IsAsciiLetterOrDigit(c) || c is '.' or '_' or '-')) return false;
            var host = config["Ldap:Host"] ?? throw new InvalidOperationException("Ldap:Host is missing");
            var domain = config["Ldap:Domain"] ?? throw new InvalidOperationException("Ldap:Domain is missing");
            try
            {
                using var connection = new LdapConnection(new LdapDirectoryIdentifier(host, config.GetValue("Ldap:Port", 636)), new NetworkCredential($"{name}@{domain}", password), AuthType.Basic);
                connection.SessionOptions.ProtocolVersion = 3;
                connection.SessionOptions.SecureSocketLayer = true;
                connection.Timeout = TimeSpan.FromSeconds(8);
                connection.Bind();
                return true;
            }
            catch (LdapException ex) { logger.LogWarning("LDAP bind failed (code {Code})", ex.ErrorCode); return false; }
        }
    }

}
