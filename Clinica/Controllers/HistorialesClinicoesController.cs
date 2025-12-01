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
    public class HistorialesClinicoesController : Controller
    {
        private readonly ClinicaContext _context;

        public HistorialesClinicoesController(ClinicaContext context)
        {
            _context = context;
        }

        // GET: HistorialesClinicoes
        public async Task<IActionResult> Index()
        {
            var clinicaContext = _context.HistorialesClinicos.Include(h => h.Paciente);
            return View(await clinicaContext.ToListAsync());
        }

        // GET: HistorialesClinicoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var historialesClinico = await _context.HistorialesClinicos
                .Include(h => h.Paciente)
                .FirstOrDefaultAsync(m => m.HistorialId == id);
            if (historialesClinico == null)
            {
                return NotFound();
            }

            return View(historialesClinico);
        }

        // GET: HistorialesClinicoes/Create
        public IActionResult Create()
        {
            // Cambiado para mostrar el nombre del paciente en lugar del ID
            ViewData["PacienteId"] = new SelectList(_context.Pacientes, "PacienteId", "Nombre");
            return View();
        }
        // POST: HistorialesClinicoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("HistorialId,PacienteId,FechaApertura,Alergias,AntecedentesFamiliares")] HistorialesClinico historialesClinico)
        {
            if (ModelState.IsValid)
            {
                _context.Add(historialesClinico);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            // Recargar el dropdown si hay error
            ViewData["PacienteId"] = new SelectList(_context.Pacientes, "PacienteId", "Nombre", historialesClinico.PacienteId);
            return View(historialesClinico);
        }

        // GET: HistorialesClinicoes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var historialesClinico = await _context.HistorialesClinicos.FindAsync(id);
            if (historialesClinico == null)
            {
                return NotFound();
            }
            // Cambiado para mostrar el nombre del paciente
            ViewData["PacienteId"] = new SelectList(_context.Pacientes, "PacienteId", "Nombre", historialesClinico.PacienteId);
            return View(historialesClinico);
        }
        // POST: HistorialesClinicoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("HistorialId,PacienteId,FechaApertura,Alergias,AntecedentesFamiliares")] HistorialesClinico historialesClinico)
        {
            if (id != historialesClinico.HistorialId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(historialesClinico);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!HistorialesClinicoExists(historialesClinico.HistorialId))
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
            // Recargar el dropdown si hay error
            ViewData["PacienteId"] = new SelectList(_context.Pacientes, "PacienteId", "Nombre", historialesClinico.PacienteId);
            return View(historialesClinico);
        }

        // GET: HistorialesClinicoes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var historialesClinico = await _context.HistorialesClinicos
                .Include(h => h.Paciente)
                .FirstOrDefaultAsync(m => m.HistorialId == id);
            if (historialesClinico == null)
            {
                return NotFound();
            }

            return View(historialesClinico);
        }

        // POST: HistorialesClinicoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var historialesClinico = await _context.HistorialesClinicos.FindAsync(id);
            if (historialesClinico != null)
            {
                _context.HistorialesClinicos.Remove(historialesClinico);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool HistorialesClinicoExists(int id)
        {
            return _context.HistorialesClinicos.Any(e => e.HistorialId == id);
        }
    }
}
