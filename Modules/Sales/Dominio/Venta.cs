namespace SupermercadoCRUD.Modules.Sales.Dominio
{
    public class Venta
    {
        public int Id_Venta { get; set; }
        public DateTime Fecha_Venta { get; set; }
        public int Id_Cliente { get; set; }
        public int Id_Empleado { get; set; }
        public decimal Total { get; set; }
        public string Metodo_Pago { get; set; } = string.Empty;
        public bool Estado { get; set; }
    }
}
