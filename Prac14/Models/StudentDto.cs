using System.ComponentModel.DataAnnotations;

namespace Prac14.Models
{
    public class StudentDto
    {
        [Required(ErrorMessage = "Поле 'Ім'я' є обов'язковим!")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Ім'я має бути від 2 до 50 символів.")]
        public string? Name { get; set; }

        [Range(16, 100, ErrorMessage = "Вік студента має бути від 16 до 100 років!")]
        public int Age { get; set; }
    }
}