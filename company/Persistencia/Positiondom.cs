using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using WinFormsApp1.dominio;

namespace company.Persistencia
{
    internal class Positiondom
    {
        public List<Position> LeerTodos()
        {
            List<Position> lista = new List<Position>();

            string sql = "SELECT idPosition, posName, posEmployee, posOffice, posStartDate, posEndDate, posYearSalary FROM positions";

            List<string[]> data = AgenteBD.GetInstance().Read(sql);

            foreach (string[] row in data)
            {
                lista.Add(CrearPosition(row));
            }

            return lista;
        }

        public void LeerPosition(Position p)
        {
            string sql = "SELECT idPosition, posName, posEmployee, posOffice, posStartDate, posEndDate, posYearSalary " +
                         "FROM positions WHERE idPosition = " + p.IdPosition;

            List<string[]> data = AgenteBD.GetInstance().Read(sql);

            if (data.Count > 0)
            {
                Position aux = CrearPosition(data[0]);

                p.PosName = aux.PosName;
                p.Employee = aux.Employee;
                p.Office = aux.Office;
                p.PosStartDate = aux.PosStartDate;
                p.PosEndDate = aux.PosEndDate;
                p.PosYearSalary = aux.PosYearSalary;
            }
        }

        public List<Position> LeerPorEmpleadoHastaFecha(Empleado empleado, DateTime fechaFin)
        {
            List<Position> lista = new List<Position>();

            string sql = "SELECT idPosition, posName, posEmployee, posOffice, posStartDate, posEndDate, posYearSalary " +
                         "FROM positions " +
                         "WHERE posEmployee = " + empleado.IdEmployee + " " +
                         "AND posStartDate <= '" + fechaFin.ToString("yyyy-MM-dd") + "' " +
                         "ORDER BY posStartDate";

            List<string[]> data = AgenteBD.GetInstance().Read(sql);

            foreach (string[] row in data)
            {
                lista.Add(CrearPosition(row));
            }

            return lista;
        }

        public List<Position> LeerActivasEnMes(int year, int month)
        {
            List<Position> lista = new List<Position>();

            DateTime inicioMes = new DateTime(year, month, 1);
            DateTime finMes = inicioMes.AddMonths(1).AddDays(-1);

            string sql = "SELECT idPosition, posName, posEmployee, posOffice, posStartDate, posEndDate, posYearSalary " +
                         "FROM positions " +
                         "WHERE posStartDate <= '" + finMes.ToString("yyyy-MM-dd") + "' " +
                         "AND (posEndDate IS NULL OR posEndDate >= '" + inicioMes.ToString("yyyy-MM-dd") + "') " +
                         "ORDER BY posEmployee, posStartDate";

            List<string[]> data = AgenteBD.GetInstance().Read(sql);

            foreach (string[] row in data)
            {
                lista.Add(CrearPosition(row));
            }

            return lista;
        }

        public List<Position> LeerActivasEmpleadoEnMes(Empleado empleado, int year, int month)
        {
            List<Position> lista = new List<Position>();

            DateTime inicioMes = new DateTime(year, month, 1);
            DateTime finMes = inicioMes.AddMonths(1).AddDays(-1);

            string sql = "SELECT idPosition, posName, posEmployee, posOffice, posStartDate, posEndDate, posYearSalary " +
                         "FROM positions " +
                         "WHERE posEmployee = " + empleado.IdEmployee + " " +
                         "AND posStartDate <= '" + finMes.ToString("yyyy-MM-dd") + "' " +
                         "AND (posEndDate IS NULL OR posEndDate >= '" + inicioMes.ToString("yyyy-MM-dd") + "') " +
                         "ORDER BY posStartDate";

            List<string[]> data = AgenteBD.GetInstance().Read(sql);

            foreach (string[] row in data)
            {
                lista.Add(CrearPosition(row));
            }

            return lista;
        }

        public int InsertarPosition(Position p)
        {
            ValidarPosition(p);

            if (HaySolapamiento(p))
                throw new Exception("Las fechas se solapan con otra posición del mismo empleado.");

            MySqlCommand cmd = new MySqlCommand(
                "INSERT INTO positions (posName, posEmployee, posOffice, posStartDate, posEndDate, posYearSalary) " +
                "VALUES (@name, @employee, @office, @startDate, @endDate, @salary)"
            );

            cmd.Parameters.AddWithValue("@name", p.PosName);
            cmd.Parameters.AddWithValue("@employee", p.Employee.IdEmployee);
            cmd.Parameters.AddWithValue("@office", p.Office.IdOffice);
            cmd.Parameters.AddWithValue("@startDate", p.PosStartDate);

            if (p.PosEndDate.HasValue)
                cmd.Parameters.AddWithValue("@endDate", p.PosEndDate.Value);
            else
                cmd.Parameters.AddWithValue("@endDate", DBNull.Value);

            cmd.Parameters.AddWithValue("@salary", p.PosYearSalary);

            return AgenteBD.GetInstance().Change(cmd);
        }

        public int ActualizarPosition(Position p)
        {
            ValidarPosition(p);

            if (HaySolapamiento(p, true))
                throw new Exception("Las fechas se solapan con otra posición del mismo empleado.");

            MySqlCommand cmd = new MySqlCommand(
                "UPDATE positions SET posName = @name, posEmployee = @employee, posOffice = @office, " +
                "posStartDate = @startDate, posEndDate = @endDate, posYearSalary = @salary " +
                "WHERE idPosition = @id"
            );

            cmd.Parameters.AddWithValue("@name", p.PosName);
            cmd.Parameters.AddWithValue("@employee", p.Employee.IdEmployee);
            cmd.Parameters.AddWithValue("@office", p.Office.IdOffice);
            cmd.Parameters.AddWithValue("@startDate", p.PosStartDate);

            if (p.PosEndDate.HasValue)
                cmd.Parameters.AddWithValue("@endDate", p.PosEndDate.Value);
            else
                cmd.Parameters.AddWithValue("@endDate", DBNull.Value);

            cmd.Parameters.AddWithValue("@salary", p.PosYearSalary);
            cmd.Parameters.AddWithValue("@id", p.IdPosition);

            return AgenteBD.GetInstance().Change(cmd);
        }

        public int EliminarPosition(Position p)
        {
            MySqlCommand cmd = new MySqlCommand(
                "DELETE FROM positions WHERE idPosition = @id"
            );

            cmd.Parameters.AddWithValue("@id", p.IdPosition);

            return AgenteBD.GetInstance().Change(cmd);
        }

        private Position CrearPosition(string[] row)
        {
            Position p = new Position(Convert.ToInt32(row[0]));

            p.PosName = row[1];
            p.Employee = new Empleado(Convert.ToInt32(row[2]));

            p.Office = new Office(Convert.ToInt32(row[3]));

            Officedom officedom = new Officedom();
            officedom.LeerOffice(p.Office);

            Countrydom countrydom = new Countrydom();
            countrydom.Leer(p.Office.Country);

            p.PosStartDate = Convert.ToDateTime(row[4]);

            if (row[5] == "")
                p.PosEndDate = null;
            else
                p.PosEndDate = Convert.ToDateTime(row[5]);

            p.PosYearSalary = Convert.ToDecimal(row[6]);

            return p;
        }

        private void ValidarPosition(Position p)
        {
            if (p.Employee == null || p.Employee.IdEmployee <= 0)
                throw new Exception("Debe seleccionarse un empleado.");

            if (p.Office == null || p.Office.IdOffice <= 0)
                throw new Exception("Debe seleccionarse una oficina.");

            if (p.PosName == null || p.PosName.Trim() == "")
                throw new Exception("El nombre de la posición no puede estar vacío.");

            if (p.PosYearSalary <= 0)
                throw new Exception("El salario anual debe ser mayor que cero.");

            if (p.PosEndDate.HasValue && p.PosEndDate.Value.Date < p.PosStartDate.Date)
                throw new Exception("La fecha de fin no puede ser anterior a la fecha de inicio.");

            if (p.PosEndDate.HasValue && p.PosEndDate.Value.Date >= DateTime.Today)
                throw new Exception("La fecha de fin debe ser una fecha pasada.");
        }

        private bool HaySolapamiento(Position p)
        {
            return HaySolapamiento(p, false);
        }

        private bool HaySolapamiento(Position p, bool excluirActual)
        {
            string sql = "SELECT idPosition, posStartDate, posEndDate FROM positions " +
                         "WHERE posEmployee = " + p.Employee.IdEmployee;

            if (excluirActual)
                sql += " AND idPosition <> " + p.IdPosition;

            List<string[]> data = AgenteBD.GetInstance().Read(sql);

            foreach (string[] row in data)
            {
                DateTime inicioExistente = Convert.ToDateTime(row[1]);
                DateTime? finExistente = row[2] == "" ? null : Convert.ToDateTime(row[2]);

                if (SeSolapan(p.PosStartDate, p.PosEndDate, inicioExistente, finExistente))
                    return true;
            }

            return false;
        }

        private bool SeSolapan(DateTime inicio1, DateTime? fin1, DateTime inicio2, DateTime? fin2)
        {
            DateTime fechaFin1 = fin1.HasValue ? fin1.Value : DateTime.MaxValue;
            DateTime fechaFin2 = fin2.HasValue ? fin2.Value : DateTime.MaxValue;

            return inicio1 <= fechaFin2 && inicio2 <= fechaFin1;
        }
    }
}