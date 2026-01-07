using ContestSystem;
using Microsoft.AspNetCore.Mvc;

namespace MyApp.Namespace
{
    public class ParticipantsController : Controller
    {
        private readonly IParticipants _ClsIParticipants;
        public ParticipantsController(IParticipants participants)
        {
            _ClsIParticipants = participants;
        }
        // GET: ParticipantsController
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Save(ParticipantsModels participantsModels)
        {
            if (!ModelState.IsValid)
            {
                return RedirectToAction("Index", "Home");
            }
            _ClsIParticipants.Save(participantsModels);

            return RedirectToAction("Index", "Home");
        }

    }
}
