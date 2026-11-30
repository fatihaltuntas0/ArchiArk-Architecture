namespace ArchiArk.WebUI.Exceptions
{
    // The API could not be used: unusable/empty body or a 5xx response. Derives from InvalidOperationException
    // so existing admin code that treats it as a generic failure keeps working; the public site catches it specifically.
    public class ApiUnavailableException(string message) : InvalidOperationException(message)
    {
    }
}
