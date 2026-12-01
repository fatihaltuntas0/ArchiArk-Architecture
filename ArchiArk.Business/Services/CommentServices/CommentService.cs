using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.CommentDTOs;
using ArchiArk.DataAccess.Repositories;
using ArchiArk.DataAccess.UOW;
using ArchiArk.Entity.Entities;
using FluentValidation;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace ArchiArk.Business.Services.CommentServices
{
    public class CommentService(
            IGenericRepository<Comment> commentRepository,
            IGenericRepository<News> newsRepository,
            IUnitOfWork unitOfWork,
            IValidator<Comment> validator
        ) : ICommentService
    {
        public async Task<BaseResult<object>> CreateAsync(CreateCommentDto createCommentDto, Guid userId, string name, string email)
        {
            var comment = createCommentDto.Adapt<Comment>();

            // The author always comes from the token, never from the request body
            comment.UserId = userId;
            comment.Name = name;
            comment.Email = email;
            comment.IsFromAdmin = false;
            comment.IsRead = false;

            var validationResult = await validator.ValidateAsync(comment);

            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }

            if (await newsRepository.GetByIdAsync(comment.NewsId) is null)
            {
                return BaseResult<object>.Fail("News not found.", ErrorType.NotFound);
            }

            if (comment.ParentCommentId is { } parentCommentId)
            {
                var parentCheck = await CheckParentAsync(parentCommentId, comment.NewsId);
                if (parentCheck is not null) return parentCheck;
            }

            await commentRepository.CreateAsync(comment);

            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Create failed.");
        }

        public async Task<BaseResult<int>> GetUnreadCountAsync()
        {
            var count = await commentRepository.GetQueryable().CountAsync(x => !x.IsRead);
            return BaseResult<int>.Success(count);
        }

        public async Task<BaseResult<object>> MarkAllReadAsync()
        {
            var unread = await commentRepository.GetQueryable().AsTracking().Where(x => !x.IsRead).ToListAsync();
            foreach (var comment in unread)
            {
                comment.IsRead = true;
                commentRepository.Update(comment);
            }

            // Nothing unread is fine too (SaveChangesAsync reports false when no rows changed)
            if (unread.Count > 0 && !await unitOfWork.SaveChangesAsync())
            {
                return BaseResult<object>.Fail("Update failed.");
            }

            return BaseResult<object>.Success();
        }

        // Shared reply rules; null means the parent is valid
        private async Task<BaseResult<object>?> CheckParentAsync(Guid parentCommentId, Guid newsId)
        {
            var parent = await commentRepository.GetByIdAsync(parentCommentId);

            if (parent is null)
            {
                return BaseResult<object>.Fail("Parent comment not found.", ErrorType.NotFound);
            }

            // A reply must belong to the same news as its parent.
            if (parent.NewsId != newsId)
            {
                return BaseResult<object>.Fail("Üst yorum bu habere ait değil.");
            }

            // Only one level of replies: GetAllAsync lists top-level comments with their direct replies.
            if (parent.ParentCommentId is not null)
            {
                return BaseResult<object>.Fail("Bir yanıta yanıt verilemez.");
            }

            return null;
        }

        public async Task<BaseResult<object>> DeleteAsync(Guid id)
        {
            var comment = await commentRepository.GetByIdAsync(id);
            if (comment is null)
            {
                return BaseResult<object>.Fail("Comment not found.", ErrorType.NotFound);
            }

            // Cascade the soft delete by hand (see TeamMemberService): replies first, then the comment.
            var replies = await commentRepository.GetQueryable().Where(x => x.ParentCommentId == id).ToListAsync();
            foreach (var reply in replies)
            {
                commentRepository.Delete(reply);
            }

            commentRepository.Delete(comment);
            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Delete failed.");
        }

        public async Task<BaseResult<List<ResultCommentDto>>> GetAllAsync()
        {
            // Top-level comments only; their replies come nested through Include.
            var entities = await commentRepository.GetQueryable()
                .Where(x => x.ParentCommentId == null)
                .Include(x => x.Replies)
                .AsNoTracking()
                .ToListAsync();

            return BaseResult<List<ResultCommentDto>>.Success(entities.Adapt<List<ResultCommentDto>>());
        }

        public async Task<BaseResult<List<ResultPublicCommentDto>>> GetByNewsIdAsync(Guid newsId)
        {
            if (await newsRepository.GetByIdAsync(newsId) is null)
            {
                return BaseResult<List<ResultPublicCommentDto>>.Fail("News not found.", ErrorType.NotFound);
            }

            // Top-level comments of this news; their replies come nested through Include.
            var entities = await commentRepository.GetQueryable()
                .Where(x => x.NewsId == newsId && x.ParentCommentId == null)
                .OrderBy(x => x.CreatedAt)
                .Include(x => x.Replies.OrderBy(r => r.CreatedAt))
                .AsNoTracking()
                .ToListAsync();

            return BaseResult<List<ResultPublicCommentDto>>.Success(entities.Adapt<List<ResultPublicCommentDto>>());
        }

        public async Task<BaseResult<ResultCommentDto>> GetByIdAsync(Guid id)
        {
            var comment = await commentRepository.GetQueryable()
                .Include(x => x.Replies)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (comment is null)
            {
                return BaseResult<ResultCommentDto>.Fail("Comment not found.", ErrorType.NotFound);
            }

            return BaseResult<ResultCommentDto>.Success(comment.Adapt<ResultCommentDto>());
        }

        public async Task<BaseResult<object>> ReplyAsync(CreateAdminReplyDto createAdminReplyDto, Guid userId, string name, string email)
        {
            var parent = await commentRepository.GetByIdAsync(createAdminReplyDto.ParentCommentId);
            if (parent is null)
            {
                return BaseResult<object>.Fail("Parent comment not found.", ErrorType.NotFound);
            }

            // The news comes from the parent, the author from the token; admin replies start as read
            var reply = new Comment
            {
                Message = createAdminReplyDto.Message,
                NewsId = parent.NewsId,
                ParentCommentId = parent.Id,
                UserId = userId,
                Name = name,
                Email = email,
                IsFromAdmin = true,
                IsRead = true
            };

            var validationResult = await validator.ValidateAsync(reply);
            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }

            var parentCheck = await CheckParentAsync(parent.Id, parent.NewsId);
            if (parentCheck is not null) return parentCheck;

            await commentRepository.CreateAsync(reply);
            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Create failed.");
        }
    }
}
