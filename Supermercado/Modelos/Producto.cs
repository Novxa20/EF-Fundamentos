
namespace Supermercado.Modelos
{
    public class Producto
    {
        public string G15_codigo { get; set; }
        public string G15_nombre { get; set; }
        public string G15_categoria { get; set; }
        public decimal G15_precio { get; set; }

        public Producto() {}

        public Producto(string cod, string nom, string cat, decimal precio)
        {
            G15_codigo = cod;
            G15_nombre = nom;
            G15_categoria = cat;
            G15_precio = precio;
        }

        public override string ToString()
        {
            return $"{G15_codigo} - {G15_nombre} ({G15_categoria}) S/.{G15_precio}";
        }
    }
}
