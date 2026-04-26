using Equipment_Rental.Data;
using Equipment_Rental.Data.Models;
using Equipment_Rental.Models;
using Humanizer;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Equipment_Rental.Controllers
{
    public class AccountsController : Controller
    {
        private readonly EquipmentRentalDbContext _context;
        private readonly IPasswordHasher<Account> _hasher;

        public AccountsController(EquipmentRentalDbContext context, IPasswordHasher<Account> hasher)
        {
            _context = context;
            _hasher = hasher;
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
        {
            var accounts = _context.Accounts.Include(a => a.Role);
            return View(await accounts.ToListAsync());
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var account = await _context.Accounts
                .Include(a => a.Role)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (account == null)
                return NotFound();

            return View(account);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            var userRoles = _context.Roles.Where(r => r.Name != "Admin");
            ViewData["RoleId"] = new SelectList(userRoles, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("Username,FirstName,LastName,RoleId")] Account account, string password)
        {
            if (ModelState.IsValid)
            {
                bool taken = await _context.Accounts.AnyAsync(a => a.Username == account.Username);
                if (taken)
                {
                    ModelState.AddModelError("Username", "Потребителското име вече е заето.");
                    var userRoles = _context.Roles.Where(r => r.Name != "Admin");
                    ViewData["RoleId"] = new SelectList(userRoles, "Id", "Name", account.RoleId);
                    return View(account);
                }

                account.PasswordHash = _hasher.HashPassword(account, password);

                _context.Add(account);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            var roles = _context.Roles.Where(r => r.Name != "Admin");
            ViewData["RoleId"] = new SelectList(roles, "Id", "Name", account.RoleId);
            return View(account);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var account = await _context.Accounts.FindAsync(id);
            if (account == null)
                return NotFound();

            var userRoles = _context.Roles.Where(r => r.Name != "Admin");
            ViewData["RoleId"] = new SelectList(userRoles, "Id", "Name", account.RoleId);
            return View(account);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Username,FirstName,LastName,RoleId")] Account account, string? newPassword)
        {
            if (id != account.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var existing = await _context.Accounts.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);
                    if (existing == null)
                        return NotFound();

                    account.PasswordHash = !string.IsNullOrWhiteSpace(newPassword)
                        ? _hasher.HashPassword(account, newPassword)
                        : existing.PasswordHash;

                    _context.Update(account);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AccountExists(account.Id))
                        return NotFound();
                    else
                        throw;
                }

                return RedirectToAction(nameof(Index));
            }

            var userRoles = _context.Roles.Where(r => r.Name != "Admin");
            ViewData["RoleId"] = new SelectList(userRoles, "Id", "Name", account.RoleId);
            return View(account);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var account = await _context.Accounts
                .Include(a => a.Role)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (account == null)
                return NotFound();

            return View(account);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var account = await _context.Accounts
                .Include(a => a.Role)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (account == null)
                return NotFound();

            // Prevent deleting admin accounts
            if (account.Role.Name == "Admin")
            {
                TempData["Error"] = "Не можете да изтриете администраторски профил.";
                return RedirectToAction(nameof(Index));
            }

            _context.Accounts.Remove(account);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [AllowAnonymous]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var account = await _context.Accounts
                .Include(a => a.Role)
                .FirstOrDefaultAsync(a => a.Username == model.Username);

            if (account == null)
            {
                ModelState.AddModelError("", "Невалидно потребителско име или парола.");
                return View(model);
            }

            var result = _hasher.VerifyHashedPassword(account, account.PasswordHash, model.Password);

            if (result == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("", "Невалидно потребителско име или парола.");
                return View(model);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, account.Id.ToString()),
                new Claim(ClaimTypes.Name, account.Username),
                new Claim(ClaimTypes.GivenName, account.FirstName),
                new Claim(ClaimTypes.Surname, account.LastName),
                new Claim(ClaimTypes.Role, account.Role.Name),
            };

            var identity = new ClaimsIdentity(claims, "Cookies");
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync("Cookies", principal);

            return account.Role.Name == "Admin"
                ? RedirectToAction("Index", "Admin")
                : RedirectToAction("Index", "Home");
        }

        [AllowAnonymous]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            bool usernameTaken = await _context.Accounts.AnyAsync(a => a.Username == model.Username);
            if (usernameTaken)
            {
                ModelState.AddModelError("Username", "Потребителското име вече е заето.");
                return View(model);
            }

            var userRole = await _context.Roles.FirstAsync(r => r.Name == "User");

            var newAccount = new Account
            {
                Username = model.Username,
                FirstName = model.FirstName,
                LastName = model.LastName,
                RoleId = userRole.Id
            };

            newAccount.PasswordHash = _hasher.HashPassword(newAccount, model.Password);

            _context.Accounts.Add(newAccount);
            await _context.SaveChangesAsync();

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, newAccount.Id.ToString()),
                new Claim(ClaimTypes.Name, newAccount.Username),
                new Claim(ClaimTypes.GivenName, newAccount.FirstName),
                new Claim(ClaimTypes.Surname, newAccount.LastName),
                new Claim(ClaimTypes.Role, "User"),
            };

            var identity = new ClaimsIdentity(claims, "Cookies");
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync("Cookies", principal);

            return newAccount.Role.Name == "Admin"
                ? RedirectToAction("Index", "Admin")
                : RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("Cookies");
            return RedirectToAction("Login");
        }

        [AllowAnonymous]
        public IActionResult AccessDenied() => View();

        private bool AccountExists(int id)
        {
            return _context.Accounts.Any(e => e.Id == id);
        }
    }
}