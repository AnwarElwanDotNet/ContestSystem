
namespace ContestSystem;

public class ClsParticipants : IParticipants
{
    private readonly ContestDbContext _Context;
    public ClsParticipants(ContestDbContext context)
    {
        _Context = context;
    }

    public bool Delete(int? id)
    {
        try
        {
            var Delete = _Context.TbParticipants.FirstOrDefault(a => a.Id == id);
            if (Delete == null)
            {
                return false;
            }
            _Context.TbParticipants.Remove(Delete);
            _Context.SaveChanges();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public List<ParticipantsModels> GetAllParticipants()
    {
        try
        {
            var Participants = _Context.TbParticipants.ToList();
            return Participants;
        }
        catch
        {
            return new List<ParticipantsModels>();
        }
    }

    public bool Save(ParticipantsModels participantsModels)
    {
        try
        {
            participantsModels.CreatedAt = DateTime.Now;
            _Context.TbParticipants.Add(participantsModels);
            _Context.SaveChanges();
            return true;
        }
        catch
        {
            return false;
        }
    }
}
