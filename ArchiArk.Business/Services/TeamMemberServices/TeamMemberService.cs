using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.TeamMemberDTOs;
using ArchiArk.DataAccess.Repositories;
using ArchiArk.DataAccess.UOW;
using ArchiArk.Entity.Entities;
using FluentValidation;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace ArchiArk.Business.Services.TeamMemberServices
{
    public class TeamMemberService(
            IGenericRepository<TeamMember> teamMemberRepository,
            IGenericRepository<SocialLink> socialLinkRepository,
            IUnitOfWork unitOfWork,
            IValidator<TeamMember> validator
        ) : ITeamMemberService
    {
        public async Task<BaseResult<object>> CreateAsync(CreateTeamMemberDto createTeamMemberDto)
        {
            var teamMember = createTeamMemberDto.Adapt<TeamMember>();
            var validationResult = await validator.ValidateAsync(teamMember);

            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }

            await teamMemberRepository.CreateAsync(teamMember);

            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Create failed.");
        }

        public async Task<BaseResult<object>> DeleteAsync(Guid id)
        {
            var teamMember = await teamMemberRepository.GetByIdAsync(id);
            if (teamMember is null)
            {
                return BaseResult<object>.Fail("Team member not found.", ErrorType.NotFound);
            }

            // Cascade the soft delete by hand: the DB never removes rows, so its cascade rules never fire.
            // Children are deleted before the parent so EF does not null their foreign key.
            var socialLinks = await socialLinkRepository.GetQueryable().Where(x => x.TeamMemberId == id).ToListAsync();
            foreach (var socialLink in socialLinks)
            {
                socialLinkRepository.Delete(socialLink);
            }

            teamMemberRepository.Delete(teamMember);
            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Delete failed.");
        }

        public async Task<BaseResult<List<ResultTeamMemberDto>>> GetAllAsync()
        {
            var entities = await teamMemberRepository.GetQueryable()
                .Include(x => x.SocialLinks)
                .AsNoTracking()
                .ToListAsync();

            return BaseResult<List<ResultTeamMemberDto>>.Success(entities.Adapt<List<ResultTeamMemberDto>>());
        }

        public async Task<BaseResult<ResultTeamMemberDto>> GetByIdAsync(Guid id)
        {
            var teamMember = await teamMemberRepository.GetQueryable()
                .Include(x => x.SocialLinks)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (teamMember is null)
            {
                return BaseResult<ResultTeamMemberDto>.Fail("Team member not found.", ErrorType.NotFound);
            }

            return BaseResult<ResultTeamMemberDto>.Success(teamMember.Adapt<ResultTeamMemberDto>());
        }

        public async Task<BaseResult<List<ResultTeamMemberDto>>> GetActiveAsync()
        {
            var entities = await teamMemberRepository.GetQueryable()
                .Where(x => x.IsActive)
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.CreatedAt)
                .Include(x => x.SocialLinks)
                .AsNoTracking()
                .ToListAsync();

            return BaseResult<List<ResultTeamMemberDto>>.Success(entities.Adapt<List<ResultTeamMemberDto>>());
        }

        public async Task<BaseResult<object>> UpdateAsync(UpdateTeamMemberDto updateTeamMemberDto)
        {
            var teamMember = await teamMemberRepository.GetByIdAsync(updateTeamMemberDto.Id);

            if (teamMember is null)
            {
                return BaseResult<object>.Fail("Team member not found.", ErrorType.NotFound);
            }

            updateTeamMemberDto.Adapt(teamMember);

            var validationResult = await validator.ValidateAsync(teamMember);

            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }

            teamMemberRepository.Update(teamMember);
            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Update failed.");
        }
    }
}
