using System;
using System.Collections.Generic;

namespace WinFormsApp1.dominio
{
    internal class MonthlyPayment
    {
        public int IdMonthlyPayment { get; set; }
        public int PayYear { get; set; }
        public int PayMonth { get; set; }
        public decimal PaySalaryGross { get; set; }
        public decimal PaySalaryNet { get; set; }
        public decimal PayBonusApplied { get; set; }
        public Empleado Employee { get; set; }

        public MonthlyPayment()
        {
            IdMonthlyPayment = 0;
            PayYear = 0;
            PayMonth = 0;
            PaySalaryGross = 0;
            PaySalaryNet = 0;
            PayBonusApplied = 0;
            Employee = null;
        }

        public MonthlyPayment(int id)
        {
            IdMonthlyPayment = id;
            PayYear = 0;
            PayMonth = 0;
            PaySalaryGross = 0;
            PaySalaryNet = 0;
            PayBonusApplied = 0;
            Employee = null;
        }

        public void CalcularSalarioNeto(decimal impuesto)
        {
            PaySalaryNet = PaySalaryGross - (PaySalaryGross * impuesto / 100);
        }

        public void AplicarBonus(decimal bonus)
        {
            PayBonusApplied = bonus;
            PaySalaryGross = PaySalaryGross * (1 + bonus / 100);
        }

        public static MonthlyPayment CalcularParte(Position p, int trienios, int year, int month)
        {
            decimal brutoBase = p.CalcularSalarioBrutoBaseEnMes(year, month);
            decimal bonus = p.Office.CalcularBonus(trienios);

            MonthlyPayment mp = new MonthlyPayment();
            mp.Employee = p.Employee;
            mp.PayYear = year;
            mp.PayMonth = month;
            mp.PaySalaryGross = brutoBase;
            mp.AplicarBonus(bonus);
            mp.CalcularSalarioNeto(p.Office.Country.CouTaxBase);

            return mp;
        }

        public static MonthlyPayment CalcularNomina(
            Empleado empleado,
            List<Position> posicionesMes,
            List<Position> posicionesHastaFecha,
            int year,
            int month)
        {
            DateTime inicioMes = new DateTime(year, month, 1);
            DateTime finMes = inicioMes.AddMonths(1).AddDays(-1);

            int trienios = empleado.CalcularTrienios(posicionesHastaFecha, finMes);

            decimal brutoTotal = 0;
            decimal netoTotal = 0;
            decimal brutoBaseTotal = 0;

            foreach (Position p in posicionesMes)
            {
                decimal brutoBase = p.CalcularSalarioBrutoBaseEnMes(year, month);
                MonthlyPayment parte = CalcularParte(p, trienios, year, month);

                brutoBaseTotal += brutoBase;
                brutoTotal += parte.PaySalaryGross;
                netoTotal += parte.PaySalaryNet;
            }

            MonthlyPayment nomina = new MonthlyPayment();
            nomina.Employee = empleado;
            nomina.PayYear = year;
            nomina.PayMonth = month;
            nomina.PaySalaryGross = Math.Round(brutoTotal, 2);
            nomina.PaySalaryNet = Math.Round(netoTotal, 2);

            if (brutoBaseTotal > 0)
                nomina.PayBonusApplied = Math.Round(((brutoTotal - brutoBaseTotal) / brutoBaseTotal) * 100, 2);
            else
                nomina.PayBonusApplied = 0;

            return nomina;
        }

        public override string ToString()
        {
            return PayMonth + "/" + PayYear + " - " + PaySalaryGross;
        }
    }
}