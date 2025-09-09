using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillSwap.Models;
using SkillSwap.Security;

namespace SkillSwap.Controllers
{
    public class AccountController : Controller
    {
        private readonly SkillSwapContext _db;
        private static readonly Dictionary<string, (int Attempts, DateTime LockoutEnd)> _loginAttempts = new();

        public AccountController(SkillSwapContext db) => _db = db;

        // === LOGIN ===
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View(new LoginVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginVM vm, string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            if (!ModelState.IsValid) return View(vm);

            var key = vm.KorisnickoImeIliEmail.ToLower();
            if (_loginAttempts.ContainsKey(key) && _loginAttempts[key].LockoutEnd > DateTime.UtcNow)
            {
                ModelState.AddModelError("", "Previše neuspjelih pokušaja. Pokušajte ponovo kasnije.");
                return View(vm);
            }

            var user = await _db.Korisnici
                .FirstOrDefaultAsync(k =>
                    k.korisnicko_ime == vm.KorisnickoImeIliEmail ||
                    k.email == vm.KorisnickoImeIliEmail);

            if (user == null || !PasswordHasher.Verify(vm.Lozinka, user.lozinka))
            {
                await Task.Delay(1000); // delay protiv brute-force

                if (!_loginAttempts.ContainsKey(key))
                    _loginAttempts[key] = (0, DateTime.MinValue);

                var attempts = _loginAttempts[key].Attempts + 1;
                var lockout = attempts >= 5 ? DateTime.UtcNow.AddMinutes(5) : _loginAttempts[key].LockoutEnd;
                _loginAttempts[key] = (attempts, lockout);

                ModelState.AddModelError("", "Neispravno korisničko ime/email ili lozinka.");
                return View(vm);
            }

            // Ako je prošao login, reset pokušaja
            if (_loginAttempts.ContainsKey(key))
                _loginAttempts.Remove(key);

            // Ako je lozinka plain → upgrade u hash
            if (PasswordHasher.NeedsUpgrade(user.lozinka))
            {
                user.lozinka = PasswordHasher.Hash(vm.Lozinka);
                await _db.SaveChangesAsync();
            }

            await SignIn(user, vm.ZapamtiMe);

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }

        // === REGISTER ===
        [HttpGet]
        public IActionResult Register() => View(new RegisterVM());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            if (await _db.Korisnici.AnyAsync(k => k.korisnicko_ime == vm.KorisnickoIme))
                ModelState.AddModelError(nameof(vm.KorisnickoIme), "Korisničko ime je zauzeto.");
            if (await _db.Korisnici.AnyAsync(k => k.email == vm.Email))
                ModelState.AddModelError(nameof(vm.Email), "Email je zauzet.");
            if (!ModelState.IsValid) return View(vm);

            var user = new korisnici
            {
                id = Guid.NewGuid(),
                korisnicko_ime = vm.KorisnickoIme,
                email = vm.Email,
                lozinka = PasswordHasher.Hash(vm.Lozinka),
                prikazno_ime = string.IsNullOrWhiteSpace(vm.PrikaznoIme) ? vm.KorisnickoIme : vm.PrikaznoIme,
                lokacija = vm.Lokacija,
                biografija = vm.Biografija
            };

            _db.Korisnici.Add(user);
            await _db.SaveChangesAsync();

            await SignIn(user, isPersistent: true);
            return RedirectToAction("Index", "Home");
        }

        // === LOGOUT ===
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        // === HELPER ===
        private async Task SignIn(korisnici user, bool isPersistent)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.id.ToString()),
                new Claim(ClaimTypes.Name, user.prikazno_ime ?? user.korisnicko_ime),
                new Claim(ClaimTypes.Email, user.email)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity),
                new AuthenticationProperties { IsPersistent = isPersistent });
        }
    }
}
