using Golazo.Backend.Domain.Enums;
using Golazo.Backend.Domain.Enums.Sorting;
using System.ComponentModel.DataAnnotations;

namespace Golazo.Backend.Presentation.ViewModels
{
    public class UnconfirmedAccountFilterVm
    {
        public string? Email { get; set; }

        public string? UserName { get; set; }

        [StringLength(100)]
        public string? FirstName { get; set; }

        [StringLength(100)]
        public string? LastName { get; set; }

        public Gender? Gender { get; set; }

        [StringLength(200)]
        public string? City { get; set; }

        public DateOnly? BirthDate { get; set; }

        [StringLength(500)]
        public string? Address { get; set; }

        public UserRoles? Role { get; set; }

        public UnconfirmedOrderBy? orderBy { get; set; }

        public bool IsDescending = true;

        public int Page { get; set; } = 1;
        public int Count { get; set; } = 10;
    }
}
