IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
CREATE TABLE [Books] (
    [BookId] int NOT NULL IDENTITY,
    [Title] nvarchar(200) NOT NULL,
    [Author] nvarchar(100) NOT NULL,
    [ISBN] nvarchar(13) NOT NULL,
    [PublishedYear] int NOT NULL,
    [AvailableCopies] int NOT NULL,
    CONSTRAINT [PK_Books] PRIMARY KEY ([BookId])
);

CREATE TABLE [Members] (
    [MemberId] int NOT NULL IDENTITY,
    [Name] nvarchar(100) NOT NULL,
    [Email] nvarchar(100) NOT NULL,
    [Phone] nvarchar(15) NULL,
    [JoinDate] datetime2 NOT NULL,
    CONSTRAINT [PK_Members] PRIMARY KEY ([MemberId])
);

CREATE TABLE [BorrowRecords] (
    [BorrowId] int NOT NULL IDENTITY,
    [MemberId] int NOT NULL,
    [BookId] int NOT NULL,
    [BorrowDate] datetime2 NOT NULL,
    [ReturnDate] datetime2 NULL,
    [IsReturned] bit NOT NULL,
    CONSTRAINT [PK_BorrowRecords] PRIMARY KEY ([BorrowId]),
    CONSTRAINT [FK_BorrowRecords_Books_BookId] FOREIGN KEY ([BookId]) REFERENCES [Books] ([BookId]) ON DELETE CASCADE,
    CONSTRAINT [FK_BorrowRecords_Members_MemberId] FOREIGN KEY ([MemberId]) REFERENCES [Members] ([MemberId]) ON DELETE CASCADE
);

CREATE UNIQUE INDEX [IX_Books_ISBN] ON [Books] ([ISBN]);

CREATE INDEX [IX_BorrowRecords_BookId] ON [BorrowRecords] ([BookId]);

CREATE INDEX [IX_BorrowRecords_MemberId] ON [BorrowRecords] ([MemberId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251102061909_Initicalcore', N'9.0.10');

COMMIT;
GO

