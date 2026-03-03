using HeladeriaWeb.Models;

//Aqui aplicamos el patron Repository

namespace HeladeriaWeb.Services
{
    public class HeladoRepository
    {
        public List<Helado> GetMenu() => new List<Helado>
        {
            new Helado { Nombre = "Triple Chocolate", Precio = 3.99m, Descripcion = "Creamy vanilla goodness", Categoria = "Chocolate Lovers" },
            new Helado { Nombre = "Dark Chocolate Raspberry", Precio = 3.99m, Descripcion = "Rich, indulgent chocolate flavor", Categoria = "Chocolate Lovers" },
            new Helado { Nombre = "Nutella Swirl", Precio = 3.99m, Descripcion = "Creamy Nutella blended", Categoria = "Chocolate Lovers" },
            new Helado { Nombre = "Chocolate Brownie", Precio = 4.49m, Descripcion = "Decadent chocolate with brownies", Categoria = "Chocolate Lovers" },
            new Helado { Nombre = "Cookies & Cream", Precio = 4.49m, Descripcion = "Cool mint with chocolate chips", Categoria = "Chocolate Lovers" },

            new Helado { Nombre = "Mango Tango", Precio = 4.99m, Descripcion = "Creamy vanilla goodness", Categoria = "Exotic Fusion" },
            new Helado { Nombre = "Coconut Lime", Precio = 4.99m, Descripcion = "Rich, indulgent chocolate flavor", Categoria = "Exotic Fusion" },
            new Helado { Nombre = "Raspberry Rose", Precio = 4.99m, Descripcion = "Creamy Nutella blended", Categoria = "Exotic Fusion" },
            new Helado { Nombre = "Pineapple Ginger", Precio = 5.49m, Descripcion = "Decadent chocolate with brownies", Categoria = "Exotic Fusion" },
            new Helado { Nombre = "Passionfruit Basil", Precio = 5.49m, Descripcion = "Cool mint with chocolate chips", Categoria = "Exotic Fusion" }
        };
    }
}
