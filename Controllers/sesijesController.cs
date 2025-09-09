using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SkillSwap.Models;

namespace SkillSwap.Controllers
{
    [Authorize]
    public class sesijesController : Controller
    {
        private readonly SkillSwapContext _context;
        public sesijesController(SkillSwapContext context) => _context = context;

        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var upit = _context.Sesije
                .Include(s => s.mentor)
                .Include(s => s.polaznik)
                .Include(s => s.vjestina)
                .OrderByDescending(s => s.pocetak);

            return View(await upit.ToListAsync());
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var s = await _context.Sesije
                .Include(x => x.mentor)
                .Include(x => x.polaznik)
                .Include(x => x.vjestina)
                .FirstOrDefaultAsync(m => m.id == id);

            if (s == null) return NotFound();
            return View(s);
        }

        public IActionResult Create()
        {
            NapuniDropdownove();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("mentor_id,polaznik_id,vjestina_id,pocetak,kraj,status,biljeske")] sesije s)
        {
            ModelState.Remove("mentor");
            ModelState.Remove("polaznik");
            ModelState.Remove("vjestina");

            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userIdStr, out var userId)) return Forbid();

            // pravilo: barem jedan sudionik = ja
            if (s.mentor_id != userId && s.polaznik_id != userId)
                ModelState.AddModelError(string.Empty, "Moraš biti mentor ili polaznik sesije koju kreiraš.");

            if (s.vjestina_id <= 0) ModelState.AddModelError(nameof(s.vjestina_id), "Odaberi vještinu.");
            if (s.pocetak == default) ModelState.AddModelError(nameof(s.pocetak), "Postavi početak.");
            if (s.kraj.HasValue && s.kraj <= s.pocetak) ModelState.AddModelError(nameof(s.kraj), "Kraj mora biti poslije početka.");

            if (!await _context.Korisnici.AnyAsync(k => k.id == s.mentor_id))
                ModelState.AddModelError(nameof(s.mentor_id), "Mentor ne postoji.");
            if (!await _context.Korisnici.AnyAsync(k => k.id == s.polaznik_id))
                ModelState.AddModelError(nameof(s.polaznik_id), "Polaznik ne postoji.");
            if (!await _context.Vjestine.AnyAsync(v => v.id == s.vjestina_id))
                ModelState.AddModelError(nameof(s.vjestina_id), "Vještina ne postoji.");

            if (!ModelState.IsValid)
            {
                NapuniDropdownove(s.mentor_id, s.polaznik_id, s.vjestina_id);
                return View(s);
            }

            _context.Sesije.Add(s);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var s = await _context.Sesije.FindAsync(id);
            if (s == null) return NotFound();

            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (s.mentor_id != userId && s.polaznik_id != userId) return Forbid();

            NapuniDropdownove(s.mentor_id, s.polaznik_id, s.vjestina_id);
            return View(s);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("id,mentor_id,polaznik_id,vjestina_id,pocetak,kraj,status,biljeske")] sesije s)
        {
            if (id != s.id) return NotFound();

            ModelState.Remove("mentor");
            ModelState.Remove("polaznik");
            ModelState.Remove("vjestina");

            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var stara = await _context.Sesije.AsNoTracking().FirstOrDefaultAsync(x => x.id == id);
            if (stara == null) return NotFound();
            if (stara.mentor_id != userId && stara.polaznik_id != userId) return Forbid();

            if (s.kraj.HasValue && s.kraj <= s.pocetak)
                ModelState.AddModelError(nameof(s.kraj), "Kraj mora biti poslije početka.");

            if (!ModelState.IsValid)
            {
                NapuniDropdownove(s.mentor_id, s.polaznik_id, s.vjestina_id);
                return View(s);
            }

            _context.Update(s);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var s = await _context.Sesije
                .Include(x => x.mentor)
                .Include(x => x.polaznik)
                .Include(x => x.vjestina)
                .FirstOrDefaultAsync(m => m.id == id);
            if (s == null) return NotFound();

            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (s.mentor_id != userId && s.polaznik_id != userId) return Forbid();

            return View(s);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var s = await _context.Sesije.FindAsync(id);
            if (s != null)
            {
                var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                if (s.mentor_id != userId && s.polaznik_id != userId) return Forbid();

                _context.Sesije.Remove(s);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private void NapuniDropdownove(Guid? mentorId = null, Guid? polaznikId = null, int? vjestinaId = null)
        {
            var korisnici = _context.Korisnici
                .Select(k => new { k.id, tekst = (k.prikazno_ime ?? k.korisnicko_ime) })
                .OrderBy(k => k.tekst).ToList();

            var vjestine = _context.Vjestine
                .Select(v => new { v.id, v.naziv })
                .OrderBy(v => v.naziv).ToList();

            ViewData["mentor_id"] = new SelectList(korisnici, "id", "tekst", mentorId);
            ViewData["polaznik_id"] = new SelectList(korisnici, "id", "tekst", polaznikId);
            ViewData["vjestina_id"] = new SelectList(vjestine, "id", "naziv", vjestinaId);
        }
    }
}
