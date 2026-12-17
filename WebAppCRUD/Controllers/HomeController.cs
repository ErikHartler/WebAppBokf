using System;
using System.ComponentModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using WebAppCRUD.Models;

namespace WebAppCRUD.Controllers
{
    public class HomeController(
        ILogger<HomeController> logger,
        IConfiguration configuration) : AbstractController(logger)
    {
        private static readonly SemaphoreSlim SsisExecutionLock = new(1, 1);

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Settings()
        {
            ViewData["AccessDatabasePath"] = configuration["Ssis:AccessDatabasePath"] ?? string.Empty;
            return View();
        }

//        [HttpPost]
//        [ValidateAntiForgeryToken]
//#nullable enable
//        public async Task<IActionResult> RunAccessImport(string? accessDatabasePath)
//        {
//#nullable restore
//            if (string.IsNullOrWhiteSpace(accessDatabasePath)
//                || !Path.IsPathFullyQualified(accessDatabasePath)
//                || !System.IO.File.Exists(accessDatabasePath))
//            {
//                logger.LogWarning("Access import was requested with an invalid or missing database file.");
//                TempData["SettingsProcessError"] = "Ange en giltig fullständig sökväg till Access-databasfilen.";
//                return RedirectToAction(nameof(Settings));
//            }

//            if (!await SsisExecutionLock.WaitAsync(0))
//            {
//                TempData["SettingsProcessError"] = "Importen körs redan. Vänta tills den är klar.";
//                return RedirectToAction(nameof(Settings));
//            }
//            string packageDirectory = Path.Combine(AppContext.BaseDirectory, "SSISImport");
//            string packagePath = Path.Combine(packageDirectory, "CreateStagingTables.dtsx");
//            try
//            {

//                string[] packageNames =
//                [

//                    "TruncateStagingTables.dtsx",
//                    "FromAccess2026.dtsx",
//                    "MergeImportedReferenceData.dtsx"
//                ];

//                foreach (string packageName in packageNames)
//                {
//                    packagePath = Path.Combine(packageDirectory, packageName);
//                    if (!System.IO.File.Exists(packagePath))
//                    {
//                        logger.LogError("SSIS package {PackageName} was not found at {PackagePath}.", packageName, packagePath);
//                        TempData["SettingsProcessError"] = $"SSIS-paketet {packageName} hittades inte i applikationens publicerade filer.";
//                        return  RedirectToAction(nameof(Settings));
//                    }

//                    (int ExitCode, string StandardOutput, string StandardError) result;
//                    try
//                    {
//                        result = await ExecuteSsisPackageAsync(
//                            packagePath,
//                            packageName == "FromAccess2026.dtsx" ? accessDatabasePath : null);
//                    }
//                    catch (Win32Exception exception)
//                    {
//                        logger.LogError(exception, "Could not start dtexec for package {PackageName}.", packageName);
//                        TempData["SettingsProcessError"] = "SSIS kunde inte startas. Kontrollera att dtexec.exe är installerat och tillgängligt.";
//                        return RedirectToAction(nameof(Settings));
//                    }
//                    catch (InvalidOperationException exception)
//                    {
//                        logger.LogError(exception, "Could not start SSIS package {PackageName}.", packageName);
//                        TempData["SettingsProcessError"] = $"SSIS-paketet {packageName} kunde inte startas.";
//                        return RedirectToAction(nameof(Settings));
//                    }

//                    if (result.ExitCode != 0)
//                    {
//                        logger.LogError(
//                            "SSIS package {PackageName} failed with exit code {ExitCode}. Output: {Output}. Error: {Error}",
//                            packageName,
//                            result.ExitCode,
//                            result.StandardOutput,
//                            result.StandardError);
//                        TempData["SettingsProcessError"] = $"SSIS-paketet {packageName} misslyckades (felkod {result.ExitCode}). Se applikationsloggen för detaljer.";
//                        return RedirectToAction(nameof(Settings));
//                    }

//                    if (logger.IsEnabled(LogLevel.Information))
//                    {
//                        logger.LogInformation("SSIS package {PackageName} completed successfully. {Output}", packageName, result.StandardOutput);
//                    }
//                }

//                TempData["SettingsProcessSuccess"] = "Access-importen och synkroniseringen av bokföringsdata slutfördes.";
//            }
//            finally
//            {
//                SsisExecutionLock.Release();
//            }

//            return RedirectToAction(nameof(Settings));
//        }
//#nullable enable
//        private async Task<(int ExitCode, string StandardOutput, string StandardError)> ExecuteSsisPackageAsync(
//            string packagePath,
//            string? accessDatabasePath = null)
//        {
//#nullable restore
//            var processStartInfo = new ProcessStartInfo
//            {
//                FileName = configuration["Ssis:DtexecPath"] ?? "dtexec.exe",
//                WorkingDirectory = Path.GetDirectoryName(packagePath)!,
//                UseShellExecute = false,
//                RedirectStandardOutput = true,
//                RedirectStandardError = true,
//                CreateNoWindow = true
//            };
//            processStartInfo.ArgumentList.Add("/F");
//            processStartInfo.ArgumentList.Add(packagePath);
//            if (accessDatabasePath is not null)
//            {
//                processStartInfo.ArgumentList.Add("/SET");
//                processStartInfo.ArgumentList.Add($"\\Package.Variables[User::AccessDatabasePath].Value;{accessDatabasePath}");
//            }

//            using var process = new Process { StartInfo = processStartInfo };
//            if (!process.Start())
//            {
//                throw new InvalidOperationException("The SSIS package process did not start.");
//            }

//            var standardOutputTask = process.StandardOutput.ReadToEndAsync();
//            var standardErrorTask = process.StandardError.ReadToEndAsync();
//            await process.WaitForExitAsync();
//            return (process.ExitCode, await standardOutputTask, await standardErrorTask);
//        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
