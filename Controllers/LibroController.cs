using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using S4T1_GesBiblioteca.Data;
using S4T1_GesBiblioteca.Models;

namespace S4T1_GesBiblioteca.Controllers
{
    public class LibroController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LibroController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Libro
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Libro.Include(l => l.Categoria);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Libro/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var libroModel = await _context.Libro
                .Include(l => l.Categoria)
                .FirstOrDefaultAsync(m => m.LibroId == id);
            if (libroModel == null)
            {
                return NotFound();
            }

            return View(libroModel);
        }

        // GET: Libro/Create
        public IActionResult Create()
        {
            ViewData["CategoriaId"] = new SelectList(_context.Categorias, "CategoriaId", "Nombre");
            return View();
        }

        // POST: Libro/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("LibroId,ISBN,Titulo,Autor,AñoPublicacion,CategoriaId")] LibroModel libroModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(libroModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoriaId"] = new SelectList(_context.Categorias, "CategoriaId", "Nombre", libroModel.CategoriaId);
            return View(libroModel);
        }

        // GET: Libro/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var libroModel = await _context.Libro.FindAsync(id);
            if (libroModel == null)
            {
                return NotFound();
            }
            ViewData["CategoriaId"] = new SelectList(_context.Categorias, "CategoriaId", "Nombre", libroModel.CategoriaId);
            return View(libroModel);
        }

        // POST: Libro/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("LibroId,ISBN,Titulo,Autor,AñoPublicacion,CategoriaId")] LibroModel libroModel)
        {
            if (id != libroModel.LibroId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(libroModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LibroModelExists(libroModel.LibroId))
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
            ViewData["CategoriaId"] = new SelectList(_context.Categorias, "CategoriaId", "Nombre", libroModel.CategoriaId);
            return View(libroModel);
        }

        // GET: Libro/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var libroModel = await _context.Libro
                .Include(l => l.Categoria)
                .FirstOrDefaultAsync(m => m.LibroId == id);
            if (libroModel == null)
            {
                return NotFound();
            }

            return View(libroModel);
        }

        // POST: Libro/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var libroModel = await _context.Libro.FindAsync(id);
            if (libroModel != null)
            {
                _context.Libro.Remove(libroModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool LibroModelExists(int id)
        {
            return _context.Libro.Any(e => e.LibroId == id);
        }
    }
}
