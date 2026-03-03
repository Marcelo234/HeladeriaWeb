using HeladeriaWeb.Models;


namespace HeladeriaWeb.Services
{
    //La interfaz define el contrato
    public interface IOrderBuilder
    {
        IOrderBuilder AgregarItem(Helado helado, int cantidad);
        decimal CalcularTotal();
        void Reiniciar();
    }
}
