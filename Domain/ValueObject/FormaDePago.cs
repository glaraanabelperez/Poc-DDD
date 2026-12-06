using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.ValueObject
{
    public record FormaPago(string Tipo);
    //public sealed record FormaPago
    //{
    //    public string Codigo { get; private set; }

    //    private FormaPago()
    //    {
    //        Codigo = string.Empty;
    //    }

    //    private FormaPago(string codigo)
    //    {
    //        Codigo = codigo;
    //    }

    //    public static FormaPago Efectivo =>
    //        new FormaPago("EFECTIVO");

    //    public static FormaPago Tarjeta =>
    //        new FormaPago("TARJETA");

    //    public static FormaPago Transferencia =>
    //        new FormaPago("TRANSFERENCIA");

    //    public static FormaPago Crear(string codigo)
    //    {
    //        return codigo.ToUpperInvariant() switch
    //        {
    //            "EFECTIVO" => Efectivo,
    //            "TARJETA" => Tarjeta,
    //            "TRANSFERENCIA" => Transferencia,

    //            _ => throw new ArgumentException(
    //                "Forma de pago no válida.")
    //        };
    //    }
    //}
}
