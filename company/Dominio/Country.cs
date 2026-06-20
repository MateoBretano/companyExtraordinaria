namespace WinFormsApp1.dominio
{
    internal class Country
    {
        public string IdCountry { get; set; }
        public string CouName { get; set; }
        public decimal CouTaxBase { get; set; }

        public Country()
        {
            IdCountry = "";
            CouName = "";
            CouTaxBase = 0;
        }

        public Country(string idCountry)
        {
            IdCountry = idCountry;
            CouName = "";
            CouTaxBase = 0;
        }

        public Country(string idCountry, string couName, decimal couTaxBase)
        {
            IdCountry = idCountry;
            CouName = couName;
            CouTaxBase = couTaxBase;
        }

        public decimal CalcularSalarioNeto(decimal salarioBruto)
        {
            return salarioBruto - (salarioBruto * CouTaxBase / 100);
        }

        public override string ToString()
        {
            return CouName;
        }
    }
}