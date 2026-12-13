
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TARge25Shop.Core.Dto.Library;
using TARge25Shop.Core.ServiceInterface.Library;

namespace TARge25Shop.Controllers
{
    public class LoansController : Controller
    {
        private readonly ILoanServices _loanServices;

        public LoansController(ILoanServices loanServices)
        {
            _loanServices = loanServices;
        }

        //rippmenüüde andmete laadimine
        private async Task LoadOptions()
        {
            ViewBag.Books = new SelectList(
                await _loanServices.GetAvailableBooks(),
                "Id",
                "Title");

            ViewBag.Readers = new SelectList(
                await _loanServices.GetReaders(),
                "Id",
                "FullName");
        }

        //kõikide laenutuste kuvamine
        public async Task<IActionResult> Index(int? readerId)
        {
            var readers = await _loanServices.GetReaders();
            ViewBag.Readers = new SelectList(readers, "Id", "FullName", readerId);
            ViewBag.ReaderId = readerId;

            var loans = readerId.HasValue
                ? await _loanServices.GetByReader(readerId.Value)
                : await _loanServices.GetAll();

            return View(loans);
        }

        //uue laenutuse vorm
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadOptions();

            return View(new LoanDto());
        }

        //laenutuse salvestamine
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LoanDto dto)
        {
            if (!ModelState.IsValid)
            {
                await LoadOptions();

                return View(dto);
            }

            try
            {
                await _loanServices.Create(dto);

                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);

                await LoadOptions();

                return View(dto);
            }
        }

        //raamatu tagastamine
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Return(int id)
        {
            try
            {
                var result = await _loanServices.ReturnBook(id);

                if (result == null)
                {
                    return NotFound();
                }

                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;

                return RedirectToAction(nameof(Index));
            }
        }

        //laenutuse kustutamine
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _loanServices.Delete(id);

                if (!result)
                {
                    return NotFound();
                }

                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;

                return RedirectToAction(nameof(Index));
            }
        }
    }
}
