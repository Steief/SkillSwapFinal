using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SkillSwap.Models;

namespace SkillSwap.Controllers
{
    [Authorize]
    public class SesijesController : Controller
    {
        private readonly SkillSwapContext _context;
        public SesijesController(SkillSwapContext context) => _context = context;

        // INDEX
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var sesije = await _context.Sesije
                .Include(s => s.mentor)
                .Include(s => s.polaznik)
                .Include(s => s.vjestina)
                .OrderByDescending(s => s.pocetak)
                .ToListAsync();

            return View(sesije);
        }

        // DETAILS
        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var sesija = await _context.Sesije
                .Include(s => s.mentor)
                .Include(s => s.polaznik)
                .Include(s => s.vjestina)
                .FirstOrDefaultAsync(m => m.id == id);

            if (sesija == null) return NotFound();

            return View(sesija);
        }

        // CREATE (GET)
        public IActionResult Create()
        {
            NapuniDropdownove();
            return View();
        }

        // CREATE (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("mentor_id,polaznik_id,vjestina_id,pocetak,kraj,status,biljeske")] sesije s)
        {
            ModelState.Remove("mentor");
            ModelState.Remove("polaznik");
            ModelState.Remove("vjestina");

            if (s.mentor_id == Guid.Empty)
                ModelState.AddModelError(nameof(s.mentor_id), "Mentor je obavezan.");
            if (s.polaznik_id == Guid.Empty)
                ModelState.AddModelError(nameof(s.polaznik_id), "Polaznik je obavezan.");
            if (s.vjestina_id <= 0)
                ModelState.AddModelError(nameof(s.vjestina_id), "Vještina je obavezna.");
            if (s.mentor_id == s.polaznik_id)
                ModelState.AddModelError(string.Empty, "Mentor i polaznik ne mogu biti ista osoba.");

            if (!ModelState.IsValid)
            {
                NapuniDropdownove(s.mentor_id, s.polaznik_id, s.vjestina_id);
                return View(s);
            }

            _context.Sesije.Add(s);
            await _context.SaveChangesAsync();
            TempData["ok"] = "Sesija je dodana.";
            return RedirectToAction(nameof(Index));
        }

        // EDIT (GET)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var sesija = await _context.Sesije.FindAsync(id);
            if (sesija == null) return NotFound();

            NapuniDropdownove(sesija.mentor_id, sesija.polaznik_id, sesija.vjestina_id);
            return View(sesija);
        }

        // EDIT (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("id,mentor_id,polaznik_id,vjestina_id,pocetak,kraj,status,biljeske")] sesije s)
        {
            if (id != s.id) return NotFound();

            ModelState.Remove("mentor");
            ModelState.Remove("polaznik");
            ModelState.Remove("vjestina");

            if (s.mentor_id == Guid.Empty)
                ModelState.AddModelError(nameof(s.mentor_id), "Mentor je obavezan.");
            if (s.polaznik_id == Guid.Empty)
                ModelState.AddModelError(nameof(s.polaznik_id), "Polaznik je obavezan.");
            if (s.vjestina_id <= 0)
                ModelState.AddModelError(nameof(s.vjestina_id), "Vještina je obavezna.");
            if (s.mentor_id == s.polaznik_id)
                ModelState.AddModelError(string.Empty, "Mentor i polaznik ne mogu biti ista osoba.");

            if (!ModelState.IsValid)
            {
                NapuniDropdownove(s.mentor_id, s.polaznik_id, s.vjestina_id);
                return View(s);
            }

            try
            {
                _context.Update(s);
                await _context.SaveChangesAsync();
                TempData["ok"] = "Sesija je izmijenjena.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Sesije.AnyAsync(x => x.id == s.id))
                    return NotFound();
                throw;
            }
        }

        // DELETE (GET)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var sesija = await _context.Sesije
                .Include(s => s.mentor)
                .Include(s => s.polaznik)
                .Include(s => s.vjestina)
                .FirstOrDefaultAsync(m => m.id == id);

            if (sesija == null) return NotFound();

            return View(sesija);
        }

        // DELETE (POST)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var sesija = await _context.Sesije.FindAsync(id);
            if (sesija != null)
            {
                _context.Sesije.Remove(sesija);
                await _context.SaveChangesAsync();
            }

            TempData["ok"] = "Sesija je obrisana.";
            return RedirectToAction(nameof(Index));
        }

        private void NapuniDropdownove(Guid? mentorId = null, Guid? polaznikId = null, int? vjestinaId = null)
        {
            ViewBag.mentor_id = new SelectList(
                _context.Korisnici.OrderBy(k => k.prikazno_ime ?? k.korisnicko_ime),
                "id", "prikazno_ime", mentorId);

            ViewBag.polaznik_id = new SelectList(
                _context.Korisnici.OrderBy(k => k.prikazno_ime ?? k.korisnicko_ime),
                "id", "prikazno_ime", polaznikId);

            ViewBag.vjestina_id = new SelectList(
                _context.Vjestine.OrderBy(v => v.naziv),
                "id", "naziv", vjestinaId);
        }
    }
}
