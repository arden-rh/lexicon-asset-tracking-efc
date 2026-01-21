/* Company Office */

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AssetTrackingEFC
{
    public class CompanyOffice
    {
        [Key]
        public int OfficeId { get; set; }
        public string Location { get; set; }
        public string CurrencyCode { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ExchangeRate { get; set; }
        public CompanyOffice() { }

        public CompanyOffice(string location, string currencyCode, decimal exchangeRate)
        {
            Location = location;
            CurrencyCode = currencyCode;
            ExchangeRate = exchangeRate;
        }

    }
}
