using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillSwap.Models;

namespace SkillSwap.Controllers
{
    [Authorize] // po defaultu treba login
    public class KorisniciController : Controller
    {
        private readonly SkillSwapContext _context;
        public KorisniciController(SkillSwapContext context) => _context = context;

        // enum za čitljivost
        private enum StranaVjestine
        {
            Nudi = 1,
            Trazi = 2
        }

        // LISTA (dopušteno i bez prijave)
        [AllowAnonymous]
        public async Task<IActionResult> Index(string? q)
        {
            var upit = _context.Korisnici.AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                string p = $"%{q}%";
                upit = upit.Where(k =>
                    EF.Functions.Like(k.prikazno_ime ?? "", p) ||
                    EF.Functions.Like(k.korisnicko_ime, p) ||
                    EF.Functions.Like(k.email, p) ||
                    EF.Functions.Like(k.lokacija ?? "", p));
            }

            var model = await upit
                .OrderBy(k => k.prikazno_ime ?? k.korisnicko_ime)
                .Select(k => new KorisnikIndexVM
                {
                    Id = k.id,
                    KorisnickoIme = k.korisnicko_ime,
                    PrikaznoIme = k.prikazno_ime,
                    Email = k.email,
                    Lokacija = k.lokacija,

                    Nudi = string.Join(", ",
                        k.korisnicke_vjestines
                            .Where(kv => kv.strana == (int)StranaVjestine.Nudi)
                            .OrderBy(kv => kv.vjestina!.naziv)
                            .Select(kv => kv.vjestina!.naziv)
                            .Take(3)),

                    Trazi = string.Join(", ",
                        k.korisnicke_vjestines
                            .Where(kv => kv.strana == (int)StranaVjestine.Trazi)
                            .OrderBy(kv => kv.vjestina!.naziv)
                            .Select(kv => kv.vjestina!.naziv)
                            .Take(3)),

                    SesijeMentor = k.sesijementors.Count(),
                    SesijePolaznik = k.sesijepolazniks.Count(),
                    RecenzijeNapisane = k.recenzijeocjenjivacs.Count(),
                    RecenzijePrimljene = k.recenzijeocijenjenis.Count()
                })
                .ToListAsync();

            foreach (var x in model)
            {
                if (string.IsNullOrWhiteSpace(x.Nudi)) x.Nudi = "-";
                if (string.IsNullOrWhiteSpace(x.Trazi)) x.Trazi = "-";
            }

            ViewBag.Q = q;
            return View(model);
        }

        // DETALJI (dopušteno i bez prijave)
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

        // ======== UREĐIVANJE VLASTITOG PROFILA (samo prijavljeni) ========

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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(KorisnikEditVM vm)
        {
            var currentId = GetCurrentUserId();
            var k = await _context.Korisnici.FirstOrDefaultAsync(x => x.id == currentId);
            if (k == null) return NotFound();

            if (!ModelState.IsValid) return View(vm);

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
