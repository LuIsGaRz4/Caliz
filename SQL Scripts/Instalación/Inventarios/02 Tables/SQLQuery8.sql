CREATE TABLE [dbo].[Client] (
    [ClientId] INT          NOT NULL,
    [Name]     VARCHAR (32) NULL,
    [Address]  VARCHAR (50) NULL,
    [Phone]    INT          NULL,
    [Email]    VARCHAR (32) NULL,
    PRIMARY KEY CLUSTERED ([ClientId] ASC)
);
