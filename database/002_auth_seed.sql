SET NOCOUNT ON;

IF NOT EXISTS (SELECT 1 FROM Roles WHERE NormalizedName = 'SUPERADMIN')
BEGIN
    INSERT INTO Roles (Id, Name, NormalizedName, Description)
    VALUES (NEWID(), 'SuperAdmin', 'SUPERADMIN', 'Platform administrator');
END;

IF NOT EXISTS (SELECT 1 FROM Roles WHERE NormalizedName = 'RESTAURANTOWNER')
BEGIN
    INSERT INTO Roles (Id, Name, NormalizedName, Description)
    VALUES (NEWID(), 'RestaurantOwner', 'RESTAURANTOWNER', 'Restaurant tenant owner');
END;

IF NOT EXISTS (SELECT 1 FROM Roles WHERE NormalizedName = 'CUSTOMER')
BEGIN
    INSERT INTO Roles (Id, Name, NormalizedName, Description)
    VALUES (NEWID(), 'Customer', 'CUSTOMER', 'Public customer');
END;
