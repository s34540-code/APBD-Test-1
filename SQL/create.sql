-- tables
-- Table: Authors
CREATE TABLE Authors (
    Id int  NOT NULL IDENTITY,
    Name varchar(150)  NOT NULL,
    CONSTRAINT Authors_pk PRIMARY KEY  (Id)
);

-- Table: Genres
CREATE TABLE Genres (
    Id int  NOT NULL IDENTITY,
    Name varchar(50)  NOT NULL,
    CONSTRAINT Genres_pk PRIMARY KEY  (Id)
);

-- Table: Books
CREATE TABLE Books (
    Id int  NOT NULL IDENTITY,
    Title varchar(200)  NOT NULL,
    Synopsis varchar(500)  NULL,
    BasePrice decimal(7,2)  NOT NULL,
    GenreId int  NOT NULL,
    AuthorId int  NOT NULL,
    CONSTRAINT Books_pk PRIMARY KEY  (Id)
);

-- Table: StoreBooks
CREATE TABLE StoreBooks (
    BookId int  NOT NULL,
    StoreCode char(10)  NOT NULL,
    Stock int  NOT NULL,
    SellingPrice decimal(7,2)  NOT NULL,
    CONSTRAINT StoreBooks_pk PRIMARY KEY  (BookId,StoreCode)
);

-- Table: Stores
CREATE TABLE Stores (
    Code char(10)  NOT NULL,
    Name varchar(100)  NOT NULL,
    CONSTRAINT Stores_pk PRIMARY KEY  (Code)
);

-- foreign keys
-- Reference: Book_Author (table: Books)
ALTER TABLE Books ADD CONSTRAINT Book_Author
    FOREIGN KEY (AuthorId)
    REFERENCES Authors (Id);

-- Reference: Book_Genre (table: Books)
ALTER TABLE Books ADD CONSTRAINT Book_Genre
    FOREIGN KEY (GenreId)
    REFERENCES Genres (Id);

-- Reference: StoreBooks_Book (table: StoreBooks)
ALTER TABLE StoreBooks ADD CONSTRAINT StoreBooks_Book
    FOREIGN KEY (BookId)
    REFERENCES Books (Id);

-- Reference: StoreBooks_Store (table: StoreBooks)
ALTER TABLE StoreBooks ADD CONSTRAINT StoreBooks_Store
    FOREIGN KEY (StoreCode)
    REFERENCES Stores (Code);

-- End of file.

-- Authors
INSERT INTO Authors (Name) VALUES
('Contoso Publishing'),
('Fabrikam Books'),
('Northwind Press'),
('AdventureWorks Media');

-- Genres
INSERT INTO Genres (Name) VALUES
('Technology'),
('History'),
('Fiction'),
('Lifestyle');

-- Stores
INSERT INTO Stores (Code, Name) VALUES
('BOOK000001', 'Central Bookshop'),
('BOOK000002', 'University Books'),
('BOOK000003', 'Global Reads Co'),
('BOOK000004', 'Corner Library');

-- Books
INSERT INTO Books (Title, Synopsis, BasePrice, GenreId, AuthorId) VALUES
('The Art of Code', 'A guide to clean programming', 89.00, 1, 3),
('History of Europe', 'Comprehensive European history', 55.00, 2, 2),
('Midnight Tales', 'A collection of short stories', 35.00, 3, 1),
('Database Design', NULL, 65.00, 1, 1),
('Ergonomic Living', NULL, 42.00, 4, 4),
('Modern Architecture', 'Patterns for scalable systems', 110.00, 1, 2);

-- StoreBooks
INSERT INTO StoreBooks (BookId, StoreCode, Stock, SellingPrice) VALUES
(1, 'BOOK000001', 50, 79.00),
(1, 'BOOK000003', 30, 82.00),
(2, 'BOOK000002', 100, 48.00),
(3, 'BOOK000003', 80, 30.00),
(4, 'BOOK000001', 200, 55.00),
(4, 'BOOK000004', 150, 58.00),
(5, 'BOOK000002', 40, 38.00),
(6, 'BOOK000001', 60, 99.00),
(6, 'BOOK000003', 70, 102.00);