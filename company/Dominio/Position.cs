using System;

namespace WinFormsApp1.dominio
{
    internal class Position
    {
        public int IdPosition { get; set; }
        public string PosName { get; set; }
        public DateTime PosStartDate { get; set; }
        public DateTime? PosEndDate { get; set; }
        public decimal PosYearSalary { get; set; }
        public Empleado Employee { get; set; }
        public Office Office { get; set; }

        public Position()
        {
            IdPosition = 0;
            PosName = "";
            PosStartDate = DateTime.Today;
            PosEndDate = null;
            PosYearSalary = 0;
            Employee = null;
            Office = null;
        }

        public Position(int id)
        {
            IdPosition = id;
            PosName = "";
            PosStartDate = DateTime.Today;
            PosEndDate = null;
            PosYearSalary = 0;
            Employee = null;
            Office = null;
        }

        public bool EstaActivoEnMes(int year, int month)
        {
            DateTime inicioMes = new DateTime(year, month, 1);
            DateTime finMes = inicioMes.AddMonths(1).AddDays(-1);

            DateTime finPuesto;

            if (PosEndDate.HasValue)
                finPuesto = PosEndDate.Value;
            else
                finPuesto = DateTime.MaxValue;

            return PosStartDate <= finMes && finPuesto >= inicioMes;
        }

        public int DiasTrabajadosEnMes(int year, int month)
        {
            DateTime inicioMes = new DateTime(year, month, 1);
            DateTime finMes = inicioMes.AddMonths(1).AddDays(-1);

            DateTime inicio = PosStartDate;
            DateTime fin;

            if (PosEndDate.HasValue)
                fin = PosEndDate.Value;
            else
                fin = finMes;

            if (inicio < inicioMes)
                inicio = inicioMes;

            if (fin > finMes)
                fin = finMes;

            if (inicio > fin)
                return 0;

            return (fin - inicio).Days + 1;
        }

        public decimal CalcularSalarioBrutoBaseEnMes(int year, int month)
        {
            int diasTrabajados = DiasTrabajadosEnMes(year, month);
            int diasMes = DateTime.DaysInMonth(year, month);

            decimal salarioMensual = PosYearSalary / 12;

            return salarioMensual * diasTrabajados / diasMes;
        }

        public override string ToString()
        {
            return PosName;
        }
    }
}