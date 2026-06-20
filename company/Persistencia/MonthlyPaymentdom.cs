using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using WinFormsApp1.dominio;

namespace company.Persistencia
{
    internal class MonthlyPaymentdom
    {
        public List<MonthlyPayment> LeerTodos()
        {
            List<MonthlyPayment> lista = new List<MonthlyPayment>();

            string sql = "SELECT idMonthlyPayment, payEmployee, payYear, payMonth, paySalaryGross, paySalaryNet, payBonusApplied FROM monthlypayments";

            List<string[]> data = AgenteBD.GetInstance().Read(sql);

            foreach (string[] row in data)
            {
                lista.Add(CrearMonthlyPayment(row));
            }

            return lista;
        }

        public bool ExisteMes(int year, int month)
        {
            string sql = "SELECT idMonthlyPayment FROM monthlypayments WHERE payYear = " + year + " AND payMonth = " + month;
            List<string[]> data = AgenteBD.GetInstance().Read(sql);
            return data.Count > 0;
        }

        public int GenerarNominas(int year, int month)
        {
            if (month < 1 || month > 12)
                throw new Exception("El mes debe estar entre 1 y 12.");

            DateTime inicioMes = new DateTime(year, month, 1);
            DateTime finMes = inicioMes.AddMonths(1).AddDays(-1);
            DateTime mesActual = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

            if (inicioMes >= mesActual)
                throw new Exception("Solo se pueden generar nóminas de meses anteriores al actual.");

            if (ExisteMes(year, month))
                throw new Exception("Ya existen nóminas generadas para ese año-mes.");

            int insertadas = 0;

            try
            {
                Positiondom positiondom = new Positiondom();
                List<Empleado> empleados = LeerEmpleadosActivosEnMes(year, month);

                foreach (Empleado empleado in empleados)
                {
                    List<Position> posicionesMes = positiondom.LeerActivasEmpleadoEnMes(empleado, year, month);
                    List<Position> posicionesHastaFecha = positiondom.LeerPorEmpleadoHastaFecha(empleado, finMes);

                    MonthlyPayment nomina = MonthlyPayment.CalcularNomina(
                        empleado,
                        posicionesMes,
                        posicionesHastaFecha,
                        year,
                        month
                    );

                    if (nomina.PaySalaryGross > 0)
                        insertadas += Insertar(nomina);
                }

                return insertadas;
            }
            catch (Exception)
            {
                EliminarPorMes(year, month);
                throw new Exception("Error al generar las nóminas. Se han eliminado las nóminas parciales de ese mes.");
            }
        }

        private List<Empleado> LeerEmpleadosActivosEnMes(int year, int month)
        {
            List<Empleado> lista = new List<Empleado>();

            DateTime inicioMes = new DateTime(year, month, 1);
            DateTime finMes = inicioMes.AddMonths(1).AddDays(-1);

            string sql = "SELECT DISTINCT e.idEmployee, e.empName, e.empIBAN, e.empCountry " +
                         "FROM employees e, positions p " +
                         "WHERE e.idEmployee = p.posEmployee " +
                         "AND p.posStartDate <= '" + finMes.ToString("yyyy-MM-dd") + "' " +
                         "AND (p.posEndDate IS NULL OR p.posEndDate >= '" + inicioMes.ToString("yyyy-MM-dd") + "')";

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

        public int Insertar(MonthlyPayment mp)
        {
            MySqlCommand cmd = new MySqlCommand(
                "INSERT INTO monthlypayments (payEmployee, payYear, payMonth, paySalaryGross, paySalaryNet, payBonusApplied) " +
                "VALUES (@employee, @year, @month, @gross, @net, @bonus)"
            );

            cmd.Parameters.AddWithValue("@employee", mp.Employee.IdEmployee);
            cmd.Parameters.AddWithValue("@year", mp.PayYear);
            cmd.Parameters.AddWithValue("@month", mp.PayMonth);
            cmd.Parameters.AddWithValue("@gross", mp.PaySalaryGross);
            cmd.Parameters.AddWithValue("@net", mp.PaySalaryNet);
            cmd.Parameters.AddWithValue("@bonus", mp.PayBonusApplied);

            return AgenteBD.GetInstance().Change(cmd);
        }

        public int EliminarPorMes(int year, int month)
        {
            MySqlCommand cmd = new MySqlCommand(
                "DELETE FROM monthlypayments WHERE payYear = @year AND payMonth = @month"
            );

            cmd.Parameters.AddWithValue("@year", year);
            cmd.Parameters.AddWithValue("@month", month);

            return AgenteBD.GetInstance().Change(cmd);
        }

        public List<MonthlyPayment> LeerPorMes(int year, int month)
        {
            List<MonthlyPayment> lista = new List<MonthlyPayment>();

            string sql = "SELECT idMonthlyPayment, payEmployee, payYear, payMonth, paySalaryGross, paySalaryNet, payBonusApplied " +
                         "FROM monthlypayments WHERE payYear = " + year + " AND payMonth = " + month;

            List<string[]> data = AgenteBD.GetInstance().Read(sql);

            foreach (string[] row in data)
            {
                lista.Add(CrearMonthlyPayment(row));
            }

            return lista;
        }

        public List<MonthlyPayment> LeerPorEmpleado(Empleado empleado)
        {
            List<MonthlyPayment> lista = new List<MonthlyPayment>();

            string sql = "SELECT idMonthlyPayment, payEmployee, payYear, payMonth, paySalaryGross, paySalaryNet, payBonusApplied " +
                         "FROM monthlypayments WHERE payEmployee = " + empleado.IdEmployee +
                         " ORDER BY payYear, payMonth";

            List<string[]> data = AgenteBD.GetInstance().Read(sql);

            foreach (string[] row in data)
            {
                MonthlyPayment mp = CrearMonthlyPayment(row);
                mp.Employee = empleado;
                lista.Add(mp);
            }

            return lista;
        }

        public int Eliminar(MonthlyPayment mp)
        {
            MySqlCommand cmd = new MySqlCommand(
                "DELETE FROM monthlypayments WHERE idMonthlyPayment = @id"
            );

            cmd.Parameters.AddWithValue("@id", mp.IdMonthlyPayment);

            return AgenteBD.GetInstance().Change(cmd);
        }

        private MonthlyPayment CrearMonthlyPayment(string[] row)
        {
            MonthlyPayment mp = new MonthlyPayment(Convert.ToInt32(row[0]));

            mp.Employee = new Empleado(Convert.ToInt32(row[1]));
            mp.PayYear = Convert.ToInt32(row[2]);
            mp.PayMonth = Convert.ToInt32(row[3]);
            mp.PaySalaryGross = Convert.ToDecimal(row[4]);
            mp.PaySalaryNet = Convert.ToDecimal(row[5]);
            mp.PayBonusApplied = Convert.ToDecimal(row[6]);

            return mp;
        }
    }
}