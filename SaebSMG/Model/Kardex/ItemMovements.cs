using SaebSMG.Tools.Enums;

internal class ItemMovements
{
    public int Id { get; set; }
    public int ItemId { get; set; }
    public int StoreId { get; set; }
    public decimal Quantity { get; set; }
    public EnumMovementType MovementType { get; set; }
    public DateTime MovementDate { get; set; }
    public string Reference { get; set; }
    public int ReferenceId { get; set; }

    public ItemMovements() { }
    public ItemMovements(int itemId, int storeId, decimal quantity, EnumMovementType movementType, DateTime movementDate, string reference, int referenceId)
    {
        ItemId = itemId;
        StoreId = storeId;
        Quantity = quantity;
        MovementType = movementType;
        MovementDate = movementDate;
        Reference = reference;
        ReferenceId = referenceId;
    }
}