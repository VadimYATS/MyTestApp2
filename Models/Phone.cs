using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace TestTaskApp.Models
{
    public class Phone
    {
        [Key]
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Введите номер телефона")]
        [Phone]
        [Display(Name = "Номер телефона")]
        public string Number { get; set; }
        
        [Display(Name = "Тип телефона")]
        public string? PhoneType { get; set; }
        
        public int UserId { get; set; }
        
        [JsonIgnore]
        public virtual User? User { get; set; }
    }
}