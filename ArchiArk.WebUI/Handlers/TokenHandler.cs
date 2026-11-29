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
                context.Response.Redirect(scheme == AuthSchemes.Admin ? "/Admin/Auth/Login" : "/Hesap/Giris");
            }

            return response;
        }
    }
}
