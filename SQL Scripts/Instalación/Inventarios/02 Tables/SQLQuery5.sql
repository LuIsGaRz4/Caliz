CREATE TABLE [dbo].[Table_Purchase] (
    [ProductId]     INT             NOT NULL,
    [SupplierId]    INT             NULL,
    [IdPurchase]    INT             NULL,
    [IdCatHistoric] NCHAR (10)      NULL,
    [AdmissionDate] DATETIME        NULL,
    [Quantity]      INT             NULL,
    [Note]          VARCHAR (128)   NULL,
    [PaymentMethod] VARCHAR (32)    NULL,
    [Discount]      DECIMAL (10, 2) NULL,
    [UserId]        VARCHAR (32)    NULL,
    PRIMARY KEY CLUSTERED ([ProductId] ASC)
);