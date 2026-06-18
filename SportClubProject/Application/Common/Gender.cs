using System.ComponentModel.DataAnnotations;

namespace SportClubProject.Application.Common
{
    public enum Gender
    {
        [Display(Name = "مذکر")]
        Male = 1,
        [Display(Name = "مونث")]
        Female = 2

    }
}
