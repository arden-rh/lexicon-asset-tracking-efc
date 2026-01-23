using Microsoft.EntityFrameworkCore;

namespace AssetTrackingEFC
{
    public class AssetRepository
    {

        private readonly MyDbContext _context;

        public AssetRepository(MyDbContext context)
        {
            _context = context;
        }

        // CRUD Operations
        public void AddAsset(CompanyAsset newAsset)
        {
            _context.CompanyAssets.Add(newAsset);
            _context.SaveChanges();
        }

        public void RemoveAsset(int assetId)
        {
            var asset = _context.CompanyAssets.Find(assetId);
            if (asset != null)
            {
                _context.CompanyAssets.Remove(asset);
                _context.SaveChanges();
            }
            else
            {
                throw new ArgumentException("Asset not found");
            }
        }

        public void UpdateAsset(CompanyAsset assetToUpdate)
        {
            _context.CompanyAssets.Update(assetToUpdate);
            _context.SaveChanges();
        }

        public List<CompanyAsset> GetAllAssets()
        {
            return _context.CompanyAssets
                .Include(a => a.Office)
                .OrderBy(a => a.Office.Location)
                .ThenBy(a => a.PurchaseDate)
                .ToList();
        }

        public CompanyAsset GetAssetById(int assetId)
        {
            try
                {
                return _context.CompanyAssets
                    .Include(a => a.Office)
                    .First(a => a.Id == assetId);
            }
            catch (InvalidOperationException)
            {
                throw new ArgumentException("Asset not found");
            }
        }

        public List<CompanyAsset> GetAssetsSortedByPurchaseDate()
        {
            return _context.CompanyAssets
                .Include(a => a.Office)
                .OrderBy(a => a.PurchaseDate)
                .ToList();
        }

        public List<CompanyOffice> GetAllOffices()
        {
            return _context.CompanyOffices
                .Include(o => o.Assets)
                .ToList();
        }

        public CompanyOffice GetOfficeById(int officeId)
        {
            try
            {
                return _context.CompanyOffices
                    .Include(o => o.Assets)
                    .First(o => o.OfficeId == officeId);
            }
            catch (InvalidOperationException)
            {
                throw new ArgumentException("Office not found");
            }
        }

    }
}
