using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SteamFamily_MVC.Models;
using SteamFamily_MVC.Data;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Xml;

namespace SteamFamily_MVC.Controllers
{
    public class AportesController : Controller
    {
        private readonly AppDbContext _bd;

        //Variable de Contexto
        public AportesController(AppDbContext bd)
        {
            _bd = bd;
        }

        //Lista de objetos
        public async Task<IActionResult> ListaAportes()
        {
            var lista = await _bd.Aportes
                .Include(aporte => aporte.Miembro)
                    .ThenInclude(miembro => miembro.GrupoFamiliar)
                .Include(aporte => aporte.Juego)
                .ToListAsync();
            return View(lista);
        }

        //Create
        public IActionResult Agregar()
        {
            ViewBag.idMiembro = new SelectList(_bd.Miembros.ToList(), "idMiembro", "Usuario");
            ViewBag.idJuego = new SelectList(_bd.Juegos.ToList(), "idJuego", "Nombre");
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Agregar(Aporte aporte)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _bd.Aportes.Add(aporte);
                    await _bd.SaveChangesAsync();
                }
                catch (Exception)
                {
                    throw;
                }
                return RedirectToAction("ListaAportes");
            }
            ViewBag.idMiembro = new SelectList(await _bd.Miembros.ToListAsync(), "idMiembro", "Usuario", aporte.idMiembro);
            ViewBag.idJuego = new SelectList(await _bd.Juegos.ToListAsync(), "idJuego", "Nombre", aporte.idJuego);
            return View(aporte);
        }

        //Update
        public async Task<IActionResult> Actualizar(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }
            ViewBag.idMiembro = new SelectList(_bd.Miembros.ToList(), "idMiembro", "Usuario");
            ViewBag.idJuego = new SelectList(_bd.Juegos.ToList(), "idJuego", "Nombre");
            var aporte = await _bd.Aportes.FindAsync(id);
            return View(aporte);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Actualizar(Aporte aporte)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _bd.Aportes.Update(aporte);
                    await _bd.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    throw;
                }
                ViewBag.idMiembro = new SelectList(await _bd.Miembros.ToListAsync(), "idMiembro", "Usuario", aporte.idMiembro);
                ViewBag.idJuego = new SelectList(await _bd.Juegos.ToListAsync(), "idJuego", "Nombre", aporte.idJuego);
                return RedirectToAction("ListaAportes");
            }
            return View(aporte);
        }

        //Delete
        public async Task<IActionResult> Eliminar(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }
            var aporte = await _bd.Aportes
                .Include(aporte => aporte.Juego)
                .Include(aporte => aporte.Miembro)
                    .ThenInclude(miembro => miembro.GrupoFamiliar)
                .FirstOrDefaultAsync(aporte => aporte.idAporte==id);
            if (aporte == null)
            {
                return NotFound();
            }
            return View(aporte);

        }
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarEliminar(int id)
        {
            var aporte = await _bd.Aportes.FindAsync(id);
            if (aporte == null)
            {
                return NotFound();
            }
            try
            {
                _bd.Aportes.Remove(aporte);
                await _bd.SaveChangesAsync();
                return RedirectToAction("ListaAportes");
            }
            catch (Exception)
            {
                throw;
            }
        }

        //Read
        public async Task<IActionResult> Detalles(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }
            var aporte = await _bd.Aportes
                .Include(aporte => aporte.Juego)
                .Include(aporte => aporte.Miembro)
                    .ThenInclude(miembro => miembro.GrupoFamiliar)
                .FirstOrDefaultAsync(aporte => aporte.idAporte == id);
            if (aporte == null)
            {
                return NotFound();
            }
            return View(aporte);
        }
    }
}
