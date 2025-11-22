using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using CsvHelper;
using Oracle.ManagedDataAccess.Client;

namespace OracleViewExporter
{
    public class Exporter
    {
        private readonly string _connectionString;
        private readonly string _outputDirectory;

        public Exporter(string connectionString, string outputDirectory)
        {
            _connectionString = connectionString;
            _outputDirectory = outputDirectory;
        }

        public void Run()
        {
            try
            {
                EnsureOutputDirectoryExists();

                using (var connection = new OracleConnection(_connectionString))
                {
                    Console.WriteLine("Connecting to Oracle database...");
                    connection.Open();
                    Console.WriteLine("Connected.");

                    var views = GetViews(connection);
                    Console.WriteLine($"Found {views.Count} views.");

                    foreach (var view in views)
                    {
                        ExportView(connection, view);
                    }
                }
                Console.WriteLine("Export completed successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
            }
        }

        private void EnsureOutputDirectoryExists()
        {
            if (!Directory.Exists(_outputDirectory))
            {
                Directory.CreateDirectory(_outputDirectory);
            }
        }

        private List<string> GetViews(OracleConnection connection)
        {
            var views = new List<string>();
            // Querying USER_VIEWS to get views owned by the current user.
            // Change to ALL_VIEWS or DBA_VIEWS if needed, but usually USER_VIEWS is safer for default.
            string query = "SELECT VIEW_NAME FROM USER_VIEWS"; 

            using (var command = new OracleCommand(query, connection))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    views.Add(reader.GetString(0));
                }
            }
            return views;
        }

        private void ExportView(OracleConnection connection, string viewName)
        {
            Console.WriteLine($"Exporting view: {viewName}...");
            string query = $"SELECT * FROM \"{viewName}\""; // Quote identifier to handle case sensitivity/special chars

            try
            {
                using (var command = new OracleCommand(query, connection))
                using (var reader = command.ExecuteReader())
                using (var writer = new StreamWriter(Path.Combine(_outputDirectory, $"{viewName}.csv")))
                using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
                {
                    // Write header
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        csv.WriteField(reader.GetName(i));
                    }
                    csv.NextRecord();

                    // Write rows
                    while (reader.Read())
                    {
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            csv.WriteField(reader[i]);
                        }
                        csv.NextRecord();
                    }
                }
                Console.WriteLine($"Finished exporting {viewName}.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to export view {viewName}: {ex.Message}");
            }
        }
    }
}
