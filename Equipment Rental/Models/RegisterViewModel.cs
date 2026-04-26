using System.ComponentModel.DataAnnotations;

namespace Equipment_Rental.Models
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Собственото име е задължително.")]
        [MaxLength(100)]
        [Display(Name = "Собствено име")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Фамилията е задължителна.")]
        [MaxLength(100)]
        [Display(Name = "Фамилия")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Потребителското име е задължително.")]
        [MaxLength(100)]
        [Display(Name = "Потребителско име")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Паролата е задължителна.")]
        [MinLength(6, ErrorMessage = "Паролата трябва да е поне 6 символа.")]
        [DataType(DataType.Password)]
        [Display(Name = "Парола")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Моля потвърдете паролата.")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Паролите не съвпадат.")]
        [Display(Name = "Потвърди паролата")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
