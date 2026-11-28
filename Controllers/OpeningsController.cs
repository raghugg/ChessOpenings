using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ChessOpenings.Data;
using ChessOpenings.Models;
using Microsoft.AspNetCore.Authorization;

namespace ChessOpenings.Controllers
{
    public class OpeningsController : Controller
    {
        private const int PageSize = 10;

        private readonly ApplicationDbContext _context;

        public OpeningsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Openings
        public async Task<IActionResult> Index(OpeningCategory? category, int page = 1)
        {
            var query = _context.Opening.AsQueryable();
            if (category != null)
            {
                query = query.Where(o => o.Category == category);
            }

            var total = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(total / (double)PageSize);
            page = Math.Clamp(page, 1, Math.Max(totalPages, 1));

            ViewData["Page"] = page;
            ViewData["TotalPages"] = totalPages;
            ViewData["Category"] = category;

            var openings = await query
                .OrderBy(o => o.OpeningName)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();
            return View(openings);
        }

        // GET: Openings/ShowSearchForm
        public async Task<IActionResult> ShowSearchForm()
        {
            return View();
        }

        // GET: Openings/ShowSearchResults
        public async Task<IActionResult> ShowSearchResults(string? SearchPhrase)
        {
            if (string.IsNullOrWhiteSpace(SearchPhrase))
            {
                return RedirectToAction(nameof(Index));
            }

            var phrase = SearchPhrase.Trim().ToLower();
            ViewData["SearchPhrase"] = SearchPhrase.Trim();
            var results = await _context.Opening
                .Where(o => o.OpeningName.ToLower().Contains(phrase)
                    || (o.EcoCode != null && o.EcoCode.ToLower() == phrase))
                .OrderBy(o => o.OpeningName)
                .ToListAsync();
            return View("Index", results);
        }

        // GET: Openings/Random
        public async Task<IActionResult> Random()
        {
            var count = await _context.Opening.CountAsync();
            if (count == 0)
            {
                return RedirectToAction(nameof(Index));
            }

            var opening = await _context.Opening
                .OrderBy(o => o.Id)
                .Skip(System.Random.Shared.Next(count))
                .FirstAsync();
            return RedirectToAction(nameof(Details), new { id = opening.Id });
        }

        // GET: Openings/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var opening = await _context.Opening
                .FirstOrDefaultAsync(m => m.Id == id);
            if (opening == null)
            {
                return NotFound();
            }

            return View(opening);
        }

        // GET: Openings/Create
        [Authorize]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Openings/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,OpeningName,EcoCode,Category,Description,OpeningPGN")] Opening opening)
        {
            if (ModelState.IsValid)
            {
                _context.Add(opening);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(opening);
        }

        // GET: Openings/Edit/5
        [Authorize]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var opening = await _context.Opening.FindAsync(id);
            if (opening == null)
            {
                return NotFound();
            }
            return View(opening);
        }

        // POST: Openings/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,OpeningName,EcoCode,Category,Description,OpeningPGN")] Opening opening)
        {
            if (id != opening.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(opening);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OpeningExists(opening.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(opening);
        }

        // GET: Openings/Delete/5
        [Authorize]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var opening = await _context.Opening
                .FirstOrDefaultAsync(m => m.Id == id);
            if (opening == null)
            {
                return NotFound();
            }

            return View(opening);
        }

        // POST: Openings/Delete/5
        [Authorize]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var opening = await _context.Opening.FindAsync(id);
            if (opening != null)
            {
                _context.Opening.Remove(opening);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool OpeningExists(int id)
        {
            return _context.Opening.Any(e => e.Id == id);
        }
    }
}
