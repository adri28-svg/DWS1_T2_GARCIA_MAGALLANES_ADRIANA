using System.Net.Http.Json;
using DSW1_T2_GARCIA_MAGALLANES_ADRIANA.Frontend.Models;
using Microsoft.AspNetCore.Mvc;

namespace DSW1_T2_GARCIA_MAGALLANES_ADRIANA.Frontend.Controllers
{
    public class LoansController : Controller
    {
        private readonly HttpClient _httpClient;

        public LoansController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("LibraryApi");
        }

        // GET: /Loans
        public async Task<IActionResult> Index()
        {
            var loans = await _httpClient.GetFromJsonAsync<List<LoanDto>>("api/loans");
            return View(loans);
        }

        // GET: /Loans/Create
        public async Task<IActionResult> Create()
        {
            // Obtener lista de libros para seleccionar
            var books = await _httpClient.GetFromJsonAsync<List<BookDto>>("api/books");
            ViewBag.Books = books;
            return View();
        }

        // POST: /Loans/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateLoanDto model)
        {
            if (!ModelState.IsValid)
            {
                var books = await _httpClient.GetFromJsonAsync<List<BookDto>>("api/books");
                ViewBag.Books = books;
                return View(model);
            }

            var response = await _httpClient.PostAsJsonAsync("api/loans", model);

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError(string.Empty, "Error al registrar el préstamo.");
                var books = await _httpClient.GetFromJsonAsync<List<BookDto>>("api/books");
                ViewBag.Books = books;
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: /Loans/Return/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Return(int id)
        {
            var response = await _httpClient.PostAsync($"api/loans/{id}/return", null);

            if (!response.IsSuccessStatusCode)
            {
                TempData["ErrorMessage"] = "Error al marcar como devuelto.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
