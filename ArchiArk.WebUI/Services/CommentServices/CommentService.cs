using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.CommentDTOs;
using ArchiArk.WebUI.Extensions;
using ArchiArk.WebUI.Services.Base;
using ArchiArk.WebUI.Services.FileServices;

namespace ArchiArk.WebUI.Services.CommentServices
{
    public class CommentService(HttpClient client, IFileService fileService)
        : CrudService<ResultCommentDto, CreateCommentDto, UpdateCommentDto>(client, fileService, "comments"), ICommentService
    {
        // Public comments of a news (top-level with replies, no Email)
        public async Task<BaseResult<List<ResultPublicCommentDto>>> GetByNewsAsync(Guid newsId)
        {
            var response = await client.GetAsync($"comments/by-news/{newsId}");
            return await response.ReadBodyAsync<List<ResultPublicCommentDto>>();
        }
    }
}
