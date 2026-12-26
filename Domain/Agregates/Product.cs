using Common.AggregateManagement;

namespace Domain.Agregates
{
    public class Product 
    {
        public int Id { get; private set; }
        public string Nombre { get; private set; }
        public decimal Precio { get; private set; }
        public bool Discontinuado { get; private set; }
        public int Cantidad { get; private set; }

        public Product(string nombre, decimal precio, int cantidad)
        {
            Nombre = nombre;
            Precio = precio;
            Cantidad = cantidad;
        }

    }
}