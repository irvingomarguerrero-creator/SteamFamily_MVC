using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SteamFamily_MVC.Data;
using SteamFamily_MVC.Models;
using System.Threading.Tasks;

namespace SteamFamily_MVC.Controllers
{
    public class JuegosController : Controller
    {
        private readonly AppDbContext _bd;

        //Variable de Contexto
        public JuegosController(AppDbContext bd)
        {
            _bd = bd;
        }

        //Lista de objetos
        public async Task<IActionResult> ListaJuegos()
        {
            return View(await _bd.Juegos.ToListAsync());
        }

        //Create
        public IActionResult Agregar()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Agregar(Juego juego)
        {
            if (ModelState.IsValid)
            {
                _bd.Juegos.Add(juego);
                await _bd.SaveChangesAsync();
                return RedirectToAction("ListaJuegos");
            }
            return View(juego);

        }

        //Update
        public async Task<IActionResult> Actualizar(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }
            var juego = await _bd.Juegos.FindAsync(id);
            return View(juego);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Actualizar(Juego juego)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _bd.Juegos.Update(juego);
                    await _bd.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    throw;
                }
                return RedirectToAction("ListaJuegos");
            }
            return View(juego);
        }

        //Delete
        public async Task<IActionResult> Eliminar(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }
            var juego = await _bd.Juegos.FindAsync(id);
            if (juego == null)
            {
                return NotFound();
            }
            return View(juego);

        }
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarEliminar(int id)
        {
            var juego = await _bd.Juegos.FindAsync(id);
            if(juego == null)
            {
                return NotFound();
            }
            try
            {
                _bd.Juegos.Remove(juego);
                await _bd.SaveChangesAsync();
                return RedirectToAction("ListaJuegos");
            }
            catch(Exception)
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
            var juego = await _bd.Juegos.FindAsync(id);
            if( juego == null)
            {
                return NotFound();
            }
            return View(juego);
        }

    }
}
