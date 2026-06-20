namespace WinFormsApp1.dominio
{
    internal class Office
    {
        public int IdOffice { get; set; }
        public string OffAddress { get; set; }
        public string OffCity { get; set; }
        public decimal OffThreeYearBonus { get; set; }
        public Country Country { get; set; }

        public Office()
        {
            IdOffice = 0;
            OffAddress = "";
            OffCity = "";
            OffThreeYearBonus = 0;
            Country = null;
        }

        public Office(int id)
        {
            IdOffice = id;
            OffAddress = "";
            OffCity = "";
            OffThreeYearBonus = 0;
            Country = null;
        }

        public Office(int id, string address, string city, decimal bonus, Country country)
        {
            IdOffice = id;
            OffAddress = address;
            OffCity = city;
            OffThreeYearBonus = bonus;
            Country = country;
        }

        public decimal CalcularBonus(int trienios)
        {
            return OffThreeYearBonus * trienios;
        }

        public override string ToString()
        {
            return IdOffice + " - " + OffCity;
        }
    }
}