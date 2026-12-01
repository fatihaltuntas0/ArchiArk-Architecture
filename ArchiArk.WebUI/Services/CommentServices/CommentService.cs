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
        public async Task ReplyAsync(ReplyCommentDto dto)
        {
            var response = await client.PostAsJsonAsync("comments/reply", dto);
            await response.ReadResultAsync();
        }

        public async Task<int> GetUnreadCountAsync()
        {
            try
            {
                var response = await client.GetAsync("comments/unread-count");
                var result = await response.ReadBodyAsync<int>();
                return result.IsFailure ? 0 : result.Data;
            }
            catch (Exception) { return 0; }
        }

        public async Task<BaseResult<object>> MarkAllReadAsync()
        {
            var response = await client.PutAsync("comments/mark-all-read", null);
            return await response.ReadResultAsync();
        }

        // Public comments of a news (top-level with replies, no Email)
        public async Task<BaseResult<List<ResultPublicCommentDto>>> GetByNewsAsync(Guid newsId)
        {
            var response = await client.GetAsync($"comments/by-news/{newsId}");
            return await response.ReadBodyAsync<List<ResultPublicCommentDto>>();
        }
    }
}
