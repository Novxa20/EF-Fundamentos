
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Supermercado.Modelos;

namespace Supermercado.Datos
{
    public static class DataManager
    {
        public static string G15_pathClientes = "cliente.txt";
        public static string G15_pathProductos = "producto.txt";

        static string Pad(string s, int len)
        {
            if (s == null) s = "";
            if (s.Length > len) return s.Substring(0, len);
            return s.PadRight(len);
        }

        public static void GuardarClientes(List<Cliente> lista)
        {
            var sb = new StringBuilder();
            foreach (var c in lista)
            {
                var compras = string.Join(",", c.G15_productosComprados);
                sb.AppendLine($"{c.G15_dni}|{c.G15_nombres}|{c.G15_apellidos}|{c.G15_celular}|{compras}");
            }
            File.WriteAllText(G15_pathClientes, sb.ToString());
        }

        public static List<Cliente> LeerClientes()
        {
            var res = new List<Cliente>();
            if (!File.Exists(G15_pathClientes)) return res;

            foreach (var line in File.ReadAllLines(G15_pathClientes))
            {
                var parts = line.Split('|');
                if (parts.Length < 5) continue;
                var c = new Cliente(parts[0], parts[1], parts[2], parts[3]);
                if (!string.IsNullOrWhiteSpace(parts[4]))
                    c.G15_productosComprados = parts[4].Split(',').ToList();
                res.Add(c);
            }
            return res;
        }

        public static void GuardarProductos(List<Producto> lista)
        {
            var sb = new StringBuilder();
            foreach (var p in lista)
                sb.AppendLine($"{p.G15_codigo}|{p.G15_nombre}|{p.G15_categoria}|{p.G15_precio}");
            File.WriteAllText(G15_pathProductos, sb.ToString());
        }

        public static List<Producto> LeerProductos()
        {
            var res = new List<Producto>();
            if (!File.Exists(G15_pathProductos)) return res;

            foreach (var line in File.ReadAllLines(G15_pathProductos))
            {
                var parts = line.Split('|');
                if (parts.Length < 4) continue;
                decimal precio = 0; 
                decimal.TryParse(parts[3], out precio);
                res.Add(new Producto(parts[0], parts[1], parts[2], precio));
            }
            return res;
        }
    }
}
