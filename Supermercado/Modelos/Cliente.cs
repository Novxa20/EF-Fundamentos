
using System;
using System.Collections.Generic;
using System.Linq;

namespace Supermercado.Modelos
{
    public class Cliente
    {
        public string G15_dni { get; set; }
        public string G15_nombres { get; set; }
        public string G15_apellidos { get; set; }
        public string G15_celular { get; set; }
        public List<string> G15_productosComprados { get; set; } = new List<string>();

        public Cliente() { }

        public Cliente(string dni, string nombres, string apellidos, string celular)
        {
            G15_dni = dni;
            G15_nombres = nombres;
            G15_apellidos = apellidos;
            G15_celular = celular;
        }

        public decimal ObtenerTotalGastado(Dictionary<string, Producto> catalogo)
        {
            decimal total = 0;
            foreach (var code in G15_productosComprados)
            {
                if (catalogo.ContainsKey(code))
                    total += catalogo[code].G15_precio;
            }
            return total;
        }

        public string NombreCompleto => $"{G15_nombres} {G15_apellidos}";
    }
}
