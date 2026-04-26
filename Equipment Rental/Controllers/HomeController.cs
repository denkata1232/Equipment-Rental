using Equipment_Rental.Data;
using Equipment_Rental.Data.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Equipment_Rental.Controllers
{
    [Authorize(Roles = "User")]
    public class HomeController : Controller
    {
        private readonly EquipmentRentalDbContext _context;

        public HomeController(EquipmentRentalDbContext context)
        {
            _context = context;
        }

        // GET: /Home — browse all equipment with optional search
        public async Task<IActionResult> Index(string? search)
        {
            var query = _context.Equipments.AsQueryable();

            // Search by name if provided
            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(e => e.Name.Contains(search));

            ViewBag.Search = search;
            return View(await query.ToListAsync());
        }

        // GET: /Home/CreateRequest — show form to create a rental request
        public async Task<IActionResult> CreateRequest()
        {
            ViewBag.Equipments = await _context.Equipments
                .Where(e => e.AvailableQuantity > 0)
                .ToListAsync();

            return View();
        }

        // POST: /Home/CreateRequest
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateRequest(
            DateTime startDate,
            DateTime endDate,
            string comment,
            List<int> equipmentIds,
            List<int> quantities)
        {
            // Get the current logged in user's id from the cookie claims
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            // Basic validation
            if (equipmentIds == null || equipmentIds.Count == 0)
            {
                ModelState.AddModelError("", "Изберете поне един артикул.");
                ViewBag.Equipments = await _context.Equipments
                    .Where(e => e.AvailableQuantity > 0)
                    .ToListAsync();
                return View();
            }

            if (endDate <= startDate)
            {
                ModelState.AddModelError("", "Крайната дата трябва да е след началната.");
                ViewBag.Equipments = await _context.Equipments
                    .Where(e => e.AvailableQuantity > 0)
                    .ToListAsync();
                return View();
            }

            // Create the request
            var request = new Request
            {
                StartDate = startDate,
                EndDate = endDate,
                Comment = comment,
                Status = RentalStatus.Pending,
                UserId = userId
            };

            _context.Requests.Add(request);
            await _context.SaveChangesAsync();

            // Add each selected equipment item to the request
            for (int i = 0; i < equipmentIds.Count; i++)
            {
                var equipmentRequest = new EquipmentRequest
                {
                    RentalRequestId = request.Id,
                    EquipmentItemId = equipmentIds[i],
                    Quantity = quantities[i]
                };
                _context.EquipmentRequests.Add(equipmentRequest);
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("MyRequests");
        }

        // GET: /Home/MyRequests — show current user's requests
        public async Task<IActionResult> MyRequests()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var requests = await _context.Requests
                .Include(r => r.EquipmentRequests)
                    .ThenInclude(er => er.Equipment)
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.Id)
                .ToListAsync();

            return View(requests);
        }

        // POST: /Home/DeleteRequest/5 — user can only delete their own pending requests
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteRequest(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var request = await _context.Requests
                .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

            if (request == null)
                return NotFound();

            // Only allow deleting pending requests
            if (request.Status != RentalStatus.Pending)
            {
                TempData["Error"] = "Може да изтривате само заявки със статус 'В изчакване'.";
                return RedirectToAction("MyRequests");
            }

            // Remove the join table rows first
            var items = _context.EquipmentRequests
                .Where(er => er.RentalRequestId == id);
            _context.EquipmentRequests.RemoveRange(items);

            _context.Requests.Remove(request);
            await _context.SaveChangesAsync();

            return RedirectToAction("MyRequests");
        }
    }
}