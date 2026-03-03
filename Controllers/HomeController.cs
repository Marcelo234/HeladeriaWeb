using Microsoft.AspNetCore.Mvc;
using HeladeriaWeb.Models;
using HeladeriaWeb.Data;
using HeladeriaWeb.Services;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace HeladeriaWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IOrderBuilder _builder;

        //EL MOTOR: El constructor recibe las herramientas de .NET
        public HomeController(ApplicationDbContext context, IOrderBuilder builder)
        {
            _context = context; //Guardamos la conexion a la DB
            _builder = builder; //Guardamos el calculador de pedidos
        }

        public IActionResult Index()
        { 
            var menu = _context.Helados.ToList(); //Obtenemos el menu de la DB
            return View(menu); //Pasamos el menu a la vista
        } 

        [HttpPost]
        public IActionResult Calcular(Dictionary<string, int> cantidades)
        {
            //Volvemos a traer el menu para procesar el calculo
            var menu = _context.Helados.ToList(); 
            _builder.Reiniciar();

            foreach (var item in cantidades)
            {
                //Buscamos el helado por el nombre en la lista que vino de la DB
                var helado = menu.FirstOrDefault(h => h.Nombre == item.Key);
                if (helado != null && item.Value > 0)
                {
                    _builder.AgregarItem(helado, item.Value);
                }
            }
            ViewBag.Total = _builder.CalcularTotal();
            //Retornamos la vista con el menu de la DB
            return View("Index", menu);
        }

        [HttpPost]
        public IActionResult Guardar(Helado nuevoHelado)
        {
            if (nuevoHelado != null)
            {
                //Agregamos el objeto al rastreador de Entity Framework
                _context.Helados.Add(nuevoHelado);

                //LA MAGIA: Este traduce el objeto C# a un comando SQL INSERT INTO
                //y lo envia por internet hasta la base de datos en Railway
                _context.SaveChanges(); //Ejecuta el comando SQL en la DB
            }

            //Volvemos a cargar la pagina principal para ver el nuevo helado agregado
            return RedirectToAction("Index"); 
        }

        [HttpPost]
        public IActionResult Eliminar(int id)
        {
            //Buscamos el helado por su ID
            var helado = _context.Helados.Find(id);

            if (helado != null)
            {
                //Le decimos a Entity Framework que queremos eliminar este objeto
                _context.Helados.Remove(helado);

                //Enviamos la orden final a Railway
                _context.SaveChanges();
            }

            //Refrescamos la pagina para ver que ya no esta
            return RedirectToAction("Index");
        }
    }
}