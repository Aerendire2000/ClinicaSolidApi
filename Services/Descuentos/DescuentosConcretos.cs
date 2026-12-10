using ClinicaSolidApi.Interfaces;

namespace ClinicaSolidApi.Services.Descuentos
{
    // L - Sustitucion de Liskov: todas implementan IDescuento y se pueden usar
    // en el CitaServicio sin que cambie nada, son intercambiables

    public class SinDescuento : IDescuento
    {
        public string Tipo => "ninguno";
        public decimal AplicarDescuento(decimal monto) => monto;
    }

    public class DescuentoEsSalud : IDescuento
    {
        public string Tipo => "essalud";
        public decimal AplicarDescuento(decimal monto) => monto * 0.50m;
    }

    public class DescuentoSeguroPrivado : IDescuento
    {
        public string Tipo => "seguroprivado";
        public decimal AplicarDescuento(decimal monto) => monto * 0.70m;
    }

    public class DescuentoAdultoMayor : IDescuento
    {
        public string Tipo => "adultomayor";
        public decimal AplicarDescuento(decimal monto) => monto * 0.80m;
    }
}
