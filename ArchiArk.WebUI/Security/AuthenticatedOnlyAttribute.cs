namespace ArchiArk.WebUI.Security
{
    // Marks an action any logged-in user may use (for example a site visitor posting a comment): no panel permission is needed,
    // but anonymous requests are sent to the login page. It is checked even when the controller is [AllowAnonymous].
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public sealed class AuthenticatedOnlyAttribute : Attribute
    {
    }
}
