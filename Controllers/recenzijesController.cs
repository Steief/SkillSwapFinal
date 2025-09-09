using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SkillSwap.Models;

namespace SkillSwap.Controllers
{
    [Authorize]
    public class RecenzijesController : Controller
    {
        private readonly SkillSwapContext _context;
        public RecenzijesController(SkillSwapContext context) => _context = context;

        // LISTA
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var upit = _context.recenzijes
                .Include(r => r.ocjenjivac)
                .Include(r => r.ocijenjeni)
                .Include(r => r.sesija)!.ThenInclude(s => s.mentor)
                .Include(r => r.sesija)!.ThenInclude(s => s.polaznik)
                .Include(r => r.sesija)!.ThenInclude(s => s.vjestina)
                .OrderByDescending(r => r.datum);

            return View(await upit.ToListAsync());
        }

        // DETALJI
        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var r = await _context.recenzijes
                .Include(x => x.ocjenjivac)
                .Include(x => x.ocijenjeni)
                .Include(x => x.sesija)!.ThenInclude(s => s.vjestina)
                .Include(x => x.sesija)!.ThenInclude(s => s.mentor)
                .Include(x => x.sesija)!.ThenInclude(s => s.polaznik)
                .FirstOrDefaultAsync(x => x.id == id);

            if (r == null) return NotFound();
            return View(r);
        }

        // CREATE
        public IActionResult Create()
        {
            NapuniSesije();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("sesija_id,ocijenjeni_id,ocjena,komentar")] recenzije r)
        {
            ModelState.Remove("ocjenjivac");
            ModelState.Remove("ocijenjeni");
            ModelState.Remove("sesija");

            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userIdStr, out var userId)) return Forbid();
            r.ocjenjivac_id = userId;

            // VALIDACIJA
            if (r.sesija_id <= 0) ModelState.AddModelError(nameof(r.sesija_id), "Odaberi sesiju.");
            if (r.ocijenjeni_id == Guid.Empty) ModelState.AddModelError(nameof(r.ocijenjeni_id), "Odaberi ocijenjenog.");
            if (r.ocjenjivac_id == r.ocijenjeni_id) ModelState.AddModelError(string.Empty, "Ne možeš recenzirati samog sebe.");
            if (r.ocjena < 1 || r.ocjena > 5) ModelState.AddModelError(nameof(r.ocjena), "Ocjena mora biti između 1 i 5.");

            // provjeri sesiju
            var sesija = await _context.Sesije
                .Include(s => s.mentor)
                .Include(s => s.polaznik)
                .FirstOrDefaultAsync(s => s.id == r.sesija_id);

            if (sesija == null)
                ModelState.AddModelError(nameof(r.sesija_id), "Sesija ne postoji.");
            else
            {
                // samo druga osoba iz sesije može biti ocijenjena
                var validni = new[] { sesija.mentor_id, sesija.polaznik_id };
                if (!validni.Contains(r.ocijenjeni_id))
                    ModelState.AddModelError(nameof(r.ocijenjeni_id), "Ocijenjeni mora biti sudionik sesije.");
            }

            // jedinstvenost
            bool exists = await _context.recenzijes.AnyAsync(x =>
                x.sesija_id == r.sesija_id && x.ocjenjivac_id == r.ocjenjivac_id);
            if (exists) ModelState.AddModelError(string.Empty, "Već postoji tvoja recenzija za ovu sesiju.");

            if (!ModelState.IsValid)
            {
                NapuniSesije(r.sesija_id, r.ocijenjeni_id);
                return View(r);
            }

            r.datum = DateTime.UtcNow;
            _context.recenzijes.Add(r);
            await _context.SaveChangesAsync();
            TempData["ok"] = "Recenzija je dodana.";
            return RedirectToAction(nameof(Index));
        }

        // EDIT
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var r = await _context.recenzijes
                .Include(x => x.sesija)!.ThenInclude(s => s.mentor)
                .Include(x => x.sesija)!.ThenInclude(s => s.polaznik)
                .FirstOrDefaultAsync(x => x.id == id);

            if (r == null) return NotFound();

            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (r.ocjenjivac_id != userId) return Forbid();

            NapuniSesije(r.sesija_id, r.ocijenjeni_id);
            ViewBag.OcjenjivacIme = r.ocjenjivac?.prikazno_ime ?? r.ocjenjivac?.korisnicko_ime;
            return View(r);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("id,sesija_id,ocijenjeni_id,ocjena,komentar,datum")] recenzije r)
        {
            if (id != r.id) return NotFound();

            ModelState.Remove("ocjenjivac");
            ModelState.Remove("ocijenjeni");
            ModelState.Remove("sesija");

            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var postojece = await _context.recenzijes.AsNoTracking().FirstOrDefaultAsync(x => x.id == id);
            if (postojece == null) return NotFound();
            if (postojece.ocjenjivac_id != userId) return Forbid();

            r.ocjenjivac_id = userId;

            if (r.ocjena < 1 || r.ocjena > 5)
                ModelState.AddModelError(nameof(r.ocjena), "Ocjena mora biti između 1 i 5.");
            if (r.ocijenjeni_id == userId)
                ModelState.AddModelError(string.Empty, "Ne možeš recenzirati samog sebe.");

            bool exists = await _context.recenzijes.AnyAsync(x =>
                x.id != r.id && x.sesija_id == r.sesija_id && x.ocjenjivac_id == r.ocjenjivac_id);
            if (exists) ModelState.AddModelError(string.Empty, "Već postoji tvoja recenzija za ovu sesiju.");

            if (!ModelState.IsValid)
            {
                NapuniSesije(r.sesija_id, r.ocijenjeni_id);
                return View(r);
            }

            _context.Update(r);
            await _context.SaveChangesAsync();
            TempData["ok"] = "Recenzija je izmijenjena.";
            return RedirectToAction(nameof(Index));
        }

        // DELETE
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var r = await _context.recenzijes
                .Include(x => x.ocjenjivac)
                .Include(x => x.ocijenjeni)
                .Include(x => x.sesija)!.ThenInclude(s => s.vjestina)
                .FirstOrDefaultAsync(x => x.id == id);

            if (r == null) return NotFound();

            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (r.ocjenjivac_id != userId) return Forbid();

            return View(r);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var r = await _context.recenzijes.FindAsync(id);
            if (r != null)
            {
                var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                if (r.ocjenjivac_id != userId) return Forbid();

                _context.recenzijes.Remove(r);
                await _context.SaveChangesAsync();
            }
            TempData["ok"] = "Recenzija je obrisana.";
            return RedirectToAction(nameof(Index));
        }

        // HELPER
        private void NapuniSesije(int? sesijaId = null, Guid? ocijenjeniId = null)
        {
            var sesije = _context.Sesije
                .Include(s => s.mentor)
                .Include(s => s.polaznik)
                .Include(s => s.vjestina)
                .Select(s => new
                {
                    s.id,
                    tekst = (s.mentor.prikazno_ime ?? s.mentor.korisnicko_ime) + " → " +
                            (s.polaznik.prikazno_ime ?? s.polaznik.korisnicko_ime) + " — " +
                            s.vjestina.naziv
                })
                .OrderBy(s => s.tekst)
                .ToList();

            ViewBag.sesija_id = new SelectList(sesije, "id", "tekst", sesijaId);

            // ako znamo sesiju, ponudi samo drugu osobu
            if (sesijaId.HasValue)
            {
                var sesija = _context.Sesije
                    .Include(s => s.mentor)
                    .Include(s => s.polaznik)
                    .FirstOrDefault(s => s.id == sesijaId.Value);

                if (sesija != null)
                {
                    var currentId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                    Guid otherId = sesija.mentor_id == currentId ? sesija.polaznik_id : sesija.mentor_id;

                    var other = _context.Korisnici
                        .Where(k => k.id == otherId)
                        .Select(k => new { k.id, tekst = k.prikazno_ime ?? k.korisnicko_ime })
                        .ToList();

                    ViewBag.ocijenjeni_id = new SelectList(other, "id", "tekst", ocijenjeniId);
                }
            }
        }
    }
}
