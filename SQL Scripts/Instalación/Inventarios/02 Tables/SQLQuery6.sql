CREATE TABLE [dbo].[User] (
    [UserId]        INT              NOT NULL,
    [Name]          VARCHAR (50)     NULL,
    [LastName]      VARCHAR (50)     NULL,
    [Status]        UNIQUEIDENTIFIER NULL,
    [AdmissionDate] DATETIME         NULL,
    PRIMARY KEY CLUSTERED ([UserId] ASC)
);