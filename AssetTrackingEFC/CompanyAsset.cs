/* Company Asset: Abstract class representing a Company Asset */

using System.ComponentModel.DataAnnotations.Schema;

namespace AssetTrackingEFC
{
    public abstract class CompanyAsset
    {
        public int Id { get; set; }
        public CompanyOffice Office { get; set; }
        public string Type { get; set; }
        public string BrandName { get; set; }
        public string ModelName { get; set; }
        public DateTime PurchaseDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PriceInUSD { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PriceInLocalCurrency { get; set; }

    }
}
