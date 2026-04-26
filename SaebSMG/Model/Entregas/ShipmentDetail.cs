internal class ShipmentDetail
{
    public int Id { get; set; }
    public int ShipmentId { get; set; }
    public int ItemId { get; set; }
    public int StoreId { get; set; }
    public decimal Quantity { get; set; }

    public ShipmentDetail() { }

    public ShipmentDetail(int id, int shipmentId, int itemId, int storeId, decimal quantity)
    {
        Id = id;
        ShipmentId = shipmentId;
        ItemId = itemId;
        StoreId = storeId;
        Quantity = quantity;
    }
}