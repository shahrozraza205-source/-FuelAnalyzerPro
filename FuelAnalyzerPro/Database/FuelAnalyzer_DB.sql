-- ============================================================
--   FUEL CONSUMPTION ANALYZER - MySQL Database Schema
--   Project: FuelAnalyzer Pro
--   Author:  Shahroz | UET Lahore
--   Date:    2025
-- ============================================================

CREATE DATABASE IF NOT EXISTS FuelAnalyzerDB;
USE FuelAnalyzerDB;

-- ============================================================
-- TABLE: Vehicles
-- ============================================================
CREATE TABLE IF NOT EXISTS Vehicles (
    VehicleID    INT AUTO_INCREMENT PRIMARY KEY,
    VehicleName  VARCHAR(100) NOT NULL,
    OwnerName    VARCHAR(100) NOT NULL,
    FuelType     VARCHAR(50)  NOT NULL,  -- Petrol, Diesel, CNG, Electric
    TankCapacity DECIMAL(6,2) NOT NULL,  -- in Liters
    CreatedAt    DATETIME DEFAULT CURRENT_TIMESTAMP
);

-- ============================================================
-- TABLE: FuelRecords
-- ============================================================
CREATE TABLE IF NOT EXISTS FuelRecords (
    RecordID      INT AUTO_INCREMENT PRIMARY KEY,
    VehicleID     INT NOT NULL,
    RecordDate    DATE NOT NULL,
    FuelAdded     DECIMAL(6,2) NOT NULL,   -- Liters
    CostPerLiter  DECIMAL(6,2) NOT NULL,   -- PKR
    TotalCost     DECIMAL(10,2) NOT NULL,  -- PKR
    OdometerKM    DECIMAL(10,2) NOT NULL,  -- KM reading
    Notes         VARCHAR(255),
    FOREIGN KEY (VehicleID) REFERENCES Vehicles(VehicleID) ON DELETE CASCADE
);

-- ============================================================
-- TABLE: Trips
-- ============================================================
CREATE TABLE IF NOT EXISTS Trips (
    TripID        INT AUTO_INCREMENT PRIMARY KEY,
    VehicleID     INT NOT NULL,
    TripDate      DATE NOT NULL,
    StartKM       DECIMAL(10,2) NOT NULL,
    EndKM         DECIMAL(10,2) NOT NULL,
    DistanceKM    DECIMAL(10,2) GENERATED ALWAYS AS (EndKM - StartKM) STORED,
    FuelUsed      DECIMAL(6,2) NOT NULL,   -- Liters
    Purpose       VARCHAR(100),
    FOREIGN KEY (VehicleID) REFERENCES Vehicles(VehicleID) ON DELETE CASCADE
);

-- ============================================================
-- VIEW: Consumption Summary per Vehicle
-- ============================================================
CREATE OR REPLACE VIEW vw_VehicleSummary AS
SELECT
    v.VehicleID,
    v.VehicleName,
    v.OwnerName,
    v.FuelType,
    COUNT(f.RecordID)         AS TotalRefuels,
    SUM(f.FuelAdded)          AS TotalFuelLiters,
    SUM(f.TotalCost)          AS TotalSpentPKR,
    ROUND(AVG(f.CostPerLiter),2) AS AvgCostPerLiter
FROM Vehicles v
LEFT JOIN FuelRecords f ON v.VehicleID = f.VehicleID
GROUP BY v.VehicleID;

-- ============================================================
-- VIEW: Mileage per Trip
-- ============================================================
CREATE OR REPLACE VIEW vw_TripMileage AS
SELECT
    t.TripID,
    v.VehicleName,
    t.TripDate,
    t.DistanceKM,
    t.FuelUsed,
    ROUND(t.DistanceKM / t.FuelUsed, 2) AS KmPerLiter,
    t.Purpose
FROM Trips t
JOIN Vehicles v ON t.VehicleID = v.VehicleID;

-- ============================================================
-- STORED PROCEDURE: Add Fuel Record
-- ============================================================
DELIMITER $$
CREATE PROCEDURE sp_AddFuelRecord(
    IN p_VehicleID    INT,
    IN p_Date         DATE,
    IN p_FuelAdded    DECIMAL(6,2),
    IN p_CostPerLiter DECIMAL(6,2),
    IN p_OdometerKM   DECIMAL(10,2),
    IN p_Notes        VARCHAR(255)
)
BEGIN
    INSERT INTO FuelRecords(VehicleID, RecordDate, FuelAdded, CostPerLiter, TotalCost, OdometerKM, Notes)
    VALUES (p_VehicleID, p_Date, p_FuelAdded, p_CostPerLiter, p_FuelAdded * p_CostPerLiter, p_OdometerKM, p_Notes);
END$$
DELIMITER ;

-- ============================================================
-- STORED PROCEDURE: Get Monthly Report
-- ============================================================
DELIMITER $$
CREATE PROCEDURE sp_MonthlyReport(IN p_VehicleID INT, IN p_Year INT)
BEGIN
    SELECT
        MONTH(RecordDate) AS Month,
        MONTHNAME(RecordDate) AS MonthName,
        SUM(FuelAdded)   AS TotalFuel,
        SUM(TotalCost)   AS TotalCost,
        COUNT(*)         AS Refuels
    FROM FuelRecords
    WHERE VehicleID = p_VehicleID AND YEAR(RecordDate) = p_Year
    GROUP BY MONTH(RecordDate)
    ORDER BY MONTH(RecordDate);
END$$
DELIMITER ;

-- ============================================================
-- SAMPLE DATA
-- ============================================================
INSERT INTO Vehicles(VehicleName, OwnerName, FuelType, TankCapacity)
VALUES
    ('Honda Civic 2020',  'Shahroz Ahmed',  'Petrol',  45.00),
    ('Toyota Corolla',    'Ali Hassan',      'Petrol',  50.00),
    ('Suzuki Cultus CNG', 'Sara Khan',       'CNG',     10.00);

INSERT INTO FuelRecords(VehicleID, RecordDate, FuelAdded, CostPerLiter, TotalCost, OdometerKM, Notes)
VALUES
    (1, '2025-01-05',  30.00, 295.00, 8850.00,  5000.00, 'Monthly fill'),
    (1, '2025-01-20',  25.00, 295.00, 7375.00,  5450.00, 'Trip to Islamabad'),
    (1, '2025-02-10',  35.00, 298.00, 10430.00, 5920.00, 'Full tank'),
    (2, '2025-01-08',  40.00, 295.00, 11800.00, 32000.00,'Weekly fill'),
    (2, '2025-02-15',  38.00, 300.00, 11400.00, 32650.00,'Price increase');

INSERT INTO Trips(VehicleID, TripDate, StartKM, EndKM, FuelUsed, Purpose)
VALUES
    (1, '2025-01-15', 5000.00, 5350.00, 32.00, 'Lahore to Islamabad'),
    (1, '2025-01-22', 5350.00, 5420.00, 6.50,  'City commute'),
    (2, '2025-01-10', 32000.00,32120.00,11.00, 'Daily office route');

SELECT 'FuelAnalyzerDB created and populated successfully!' AS Status;
