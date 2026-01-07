using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ContestSystem;

public class ParticipantsModels
{
    public ParticipantsModels()
    {
        TbWinners = new HashSet<WinnersModels>();
    }
    [Key]
    public int Id { get; set; }
    [Required(ErrorMessage = "Please Enter Your Name?")]
    public string Name { get; set; } = null!;
    [Required(ErrorMessage = "Please Enter Your Email?")]
    public string Email { get; set; } = null!;
    [Required(ErrorMessage = "Please Enter Your Phone?")]
    public string Phone { get; set; } = null!;
    [ValidateNever]
    public DateTime? CreatedAt { get; set; }
    [ValidateNever]
    public ICollection<WinnersModels>? TbWinners { get; set; }

}
