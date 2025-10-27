CREATE TABLE Vendors (
    VendorId INT IDENTITY(1,1) PRIMARY KEY,
    VendorCode NVARCHAR(50) NOT NULL,
    VendorName NVARCHAR(150) NOT NULL,
    VendorEmail NVARCHAR(100),
    VATRegistrationNo NVARCHAR(50),
    CountryName NVARCHAR(100),
    GovernmentOfficial BIT,
    InteractingWithGovernment BIT,
    VendorActivities NVARCHAR(MAX),
    AddedBy NVARCHAR(100),
    Status INT,
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedAt DATETIME NULL
);