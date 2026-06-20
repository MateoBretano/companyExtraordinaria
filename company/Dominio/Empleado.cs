using System;
using System.Collections.Generic;

namespace WinFormsApp1.dominio
{
    internal class Empleado
    {
        public int IdEmployee { get; set; }
        public string EmpName { get; set; }
        public string EmpIBAN { get; set; }
        public Country Country { get; set; }

        public Empleado()
        {
            IdEmployee = 0;
            EmpName = "";
            EmpIBAN = "";
            Country = null;
        }

        public Empleado(int id)
        {
            IdEmployee = id;
            EmpName = "";
            EmpIBAN = "";
            Country = null;
        }

        public Empleado(int id, string nombre, string iban, Country country)
        {
            IdEmployee = id;
            EmpName = nombre;
            EmpIBAN = iban;
            Country = country;
        }

        public int CalcularDiasTrabajadosHastaFecha(List<Position> posiciones, DateTime fechaFin)
        {
            int totalDias = 0;

            foreach (Position p in posiciones)
            {
                DateTime inicio = p.PosStartDate.Date;
                DateTime fin = fechaFin.Date;

                if (p.PosEndDate.HasValue && p.PosEndDate.Value.Date < fechaFin.Date)
                    fin = p.PosEndDate.Value.Date;

                if (inicio <= fechaFin.Date && fin >= inicio)
                    totalDias += (fin - inicio).Days + 1;
            }

            return totalDias;
        }

        public int CalcularTrienios(List<Position> posiciones, DateTime fechaFin)
        {
            int dias = CalcularDiasTrabajadosHastaFecha(posiciones, fechaFin);
            return dias / 1095;
        }

        public override string ToString()
        {
            return EmpName;
        }
    }
}