IF DB_ID('Lab10DB') IS NULL
BEGIN
    CREATE DATABASE [Lab10DB];
END
GO

USE [Lab10DB];
GO

IF OBJECT_ID('dbo.products', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[products]
    (
        [Id]          INT           IDENTITY (1, 1) NOT NULL,
        [Title]       VARCHAR (50)  NOT NULL,
        [description] VARCHAR (50)  NOT NULL,
        [image]       VARCHAR (255) NULL,
        [price]       INT           NOT NULL,
        [quantity]    INT           NOT NULL,
        [status]      VARCHAR (150) NOT NULL,
        PRIMARY KEY CLUSTERED ([Id] ASC)
    );
END
GO
