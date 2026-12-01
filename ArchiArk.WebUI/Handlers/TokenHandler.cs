using ArchiArk.WebUI.Security;
using ArchiArk.WebUI.Services.TokenServices;
using Microsoft.AspNetCore.Authentication;
using System.Net;
using System.Net.Http.Headers;

namespace ArchiArk.WebUI.Handlers
{
    public class TokenHandler(IHttpContextAccessor httpContextAccessor, ITokenService tokenService) : DelegatingHandler
    {

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var token = tokenService.GetUserToken;

            if (!string.IsNullOrEmpty(token))
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await base.SendAsync(request, cancellationToken);

            if (!string.IsNullOrEmpty(token) && response.StatusCode == HttpStatusCode.Unauthorized)
            {
                // The token was rejected: end the session of whichever area the request came from and send the user to its login.
                var context = httpContextAccessor.HttpContext!;
                var scheme = AuthSchemes.ForPath(context.Request.Path);
                await context.SignOutAsync(scheme);
                if (scheme == AuthSchemes.Admin)
                {
                    context.Response.Redirect("/Admin/Auth/Login");
                }
                else
                {
                    // Visitors come back to the page they were on (a POST has no page of its own, so the Referer is used)
                    var back = context.Request.Method == HttpMethods.Get
                        ? context.Request.Path + context.Request.QueryString
                        : Uri.TryCreate(context.Request.Headers.Referer.ToString(), UriKind.Absolute, out var referer) && referer.Host == context.Request.Host.Host
                            ? referer.PathAndQuery
                            : "/";
                    context.Response.Redirect("/hesap/giris?returnUrl=" + Uri.EscapeDataString(back));
                }
            }

            return response;
        }
    }
}
