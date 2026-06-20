using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using WinFormsApp1.dominio;

namespace company.Persistencia
{
    internal class Empleadodom
    {
        public List<Empleado> LeerTodos()
        {
            List<Empleado> lista = new List<Empleado>();

            string sql = "SELECT idEmployee, empName, empIBAN, empCountry FROM employees";

            List<string[]> data = AgenteBD.GetInstance().Read(sql);

            foreach (string[] row in data)
            {
                Empleado e = new Empleado(Convert.ToInt32(row[0]));
                e.EmpName = row[1];
                e.EmpIBAN = row[2];
                e.Country = new Country(row[3]);

                lista.Add(e);
            }

            return lista;
        }

        public void LeerEmpleado(Empleado e)
        {
            string sql = "SELECT idEmployee, empName, empIBAN, empCountry FROM employees WHERE idEmployee = "
                         + e.IdEmployee;

            List<string[]> data = AgenteBD.GetInstance().Read(sql);

            if (data.Count > 0)
            {
                e.EmpName = data[0][1];
                e.EmpIBAN = data[0][2];
                e.Country = new Country(data[0][3]);
            }
        }

        public int InsertarEmpleado(Empleado e)
        {
            ValidarEmpleado(e);

            MySqlCommand cmd = new MySqlCommand(
                "INSERT INTO employees (idEmployee, empName, empIBAN, empCountry) VALUES (@id, @name, @iban, @country)"
            );

            cmd.Parameters.AddWithValue("@id", e.IdEmployee);
            cmd.Parameters.AddWithValue("@name", e.EmpName);
            cmd.Parameters.AddWithValue("@iban", e.EmpIBAN);
            cmd.Parameters.AddWithValue("@country", e.Country.IdCountry);

            return AgenteBD.GetInstance().Change(cmd);
        }

        public int ActualizarEmpleado(Empleado e)
        {
            ValidarEmpleado(e);

            MySqlCommand cmd = new MySqlCommand(
                "UPDATE employees SET empName = @name, empIBAN = @iban, empCountry = @country WHERE idEmployee = @id"
            );

            cmd.Parameters.AddWithValue("@id", e.IdEmployee);
            cmd.Parameters.AddWithValue("@name", e.EmpName);
            cmd.Parameters.AddWithValue("@iban", e.EmpIBAN);
            cmd.Parameters.AddWithValue("@country", e.Country.IdCountry);

            return AgenteBD.GetInstance().Change(cmd);
        }

        public int EliminarEmpleado(Empleado e)
        {
            MySqlCommand cmd = new MySqlCommand(
                "DELETE FROM employees WHERE idEmployee = @id"
            );

            cmd.Parameters.AddWithValue("@id", e.IdEmployee);

            return AgenteBD.GetInstance().Change(cmd);
        }

        private void ValidarEmpleado(Empleado e)
        {
            if (e.IdEmployee <= 0)
                throw new Exception("El identificador del empleado debe ser mayor que cero.");

            if (e.EmpName == null || e.EmpName.Trim() == "")
                throw new Exception("El nombre del empleado no puede estar vacío.");

            if (e.Country == null || e.Country.IdCountry == "")
                throw new Exception("Debe seleccionarse un país para el empleado.");

            if (e.EmpIBAN == null || e.EmpIBAN.Trim() == "")
                throw new Exception("El IBAN no puede estar vacío.");
        }
    }
}