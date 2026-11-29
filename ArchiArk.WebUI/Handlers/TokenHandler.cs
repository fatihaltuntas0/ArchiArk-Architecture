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
                await httpContextAccessor.HttpContext!.SignOutAsync();
                httpContextAccessor.HttpContext.Response.Redirect("/Admin/Auth/Login");
            }

            return response;
        }
    }
}
