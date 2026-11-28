using ArchiArk.WebUI.DTOs.CommentDTOs;
using ArchiArk.WebUI.DTOs.ContactMessageDTOs;

namespace ArchiArk.WebUI.Models
{
    public class DashboardViewModel
    {
        public int ProjectCount { get; set; }
        public int NewsCount { get; set; }
        public int ServiceCount { get; set; }
        public int TeamMemberCount { get; set; }
        public int TestimonialCount { get; set; }
        public int BannerCount { get; set; }
        public int MessageCount { get; set; }
        public int CommentCount { get; set; }

        public List<ResultContactMessageDto> LatestMessages { get; set; } = new();
        public List<ResultCommentDto> LatestComments { get; set; } = new();
    }
}
