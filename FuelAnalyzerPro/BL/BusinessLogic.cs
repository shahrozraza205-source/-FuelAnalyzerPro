using System;
using System.Data;
using FuelAnalyzer.DL;

namespace FuelAnalyzer.BL
{
    // ============================================================
    //  Vehicle Model
    // ============================================================
    public class Vehicle
    {
        public int     VehicleID    { get; set; }
        public string  VehicleName  { get; set; }
        public string  OwnerName    { get; set; }
        public string  FuelType     { get; set; }
        public decimal TankCapacity { get; set; }

        public override string ToString() => VehicleName;
    }

    // ============================================================
    //  FuelRecord Model
    // ============================================================
    public class FuelRecord
    {
        public int     RecordID     { get; set; }
        public int     VehicleID   { get; set; }
        public DateTime RecordDate { get; set; }
        public decimal FuelAdded   { get; set; }
        public decimal CostPerLiter{ get; set; }
        public decimal TotalCost   { get; set; }
        public decimal OdometerKM  { get; set; }
        public string  Notes       { get; set; }
    }

    // ============================================================
    //  Trip Model
    // ============================================================
    public class Trip
    {
        public int     TripID      { get; set; }
        public int     VehicleID   { get; set; }
        public DateTime TripDate   { get; set; }
        public decimal StartKM     { get; set; }
        public decimal EndKM       { get; set; }
        public decimal DistanceKM  { get; set; }
        public decimal FuelUsed    { get; set; }
        public decimal KmPerLiter  { get; set; }
        public string  Purpose     { get; set; }
    }

    // ============================================================
    //  VehicleBL — Business Logic for Vehicles
    // ============================================================
    public class VehicleBL
    {
        public static DataTable GetAllVehicles()   => VehicleDL.GetAllVehicles();
        public static DataTable GetVehicleSummary()=> VehicleDL.GetVehicleSummary();

        public static (bool success, string message) AddVehicle(
            string name, string owner, string fuelType, string tankStr)
        {
            if (string.IsNullOrWhiteSpace(name))   return (false, "Vehicle name is required.");
            if (string.IsNullOrWhiteSpace(owner))  return (false, "Owner name is required.");
            if (string.IsNullOrWhiteSpace(fuelType)) return (false, "Fuel type is required.");
            if (!decimal.TryParse(tankStr, out decimal tank) || tank <= 0)
                return (false, "Enter a valid tank capacity (litres).");

            VehicleDL.AddVehicle(name.Trim(), owner.Trim(), fuelType, tank);
            return (true, $"Vehicle '{name}' added successfully!");
        }

        public static (bool success, string message) UpdateVehicle(
            int id, string name, string owner, string fuelType, string tankStr)
        {
            if (string.IsNullOrWhiteSpace(name))  return (false, "Vehicle name is required.");
            if (!decimal.TryParse(tankStr, out decimal tank) || tank <= 0)
                return (false, "Enter a valid tank capacity.");

            VehicleDL.UpdateVehicle(id, name.Trim(), owner.Trim(), fuelType, tank);
            return (true, "Vehicle updated successfully!");
        }

        public static (bool success, string message) DeleteVehicle(int id)
        {
            VehicleDL.DeleteVehicle(id);
            return (true, "Vehicle deleted.");
        }
    }

    // ============================================================
    //  FuelRecordBL — Business Logic for Fuel Records
    // ============================================================
    public class FuelRecordBL
    {
        public static DataTable GetRecords(int vehicleId) =>
            FuelRecordDL.GetRecordsByVehicle(vehicleId);

        public static DataTable GetMonthlyReport(int vehicleId, int year) =>
            FuelRecordDL.GetMonthlyReport(vehicleId, year);

        public static decimal GetTotalSpent(int vehicleId) =>
            FuelRecordDL.GetTotalSpent(vehicleId);

        public static decimal GetTotalFuel(int vehicleId) =>
            FuelRecordDL.GetTotalFuel(vehicleId);

        public static (bool success, string message) AddRecord(
            int vehicleId, DateTime date, string fuelStr,
            string costStr, string odoStr, string notes)
        {
            if (!decimal.TryParse(fuelStr, out decimal fuel) || fuel <= 0)
                return (false, "Enter valid fuel amount (litres).");
            if (!decimal.TryParse(costStr, out decimal cost) || cost <= 0)
                return (false, "Enter valid cost per litre.");
            if (!decimal.TryParse(odoStr, out decimal odo) || odo < 0)
                return (false, "Enter valid odometer reading.");

            FuelRecordDL.AddRecord(vehicleId, date, fuel, cost, odo, notes);
            return (true, $"Record added! Total cost: PKR {fuel * cost:N0}");
        }

        public static void DeleteRecord(int id) => FuelRecordDL.DeleteRecord(id);
    }

    // ============================================================
    //  TripBL — Business Logic for Trips
    // ============================================================
    public class TripBL
    {
        public static DataTable GetTrips(int vehicleId) =>
            TripDL.GetTripsByVehicle(vehicleId);

        public static (bool success, string message) AddTrip(
            int vehicleId, DateTime date, string startStr,
            string endStr, string fuelStr, string purpose)
        {
            if (!decimal.TryParse(startStr, out decimal start) || start < 0)
                return (false, "Enter valid start KM.");
            if (!decimal.TryParse(endStr, out decimal end) || end <= start)
                return (false, "End KM must be greater than Start KM.");
            if (!decimal.TryParse(fuelStr, out decimal fuel) || fuel <= 0)
                return (false, "Enter valid fuel used (litres).");

            decimal dist = end - start;
            decimal kmpl = dist / fuel;

            TripDL.AddTrip(vehicleId, date, start, end, fuel, purpose);
            return (true, $"Trip added! Distance: {dist:N0} km | {kmpl:F1} km/L");
        }

        public static void DeleteTrip(int id) => TripDL.DeleteTrip(id);
    }

    // ============================================================
    //  AnalyticsBL — Compute stats & insights
    // ============================================================
    public static class AnalyticsBL
    {
        public static string GetEfficiencyRating(decimal kmpl)
        {
            if (kmpl >= 20) return "🟢 Excellent";
            if (kmpl >= 15) return "🟡 Good";
            if (kmpl >= 10) return "🟠 Average";
            return "🔴 Poor";
        }

        public static decimal GetMonthlyAvgCost(int vehicleId)
        {
            DataTable dt = FuelRecordDL.GetMonthlyReport(vehicleId, DateTime.Now.Year);
            if (dt.Rows.Count == 0) return 0;
            decimal total = 0;
            foreach (DataRow row in dt.Rows) total += Convert.ToDecimal(row["TotalCost"]);
            return total / dt.Rows.Count;
        }
    }
}
