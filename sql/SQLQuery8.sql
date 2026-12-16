CREATE TABLE Reviews (
    ReviewId INT IDENTITY(1,1) PRIMARY KEY,
    ProductId INT NOT NULL,
    UserId INT NOT NULL,
    Rating INT CHECK (Rating BETWEEN 1 AND 5),
    Comment NVARCHAR(300),
    CreatedAt DATETIME,

    CONSTRAINT FK_Reviews_Products
        FOREIGN KEY (ProductId) REFERENCES Products(ProductId),

    CONSTRAINT FK_Reviews_Users
        FOREIGN KEY (UserId) REFERENCES Users(UserId)
);
