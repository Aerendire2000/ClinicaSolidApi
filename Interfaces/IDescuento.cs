namespace ClinicaSolidApi.Interfaces
{
    public interface IDescuento
    {
        string Tipo { get; }  // nombre con el que se pide en la url, ej: essalud
        decimal AplicarDescuento(decimal monto);
    }
}
