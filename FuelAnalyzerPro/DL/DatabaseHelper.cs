using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace FuelAnalyzer.DL
{
    // ============================================================
    //  DatabaseHelper.cs  —  Data Layer
    //  Handles all MySQL operations for FuelAnalyzer Pro
    // ============================================================
    public class DatabaseHelper
    {
        private static string connectionString =
            "Server=localhost;Database=FuelAnalyzerDB;Uid=root;Pwd=;";

        // ─── Get Connection ─────────────────────────────────────
        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        // ─── Execute Non-Query (INSERT/UPDATE/DELETE) ────────────
        public static bool ExecuteNonQuery(string query, MySqlParameter[] parameters = null)
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("DB Error: " + ex.Message);
            }
        }

        // ─── Execute Query (SELECT) ──────────────────────────────
        public static DataTable ExecuteQuery(string query, MySqlParameter[] parameters = null)
        {
            DataTable dt = new DataTable();
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);
                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    adapter.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("DB Error: " + ex.Message);
            }
            return dt;
        }

        // ─── Execute Scalar ──────────────────────────────────────
        public static object ExecuteScalar(string query, MySqlParameter[] parameters = null)
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);
                    return cmd.ExecuteScalar();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("DB Error: " + ex.Message);
            }
        }

        // ─── Execute Stored Procedure ────────────────────────────
        public static DataTable ExecuteProcedure(string procName, MySqlParameter[] parameters = null)
        {
            DataTable dt = new DataTable();
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand(procName, conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);
                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    adapter.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Procedure Error: " + ex.Message);
            }
            return dt;
        }

        // ─── Test Connection ─────────────────────────────────────
        public static bool TestConnection()
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    return conn.State == ConnectionState.Open;
                }
            }
            catch { return false; }
        }
    }
}
