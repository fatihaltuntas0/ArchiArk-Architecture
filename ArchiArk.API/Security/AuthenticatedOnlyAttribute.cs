namespace ArchiArk.API.Security
{
    // Marks an endpoint any logged-in user may call (for example a site visitor posting a comment): no panel permission is needed,
    // but anonymous requests are rejected. Without this marker an endpoint needs a catalog permission or [AllowAnonymous].
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public sealed class AuthenticatedOnlyAttribute : Attribute
    {
    }
}
