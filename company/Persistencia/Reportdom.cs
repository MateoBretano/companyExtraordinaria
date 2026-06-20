using System;
using System.Collections.Generic;
using WinFormsApp1.dominio;

namespace company.Persistencia
{
    internal class Reportdom
    {
        public List<string[]> NominasPorMes(int year, int month)
        {
            string sql =
                "SELECT e.empName, mp.payYear, mp.payMonth, mp.paySalaryGross, mp.paySalaryNet, mp.payBonusApplied " +
                "FROM monthlypayments mp, employees e " +
                "WHERE mp.payEmployee = e.idEmployee " +
                "AND mp.payYear = " + year + " " +
                "AND mp.payMonth = " + month + " " +
                "ORDER BY mp.paySalaryGross DESC";

            return AgenteBD.GetInstance().Read(sql);
        }

        public List<string[]> NominasPorMesYOficina(int year, int month, int idOffice)
        {
            List<string[]> resultado = new List<string[]>();

            Positiondom positiondom = new Positiondom();
            DateTime finMes = new DateTime(year, month, 1).AddMonths(1).AddDays(-1);

            List<Position> posiciones = positiondom.LeerActivasEnMes(year, month);

            foreach (Position p in posiciones)
            {
                if (p.Office.IdOffice == idOffice)
                {
                    List<Position> historial = positiondom.LeerPorEmpleadoHastaFecha(p.Employee, finMes);
                    int trienios = p.Employee.CalcularTrienios(historial, finMes);

                    MonthlyPayment parte = MonthlyPayment.CalcularParte(p, trienios, year, month);

                    string[] fila = new string[7];
                    fila[0] = p.Employee.EmpName;
                    fila[1] = year.ToString();
                    fila[2] = month.ToString();
                    fila[3] = Math.Round(parte.PaySalaryGross, 2).ToString();
                    fila[4] = Math.Round(parte.PaySalaryNet, 2).ToString();
                    fila[5] = Math.Round(parte.PayBonusApplied, 2).ToString();
                    fila[6] = p.Office.OffCity;

                    resultado.Add(fila);
                }
            }

            OrdenarPorBrutoDesc(resultado);
            return resultado;
        }

        public List<string[]> NominasPorEmpleado(int idEmployee)
        {
            string sql =
                "SELECT e.empName, mp.payYear, mp.payMonth, mp.paySalaryGross, mp.paySalaryNet, mp.payBonusApplied " +
                "FROM monthlypayments mp, employees e " +
                "WHERE mp.payEmployee = e.idEmployee " +
                "AND e.idEmployee = " + idEmployee + " " +
                "ORDER BY mp.payYear, mp.payMonth";

            return AgenteBD.GetInstance().Read(sql);
        }

        public List<string[]> GastoPorOficina(int year, int month)
        {
            List<string[]> resultado = new List<string[]>();

            Positiondom positiondom = new Positiondom();
            DateTime finMes = new DateTime(year, month, 1).AddMonths(1).AddDays(-1);

            List<Position> posiciones = positiondom.LeerActivasEnMes(year, month);

            foreach (Position p in posiciones)
            {
                List<Position> historial = positiondom.LeerPorEmpleadoHastaFecha(p.Employee, finMes);
                int trienios = p.Employee.CalcularTrienios(historial, finMes);

                MonthlyPayment parte = MonthlyPayment.CalcularParte(p, trienios, year, month);

                SumarGastoOficina(resultado, p.Office, parte.PaySalaryGross);
            }

            return resultado;
        }

        public List<string[]> GastoPorPaisYMes()
        {
            List<string[]> resultado = new List<string[]>();

            string sql = "SELECT DISTINCT payYear, payMonth FROM monthlypayments ORDER BY payYear, payMonth";
            List<string[]> meses = AgenteBD.GetInstance().Read(sql);

            Positiondom positiondom = new Positiondom();

            foreach (string[] mes in meses)
            {
                int year = Convert.ToInt32(mes[0]);
                int month = Convert.ToInt32(mes[1]);
                DateTime finMes = new DateTime(year, month, 1).AddMonths(1).AddDays(-1);

                List<Position> posiciones = positiondom.LeerActivasEnMes(year, month);

                foreach (Position p in posiciones)
                {
                    List<Position> historial = positiondom.LeerPorEmpleadoHastaFecha(p.Employee, finMes);
                    int trienios = p.Employee.CalcularTrienios(historial, finMes);

                    MonthlyPayment parte = MonthlyPayment.CalcularParte(p, trienios, year, month);

                    SumarGastoPaisMes(resultado, p.Office.Country, year, month, parte.PaySalaryGross);
                }
            }

            return resultado;
        }

        public List<string[]> TrieniosPorSede()
        {
            List<string[]> resultado = new List<string[]>();

            DateTime hoy = DateTime.Today;

            Positiondom positiondom = new Positiondom();
            List<Position> posicionesActuales = positiondom.LeerActivasEnMes(hoy.Year, hoy.Month);

            foreach (Position p in posicionesActuales)
            {
                List<Position> historial = positiondom.LeerPorEmpleadoHastaFecha(p.Employee, hoy);
                int trienios = p.Employee.CalcularTrienios(historial, hoy);

                string[] fila = new string[4];
                fila[0] = p.Office.IdOffice.ToString();
                fila[1] = p.Office.OffCity;
                fila[2] = p.Employee.EmpName;
                fila[3] = trienios.ToString();

                resultado.Add(fila);
            }

            return resultado;
        }

        private void SumarGastoOficina(List<string[]> lista, Office office, decimal cantidad)
        {
            foreach (string[] fila in lista)
            {
                if (fila[0] == office.IdOffice.ToString())
                {
                    decimal total = Convert.ToDecimal(fila[2]);
                    total += cantidad;
                    fila[2] = Math.Round(total, 2).ToString();
                    return;
                }
            }

            string[] nuevaFila = new string[3];
            nuevaFila[0] = office.IdOffice.ToString();
            nuevaFila[1] = office.OffCity;
            nuevaFila[2] = Math.Round(cantidad, 2).ToString();

            lista.Add(nuevaFila);
        }

        private void SumarGastoPaisMes(List<string[]> lista, Country country, int year, int month, decimal cantidad)
        {
            foreach (string[] fila in lista)
            {
                if (fila[0] == country.CouName &&
                    fila[1] == year.ToString() &&
                    fila[2] == month.ToString())
                {
                    decimal total = Convert.ToDecimal(fila[3]);
                    total += cantidad;
                    fila[3] = Math.Round(total, 2).ToString();
                    return;
                }
            }

            string[] nuevaFila = new string[4];
            nuevaFila[0] = country.CouName;
            nuevaFila[1] = year.ToString();
            nuevaFila[2] = month.ToString();
            nuevaFila[3] = Math.Round(cantidad, 2).ToString();

            lista.Add(nuevaFila);
        }

        private void OrdenarPorBrutoDesc(List<string[]> lista)
        {
            for (int i = 0; i < lista.Count - 1; i++)
            {
                for (int j = i + 1; j < lista.Count; j++)
                {
                    decimal brutoI = Convert.ToDecimal(lista[i][3]);
                    decimal brutoJ = Convert.ToDecimal(lista[j][3]);

                    if (brutoJ > brutoI)
                    {
                        string[] aux = lista[i];
                        lista[i] = lista[j];
                        lista[j] = aux;
                    }
                }
            }
        }
    }
}