using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SkillSwap.Models;

namespace SkillSwap.Controllers
{
    [Authorize]
    public class KorisnickeVjestineController : Controller
    {
        private readonly SkillSwapContext _db;
        public KorisnickeVjestineController(SkillSwapContext db) => _db = db;

        private Guid? CurrentUserId =>
            Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var g) ? g : (Guid?)null;

        // GET: /KorisnickeVjestine
        public async Task<IActionResult> Index()
        {
            if (CurrentUserId is null) return Challenge();

            var moje = await _db.Korisnicke_vjestine
                .Include(kv => kv.vjestina)!.ThenInclude(v => v.kategorija)
                .Where(kv => kv.korisnik_id == CurrentUserId.Value)
                .OrderByDescending(kv => kv.strana)  // prvo "Nudim", zatim "Tražim"
                .ThenBy(kv => kv.vjestina!.naziv)
                .ToListAsync();

            return View(moje);
        }

        // GET: /KorisnickeVjestine/Create
        public async Task<IActionResult> Create()
        {
            await NapuniDropove();
            return View();
        }

        // POST: /KorisnickeVjestine/Create
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("vjestina_id, strana, razina")] korisnicke_vjestine kv)
        {
            if (CurrentUserId is null) return Challenge();

            // veži na trenutnog korisnika
            kv.korisnik_id = CurrentUserId.Value;

            // validacija domene
            if (kv.razina < 1 || kv.razina > 5)
                ModelState.AddModelError(nameof(kv.razina), "Razina mora biti između 1 i 5.");

            // provjera duplikata (unikat: korisnik + vještina + strana)
            bool exists = await _db.Korisnicke_vjestine.AnyAsync(x =>
                x.korisnik_id == kv.korisnik_id &&
                x.vjestina_id == kv.vjestina_id &&
                x.strana == kv.strana);

            if (exists)
                ModelState.AddModelError(string.Empty, "Već postoji ista kombinacija (ista vještina i ista strana).");

            if (!ModelState.IsValid)
            {
                await NapuniDropove(kv.vjestina_id, kv.strana);
                return View(kv);
            }

            _db.Korisnicke_vjestine.Add(kv);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: /KorisnickeVjestine/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            if (CurrentUserId is null) return Challenge();

            var kv = await _db.Korisnicke_vjestine.FindAsync(id);
            if (kv == null || kv.korisnik_id != CurrentUserId.Value) return NotFound();

            await NapuniDropove(kv.vjestina_id, kv.strana);
            return View(kv);
        }

        // POST: /KorisnickeVjestine/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("id, vjestina_id, strana, razina, korisnik_id")] korisnicke_vjestine kv)
        {
            if (id != kv.id) return NotFound();
            if (CurrentUserId is null || kv.korisnik_id != CurrentUserId.Value) return Forbid();

            if (kv.razina < 1 || kv.razina > 5)
                ModelState.AddModelError(nameof(kv.razina), "Razina mora biti između 1 i 5.");

            // provjera duplikata za drugi zapis (ignoriraj current id)
            bool exists = await _db.Korisnicke_vjestine.AnyAsync(x =>
                x.id != kv.id &&
                x.korisnik_id == kv.korisnik_id &&
                x.vjestina_id == kv.vjestina_id &&
                x.strana == kv.strana);

            if (exists)
                ModelState.AddModelError(string.Empty, "Već postoji ista kombinacija (ista vještina i ista strana).");

            if (!ModelState.IsValid)
            {
                await NapuniDropove(kv.vjestina_id, kv.strana);
                return View(kv);
            }

            try
            {
                _db.Update(kv);
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _db.Korisnicke_vjestine.AnyAsync(x => x.id == kv.id)) return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: /KorisnickeVjestine/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            if (CurrentUserId is null) return Challenge();

            var kv = await _db.Korisnicke_vjestine
                .Include(x => x.vjestina)!.ThenInclude(v => v.kategorija)
                .FirstOrDefaultAsync(m => m.id == id && m.korisnik_id == CurrentUserId.Value);

            if (kv == null) return NotFound();

            return View(kv);
        }

        // POST: /KorisnickeVjestine/Delete/5
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (CurrentUserId is null) return Challenge();

            var kv = await _db.Korisnicke_vjestine
                .FirstOrDefaultAsync(x => x.id == id && x.korisnik_id == CurrentUserId.Value);

            if (kv != null)
            {
                _db.Korisnicke_vjestine.Remove(kv);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task NapuniDropove(int? vjestinaId = null, int? strana = null)
        {
            ViewData["vjestina_id"] = new SelectList(
                await _db.Vjestine.Include(v => v.kategorija)
                    .OrderBy(v => v.kategorija!.naziv).ThenBy(v => v.naziv)
                    .Select(v => new { v.id, label = v.naziv + " (" + v.kategorija!.naziv + ")" })
                    .ToListAsync(),
                "id", "label", vjestinaId);

            // strana: 1 = NUDIM, 2 = TRAŽIM
            ViewData["strana"] = new SelectList(
                new[]
                {
                    new { id = 1, naziv = "Nudim" },
                    new { id = 2, naziv = "Tražim" }
                }, "id", "naziv", strana);
        }
    }
}
