using System;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using EasyTeb;

namespace ExirModuleUnitGlobal
{
    /// <summary>
    /// Locates an installed Exir copy, resolves cn.config, and verifies the EasyTeb database.
    /// </summary>
    internal static class ExirEnvironment
    {
        public static string InstallPath { get; private set; }
        public static string ConnectionString { get; private set; }

        public static bool TryInitialize(out string errorMessage)
        {
            errorMessage = null;
            InstallPath = FindInstallPath();

            if (string.IsNullOrEmpty(InstallPath))
            {
                errorMessage =
                    "Exir (EasyTeb) installation was not found.\n\n" +
                    "Install Exir and complete a full first run so the EasyTeb database is created.\n" +
                    "Default look-up path: C:\\Exir\n" +
                    "If Exir is not installed, get it from https://ExirMatab.com\n" +
                    "or download it directly: https://exirmatab.com/uploads/Exir-latest.zip\n\n" +
                    "Or set environment variable EXIR_HOME to your Exir install folder.";
                return false;
            }

            if (!File.Exists(Path.Combine(InstallPath, "PluginManager.dll")) ||
                !File.Exists(Path.Combine(InstallPath, "EasyTeb.exe")))
            {
                errorMessage =
                    "Folder looks incomplete as an Exir install:\n" + InstallPath + "\n\n" +
                    "Install Exir (https://ExirMatab.com or https://exirmatab.com/uploads/Exir-latest.zip) " +
                    "and run it fully once, then try again.\n" +
                    "Or set EXIR_HOME to the folder that contains EasyTeb.exe.";
                return false;
            }

            AppDomain.CurrentDomain.AssemblyResolve += ResolveFromExirInstall;

            string cnPath;
            ConnectionString = ResolveConnectionString(out cnPath);
            if (string.IsNullOrWhiteSpace(ConnectionString))
            {
                errorMessage =
                    "Could not resolve a SQL connection string.\n\n" +
                    "Expected cn.config next to EasyTeb.exe in the Exir install folder,\n" +
                    "or a local cn.config beside this harness (copy from cn.config.example).\n\n" +
                    "Install path checked: " + InstallPath;
                return false;
            }

            DBConnect.ConnectionStr = ConnectionString;

            string dbError;
            if (!EnsureEasyTebDatabase(ConnectionString, out dbError))
            {
                errorMessage = dbError;
                return false;
            }

            return true;
        }

        private static string FindInstallPath()
        {
            string env = Environment.GetEnvironmentVariable("EXIR_HOME");
            if (!string.IsNullOrWhiteSpace(env) && Directory.Exists(env.Trim()))
                return Path.GetFullPath(env.Trim());

            string[] candidates =
            {
                @"C:\Exir",
                @"C:\ExirSecretary",
                @"D:\Exir",
                @"D:\ExirSecretary",
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Exir"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Exir")
            };

            foreach (string path in candidates)
            {
                if (Directory.Exists(path) && File.Exists(Path.Combine(path, "EasyTeb.exe")))
                    return path;
            }

            return null;
        }

        private static string ResolveConnectionString(out string usedPath)
        {
            usedPath = null;

            // Preference C: installed Exir cn.config first, then local harness cn.config.
            string[] candidates =
            {
                Path.Combine(InstallPath ?? "", "cn.config"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "cn.config"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "cn.config"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "cn.config")
            };

            foreach (string path in candidates.Where(p => !string.IsNullOrWhiteSpace(p)))
            {
                string full = Path.GetFullPath(path);
                if (!File.Exists(full))
                    continue;

                string line = File.ReadLines(full).FirstOrDefault();
                if (!string.IsNullOrWhiteSpace(line))
                {
                    usedPath = full;
                    return line.Trim();
                }
            }

            return null;
        }

        private static bool EnsureEasyTebDatabase(string connectionString, out string errorMessage)
        {
            errorMessage = null;
            try
            {
                var builder = new SqlConnectionStringBuilder(connectionString);
                string databaseName = builder.InitialCatalog;
                if (string.IsNullOrWhiteSpace(databaseName))
                    databaseName = "EasyTeb";

                builder.InitialCatalog = "master";

                using (var conn = new SqlConnection(builder.ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(
                        "SELECT COUNT(1) FROM sys.databases WHERE name = @name", conn))
                    {
                        cmd.Parameters.AddWithValue("@name", databaseName);
                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        if (count == 0)
                        {
                            errorMessage =
                                "The EasyTeb database was not found on this machine.\n\n" +
                                "Before developing modules with this kit you must:\n" +
                                "1) Install Exir (EasyTeb) - https://ExirMatab.com or " +
                                "https://exirmatab.com/uploads/Exir-latest.zip\n" +
                                "2) Run Exir fully at least once so SQL Express and the EasyTeb database are created\n" +
                                "3) Then open this solution and run the harness again.\n\n" +
                                "Looked for database: " + databaseName;
                            return false;
                        }
                    }
                }

                // Also verify we can open the target database (permissions / server).
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                }

                return true;
            }
            catch (Exception ex)
            {
                errorMessage =
                    "Could not connect to SQL Server / EasyTeb database.\n\n" +
                    "Install Exir, complete a full first run, and ensure SQL Server Express is running.\n\n" +
                    "Details: " + ex.Message;
                return false;
            }
        }

        private static Assembly ResolveFromExirInstall(object sender, ResolveEventArgs args)
        {
            try
            {
                if (string.IsNullOrEmpty(InstallPath))
                    return null;

                // Ignore resource / already-failed mscorlib-style requests.
                string simpleName = new AssemblyName(args.Name).Name;
                if (string.IsNullOrEmpty(simpleName) ||
                    simpleName.EndsWith(".resources", StringComparison.OrdinalIgnoreCase))
                    return null;

                string[] probeDirs =
                {
                    AppDomain.CurrentDomain.BaseDirectory,
                    InstallPath
                };

                foreach (string dir in probeDirs)
                {
                    string path = Path.Combine(dir, simpleName + ".dll");
                    if (File.Exists(path))
                        return Assembly.LoadFrom(path);

                    path = Path.Combine(dir, simpleName + ".exe");
                    if (File.Exists(path))
                        return Assembly.LoadFrom(path);
                }
            }
            catch
            {
                // Let the original FileNotFoundException surface.
            }

            return null;
        }

        public static void ShowFatalAndExit(string message)
        {
            MessageBox.Show(
                message,
                "ExirModuleUnitGlobal — setup required",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
