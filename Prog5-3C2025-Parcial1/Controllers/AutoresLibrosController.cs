using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Prog5_3C2025_Parcial1.Data;
using Prog5_3C2025_Parcial1.Models;

namespace Prog5_3C2025_Parcial1.Controllers
{
    public class AutoresLibrosController : Controller
    {
        private readonly AppDbContext _context;

        public AutoresLibrosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: AutoresLibros
        public async Task<IActionResult> Index()
        {
            return View(await _context.AutoresLibros.ToListAsync());
        }

        // GET: AutoresLibros/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var autoresLibros = await _context.AutoresLibros
                .FirstOrDefaultAsync(m => m.Id == id);
            if (autoresLibros == null)
            {
                return NotFound();
            }

            return View(autoresLibros);
        }

        // GET: AutoresLibros/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: AutoresLibros/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,AutorId,LibroId,TipoContribucion,FechaCreacion")] AutoresLibros autoresLibros)
        {
            if (ModelState.IsValid)
            {
                _context.Add(autoresLibros);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(autoresLibros);
        }

        // GET: AutoresLibros/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var autoresLibros = await _context.AutoresLibros.FindAsync(id);
            if (autoresLibros == null)
            {
                return NotFound();
            }
            return View(autoresLibros);
        }

        // POST: AutoresLibros/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,AutorId,LibroId,TipoContribucion,FechaCreacion")] AutoresLibros autoresLibros)
        {
            if (id != autoresLibros.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(autoresLibros);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AutoresLibrosExists(autoresLibros.Id))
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
            return View(autoresLibros);
        }

        // GET: AutoresLibros/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var autoresLibros = await _context.AutoresLibros
                .FirstOrDefaultAsync(m => m.Id == id);
            if (autoresLibros == null)
            {
                return NotFound();
            }

            return View(autoresLibros);
        }

        // POST: AutoresLibros/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var autoresLibros = await _context.AutoresLibros.FindAsync(id);
            if (autoresLibros != null)
            {
                _context.AutoresLibros.Remove(autoresLibros);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AutoresLibrosExists(int id)
        {
            return _context.AutoresLibros.Any(e => e.Id == id);
        }
    }
}
