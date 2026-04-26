using Equipment_Rental.Data;
using Equipment_Rental.Data.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Equipment_Rental.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RequestsController : Controller
    {
        private readonly EquipmentRentalDbContext _context;

        public RequestsController(EquipmentRentalDbContext context)
        {
            _context = context;
        }

        // GET: /Requests — all requests
        public async Task<IActionResult> Index()
        {
            var requests = await _context.Requests
                .Include(r => r.User)
                .Include(r => r.EquipmentRequests)
                    .ThenInclude(er => er.Equipment)
                .OrderByDescending(r => r.Id)
                .ToListAsync();

            return View(requests);
        }

        // GET: /Requests/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var request = await _context.Requests
                .Include(r => r.User)
                .Include(r => r.EquipmentRequests)
                    .ThenInclude(er => er.Equipment)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (request == null)
                return NotFound();

            return View(request);
        }

        // POST: /Requests/Approve/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var request = await _context.Requests.FindAsync(id);

            if (request == null)
                return NotFound();

            request.Status = RentalStatus.Approved;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // POST: /Requests/Reject/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id)
        {
            var request = await _context.Requests.FindAsync(id);

            if (request == null)
                return NotFound();

            request.Status = RentalStatus.Rejected;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // POST: /Requests/SetPending/5 — reset back to pending
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetPending(int id)
        {
            var request = await _context.Requests.FindAsync(id);

            if (request == null)
                return NotFound();

            request.Status = RentalStatus.Pending;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}