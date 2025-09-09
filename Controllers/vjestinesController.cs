using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using SkillSwap.Models;

namespace SkillSwap.Controllers
{
    [Authorize] // default: sve zahtijeva login
    public class VjestinesController : Controller
    {
        private readonly SkillSwapContext _context;

        public VjestinesController(SkillSwapContext context)
        {
            _context = context;
        }

        // GET: Vjestines
        [AllowAnonymous]
        public async Task<IActionResult> Index(string? q, int? kategorijaId)
        {
            ViewBag.Kategorije = new SelectList(
                await _context.Kategorije_vjestina.OrderBy(k => k.naziv).ToListAsync(),
                "id", "naziv", kategorijaId
            );

            var upit = _context.Vjestine
                .Include(v => v.kategorija)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
                upit = upit.Where(v => v.naziv.Contains(q));

            if (kategorijaId.HasValue)
                upit = upit.Where(v => v.kategorija_id == kategorijaId.Value);

            ViewBag.Q = q;
            return View(await upit.OrderBy(v => v.naziv).ToListAsync());
        }

        // GET: Vjestines/Details/5
        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var vjestina = await _context.Vjestine
                .Include(v => v.kategorija)
                .FirstOrDefaultAsync(m => m.id == id);

            if (vjestina == null) return NotFound();

            return View(vjestina);
        }

        // GET: Vjestines/Create
        public IActionResult Create()
        {
            ViewData["kategorija_id"] = new SelectList(_context.Kategorije_vjestina, "id", "naziv");
            return View();
        }

        // POST: Vjestines/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("naziv,kategorija_id")] vjestine vjestina)
        {
            // IGNORIRAJ navigacijsko svojstvo koje se ne bind-a iz forme
            ModelState.Remove("kategorija");

            // osnovna validacija
            if (string.IsNullOrWhiteSpace(vjestina.naziv))
                ModelState.AddModelError(nameof(vjestina.naziv), "Naziv je obavezan.");
            if (vjestina.kategorija_id <= 0)
                ModelState.AddModelError(nameof(vjestina.kategorija_id), "Odaberi kategoriju.");

            // unikat: (naziv, kategorija)
            bool exists = await _context.Vjestine.AnyAsync(v =>
                v.naziv == vjestina.naziv && v.kategorija_id == vjestina.kategorija_id);

            if (exists)
                ModelState.AddModelError(string.Empty, "Vještina s tim nazivom već postoji u odabranoj kategoriji.");

            if (!ModelState.IsValid)
            {
                ViewData["kategorija_id"] = new SelectList(_context.Kategorije_vjestina, "id", "naziv", vjestina.kategorija_id);
                return View(vjestina);
            }

            try
            {
                _context.Add(vjestina);
                await _context.SaveChangesAsync();
                TempData["ok"] = "Vještina je dodana.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty, "Već postoji ista kombinacija naziva i kategorije.");
                ViewData["kategorija_id"] = new SelectList(_context.Kategorije_vjestina, "id", "naziv", vjestina.kategorija_id);
                return View(vjestina);
            }
        }

        // GET: Vjestines/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var vjestina = await _context.Vjestine.FindAsync(id);
            if (vjestina == null) return NotFound();

            ViewData["kategorija_id"] = new SelectList(_context.Kategorije_vjestina, "id", "naziv", vjestina.kategorija_id);
            return View(vjestina);
        }

        // POST: Vjestines/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("id,naziv,kategorija_id")] vjestine vjestina)
        {
            if (id != vjestina.id) return NotFound();

            // IGNORIRAJ navigacijsko svojstvo koje se ne bind-a iz forme
            ModelState.Remove("kategorija");

            // validacija
            if (string.IsNullOrWhiteSpace(vjestina.naziv))
                ModelState.AddModelError(nameof(vjestina.naziv), "Naziv je obavezan.");
            if (vjestina.kategorija_id <= 0)
                ModelState.AddModelError(nameof(vjestina.kategorija_id), "Odaberi kategoriju.");

            // unikat za drugi zapis
            bool exists = await _context.Vjestine.AnyAsync(v =>
                v.id != vjestina.id &&
                v.naziv == vjestina.naziv &&
                v.kategorija_id == vjestina.kategorija_id);

            if (exists)
                ModelState.AddModelError(string.Empty, "Vještina s tim nazivom već postoji u odabranoj kategoriji.");

            if (!ModelState.IsValid)
            {
                ViewData["kategorija_id"] = new SelectList(_context.Kategorije_vjestina, "id", "naziv", vjestina.kategorija_id);
                return View(vjestina);
            }

            try
            {
                _context.Update(vjestina);
                await _context.SaveChangesAsync();
                TempData["ok"] = "Vještina je izmijenjena.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                bool existsById = await _context.Vjestine.AnyAsync(e => e.id == vjestina.id);
                if (!existsById) return NotFound();
                throw;
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty, "Već postoji ista kombinacija naziva i kategorije.");
                ViewData["kategorija_id"] = new SelectList(_context.Kategorije_vjestina, "id", "naziv", vjestina.kategorija_id);
                return View(vjestina);
            }
        }

        // GET: Vjestines/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var vjestina = await _context.Vjestine
                .Include(v => v.kategorija)
                .FirstOrDefaultAsync(m => m.id == id);

            if (vjestina == null) return NotFound();

            return View(vjestina);
        }

        // POST: Vjestines/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var vjestina = await _context.Vjestine.FindAsync(id);
            if (vjestina != null)
                _context.Vjestine.Remove(vjestina);

            await _context.SaveChangesAsync();
            TempData["ok"] = "Vještina je obrisana.";
            return RedirectToAction(nameof(Index));
        }
    }
}
