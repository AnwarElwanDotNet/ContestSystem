
using Microsoft.EntityFrameworkCore;

namespace ContestSystem;

public class ClsWinners : IWinners
{
    private readonly ContestDbContext _Context;
    public ClsWinners(ContestDbContext context)
    {
        _Context = context;
    }

    public bool Delete(int? id)
    {
        try
        {
            var deleteWinners = _Context.TbWinners.FirstOrDefault(a => a.Id == id);
            if (deleteWinners == null)
            {
                return false;
            }
            _Context.TbWinners.Remove(deleteWinners);
            _Context.SaveChanges();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public List<WinnersModels> GetWinnersAll()
    {
        try
        {
            var winners = _Context.TbWinners.Include(p => p.TbParticipants).ToList();
            if (winners == null)
            {
                return new List<WinnersModels>();
            }
            return winners;
        }
        catch
        {
            return new List<WinnersModels>();
        }
    }

    public bool RandomWinners()
    {
        try
        {
            var Participants = _Context.TbParticipants
            .Where(p => !_Context.TbWinners.Any(w => w.ParticipantId == p.Id)).ToList();
            var random = new Random();
            var selected = Participants.OrderBy(x => random.Next()).Take(20).ToList();
            foreach (var item in selected)
            {
                _Context.TbWinners.Add(new WinnersModels
                {
                    ParticipantId = item.Id,
                    DrawDate = DateTime.Now
                });
            }
            _Context.SaveChanges();
            return true;
        }
        catch
        {
            return false;
        }
    }
}
