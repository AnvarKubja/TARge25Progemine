using Microsoft.AspNetCore.Mvc;
using TARge25Shop.Core.Dto.Library;
using TARge25Shop.Core.ServiceInterface.Library;

namespace TARge25Shop.Controllers
{
    public class ReadersController : Controller
    {
        private readonly IReaderServices _readerServices;

        public ReadersController(IReaderServices readerServices)
        {
            _readerServices = readerServices;
        }

        //kõikide lugejate nimekiri
        public async Task<IActionResult> Index()
        {
            var readers = await _readerServices.GetAll();
            return View(readers);
        }

        //lugeja detailid
        public async Task<IActionResult> Details(int id)
        {
            var reader = await _readerServices.DetailAsync(id);

            if (reader == null)
            {
                return NotFound();
            }

            return View(reader);
        }

        //lugeja lisamise vorm
        [HttpGet]
        public IActionResult Create()
        {
            return View(new ReaderDto());
        }

        //lugeja salvestamine
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ReaderDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            await _readerServices.Create(dto);

            return RedirectToAction(nameof(Index));
        }

        //lugeja muutmise vorm
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var reader = await _readerServices.DetailAsync(id);

            if (reader == null)
            {
                return NotFound();
            }

            ReaderDto dto = new()
            {
                Id = reader.Id,
                FullName = reader.FullName,
                Email = reader.Email
            };

            return View(dto);
        }

        //lugeja andmete uuendamine
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ReaderDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            var result = await _readerServices.Update(dto);

            if (result == null)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        //kustatamise kinnitus
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var reader = await _readerServices.DetailAsync(id);

            if (reader == null)
            {
                return NotFound();
            }

            return View(reader);
        }

        //lugeja kustutamine
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var result = await _readerServices.Delete(id);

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
