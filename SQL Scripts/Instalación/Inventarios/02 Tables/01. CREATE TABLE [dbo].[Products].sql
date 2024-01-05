IF NOT EXISTS(SELECT * FROM sys.tables WHERE name='Products' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
	CREATE TABLE [dbo].[Products] (
		[ProductId]				INT				NOT NULL IDENTITY(1,1),
		[ProductName]			VARCHAR (128)	NULL,
		[ProductDescription]    VARCHAR (512)	NULL,
		[UnitMeasurement]		VARCHAR (32)	NULL,
		[CurrentQuantity]		INT				NULL,
		[UnitPrice]				DECIMAL(18,2)	NULL,		
		[CurrentStock]			INT				NULL,
		[Barcode]				VARCHAR(128)	NULL,
		[LastDate]				DATETIME		DEFAULT GETDATE(),
		[AvailableProduct]		BIT				DEFAULT 1
		PRIMARY KEY CLUSTERED ([ProductId] ASC)
	);
END