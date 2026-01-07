using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ContestSystem;

public class WinnersModels
{
    [Key]
    public int Id { get; set; }
    public int ParticipantId { get; set; }
    [ValidateNever]
    public ParticipantsModels? TbParticipants { get; set; }
    [ValidateNever]
    public DateTime? DrawDate { get; set; }
}
