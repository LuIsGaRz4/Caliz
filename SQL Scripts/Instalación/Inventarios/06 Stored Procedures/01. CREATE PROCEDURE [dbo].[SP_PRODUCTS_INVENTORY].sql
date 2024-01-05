-- -------------------------------------------------------------------------------------------------
IF (EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SP_PRODUCTS_INVENTORY'))
    DROP PROCEDURE [dbo].[SP_PRODUCTS_INVENTORY]
GO
-- -------------------------------------------------------------------------------------------------

CREATE PROCEDURE [dbo].[SP_PRODUCTS_INVENTORY]
     @Opc					VARCHAR(2)
,    @ProductName			NVARCHAR(128) = NULL
,    @ProductDescription	NVARCHAR(512) = NULL
,    @UnitMeasurement		NVARCHAR(32)  = NULL
,    @CurrentQuantity		INT			  = NULL
,    @UnitPrice				DECIMAL(18,2) = NULL
,    @CurrentStock			INT			  = NULL
,    @Barcode				NVARCHAR(128) = NULL
,	 @SearchText			NVARCHAR(128) = NULL
,	 @ProductId				INT			  = NULL
AS
-- ------------------------------------------------------------------------------------------------- INICIO DE PROCEDIMIENTO
BEGIN
-- ------------------------------------------------------------------------------------------------- INICIO DE PROCEDIMIENTO
-- Base de Datos	: Inventories
-- Módulo			: 
-- Objetivo			: 
--
-- Observaciones	: 
--
-- CNSC	AUTOR			FECHA			MODIFICACION
-- -------------------------------------------------------------------------------------------------
-- 0001	Moises Mata		01/Jul/2021		Creacion de SP.
-- -------------------------------------------------------------------------------------------------
SET NOCOUNT ON -- Inhibe el envío de DONE_IN_PROC al cliente

-- -------------------------------------------------------------------------------------------------
-- DECLARACION DE VARIABLES
-- -------------------------------------------------------------------------------------------------
DECLARE @MensajeError					VARCHAR(255) -- Mensaje de Error
,       @NumError						INT -- Número de Error
,       @RowCount						INT -- @@ROWCOUNT

-- Si la operación es 'SE' (Select All), devuelve todos los productos disponibles
IF(UPPER(@Opc) = 'SE')
BEGIN
	SELECT   p.ProductId
			,p.ProductName
			,p.ProductDescription
			,p.UnitMeasurement
			,p.CurrentQuantity
			,p.UnitPrice
			,p.CurrentStock
			,p.Barcode
		FROM [dbo].[Products] p
		WHERE p.AvailableProduct = 1
		ORDER BY p.ProductId ASC;

	GOTO FIN
END

-- Si la operación es 'SL' (Select by Search), devuelve productos filtrados por nombre o código de barras
IF(UPPER(@Opc) = 'SL')
BEGIN
	SELECT   p.ProductId
			,p.ProductName
			,p.ProductDescription
			,p.UnitMeasurement
			,p.CurrentQuantity
			,p.UnitPrice
			,p.CurrentStock
			,p.Barcode
		FROM [dbo].[Products] p
		WHERE p.ProductName LIKE '%' + @SearchText + '%' 
			OR p.Barcode LIKE '%' + @SearchText + '%'
			AND p.AvailableProduct = 1;

END

-- Si la operación es 'IN' (Insert), inserta un nuevo producto
IF(UPPER(@Opc) = 'IN')
BEGIN
    INSERT INTO [dbo].[Products] (
        [ProductName], 
        [ProductDescription], 
        [UnitMeasurement], 
        [CurrentQuantity], 
        [UnitPrice], 
        [CurrentStock], 
        [Barcode]
    )
    VALUES (
        @ProductName, 
        @ProductDescription, 
        @UnitMeasurement, 
        @CurrentQuantity, 
        @UnitPrice, 
        @CurrentStock, 
        @Barcode
    );

	GOTO FIN
END

-- Si la operación es 'DL' (Delete), actualiza el estado de AvailableProduct a 0 para el producto especificado
IF(UPPER(@Opc) = 'DL')
BEGIN
	UPDATE p 
		SET p.AvailableProduct = 0
		FROM dbo.Products p
		WHERE p.ProductId = @ProductId;

	GOTO FIN
END

-- Si la operación es 'UP' (Update), actualiza el precio de venta y el stock solo si son diferentes
IF(UPPER(@Opc) = 'UP')
BEGIN
	UPDATE p
		SET p.UnitPrice = CASE WHEN p.UnitPrice <> @UnitPrice THEN @UnitPrice ELSE p.UnitPrice END,
			p.CurrentStock = CASE WHEN p.CurrentStock <> @CurrentStock THEN @CurrentStock ELSE p.CurrentStock END
		FROM dbo.Products p
		WHERE p.ProductId = @ProductId
			AND p.AvailableProduct = 1;

	GOTO FIN
END

GOTO FIN
-- -------------------------------------------------------------------------------------------------
ERROR:
-- -------------------------------------------------------------------------------------------------
RAISERROR (@MensajeError, 16, 1)
RETURN 1

-- -------------------------------------------------------------------------------------------------
FIN:
-- -------------------------------------------------------------------------------------------------
RETURN 0

-- ------------------------------------------------------------------------------------------------- FIN DE PROCEDIMIENTO
END
-- ------------------------------------------------------------------------------------------------- FIN DE PROCEDIMIENTO