namespace ContestSystem;

public interface IParticipants
{
    public List<ParticipantsModels> GetAllParticipants();
    public bool Save(ParticipantsModels participantsModels);
    public bool Delete(int? id);
}
