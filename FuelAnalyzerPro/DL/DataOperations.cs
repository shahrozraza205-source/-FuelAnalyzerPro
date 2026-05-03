using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace FuelAnalyzer.DL
{
    // ============================================================
    //  VehicleDL.cs  —  Data Layer for Vehicles
    // ============================================================
    public class VehicleDL
    {
        public static DataTable GetAllVehicles()
        {
            string query = "SELECT * FROM Vehicles ORDER BY VehicleID DESC";
            return DatabaseHelper.ExecuteQuery(query);
        }

        public static DataTable GetVehicleSummary()
        {
            string query = "SELECT * FROM vw_VehicleSummary";
            return DatabaseHelper.ExecuteQuery(query);
        }

        public static bool AddVehicle(string name, string owner, string fuelType, decimal tank)
        {
            string query = @"INSERT INTO Vehicles(VehicleName, OwnerName, FuelType, TankCapacity)
                             VALUES (@name, @owner, @fuelType, @tank)";
            MySqlParameter[] p = {
                new MySqlParameter("@name",     name),
                new MySqlParameter("@owner",    owner),
                new MySqlParameter("@fuelType", fuelType),
                new MySqlParameter("@tank",     tank)
            };
            return DatabaseHelper.ExecuteNonQuery(query, p);
        }

        public static bool UpdateVehicle(int id, string name, string owner, string fuelType, decimal tank)
        {
            string query = @"UPDATE Vehicles SET VehicleName=@name, OwnerName=@owner,
                             FuelType=@fuelType, TankCapacity=@tank WHERE VehicleID=@id";
            MySqlParameter[] p = {
                new MySqlParameter("@id",       id),
                new MySqlParameter("@name",     name),
                new MySqlParameter("@owner",    owner),
                new MySqlParameter("@fuelType", fuelType),
                new MySqlParameter("@tank",     tank)
            };
            return DatabaseHelper.ExecuteNonQuery(query, p);
        }

        public static bool DeleteVehicle(int id)
        {
            string query = "DELETE FROM Vehicles WHERE VehicleID = @id";
            MySqlParameter[] p = { new MySqlParameter("@id", id) };
            return DatabaseHelper.ExecuteNonQuery(query, p);
        }
    }

    // ============================================================
    //  FuelRecordDL.cs  —  Data Layer for Fuel Records
    // ============================================================
    public class FuelRecordDL
    {
        public static DataTable GetRecordsByVehicle(int vehicleId)
        {
            string query = @"SELECT f.RecordID, f.RecordDate, f.FuelAdded,
                             f.CostPerLiter, f.TotalCost, f.OdometerKM, f.Notes
                             FROM FuelRecords f
                             WHERE f.VehicleID = @vid
                             ORDER BY f.RecordDate DESC";
            MySqlParameter[] p = { new MySqlParameter("@vid", vehicleId) };
            return DatabaseHelper.ExecuteQuery(query, p);
        }

        public static bool AddRecord(int vehicleId, DateTime date, decimal fuelAdded,
                                     decimal costPerLiter, decimal odometer, string notes)
        {
            MySqlParameter[] p = {
                new MySqlParameter("@vid",   vehicleId),
                new MySqlParameter("@date",  date.ToString("yyyy-MM-dd")),
                new MySqlParameter("@fuel",  fuelAdded),
                new MySqlParameter("@cost",  costPerLiter),
                new MySqlParameter("@odo",   odometer),
                new MySqlParameter("@notes", notes ?? "")
            };
            return DatabaseHelper.ExecuteProcedure("sp_AddFuelRecord", p) != null;
        }

        public static bool DeleteRecord(int recordId)
        {
            string query = "DELETE FROM FuelRecords WHERE RecordID = @id";
            MySqlParameter[] p = { new MySqlParameter("@id", recordId) };
            return DatabaseHelper.ExecuteNonQuery(query, p);
        }

        public static DataTable GetMonthlyReport(int vehicleId, int year)
        {
            MySqlParameter[] p = {
                new MySqlParameter("@vid",  vehicleId),
                new MySqlParameter("@year", year)
            };
            return DatabaseHelper.ExecuteProcedure("sp_MonthlyReport", p);
        }

        public static decimal GetTotalSpent(int vehicleId)
        {
            string query = "SELECT IFNULL(SUM(TotalCost),0) FROM FuelRecords WHERE VehicleID=@vid";
            MySqlParameter[] p = { new MySqlParameter("@vid", vehicleId) };
            object result = DatabaseHelper.ExecuteScalar(query, p);
            return result == DBNull.Value ? 0 : Convert.ToDecimal(result);
        }

        public static decimal GetTotalFuel(int vehicleId)
        {
            string query = "SELECT IFNULL(SUM(FuelAdded),0) FROM FuelRecords WHERE VehicleID=@vid";
            MySqlParameter[] p = { new MySqlParameter("@vid", vehicleId) };
            object result = DatabaseHelper.ExecuteScalar(query, p);
            return result == DBNull.Value ? 0 : Convert.ToDecimal(result);
        }
    }

    // ============================================================
    //  TripDL.cs  —  Data Layer for Trips
    // ============================================================
    public class TripDL
    {
        public static DataTable GetTripsByVehicle(int vehicleId)
        {
            string query = @"SELECT t.TripID, t.TripDate, t.StartKM, t.EndKM,
                             t.DistanceKM, t.FuelUsed,
                             ROUND(t.DistanceKM / t.FuelUsed, 2) AS KmPerLiter,
                             t.Purpose
                             FROM Trips t
                             WHERE t.VehicleID = @vid
                             ORDER BY t.TripDate DESC";
            MySqlParameter[] p = { new MySqlParameter("@vid", vehicleId) };
            return DatabaseHelper.ExecuteQuery(query, p);
        }

        public static bool AddTrip(int vehicleId, DateTime date, decimal startKM,
                                   decimal endKM, decimal fuelUsed, string purpose)
        {
            string query = @"INSERT INTO Trips(VehicleID, TripDate, StartKM, EndKM, FuelUsed, Purpose)
                             VALUES (@vid, @date, @start, @end, @fuel, @purpose)";
            MySqlParameter[] p = {
                new MySqlParameter("@vid",     vehicleId),
                new MySqlParameter("@date",    date.ToString("yyyy-MM-dd")),
                new MySqlParameter("@start",   startKM),
                new MySqlParameter("@end",     endKM),
                new MySqlParameter("@fuel",    fuelUsed),
                new MySqlParameter("@purpose", purpose ?? "")
            };
            return DatabaseHelper.ExecuteNonQuery(query, p);
        }

        public static bool DeleteTrip(int tripId)
        {
            string query = "DELETE FROM Trips WHERE TripID = @id";
            MySqlParameter[] p = { new MySqlParameter("@id", tripId) };
            return DatabaseHelper.ExecuteNonQuery(query, p);
        }
    }
}
