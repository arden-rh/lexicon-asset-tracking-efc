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

        // Navigation property
        public List<CompanyAsset> Assets { get; set; } = new List<CompanyAsset>();

        // Calculated properties
        [NotMapped]
        public int AssetCount => Assets?.Count ?? 0;

        [NotMapped]
        public decimal TotalValueInUSD => Assets?.Sum(a => a.PriceInUSD) ?? 0m;

        [NotMapped]
        public decimal TotalValueInLocalCurrency => Assets?.Sum(a => a.PriceInLocalCurrency) ?? 0m;

        public CompanyOffice() { }

        public CompanyOffice(string location, string currencyCode, decimal exchangeRate)
        {
            Location = location;
            CurrencyCode = currencyCode;
            ExchangeRate = exchangeRate;
        }

    }
}
