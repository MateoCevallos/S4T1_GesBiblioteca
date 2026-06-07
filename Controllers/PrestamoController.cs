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
    public class PrestamoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PrestamoController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Prestamo
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Prestamo.Include(p => p.Empleado).Include(p => p.Libro).Include(p => p.Usuario);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Prestamo/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var prestamoModel = await _context.Prestamo
                .Include(p => p.Empleado)
                .Include(p => p.Libro)
                .Include(p => p.Usuario)
                .FirstOrDefaultAsync(m => m.PrestamoId == id);
            if (prestamoModel == null)
            {
                return NotFound();
            }

            return View(prestamoModel);
        }

        // GET: Prestamo/Create
        public IActionResult Create()
        {
            ViewData["EmpleadoId"] = new SelectList(_context.Empleado, "EmpleadoId", "Apellido");
            ViewData["LibroId"] = new SelectList(_context.Libro, "LibroId", "Titulo");
            ViewData["UsuarioId"] = new SelectList(_context.Usuario, "UsuarioId", "Apellido");
            return View();
        }

        // POST: Prestamo/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PrestamoId,UsuarioId,LibroId,EmpleadoId,FechaPrestamo,FechaDevolucion")] PrestamoModel prestamoModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(prestamoModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["EmpleadoId"] = new SelectList(_context.Empleado, "EmpleadoId", "Apellido", prestamoModel.EmpleadoId);
            ViewData["LibroId"] = new SelectList(_context.Libro, "LibroId", "Titulo", prestamoModel.LibroId);
            ViewData["UsuarioId"] = new SelectList(_context.Usuario, "UsuarioId", "Apellido", prestamoModel.UsuarioId);
            return View(prestamoModel);
        }

        // GET: Prestamo/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var prestamoModel = await _context.Prestamo.FindAsync(id);
            if (prestamoModel == null)
            {
                return NotFound();
            }
            ViewData["EmpleadoId"] = new SelectList(_context.Empleado, "EmpleadoId", "Apellido", prestamoModel.EmpleadoId);
            ViewData["LibroId"] = new SelectList(_context.Libro, "LibroId", "Titulo", prestamoModel.LibroId);
            ViewData["UsuarioId"] = new SelectList(_context.Usuario, "UsuarioId", "Apellido", prestamoModel.UsuarioId);
            return View(prestamoModel);
        }

        // POST: Prestamo/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PrestamoId,UsuarioId,LibroId,EmpleadoId,FechaPrestamo,FechaDevolucion")] PrestamoModel prestamoModel)
        {
            if (id != prestamoModel.PrestamoId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(prestamoModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PrestamoModelExists(prestamoModel.PrestamoId))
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
            ViewData["EmpleadoId"] = new SelectList(_context.Empleado, "EmpleadoId", "Apellido", prestamoModel.EmpleadoId);
            ViewData["LibroId"] = new SelectList(_context.Libro, "LibroId", "Titulo", prestamoModel.LibroId);
            ViewData["UsuarioId"] = new SelectList(_context.Usuario, "UsuarioId", "Apellido", prestamoModel.UsuarioId);
            return View(prestamoModel);
        }

        // GET: Prestamo/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var prestamoModel = await _context.Prestamo
                .Include(p => p.Empleado)
                .Include(p => p.Libro)
                .Include(p => p.Usuario)
                .FirstOrDefaultAsync(m => m.PrestamoId == id);
            if (prestamoModel == null)
            {
                return NotFound();
            }

            return View(prestamoModel);
        }

        // POST: Prestamo/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var prestamoModel = await _context.Prestamo.FindAsync(id);
            if (prestamoModel != null)
            {
                _context.Prestamo.Remove(prestamoModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PrestamoModelExists(int id)
        {
            return _context.Prestamo.Any(e => e.PrestamoId == id);
        }
    }
}
