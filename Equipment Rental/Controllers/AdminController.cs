using Equipment_Rental.Data;
using Equipment_Rental.Data.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Equipment_Rental.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly EquipmentRentalDbContext _context;

        public AdminController(EquipmentRentalDbContext context)
        {
            _context = context;
        }

        // GET: /Admin
        public async Task<IActionResult> Index()
        {
            // Dashboard summary stats required by the exam
            ViewBag.UserCount = await _context.Accounts.CountAsync();
            ViewBag.EquipmentCount = await _context.Equipments.CountAsync();
            ViewBag.RequestCount = await _context.Requests.CountAsync();
            ViewBag.PendingCount = await _context.Requests
                                        .CountAsync(r => r.Status == RentalStatus.Pending);

            return View();
        }
    }
}