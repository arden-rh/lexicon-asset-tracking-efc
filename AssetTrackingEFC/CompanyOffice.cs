/* Company Office */

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AssetTrackingEFC
{
    public class CompanyOffice
    {
        [Key]
        public string OfficeId { get; }
        public string Location { get; }
        public string CurrencyCode { get; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal ExchangeRate { get; }

    }
}
