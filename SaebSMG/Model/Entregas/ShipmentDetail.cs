public class ShipmentDetail
{
    public int Id { get; set; }
    public int ShipmentId { get; set; }
    public int ItemId { get; set; }
    public int StoreId { get; set; }
    public decimal Quantity { get; set; }
    // Factura de la que sale esta línea. Un envío puede tener líneas de varias facturas.
    public int BillId { get; set; }

    public ShipmentDetail() { }

    public ShipmentDetail(int id, int shipmentId, int itemId, int storeId, decimal quantity, int billId)
    {
        Id = id;
        ShipmentId = shipmentId;
        ItemId = itemId;
        StoreId = storeId;
        Quantity = quantity;
        BillId = billId;
    }
}