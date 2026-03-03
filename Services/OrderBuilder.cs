using HeladeriaWeb.Models;

//Aqui aplicamos el patron Builder

//Crea la implementacion
namespace HeladeriaWeb.Services
{
    public class OrderBuilder: IOrderBuilder
    {
        private decimal _total = 0;
        public IOrderBuilder AgregarItem(Helado helado, int cantidad)
        { 
            _total += helado.Precio * cantidad;
            return this; //Para encadenamiento fluido
        }

        public decimal CalcularTotal() => _total;
        public void Reiniciar() => _total = 0;
    }
}
