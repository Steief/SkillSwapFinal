using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillSwap.Models;

namespace SkillSwap.Controllers
{
    [Authorize]
    public class KorisniciController : Controller
    {
        private readonly SkillSwapContext _context;
        public KorisniciController(SkillSwapContext context) => _context = context;

        // LISTA (pretraživanje)
        [AllowAnonymous]
        public async Task<IActionResult> Index(string? q)
        {
            var upit = _context.Korisnici.AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                upit = upit.Where(k =>
                    EF.Functions.Like(k.prikazno_ime ?? "", $"%{q}%") ||
                    EF.Functions.Like(k.korisnicko_ime, $"%{q}%") ||
                    EF.Functions.Like(k.email, $"%{q}%") ||
                    EF.Functions.Like(k.lokacija ?? "", $"%{q}%"));
            }

            var korisnici = await upit
                .OrderBy(k => k.prikazno_ime ?? k.korisnicko_ime)
                .ToListAsync();

            ViewBag.Q = q;
            return View(korisnici);
        }

        // DETALJI
        [AllowAnonymous]
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null) return NotFound();

            var korisnik = await _context.Korisnici
                .Include(k => k.korisnicke_vjestines)!.ThenInclude(kv => kv.vjestina)!.ThenInclude(v => v.kategorija)
                .Include(k => k.sesijementors)!.ThenInclude(s => s.polaznik)
                .Include(k => k.sesijepolazniks)!.ThenInclude(s => s.mentor)
                .Include(k => k.recenzijeocjenjivacs)!.ThenInclude(r => r.sesija)!.ThenInclude(s => s.vjestina)
                .Include(k => k.recenzijeocijenjenis)!.ThenInclude(r => r.sesija)!.ThenInclude(s => s.vjestina)
                .FirstOrDefaultAsync(m => m.id == id);

            if (korisnik == null) return NotFound();

            return View(korisnik);
        }

        // ======== UREĐIVANJE VLASTITOG PROFILA ========

        // GET: /Korisnici/Edit  (ako bez id -> uređuješ sebe)
        public async Task<IActionResult> Edit(Guid? id)
        {
            var currentId = GetCurrentUserId();
            var targetId = id ?? currentId;

            if (targetId != currentId) return Forbid();

            var k = await _context.Korisnici.FirstOrDefaultAsync(x => x.id == targetId);
            if (k == null) return NotFound();

            var vm = new KorisnikEditVM
            {
                KorisnickoIme = k.korisnicko_ime,
                Email = k.email,
                PrikaznoIme = k.prikazno_ime,
                Lokacija = k.lokacija,
                Biografija = k.biografija
            };

            return View(vm);
        }

        // POST: /Korisnici/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(KorisnikEditVM vm)
        {
            var currentId = GetCurrentUserId();
            var k = await _context.Korisnici.FirstOrDefaultAsync(x => x.id == currentId);
            if (k == null) return NotFound();

            if (!ModelState.IsValid) return View(vm);

            // jedinstven email ako mijenja
            if (!string.Equals(k.email, vm.Email, StringComparison.OrdinalIgnoreCase))
            {
                bool emailTaken = await _context.Korisnici.AnyAsync(x => x.email == vm.Email && x.id != currentId);
                if (emailTaken)
                {
                    ModelState.AddModelError(nameof(vm.Email), "Email je već zauzet.");
                    return View(vm);
                }
            }

            k.email = vm.Email;
            k.prikazno_ime = string.IsNullOrWhiteSpace(vm.PrikaznoIme) ? k.korisnicko_ime : vm.PrikaznoIme;
            k.lokacija = vm.Lokacija;
            k.biografija = vm.Biografija;

            await _context.SaveChangesAsync();
            TempData["ok"] = "Profil je uspješno spremljen.";
            return RedirectToAction(nameof(Details), new { id = k.id });
        }

        // ======== PROMJENA LOZINKE ========

        [HttpGet]
        public IActionResult ChangePassword() => View(new ChangePasswordVM());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var currentId = GetCurrentUserId();
            var k = await _context.Korisnici.FirstOrDefaultAsync(x => x.id == currentId);
            if (k == null) return NotFound();

            // provjera stare lozinke
            if (!Security.PasswordHasher.Verify(vm.CurrentPassword, k.lozinka))
            {
                ModelState.AddModelError(nameof(vm.CurrentPassword), "Trenutna lozinka nije ispravna.");
                return View(vm);
            }

            k.lozinka = Security.PasswordHasher.Hash(vm.NewPassword);
            await _context.SaveChangesAsync();

            TempData["ok"] = "Lozinka je promijenjena.";
            return RedirectToAction(nameof(Details), new { id = k.id });
        }

        private Guid GetCurrentUserId()
        {
            var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.Parse(idStr!);
        }
    }
}
