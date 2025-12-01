using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Clinica.Models;

namespace Clinica.Controllers
{
    public class AtencionesController : Controller
    {
        private readonly ClinicaContext _context;

        public AtencionesController(ClinicaContext context)
        {
            _context = context;
        }

        // GET: Atenciones
        public async Task<IActionResult> Index()
        {
            var clinicaContext = _context.Atenciones.Include(a => a.Cita).Include(a => a.Historial);
            return View(await clinicaContext.ToListAsync());
        }

        // GET: Atenciones/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var atencione = await _context.Atenciones
                .Include(a => a.Cita)
                .Include(a => a.Historial)
                .FirstOrDefaultAsync(m => m.AtencionId == id);
            if (atencione == null)
            {
                return NotFound();
            }

            return View(atencione);
        }

        // GET: Atenciones/Create
        public IActionResult Create()
        {
            ViewData["CitaId"] = new SelectList(_context.Citas, "CitaId", "CitaId");
            ViewData["HistorialId"] = new SelectList(_context.HistorialesClinicos, "HistorialId", "HistorialId");
            return View();
        }

        // POST: Atenciones/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("AtencionId,HistorialId,CitaId,FechaAtencion,MotivoConsulta,Diagnostico,Tratamiento")] Atencione atencione)
        {
            if (ModelState.IsValid)
            {
                _context.Add(atencione);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CitaId"] = new SelectList(_context.Citas, "CitaId", "CitaId", atencione.CitaId);
            ViewData["HistorialId"] = new SelectList(_context.HistorialesClinicos, "HistorialId", "HistorialId", atencione.HistorialId);
            return View(atencione);
        }

        // GET: Atenciones/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var atencione = await _context.Atenciones.FindAsync(id);
            if (atencione == null)
            {
                return NotFound();
            }
            ViewData["CitaId"] = new SelectList(_context.Citas, "CitaId", "CitaId", atencione.CitaId);
            ViewData["HistorialId"] = new SelectList(_context.HistorialesClinicos, "HistorialId", "HistorialId", atencione.HistorialId);
            return View(atencione);
        }

        // POST: Atenciones/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("AtencionId,HistorialId,CitaId,FechaAtencion,MotivoConsulta,Diagnostico,Tratamiento")] Atencione atencione)
        {
            if (id != atencione.AtencionId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(atencione);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AtencioneExists(atencione.AtencionId))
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
            ViewData["CitaId"] = new SelectList(_context.Citas, "CitaId", "CitaId", atencione.CitaId);
            ViewData["HistorialId"] = new SelectList(_context.HistorialesClinicos, "HistorialId", "HistorialId", atencione.HistorialId);
            return View(atencione);
        }

        // GET: Atenciones/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var atencione = await _context.Atenciones
                .Include(a => a.Cita)
                .Include(a => a.Historial)
                .FirstOrDefaultAsync(m => m.AtencionId == id);
            if (atencione == null)
            {
                return NotFound();
            }

            return View(atencione);
        }

        // POST: Atenciones/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var atencione = await _context.Atenciones.FindAsync(id);
            if (atencione != null)
            {
                _context.Atenciones.Remove(atencione);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AtencioneExists(int id)
        {
            return _context.Atenciones.Any(e => e.AtencionId == id);
        }
    }
}
