/* Company Asset */

using System.ComponentModel.DataAnnotations.Schema;

namespace AssetTrackingEFC
{
    public class CompanyAsset
    {
        public int Id { get; set; }
        public string Category { get; set; }
        public string BrandName { get; set; }
        public string ModelName { get; set; }
        public DateTime PurchaseDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PriceInUSD { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PriceInLocalCurrency { get; set; }
        public int OfficeId { get; set; }
        public CompanyOffice Office { get; set; }

    }
}
