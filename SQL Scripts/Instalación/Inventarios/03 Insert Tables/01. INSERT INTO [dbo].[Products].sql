INSERT INTO [dbo].[Products] ([ProductName], [ProductDescription], [UnitMeasurement], [CurrentQuantity], [UnitPrice], [CurrentStock], [Barcode], [LastDate])
VALUES
    ('Colchón de Espuma', 'Colchón de espuma estándar', 'Unidad', 50, 199.99, 20, 'CBN123', GETDATE()),
    ('Colchón de Resortes', 'Colchón con núcleo de resortes', 'Unidad', 30, 299.99, 15, 'RST456', GETDATE()),
    ('Colchón de Memory Foam', 'Colchón de espuma viscoelástica', 'Unidad', 40, 349.99, 25, 'MFM789', GETDATE()),
    ('Colchón de Látex', 'Colchón con núcleo de látex natural', 'Unidad', 20, 449.99, 10, 'LAT012', GETDATE()),
    ('Colchón Ortopédico', 'Colchón diseñado para soporte ortopédico', 'Unidad', 15, 399.99, 12, 'ORT345', GETDATE()),
    ('Colchón de Aire', 'Colchón inflable con bomba incorporada', 'Unidad', 5, 79.99, 3, 'AIR678', GETDATE()),
    ('Colchón de Cuna', 'Colchón para cuna de bebé', 'Unidad', 10, 89.99, 8, 'CUN901', GETDATE()),
    ('Colchón Futón', 'Colchón versátil para futones', 'Unidad', 25, 149.99, 18, 'FUT234', GETDATE()),
    ('Colchón King Size', 'Colchón extra grande para camas King Size', 'Unidad', 8, 599.99, 5, 'KNG567', GETDATE()),
    ('Colchón de Gel', 'Colchón con capa de gel para mayor frescura', 'Unidad', 12, 499.99, 9, 'GEL890', GETDATE());
