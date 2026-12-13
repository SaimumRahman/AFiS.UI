namespace JM.UI.Entities.Model.Items
{
    public class ItemDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int? GroupId { get; set; }
        public int? OriginId { get; set; }
        public int? BrandId { get; set; }
        public int? ItemWiseFeatureId { get; set; }
        public List<int> FeatureIds { get; set; }
        public string? GroupName { get; set; }
        public string? MesurementUnitName { get; set; }
        public string? ReturnRefNo { get; set; }
        public int? SubGroupId { get; set; }
        public int? DesignId { get; set; }
        public string? DesignName { get; set; }
        public string? StoreName { get; set; }
        public string? SubGroupName { get; set; }
        public int? UnitId { get; set; }
        public int? ColorId { get; set; }
        public int? SizeId { get; set; }
        public string? ColorName { get; set; }
        public string? SizeName { get; set; }
        public decimal CurrentStock { get; set; }
        public string? UnitName { get; set; }
        public string? ShadeNo { get; set; }
        public string? ImageBase64 { get; set; }
        public string? OldBarcode { get; set; }
        public string? MaterialType { get; set; }
        public string? Origin { get; set; }
        public string? Features { get; set; }
        public string? BrandColor { get; set; }
        public decimal? ProductPricePercentage { get; set; }
        public decimal? PurchasePrice { get; set; }
        public decimal? SalePrice { get; set; }
        public decimal? WholeSalePrice { get; set; }
        public decimal? LastCostPrice { get; set; }
        public bool IsActive { get; set; }
        public int? SupplierId { get; set; }
        public int? CatalogueId { get; set; }
        public string? SupplierName { get; set; }
        public bool? RawMaterial { get; set; }
        public bool? FinishedGood { get; set; }
        public bool? IsConsume { get; set; }
        public bool? IsSaleable { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? LastModifiedBy { get; set; }
        public int? AlarmLevel { get; set; }
        public DateTime? LastModifiedDate { get; set; }
        public string? Barcode { get; set; }
        public int? MesurementUnitId { get; set; }
        public bool CountStockByColor { get; set; }
        public bool CountStockBySize { get; set; }
        public string? ProductType { get; set; }
        public string? Catalogue { get; set; }
        public int ItemCode { get; set; }

        // Display fields (populated via joins in the API)
        public string? BrandName { get; set; }
        public string? OriginName { get; set; }
        public string? FeaturesDisplay { get; set; }
    }
}
