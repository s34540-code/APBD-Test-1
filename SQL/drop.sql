-- foreign keys
ALTER TABLE Books DROP CONSTRAINT Book_Author;

ALTER TABLE Books DROP CONSTRAINT Book_Genre;

ALTER TABLE StoreBooks DROP CONSTRAINT StoreBooks_Book;

ALTER TABLE StoreBooks DROP CONSTRAINT StoreBooks_Store;

-- tables
DROP TABLE Authors;

DROP TABLE Genres;

DROP TABLE Books;

DROP TABLE StoreBooks;

DROP TABLE Stores;

-- End of file.