-- SQL Server script to create tables and sample data
CREATE TABLE Users
(
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(100) NOT NULL UNIQUE,
    Password NVARCHAR(200) NOT NULL, -- store hashed password in real apps
    Role NVARCHAR(50) NOT NULL
);

CREATE TABLE Customers
(
    CustomerId INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    Email NVARCHAR(200) NULL
);

INSERT INTO Users (Username, Password, Role) VALUES
('admin', '123', 'Admin'),
('employee1', '123', 'Employee'),
('customer1', '123', 'Customer');

INSERT INTO Customers (Name, Email) VALUES
('John Doe', 'john@example.com'),
('Jane Roe', 'jane@example.com');
