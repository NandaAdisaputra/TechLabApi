USE TechLabDB;
GO

-- Create Categories Table
CREATE TABLE Categories (
    CategoryId INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName VARCHAR(100) NOT NULL
);
GO

-- Create Equipments Table
CREATE TABLE Equipments (
    EquipmentId INT IDENTITY(1,1) PRIMARY KEY,
    EquipmentCode VARCHAR(50) UNIQUE NOT NULL,
    EquipmentName VARCHAR(255) NOT NULL,
    CategoryId INT FOREIGN KEY REFERENCES Categories(CategoryId),
    Status VARCHAR(50) NOT NULL, -- 'Tersedia', 'Dipinjam', 'Rusak'
    Stock INT NOT NULL,
    LastUpdated DATETIME DEFAULT GETDATE()
);
GO

-- Insert Dummy Data
INSERT INTO Categories (CategoryName) 
VALUES ('Komputer'), ('Jaringan');
GO

INSERT INTO Equipments (EquipmentCode, EquipmentName, CategoryId, Status, Stock) 
VALUES 
('LAB-KOM-001', 'PC All-in-One HP', 1, 'Tersedia', 20),
('LAB-JAR-001', 'Cisco Router 2960', 2, 'Rusak', 2);
GO
