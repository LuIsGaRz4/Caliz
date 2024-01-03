CREATE TABLE [dbo].[Sales] (
    [ProductId]     INT             NOT NULL,
    [IdSales]       INT             NOT NULL,
    [DepartureDate] DATETIME        NULL,
    [QuantitySold]  INT             NULL,
    [ClientId]      VARCHAR (256)   NULL,
    [PaymentMethod] VARCHAR (32)    NULL,
    [Discount]      DECIMAL (10, 2) NULL,
    [UserId]        VARCHAR (32)    NULL,
    [TotalSales]    INT             NOT NULL,
    PRIMARY KEY CLUSTERED ([ProductId] ASC)
);