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
    }
}
