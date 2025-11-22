using System;
using System.IO;
using Microsoft.Extensions.Configuration;

namespace OracleViewExporter
{
    class Program
    {
        static void Main(string[] args)
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            IConfiguration config = builder.Build();

            var oracleConfig = config.GetSection("OracleConnection");
            string host = oracleConfig["Host"];
            int port = int.Parse(oracleConfig["Port"]);
            string serviceName = oracleConfig["ServiceName"];
            string userId = oracleConfig["UserId"];
            string password = oracleConfig["Password"];
            string outputDirectory = config["OutputDirectory"];

            // Construct Oracle Connection String
            // Format: User Id=<username>;Password=<password>;Data Source=<host>:<port>/<service_name>;
            string connectionString = $"User Id={userId};Password={password};Data Source={host}:{port}/{serviceName};";

            Console.WriteLine("Starting Oracle View Exporter...");
            Console.WriteLine($"Target: {host}:{port}/{serviceName}");
            Console.WriteLine($"Output: {outputDirectory}");

            var exporter = new Exporter(connectionString, outputDirectory);
            exporter.Run();
        }
    }
}
