using System.ComponentModel.DataAnnotations;

namespace Giulipesca.Web.ViewModels
{
    public class LoginViewModel
    {
        [Required]
        public string Usuario { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public string Contrasena { get; set; } = string.Empty;
    }
}