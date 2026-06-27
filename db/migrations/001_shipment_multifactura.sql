/*
    Migración: Envíos multi-factura
    --------------------------------
    Agrega ShipmentDetails.BillId (cada línea del envío sabe de qué factura sale)
    y permite NULL en Shipments.BillId (los envíos nuevos ya no usan esa columna;
    se conserva por compatibilidad con envíos antiguos de una sola factura).

    Sin esto, la vista de Envíos lanza "Invalid column name 'BillId'".

    Idempotente: se puede ejecutar varias veces sin error.
    Ejecutar en SSMS / Azure Data Studio contra la base de datos del sistema.
*/

USE Bodega_BD_Principal;
GO

-- 1) Agregar la columna que falta (nullable primero para no romper filas existentes).
IF NOT EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'ShipmentDetails' AND COLUMN_NAME = 'BillId')
BEGIN
    ALTER TABLE ShipmentDetails ADD BillId INT NULL;
END
GO

-- 2) Rellenar los detalles antiguos con el BillId del envío al que pertenecen.
UPDATE sd
SET sd.BillId = s.BillId
FROM ShipmentDetails sd
INNER JOIN Shipments s ON s.Id = sd.ShipmentId
WHERE sd.BillId IS NULL AND s.BillId IS NOT NULL;
GO

-- 3) Hacerla obligatoria (el código siempre escribe BillId en cada INSERT).
--    Solo si ya no quedan NULLs tras el relleno.
IF EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'ShipmentDetails' AND COLUMN_NAME = 'BillId' AND IS_NULLABLE = 'YES')
   AND NOT EXISTS (SELECT 1 FROM ShipmentDetails WHERE BillId IS NULL)
BEGIN
    ALTER TABLE ShipmentDetails ALTER COLUMN BillId INT NOT NULL;
END
GO

-- 4) Permitir NULL en Shipments.BillId (los envíos nuevos multi-factura no lo usan).
IF EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'Shipments' AND COLUMN_NAME = 'BillId' AND IS_NULLABLE = 'NO')
BEGIN
    ALTER TABLE Shipments ALTER COLUMN BillId INT NULL;
END
GO
