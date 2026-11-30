namespace ArchiArk.WebUI.Services
{
    // Per-request circuit breaker for the public site: after the first connectivity failure (network error or timeout)
    // later components/providers skip their API call and use their fallback instead of each waiting a full timeout.
    public class ApiHealth
    {
        public bool Failed { get; private set; }
        public void MarkFailed() => Failed = true;
    }
}
