using ContestSystem;
using Microsoft.AspNetCore.Mvc;

namespace MyApp.Namespace
{
    [Area("Admin")]
    public class WinnersController : Controller
    {
        // GET: WinnersController
        private readonly IWinners _ClsIWinners;
        public WinnersController(IWinners winners)
        {
            _ClsIWinners = winners;
        }
        public ActionResult List()
        {
            return View(_ClsIWinners.GetWinnersAll());
        }
        public ActionResult Save()
        {
            _ClsIWinners.RandomWinners();
            return RedirectToAction("List", "Participants");
        }

        public ActionResult Delete(int? id)
        {
            if (id != null)
            {
                _ClsIWinners.Delete(id);
            }
            return RedirectToAction("List");
        }

    }
}
