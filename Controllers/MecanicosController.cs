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
    public class MecanicosController : Controller
    {
        private readonly DatosDbContext _context;

        public MecanicosController(DatosDbContext context)
        {
            _context = context;
        }

        // GET: Mecanicos
        public async Task<IActionResult> Index()
        {
            return View(await _context.Mecanicos.ToListAsync());
        }

        // GET: Mecanicos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mecanicoModel = await _context.Mecanicos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (mecanicoModel == null)
            {
                return NotFound();
            }

            return View(mecanicoModel);
        }

        // GET: Mecanicos/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Mecanicos/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nombres,Apellidos,Especialidad,Telefono,Id,isDelete")] MecanicoModel mecanicoModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(mecanicoModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(mecanicoModel);
        }

        // GET: Mecanicos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mecanicoModel = await _context.Mecanicos.FindAsync(id);
            if (mecanicoModel == null)
            {
                return NotFound();
            }
            return View(mecanicoModel);
        }

        // POST: Mecanicos/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Nombres,Apellidos,Especialidad,Telefono,Id,FechaCreacion,FechaActualizacion,isDelete")] MecanicoModel mecanicoModel)
        {
            if (id != mecanicoModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(mecanicoModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MecanicoModelExists(mecanicoModel.Id))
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
            return View(mecanicoModel);
        }

        // GET: Mecanicos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mecanicoModel = await _context.Mecanicos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (mecanicoModel == null)
            {
                return NotFound();
            }

            return View(mecanicoModel);
        }

        // POST: Mecanicos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var mecanicoModel = await _context.Mecanicos.FindAsync(id);
            if (mecanicoModel != null)
            {
                _context.Mecanicos.Remove(mecanicoModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MecanicoModelExists(int id)
        {
            return _context.Mecanicos.Any(e => e.Id == id);
        }
    }
}
