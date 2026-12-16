using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using EcommerceMVC.Data;
using EcommerceMVC.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.Authorization;

namespace EcommerceMVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly PasswordHasher<User> _passwordHasher = new();

        private bool IsLocalRequest()
        {
            var remote = HttpContext?.Connection?.RemoteIpAddress;
            var local = HttpContext?.Connection?.LocalIpAddress;
            if (remote == null) return true; // non-HTTP contexts allow
            if (remote.Equals(local)) return true;
            // IPv6 loopback
            if (System.Net.IPAddress.IsLoopback(remote)) return true;
            return false;
        }

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Registration (preserve returnUrl)
        [HttpGet]
        public IActionResult Register(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(User user, string? returnUrl = null)
        {
            if (!ModelState.IsValid)
            {
                ViewData["ReturnUrl"] = returnUrl;
                return View(user);
            }

            if (await _context.Users.AnyAsync(u => u.Email == user.Email))
            {
                ModelState.AddModelError(nameof(user.Email), "Email already registered.");
                ViewData["ReturnUrl"] = returnUrl;
                return View(user);
            }

            // Hash password before saving
            user.Password = _passwordHasher.HashPassword(user, user.Password);
            user.Role = "User";
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // After register, redirect to login with returnUrl so user can sign in and continue
            return RedirectToAction("Login", new { returnUrl });
        }

        // Login (preserve returnUrl)
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            var vm = new LoginViewModel { ReturnUrl = returnUrl };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _context.Users.FirstOrDefaultAsync(x => x.Email == model.Email);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid login credentials.");
                return View(model);
            }

            // Try verify as hashed password safely (some stored values may be plain-text or malformed)
            PasswordVerificationResult verifyResult = PasswordVerificationResult.Failed;
            try
            {
                verifyResult = _passwordHasher.VerifyHashedPassword(user, user.Password, model.Password);
            }
            catch (FormatException)
            {
                // Stored password is not a valid Identity hashed string — treat as failure and handle below
                verifyResult = PasswordVerificationResult.Failed;
            }

            if (verifyResult == PasswordVerificationResult.Failed)
            {
                // Backwards compatibility: if the stored password is plain-text and matches, accept and re-hash
                if (user.Password == model.Password)
                {
                    user.Password = _passwordHasher.HashPassword(user, model.Password);
                    _context.Users.Update(user);
                    await _context.SaveChangesAsync();
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Invalid login credentials.");
                    return View(model);
                }
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Email),
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Role, user.Role ?? "User")
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme, ClaimTypes.Name, ClaimTypes.Role);
            var principal = new ClaimsPrincipal(identity);
            var props = new AuthenticationProperties
            {
                IsPersistent = true,
                AllowRefresh = true
            };

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, props);

            // If admin, go to dashboard
            if (string.Equals(user.Role, "Admin", StringComparison.OrdinalIgnoreCase))
                return RedirectToAction("Dashboard", "Admin");

            // Otherwise redirect to ReturnUrl if local, otherwise Home
            var returnUrl = model.ReturnUrl;
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }

        // Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        // Profile - view and update
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(idClaim, out var userId))
                return RedirectToAction("Login");

            var user = await _context.Users.FindAsync(userId);
            if (user == null) return NotFound();

            var vm = new UpdateProfileViewModel
            {
                UserId = user.UserId,
                FullName = user.FullName,
                Email = user.Email
            };

            return View(vm);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(UpdateProfileViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _context.Users.FindAsync(model.UserId);
            if (user == null) return NotFound();

            // Check for email uniqueness
            if (await _context.Users.AnyAsync(u => u.Email == model.Email && u.UserId != model.UserId))
            {
                ModelState.AddModelError(nameof(model.Email), "Email already in use by another account.");
                return View(model);
            }

            user.FullName = model.FullName;
            user.Email = model.Email;

            if (!string.IsNullOrWhiteSpace(model.Password))
            {
                user.Password = _passwordHasher.HashPassword(user, model.Password);
            }

            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            // Re-issue authentication cookie with updated claims (email may have changed)
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Email),
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Role, user.Role ?? "User")
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme, ClaimTypes.Name, ClaimTypes.Role);
            var principal = new ClaimsPrincipal(identity);
            var props = new AuthenticationProperties { IsPersistent = true, AllowRefresh = true };

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, props);

            ViewBag.Message = "Profile updated successfully.";
            return View(model);
        }

        // Dev-only helper: return hashed password for a provided plain password (Development only)
        [HttpGet]
        public IActionResult HashPassword(string pw)
        {
            var env = HttpContext.RequestServices.GetService(typeof(IWebHostEnvironment)) as IWebHostEnvironment;
            if ((env == null || !env.IsDevelopment()) && !IsLocalRequest())
            {
                return NotFound();
            }

            if (string.IsNullOrEmpty(pw)) return BadRequest("pw query required");

            var tmpUser = new User();
            var hashed = _passwordHasher.HashPassword(tmpUser, pw);
            return Content(hashed);
        }

        // Dev helper: returns current user's claims (useful to check role)
        [HttpGet]
        public IActionResult DebugClaims()
        {
            var env = HttpContext.RequestServices.GetService(typeof(IWebHostEnvironment)) as IWebHostEnvironment;
            if ((env == null || !env.IsDevelopment()) && !IsLocalRequest())
            {
                return NotFound();
            }

            var claimsEnumerable = User?.Claims?.Select(c => new { Type = c.Type, Value = c.Value }).Select(x => (object)x) ?? Enumerable.Empty<object>();
            var claims = claimsEnumerable.ToList();
            return Json(claims);
        }

        // Dev-only: list users known to this running app (use /Account/TestUsers)
        [HttpGet]
        public async Task<IActionResult> TestUsers()
        {
            var env = HttpContext.RequestServices.GetService(typeof(IWebHostEnvironment)) as IWebHostEnvironment;
            if ((env == null || !env.IsDevelopment()) && !IsLocalRequest())
            {
                return NotFound();
            }

            var list = await _context.Users.Select(u => new { u.UserId, u.FullName, u.Email, u.Role, u.Password }).ToListAsync();
            return Json(list);
        }

        // Local-only diagnostic: show DB connection/ database name used by the app
        [HttpGet]
        public IActionResult DbInfo()
        {
            var env = HttpContext.RequestServices.GetService(typeof(IWebHostEnvironment)) as IWebHostEnvironment;
            if ((env == null || !env.IsDevelopment()) && !IsLocalRequest())
            {
                return NotFound();
            }

            try
            {
                var conn = _context.Database.GetDbConnection();
                return Json(new { conn.DataSource, conn.Database, ConnectionString = conn.ConnectionString });
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message });
            }
        }
    }
}
