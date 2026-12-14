namespace MPAAPI.Configuration;

public sealed class LdapAuthSettings
{
    public const string SectionName = "LdapAuth";

    public bool RequireAuthenticatedUser { get; set; } = true;

    public string DomainAdminsPolicyName { get; set; } = "DomainAdminsOnly";

    public string? DomainAdminsGroup { get; set; }
}