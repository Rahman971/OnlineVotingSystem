using System.ComponentModel.DataAnnotations;

namespace OnlineVotingSystem.Models
{
    public class Candidate
    {
        [Key]
        public int CandidateId { get; set; }

        [Required]
        public string CandidateName { get; set; } = string.Empty;

        [Required]
        public string Department { get; set; } = string.Empty;

        [Required]
        public string Position { get; set; } = string.Empty;

        public string Symbol { get; set; } = string.Empty;

        public int VoteCount { get; set; } = 0;
    }
}