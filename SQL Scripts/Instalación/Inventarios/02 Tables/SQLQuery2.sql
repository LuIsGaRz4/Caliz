CREATE TABLE [dbo].[MovementsInventories] (
    [ProductId]    INT          NOT NULL,
    [MovementId]   INT          NULL,
    [MovementType] VARCHAR (50) NULL,
    [Quantity]     INT          NULL,
    [DateMovement] DATETIME     NULL,
    [UserId]       VARCHAR (32) NULL,
    PRIMARY KEY CLUSTERED ([ProductId] ASC)
);