using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using WinFormsApp1.dominio;

namespace company.Persistencia
{
    internal class Countrydom
    {
        public List<Country> LeerTodos()
        {
            List<Country> lista = new List<Country>();

            string sql = "SELECT idCountry, couName, couTaxBase FROM countries";

            List<string[]> data = AgenteBD.GetInstance().Read(sql);

            foreach (string[] row in data)
            {
                Country c = new Country(row[0]);
                c.CouName = row[1];
                c.CouTaxBase = Convert.ToDecimal(row[2]);

                lista.Add(c);
            }

            return lista;
        }

        public void Leer(Country c)
        {
            string sql = "SELECT idCountry, couName, couTaxBase FROM countries WHERE idCountry = '"
                         + c.IdCountry + "'";

            List<string[]> data = AgenteBD.GetInstance().Read(sql);

            if (data.Count > 0)
            {
                c.CouName = data[0][1];
                c.CouTaxBase = Convert.ToDecimal(data[0][2]);
            }
        }

        public int Insertar(Country c)
        {
            ValidarCountry(c);

            c.IdCountry = GenerarCodigoPais(c.CouName);

            MySqlCommand cmd = new MySqlCommand(
                "INSERT INTO countries (idCountry, couName, couTaxBase) VALUES (@id, @name, @tax)"
            );

            cmd.Parameters.AddWithValue("@id", c.IdCountry);
            cmd.Parameters.AddWithValue("@name", c.CouName);
            cmd.Parameters.AddWithValue("@tax", c.CouTaxBase);

            return AgenteBD.GetInstance().Change(cmd);
        }

        public int Actualizar(Country c)
        {
            ValidarCountry(c);

            MySqlCommand cmd = new MySqlCommand(
                "UPDATE countries SET couName = @name, couTaxBase = @tax WHERE idCountry = @id"
            );

            cmd.Parameters.AddWithValue("@id", c.IdCountry);
            cmd.Parameters.AddWithValue("@name", c.CouName);
            cmd.Parameters.AddWithValue("@tax", c.CouTaxBase);

            return AgenteBD.GetInstance().Change(cmd);
        }

        public int Eliminar(Country c)
        {
            MySqlCommand cmd = new MySqlCommand(
                "DELETE FROM countries WHERE idCountry = @id"
            );

            cmd.Parameters.AddWithValue("@id", c.IdCountry);

            return AgenteBD.GetInstance().Change(cmd);
        }

        private void ValidarCountry(Country c)
        {
            if (c.CouName == null || c.CouName.Trim() == "")
                throw new Exception("El nombre del país no puede estar vacío.");

            if (c.CouTaxBase < 0)
                throw new Exception("El porcentaje de impuestos no puede ser negativo.");
        }

        private string GenerarCodigoPais(string nombrePais)
        {
            if (nombrePais == null || nombrePais.Trim().Length < 3)
                throw new Exception("El nombre del país debe tener al menos 3 letras.");

            string nombre = nombrePais.Trim().ToUpper();
            string codigo = nombre.Substring(0, 3);

            if (!ExisteCodigoPais(codigo))
                return codigo;

            string prefijo = nombre.Substring(0, 2);

            for (int i = 2; i < nombre.Length; i++)
            {
                codigo = prefijo + nombre[i];

                if (!ExisteCodigoPais(codigo))
                    return codigo;
            }

            throw new Exception("No se pudo generar el código del país.");
        }

        private bool ExisteCodigoPais(string codigo)
        {
            string sql = "SELECT idCountry FROM countries WHERE idCountry = '" + codigo + "'";

            List<string[]> data = AgenteBD.GetInstance().Read(sql);

            return data.Count > 0;
        }
    }
}