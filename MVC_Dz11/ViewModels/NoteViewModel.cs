using System.ComponentModel.DataAnnotations;

namespace MVC_Dz11.ViewModels
{
    public class NoteViewModel
    {
        [Key]
        public Guid? Id { get; set; }
        [Display(Name = "Заголовок")]
        [Required(ErrorMessage = "Не вказано заголовок публікації")]
        public string? Title { get; set; }
        [Display(Name = "Вміст")]
        [Required(ErrorMessage = "Не вказано вміст публікації")]
        public string? Description { get; set; }
    }
}
