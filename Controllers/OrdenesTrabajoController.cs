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
    public class OrdenesTrabajoController : Controller
    {
        private readonly DatosDbContext _context;

        public OrdenesTrabajoController(DatosDbContext context)
        {
            _context = context;
        }

        // GET: OrdenesTrabajo
        public async Task<IActionResult> Index()
        {
            var datosDbContext = _context.OrdenesTrabajo.Include(o => o.MecanicoModel).Include(o => o.VehiculoModel);
            return View(await datosDbContext.ToListAsync());
        }

        // GET: OrdenesTrabajo/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ordenTrabajoModel = await _context.OrdenesTrabajo
                .Include(o => o.MecanicoModel)
                .Include(o => o.VehiculoModel)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (ordenTrabajoModel == null)
            {
                return NotFound();
            }

            return View(ordenTrabajoModel);
        }

        // GET: OrdenesTrabajo/Create
        public IActionResult Create()
        {
            ViewData["MecanicoModelId"] = new SelectList(_context.Mecanicos, "Id", "Apellidos");
            ViewData["VehiculoModelId"] = new SelectList(_context.Vehiculos, "Id", "Marca");
            return View();
        }

        // POST: OrdenesTrabajo/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FechaIngreso,FechaEntrega,Estado,VehiculoModelId,MecanicoModelId,Id,FechaCreacion,FechaActualizacion,isDelete")] OrdenTrabajoModel ordenTrabajoModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(ordenTrabajoModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["MecanicoModelId"] = new SelectList(_context.Mecanicos, "Id", "Apellidos", ordenTrabajoModel.MecanicoModelId);
            ViewData["VehiculoModelId"] = new SelectList(_context.Vehiculos, "Id", "Marca", ordenTrabajoModel.VehiculoModelId);
            return View(ordenTrabajoModel);
        }

        // GET: OrdenesTrabajo/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ordenTrabajoModel = await _context.OrdenesTrabajo.FindAsync(id);
            if (ordenTrabajoModel == null)
            {
                return NotFound();
            }
            ViewData["MecanicoModelId"] = new SelectList(_context.Mecanicos, "Id", "Apellidos", ordenTrabajoModel.MecanicoModelId);
            ViewData["VehiculoModelId"] = new SelectList(_context.Vehiculos, "Id", "Marca", ordenTrabajoModel.VehiculoModelId);
            return View(ordenTrabajoModel);
        }

        // POST: OrdenesTrabajo/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("FechaIngreso,FechaEntrega,Estado,VehiculoModelId,MecanicoModelId,Id,FechaCreacion,FechaActualizacion,isDelete")] OrdenTrabajoModel ordenTrabajoModel)
        {
            if (id != ordenTrabajoModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ordenTrabajoModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OrdenTrabajoModelExists(ordenTrabajoModel.Id))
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
            ViewData["MecanicoModelId"] = new SelectList(_context.Mecanicos, "Id", "Apellidos", ordenTrabajoModel.MecanicoModelId);
            ViewData["VehiculoModelId"] = new SelectList(_context.Vehiculos, "Id", "Marca", ordenTrabajoModel.VehiculoModelId);
            return View(ordenTrabajoModel);
        }

        // GET: OrdenesTrabajo/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ordenTrabajoModel = await _context.OrdenesTrabajo
                .Include(o => o.MecanicoModel)
                .Include(o => o.VehiculoModel)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (ordenTrabajoModel == null)
            {
                return NotFound();
            }

            return View(ordenTrabajoModel);
        }

        // POST: OrdenesTrabajo/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ordenTrabajoModel = await _context.OrdenesTrabajo.FindAsync(id);
            if (ordenTrabajoModel != null)
            {
                _context.OrdenesTrabajo.Remove(ordenTrabajoModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool OrdenTrabajoModelExists(int id)
        {
            return _context.OrdenesTrabajo.Any(e => e.Id == id);
        }
    }
}
