
namespace Entidades
{
    public class E_ReportePiezaVendida
    {
        public int IdInventario { get; set; }
        public string NombrePieza { get; set; }
        public string Categoria { get; set; }
        public int UnidadesVendidas { get; set; }
        public decimal TotalVendido { get; set; }
    }
}
