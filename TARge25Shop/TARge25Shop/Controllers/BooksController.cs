using Microsoft.AspNetCore.Mvc;
using TARge25Shop.Core.Dto.Library;
using TARge25Shop.Core.ServiceInterface.Library;

namespace TARge25Shop.Controllers
{
    public class BooksController : Controller
    {
        private readonly IBookServices _bookServices;

        public BooksController(IBookServices bookServices)
        {
            _bookServices = bookServices;
        }

        // Kõikide raamatute kuvamine
        public async Task<IActionResult> Index(int? publishedYear, string? title, bool onlyBorrowed = false)
        {
            var books = await _bookServices.Search(publishedYear, title, onlyBorrowed);

            ViewBag.PublishedYear = publishedYear;
            ViewBag.TitleSearch = title;
            ViewBag.OnlyBorrowed = onlyBorrowed;

            return View(books);
        }

        // Ühe raamatu detailid
        public async Task<IActionResult> Details(int id)
        {
            var book = await _bookServices.DetailAsync(id);

            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }

        // Uue raamatu lisamise vorm
        [HttpGet]
        public IActionResult Create()
        {
            return View(new BookDto());
        }

        // Uue raamatu salvestamine
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            await _bookServices.Create(dto);

            return RedirectToAction(nameof(Index));
        }

        // Raamatu muutmise vorm
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var book = await _bookServices.DetailAsync(id);

            if (book == null)
            {
                return NotFound();
            }

            BookDto dto = new()
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                PublishedYear = book.PublishedYear,
                IsAvailable = book.IsAvailable
            };

            return View(dto);
        }

        //Raamatu andmete uuendamine
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(BookDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            var result = await _bookServices.Update(dto);

            if (result == null)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        //Kustutamise kinnitamise leht
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _bookServices.DetailAsync(id);

            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }

        //Raamatu kustutamine
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var result = await _bookServices.Delete(id);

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
