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
    public class VehiculosController : Controller
    {
        private readonly DatosDbContext _context;

        public VehiculosController(DatosDbContext context)
        {
            _context = context;
        }

        // GET: Vehiculos
        public async Task<IActionResult> Index()
        {
            var datosDbContext = _context.Vehiculos.Include(v => v.ClienteModel);
            return View(await datosDbContext.ToListAsync());
        }

        // GET: Vehiculos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vehiculoModel = await _context.Vehiculos
                .Include(v => v.ClienteModel)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (vehiculoModel == null)
            {
                return NotFound();
            }

            return View(vehiculoModel);
        }

        // GET: Vehiculos/Create
        public IActionResult Create()
        {
            ViewData["ClienteModelId"] = new SelectList(_context.Clientes, "Id", "Apellidos");
            return View();
        }

        // POST: Vehiculos/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Marca,Modelo,Anio,Placa,ClienteModelId,Id,isDelete")] VehiculoModel vehiculoModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(vehiculoModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ClienteModelId"] = new SelectList(_context.Clientes, "Id", "Apellidos", vehiculoModel.ClienteModelId);
            return View(vehiculoModel);
        }

        // GET: Vehiculos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vehiculoModel = await _context.Vehiculos.FindAsync(id);
            if (vehiculoModel == null)
            {
                return NotFound();
            }
            ViewData["ClienteModelId"] = new SelectList(_context.Clientes, "Id", "Apellidos", vehiculoModel.ClienteModelId);
            return View(vehiculoModel);
        }

        // POST: Vehiculos/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Marca,Modelo,Anio,Placa,ClienteModelId,Id,FechaCreacion,FechaActualizacion,isDelete")] VehiculoModel vehiculoModel)
        {
            if (id != vehiculoModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(vehiculoModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VehiculoModelExists(vehiculoModel.Id))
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
            ViewData["ClienteModelId"] = new SelectList(_context.Clientes, "Id", "Apellidos", vehiculoModel.ClienteModelId);
            return View(vehiculoModel);
        }

        // GET: Vehiculos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vehiculoModel = await _context.Vehiculos
                .Include(v => v.ClienteModel)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (vehiculoModel == null)
            {
                return NotFound();
            }

            return View(vehiculoModel);
        }

        // POST: Vehiculos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var vehiculoModel = await _context.Vehiculos.FindAsync(id);
            if (vehiculoModel != null)
            {
                _context.Vehiculos.Remove(vehiculoModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool VehiculoModelExists(int id)
        {
            return _context.Vehiculos.Any(e => e.Id == id);
        }
    }
}
