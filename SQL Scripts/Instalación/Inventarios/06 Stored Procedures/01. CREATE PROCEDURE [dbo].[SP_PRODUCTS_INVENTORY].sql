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
		ORDER BY p.ProductId ASC;

	GOTO FIN
END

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