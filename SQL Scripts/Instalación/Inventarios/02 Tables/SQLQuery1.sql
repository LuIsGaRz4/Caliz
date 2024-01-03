CREATE TABLE [dbo].[Products] (
    [ProductId]       INT           NOT NULL,
    [Name]            VARCHAR (32)  NULL,
    [Description]     VARCHAR (128) NULL,
    [UnitPrice]       INT           NULL,
    [UnitMeasurement] VARCHAR (6)   NULL,
    [CurrentStock]    INT           NULL,
    [LastDate]        DATETIME      NULL,
    PRIMARY KEY CLUSTERED ([ProductId] ASC)
);