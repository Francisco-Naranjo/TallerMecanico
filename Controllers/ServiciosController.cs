using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TallerMecanico.Data;
using TallerMecanico.Models.Entidades;

namespace TallerMecanico.Controllers
{
    public class ServiciosController : Controller
    {
        private readonly DatosDbContext _context;

        public ServiciosController(DatosDbContext context)
        {
            _context = context;
        }

        // GET: Servicios
        public async Task<IActionResult> Index()
        {
            var datosDbContext = _context.Servicios.Include(s => s.OrdenTrabajoModel);
            return View(await datosDbContext.ToListAsync());
        }

        // GET: Servicios/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var servicioModel = await _context.Servicios
                .Include(s => s.OrdenTrabajoModel)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (servicioModel == null)
            {
                return NotFound();
            }

            return View(servicioModel);
        }

        // GET: Servicios/Create
        public IActionResult Create()
        {
            ViewData["OrdenTrabajoModelId"] = new SelectList(_context.OrdenesTrabajo, "Id", "Estado");
            return View();
        }

        // POST: Servicios/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nombre,Descripcion,Precio,OrdenTrabajoModelId,Id,FechaCreacion,FechaActualizacion,isDelete")] ServicioModel servicioModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(servicioModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["OrdenTrabajoModelId"] = new SelectList(_context.OrdenesTrabajo, "Id", "Estado", servicioModel.OrdenTrabajoModelId);
            return View(servicioModel);
        }

        // GET: Servicios/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var servicioModel = await _context.Servicios.FindAsync(id);
            if (servicioModel == null)
            {
                return NotFound();
            }
            ViewData["OrdenTrabajoModelId"] = new SelectList(_context.OrdenesTrabajo, "Id", "Estado", servicioModel.OrdenTrabajoModelId);
            return View(servicioModel);
        }

        // POST: Servicios/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Nombre,Descripcion,Precio,OrdenTrabajoModelId,Id,FechaCreacion,FechaActualizacion,isDelete")] ServicioModel servicioModel)
        {
            if (id != servicioModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(servicioModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ServicioModelExists(servicioModel.Id))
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
            ViewData["OrdenTrabajoModelId"] = new SelectList(_context.OrdenesTrabajo, "Id", "Estado", servicioModel.OrdenTrabajoModelId);
            return View(servicioModel);
        }

        // GET: Servicios/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var servicioModel = await _context.Servicios
                .Include(s => s.OrdenTrabajoModel)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (servicioModel == null)
            {
                return NotFound();
            }

            return View(servicioModel);
        }

        // POST: Servicios/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var servicioModel = await _context.Servicios.FindAsync(id);
            if (servicioModel != null)
            {
                _context.Servicios.Remove(servicioModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ServicioModelExists(int id)
        {
            return _context.Servicios.Any(e => e.Id == id);
        }
    }
}
