using GymSystem.Repositories.Interfaces;
using GymSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymSystem.Controllers
{
    public class PlansController : Controller
    {
        private readonly IPlanRepositry _planRepositry;
        private readonly IMemberShipRepository _memberShipRepository;

        //ctor
        public PlansController(IPlanRepositry PlanRepository,
            IMemberShipRepository memberShipRepository
            )
        {

            _planRepositry = PlanRepository;
            _memberShipRepository = memberShipRepository;
        }



        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {


            var plans = await _planRepositry.GetAllAsync(ct);

            //mapping
            var PlanViewModel = plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive,
                Price = p.Price,

            });



            return View(PlanViewModel); // passing plans to index views
            // /plans/Index
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var plan = await _planRepositry.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
            {
                // todo:error message
                return RedirectToAction(nameof(Index));
            }
            var flage = await _memberShipRepository.AnyAsync(M => M.Id == id && M.EndDate > DateTime.Now, ct);
            if (flage)
            {
                // todo:error message
                return RedirectToAction(nameof(Index));
            }
            var PlanViewModel = new EditPlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price,

            };

            return View(PlanViewModel);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Edit(int id, EditPlanViewModel plan, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(plan);

            var planFromDb = await _planRepositry.GetByIdAsync(id, ct);
            if (planFromDb is null || !planFromDb.IsActive)
            {
                // todo:error message
                return RedirectToAction(nameof(Index));
            }
            var flage = await _memberShipRepository.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (flage)
            {
                // todo:error message
                return RedirectToAction(nameof(Index));
            }
            //apply update
            planFromDb.Price = plan.Price;
            planFromDb.Description = plan.Description;
            planFromDb.DurationDays = plan.DurationDays;
            planFromDb.UpdateAt = DateTime.Now;

            //save change
            var result = await _planRepositry.UpdateAsync(ct);
            if (result > 0)
            {
                //succes message
                return RedirectToAction(nameof(Index));
            }


            ModelState.AddModelError(string.Empty, "Faild To Edit Plan !");


            return View(plan);
        }


    }
}
