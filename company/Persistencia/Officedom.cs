using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using WinFormsApp1.dominio;

namespace company.Persistencia
{
    internal class Officedom
    {
        public List<Office> LeerTodos()
        {
            List<Office> lista = new List<Office>();

            string sql = "SELECT idOffice, offAddress, offCity, offCountry, offThreeYearBonus FROM offices";

            List<string[]> data = AgenteBD.GetInstance().Read(sql);

            foreach (string[] row in data)
            {
                Office o = new Office(Convert.ToInt32(row[0]));
                o.OffAddress = row[1];
                o.OffCity = row[2];
                o.Country = new Country(row[3]);
                o.OffThreeYearBonus = Convert.ToDecimal(row[4]);

                lista.Add(o);
            }

            return lista;
        }

        public void LeerOffice(Office o)
        {
            string sql = "SELECT idOffice, offAddress, offCity, offCountry, offThreeYearBonus FROM offices WHERE idOffice = "
                         + o.IdOffice;

            List<string[]> data = AgenteBD.GetInstance().Read(sql);

            if (data.Count > 0)
            {
                o.OffAddress = data[0][1];
                o.OffCity = data[0][2];
                o.Country = new Country(data[0][3]);
                o.OffThreeYearBonus = Convert.ToDecimal(data[0][4]);
            }
        }

        public int InsertarOffice(Office o)
        {
            ValidarOffice(o);

            MySqlCommand cmd = new MySqlCommand(
                "INSERT INTO offices (offAddress, offCity, offCountry, offThreeYearBonus) VALUES (@address, @city, @country, @bonus)"
            );

            cmd.Parameters.AddWithValue("@address", o.OffAddress);
            cmd.Parameters.AddWithValue("@city", o.OffCity);
            cmd.Parameters.AddWithValue("@country", o.Country.IdCountry);
            cmd.Parameters.AddWithValue("@bonus", o.OffThreeYearBonus);

            return AgenteBD.GetInstance().Change(cmd);
        }

        public int ActualizarOffice(Office o)
        {
            ValidarOffice(o);

            MySqlCommand cmd = new MySqlCommand(
                "UPDATE offices SET offAddress = @address, offCity = @city, offCountry = @country, offThreeYearBonus = @bonus WHERE idOffice = @id"
            );

            cmd.Parameters.AddWithValue("@address", o.OffAddress);
            cmd.Parameters.AddWithValue("@city", o.OffCity);
            cmd.Parameters.AddWithValue("@country", o.Country.IdCountry);
            cmd.Parameters.AddWithValue("@bonus", o.OffThreeYearBonus);
            cmd.Parameters.AddWithValue("@id", o.IdOffice);

            return AgenteBD.GetInstance().Change(cmd);
        }

        public int EliminarOffice(Office o)
        {
            MySqlCommand cmd = new MySqlCommand(
                "DELETE FROM offices WHERE idOffice = @id"
            );

            cmd.Parameters.AddWithValue("@id", o.IdOffice);

            return AgenteBD.GetInstance().Change(cmd);
        }

        private void ValidarOffice(Office o)
        {
            if (o.OffAddress == null || o.OffAddress.Trim() == "")
                throw new Exception("La dirección de la oficina no puede estar vacía.");

            if (o.OffCity == null || o.OffCity.Trim() == "")
                throw new Exception("La ciudad de la oficina no puede estar vacía.");

            if (o.Country == null || o.Country.IdCountry == "")
                throw new Exception("Debe seleccionarse un país para la oficina.");

            if (o.OffThreeYearBonus < 0)
                throw new Exception("El bonus por trienios no puede ser negativo.");
        }
    }
}