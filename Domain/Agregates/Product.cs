using Common;
using Domain.Agregates.Events;

namespace Domain.Agregates
{
    public class Product: AgregateRoot
    {
        public string Nombre { get; private set; }
        public decimal Precio { get; private set; }
        public bool Discontinuado { get; private set; }

        public Product(string nombre, decimal precio)
        {
            Nombre = nombre;
            Precio = precio;
        }

        public void Descontinuar()
        {
            Discontinuado = true;

            AddDomainEvent(
                new ProductoDiscontinuadoEvent(Id, DateTime.Now));
        }

    }
}