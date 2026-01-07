namespace ContestSystem;

public interface IWinners
{
    public List<WinnersModels> GetWinnersAll();
    public bool RandomWinners();
    public bool Delete(int? id);
}
