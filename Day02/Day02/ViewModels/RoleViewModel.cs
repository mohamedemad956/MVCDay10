using System.ComponentModel.DataAnnotations;

namespace Day02.ViewModels
{
    public class RoleViewModel
    {
        [Display(Name = "Role Name")]
        [Required(ErrorMessage = "*")]
        public string RoleName { get; set; }
    }
}
