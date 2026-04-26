using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Equipment_Rental.Data;
using Equipment_Rental.Data.Models;

namespace Equipment_Rental.Controllers
{
    public class EquipmentRequestsController : Controller
    {
        private readonly EquipmentRentalDbContext _context;

        public EquipmentRequestsController(EquipmentRentalDbContext context)
        {
            _context = context;
        }

        // GET: EquipmentRequests
        public async Task<IActionResult> Index()
        {
            var equipmentRentalDbContext = _context.EquipmentRequests.Include(e => e.Equipment).Include(e => e.Request);
            return View(await equipmentRentalDbContext.ToListAsync());
        }

        // GET: EquipmentRequests/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var equipmentRequest = await _context.EquipmentRequests
                .Include(e => e.Equipment)
                .Include(e => e.Request)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (equipmentRequest == null)
            {
                return NotFound();
            }

            return View(equipmentRequest);
        }

        // GET: EquipmentRequests/Create
        public IActionResult Create()
        {
            ViewData["EquipmentItemId"] = new SelectList(_context.Equipments, "Id", "Condition");
            ViewData["RentalRequestId"] = new SelectList(_context.Requests, "Id", "Status");
            return View();
        }

        // POST: EquipmentRequests/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,RentalRequestId,EquipmentItemId,Quantity")] EquipmentRequest equipmentRequest)
        {
            if (ModelState.IsValid)
            {
                _context.Add(equipmentRequest);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["EquipmentItemId"] = new SelectList(_context.Equipments, "Id", "Condition", equipmentRequest.EquipmentItemId);
            ViewData["RentalRequestId"] = new SelectList(_context.Requests, "Id", "Status", equipmentRequest.RentalRequestId);
            return View(equipmentRequest);
        }

        // GET: EquipmentRequests/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var equipmentRequest = await _context.EquipmentRequests.FindAsync(id);
            if (equipmentRequest == null)
            {
                return NotFound();
            }
            ViewData["EquipmentItemId"] = new SelectList(_context.Equipments, "Id", "Condition", equipmentRequest.EquipmentItemId);
            ViewData["RentalRequestId"] = new SelectList(_context.Requests, "Id", "Status", equipmentRequest.RentalRequestId);
            return View(equipmentRequest);
        }

        // POST: EquipmentRequests/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,RentalRequestId,EquipmentItemId,Quantity")] EquipmentRequest equipmentRequest)
        {
            if (id != equipmentRequest.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(equipmentRequest);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EquipmentRequestExists(equipmentRequest.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["EquipmentItemId"] = new SelectList(_context.Equipments, "Id", "Condition", equipmentRequest.EquipmentItemId);
            ViewData["RentalRequestId"] = new SelectList(_context.Requests, "Id", "Status", equipmentRequest.RentalRequestId);
            return View(equipmentRequest);
        }

        // GET: EquipmentRequests/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var equipmentRequest = await _context.EquipmentRequests
                .Include(e => e.Equipment)
                .Include(e => e.Request)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (equipmentRequest == null)
            {
                return NotFound();
            }

            return View(equipmentRequest);
        }

        // POST: EquipmentRequests/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var equipmentRequest = await _context.EquipmentRequests.FindAsync(id);
            if (equipmentRequest != null)
            {
                _context.EquipmentRequests.Remove(equipmentRequest);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EquipmentRequestExists(int id)
        {
            return _context.EquipmentRequests.Any(e => e.Id == id);
        }
    }
}
