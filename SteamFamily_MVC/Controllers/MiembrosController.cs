using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SteamFamily_MVC.Models;
using SteamFamily_MVC.Data;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SteamFamily_MVC.Controllers
{
    public class MiembrosController : Controller
    {

        private readonly AppDbContext _bd;

        //Variable de Contexto
        public MiembrosController(AppDbContext bd)
        {
            _bd = bd;
        }

        //Lista de objetos
        public async Task<IActionResult> ListaMiembros()
        {
            var lista = await _bd.Miembros
                .Include(miembro => miembro.GrupoFamiliar)
                .ToListAsync();
            return View(lista);
        }

        //Create
        public IActionResult Agregar()
        {
            ViewBag.idGrupo = new SelectList(_bd.GruposFamiliares.ToList(), "idGrupo", "Nombre");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Agregar(Miembro miembro)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _bd.Miembros.Add(miembro);
                    await _bd.SaveChangesAsync();
                }
                catch (Exception) 
                {
                    throw;
                }
                return RedirectToAction("ListaMiembros");
            }
            ViewBag.idGrupo = new SelectList(await _bd.GruposFamiliares.ToListAsync(), "idGrupo", "Nombre", miembro.idGrupo);
            return View(miembro);
        }

        //Update
        public async Task<IActionResult> Actualizar(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }
            ViewBag.idGrupo = new SelectList(_bd.GruposFamiliares.ToList(), "idGrupo", "Nombre");
            var miembro = await _bd.Miembros.FindAsync(id);
            return View(miembro);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Actualizar(Miembro miembro)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _bd.Miembros.Update(miembro);
                    await _bd.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    throw;
                }
                ViewBag.idGrupo = new SelectList(await _bd.GruposFamiliares.ToListAsync(), "idGrupo", "Nombre", miembro.idGrupo);
                return RedirectToAction("ListaMiembros");
            }
            return View(miembro);
        }

        //Delete
        public async Task<IActionResult> Eliminar(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }
            var miembro = await _bd.Miembros.FindAsync(id);
            ViewBag.idGrupo = new SelectList(_bd.GruposFamiliares.ToList(), "idGrupo", "Nombre");
            if (miembro == null)
            {
                return NotFound();
            }
            return View(miembro);

        }
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarEliminar(int id)
        {
            var miembro = await _bd.Miembros.FindAsync(id);
            if (miembro == null)
            {
                return NotFound();
            }
            try
            {
                _bd.Miembros.Remove(miembro);
                await _bd.SaveChangesAsync();
                return RedirectToAction("ListaMiembros");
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
            var miembro = await _bd.Miembros.FindAsync(id);
            ViewBag.idGrupo = new SelectList(_bd.GruposFamiliares.ToList(), "idGrupo", "Nombre");
            if (miembro == null)
            {
                return NotFound();
            }
            return View(miembro);
        }

    }
}
