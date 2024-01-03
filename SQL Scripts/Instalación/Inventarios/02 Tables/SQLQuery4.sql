CREATE TABLE [dbo].[Stock_Table] (
    [PtoductId]         INT          NOT NULL,
    [StockId]           INT          NULL,
    [Quantity]          INT          NULL,
    [Location]          VARCHAR (32) NULL,
    [DaterRegistration] DATETIME     NULL,
    PRIMARY KEY CLUSTERED ([ProductId] ASC)
);