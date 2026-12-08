using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TARge25Shop.Core.Dto.Library;
using TARge25Shop.Core.ServiceInterface.Library;
using TARge25Shop.Data;

namespace TARge25Shop.Controllers
{
    public class LoansController : Controller
    {
        private readonly ILoanServices _loanServices;
        private readonly TARge25ShopContext _context;

        public LoansController(
            ILoanServices loanServices,
            TARge25ShopContext context)
        {
            _loanServices = loanServices;
            _context = context;
        }

        //rippmenüüde andmete laadimine
        private async Task LoadOptions()
        {
            ViewBag.Books = new SelectList(
                await _context.Books
                .Where(x => x.IsAvailable)
                .OrderBy(x => x.Title)
                .ToListAsync(),
                "Id",
                "Title");

            ViewBag.Readers = new SelectList(
                await _context.Readers
                .OrderBy(x => x.FullName)
                .ToListAsync(),
                "Id",
                "Fullname");
        }

        //kõikide laenutuste kuvamine
        public async Task<IActionResult> Index()
        {
            var loans = await _loanServices.GetAll();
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
    }
}
