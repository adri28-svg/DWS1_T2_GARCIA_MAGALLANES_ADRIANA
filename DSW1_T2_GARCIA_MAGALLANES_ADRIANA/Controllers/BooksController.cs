using System.Net.Http.Json;
using DSW1_T2_GARCIA_MAGALLANES_ADRIANA.Frontend.Models;
using Microsoft.AspNetCore.Mvc;

namespace DSW1_T2_GARCIA_MAGALLANES_ADRIANA.Frontend.Controllers
{
    public class BooksController : Controller
    {
        private readonly HttpClient _httpClient;

        public BooksController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("LibraryApi");
        }

        // GET: /Books
        public async Task<IActionResult> Index()
        {
            var books = await _httpClient.GetFromJsonAsync<List<BookDto>>("api/books")
                         ?? new List<BookDto>();

            return View(books);
        }

        // GET: /Books/Create
        public IActionResult Create()
        {
            return View();
        }
        // POST: /Books/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateBookDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var response = await _httpClient.PostAsJsonAsync("api/books", model);

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError(string.Empty, "Error al crear el libro.");
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: /Books/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var book = await _httpClient.GetFromJsonAsync<BookDto>($"api/books/{id}");
            if (book == null) return NotFound();

            var model = new CreateBookDto
            {
                Title = book.Title,
                Author = book.Author,
                Year = book.Year
            };

            ViewBag.BookId = book.Id;
            return View(model);
        }

        // POST: /Books/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CreateBookDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var response = await _httpClient.PutAsJsonAsync($"api/books/{id}", model);

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError(string.Empty, "Error al editar el libro.");
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: /Books/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/books/{id}");

            if (!response.IsSuccessStatusCode)
            {
                TempData["ErrorMessage"] = "Error al eliminar el libro.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
