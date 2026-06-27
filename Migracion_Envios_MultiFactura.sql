-- ============================================================================
--  Migración: Envíos con ítems de varias facturas
--  ----------------------------------------------------------------------------
--  Antes, cada envío estaba atado a UNA factura (Shipments.BillId).
--  Ahora un envío puede llevar ítems de varias facturas (incluso de distintos
--  clientes), por lo que la referencia a la factura baja al nivel de detalle
--  (ShipmentDetails.BillId).
--
--  Ejecutar UNA sola vez en la base de datos ANTES de usar la nueva versión.
-- ============================================================================

-- 1) Nueva columna: cada línea de envío referencia su factura de origen.
IF COL_LENGTH('ShipmentDetails', 'BillId') IS NULL
    ALTER TABLE ShipmentDetails ADD BillId INT NULL;
GO

-- 2) Backfill: rellenar BillId de los envíos existentes desde Shipments.BillId.
UPDATE sd
SET    sd.BillId = s.BillId
FROM   ShipmentDetails sd
INNER JOIN Shipments s ON sd.ShipmentId = s.Id
WHERE  sd.BillId IS NULL;
GO

-- 3) Shipments.BillId deja de ser obligatorio (los envíos nuevos son multi-factura
--    y no guardan una factura única). Se conserva la columna por compatibilidad
--    con los envíos antiguos.
ALTER TABLE Shipments ALTER COLUMN BillId INT NULL;
GO

-- 4) (Opcional) Índice para acelerar las búsquedas de envíos por factura.
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_ShipmentDetails_BillId')
    CREATE INDEX IX_ShipmentDetails_BillId ON ShipmentDetails(BillId);
GO
