using System.ComponentModel.DataAnnotations;

namespace Carpool.Application.Queries
{
    public class GetArchivedTripsQuery
    {
        /// <summary>
        /// Filter by user ID (automatically set from token)
        /// </summary>
        public int UserId { get; set; }
        
        /// <summary>
        /// Page number (1-based)
        /// </summary>
        public int CurrentPage { get; set; } = 1;
        
        /// <summary>
        /// Number of items per page (10-50)
        /// </summary>
        [Range(10, 50, ErrorMessage = "Page size must be between 10 and 50")]
        public int PageSize { get; set; } = 20;
    }
}