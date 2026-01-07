using Microsoft.AspNetCore.Mvc;

namespace ContestSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ParticipantsController : Controller
    {
        // GET: ParticipantsController
        private readonly IParticipants _ClsIParticipants;
        public ParticipantsController(IParticipants participants)
        {
            _ClsIParticipants = participants;
        }
        public ActionResult List()
        {
            return View(_ClsIParticipants.GetAllParticipants());
        }

        public ActionResult Delete(int? id)
        {
            if (id != null)
            {
                _ClsIParticipants.Delete(id);
            }
            return RedirectToAction("List");
        }

    }
}
