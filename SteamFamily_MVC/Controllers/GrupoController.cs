using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SteamFamily_MVC.Data;
using SteamFamily_MVC.Models;
using System.Threading.Tasks;

namespace SteamFamily_MVC.Controllers
{
    public class GrupoController : Controller
    {

        private readonly AppDbContext _bd;

        public GrupoController(AppDbContext bd)
        {
            _bd = bd;
        }

        //Lista de objetos
        public async Task<IActionResult> ListaGrupos()
        {
            return View(await _bd.GruposFamiliares.ToListAsync());
        }

        //Create
        public IActionResult Agregar()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Agregar(GrupoFamiliar grupo)
        {
            if (ModelState.IsValid)
            {
                _bd.GruposFamiliares.Add(grupo);
                await _bd.SaveChangesAsync();
                return RedirectToAction("ListaGrupos");
            }
            return View(grupo);
        }

        //Update
        public async Task<IActionResult> Actualizar(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }
            var grupo = await _bd.GruposFamiliares.FindAsync(id);
            return View(grupo);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Actualizar(GrupoFamiliar grupo)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _bd.GruposFamiliares.Update(grupo);
                    await _bd.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    throw;
                }
                return RedirectToAction("ListaGrupos");
            }
            return View(grupo);
        }

        //Delete
        public async Task<IActionResult> Eliminar(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }
            var grupo = await _bd.GruposFamiliares.FindAsync(id);
            if (grupo == null)
            {
                return NotFound();
            }
            return View(grupo);

        }
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarEliminar(int id)
        {
            var grupo = await _bd.GruposFamiliares.FindAsync(id);
            if (grupo == null)
            {
                return NotFound();
            }
            try
            {
                _bd.GruposFamiliares.Remove(grupo);
                await _bd.SaveChangesAsync();
                return RedirectToAction("ListaGrupos");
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
            var grupo = await _bd.GruposFamiliares
                .Include(grupo => grupo.Miembros)
                .FirstOrDefaultAsync(grupo => grupo.idGrupo == id);
            if (grupo == null)
            {
                return NotFound();
            }
            return View(grupo);
        }

    }
}
