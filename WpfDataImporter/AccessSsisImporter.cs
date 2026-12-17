using System;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace WpfDataImporter
{
    public class AccessSsisImporter(IConfigurationRoot configuration)   
    {
        private static readonly SemaphoreSlim SsisExecutionLock = new(1, 1);
        private readonly IConfigurationRoot _configuration=configuration;
        
        public class ReturnValue
        {
            public bool Success { get; set; }
            public string? Message { get; set; }
        }

#nullable enable
        public async Task<ReturnValue>  RunAccessImport(string? accessDatabasePath)
        {
#nullable restore
            if (string.IsNullOrWhiteSpace(accessDatabasePath)
                || !Path.IsPathFullyQualified(accessDatabasePath)
                || !File.Exists(accessDatabasePath))
            {
                 
                return new ReturnValue { Success = false, Message = "Ange en giltig fullständig sökväg till Access-databasfilen." };
              
            }

            if (!await SsisExecutionLock.WaitAsync(0))
            {
                
                return new ReturnValue { Success = false, Message = "Importen körs redan. Vänta tills den är klar." };
            }
            string packageDirectory = Path.Combine(AppContext.BaseDirectory, "SSISImport");
            string packagePath = Path.Combine(packageDirectory, "CreateStagingTables.dtsx");
            try
            {

                string[] packageNames =
                [

                    "TruncateStagingTables.dtsx",
                    "FromAccess2026.dtsx",
                    "MergeImportedReferenceData.dtsx"
                ];
                StringBuilder logBuilder = new StringBuilder();
                logBuilder.AppendLine("Starting SSIS import process...");
                foreach (string packageName in packageNames)
                {
                    packagePath = Path.Combine(packageDirectory, packageName);
                    if (!File.Exists(packagePath))
                    {
                        return new ReturnValue { Success = false, Message = $"SSIS-paketet {packageName} hittades inte i applikationens publicerade filer." }; 
                    }

                    (int ExitCode, string StandardOutput, string StandardError) result;
                    try
                    {
                        result = await ExecuteSsisPackageAsync(
                            packagePath,
                            packageName == "FromAccess2026.dtsx" ? accessDatabasePath : null);
                        logBuilder.AppendLine($"executing {packageName}...");

                    }
                    catch (Win32Exception exception)
                    {
                        //logger.LogError(exception, "Could not start dtexec for package {PackageName}.", packageName);
                        //TempData["SettingsProcessError"] = "SSIS kunde inte startas. Kontrollera att dtexec.exe är installerat och tillgängligt.";
                        return new ReturnValue { Success = false, Message = $"SSIS-paketet {packageName} kunde inte startas. Kontrollera att dtexec.exe är installerat och tillgängligt.  {exception}" };
                    }
                    catch (InvalidOperationException exception)
                    {
                        //logger.LogError(exception, "Could not start SSIS package {PackageName}.", packageName);
                        //TempData["SettingsProcessError"] = $"SSIS-paketet {packageName} kunde inte startas.";
                        return new ReturnValue { Success = false, Message = $"SSIS-paketet {packageName} kunde inte startas. Kontrollera att dtexec.exe är installerat och tillgängligt. {exception}" };
                    }

                    if (result.ExitCode != 0)
                    {
                        //logger.LogError(
                        //    "SSIS package {PackageName} failed with exit code {ExitCode}. Output: {Output}. Error: {Error}",
                        //    packageName,
                        //    result.ExitCode,
                        //    result.StandardOutput,
                        //    result.StandardError);
                        //TempData["SettingsProcessError"] = $"SSIS-paketet {packageName} misslyckades (felkod {result.ExitCode}). Se applikationsloggen för detaljer.";
                        return new ReturnValue { Success = false, Message = $"SSIS-paketet {packageName} misslyckades (felkod {result.ExitCode}). Se applikationsloggen för detaljer." };
                    }

                    //if (logger.IsEnabled(LogLevel.Information))
                    //{
                    //    logger.LogInformation("SSIS package {PackageName} completed successfully. {Output}", packageName, result.StandardOutput);
                    //}
                }

                //TempData["SettingsProcessSuccess"] = "Access-importen och synkroniseringen av bokföringsdata slutfördes.";
                return new ReturnValue { Success = true, Message = $"Access-importen och synkroniseringen av bokföringsdata slutfördes. {logBuilder};" };
            }
            finally
            {
                SsisExecutionLock.Release();
            }
        }
#nullable enable
        private async Task<(int ExitCode, string StandardOutput, string StandardError)> ExecuteSsisPackageAsync(
            string packagePath,
            string? accessDatabasePath = null)
        {
#nullable restore
            var processStartInfo = new ProcessStartInfo {
                FileName = _configuration["Ssis:DtexecPath"] ?? "dtexec.exe",
                WorkingDirectory = Path.GetDirectoryName(packagePath)!,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };
            processStartInfo.ArgumentList.Add("/F");
            processStartInfo.ArgumentList.Add(packagePath);
            if (accessDatabasePath is not null)
            {
                processStartInfo.ArgumentList.Add("/SET");
                processStartInfo.ArgumentList.Add($"\\Package.Variables[User::AccessDatabasePath].Value;{accessDatabasePath}");
            }

            using var process = new Process { StartInfo = processStartInfo };
            if (!process.Start())
            {
                throw new InvalidOperationException("The SSIS package process did not start.");
            }

            var standardOutputTask = process.StandardOutput.ReadToEndAsync();
            var standardErrorTask = process.StandardError.ReadToEndAsync();
            await process.WaitForExitAsync();
            return (process.ExitCode, await standardOutputTask, await standardErrorTask);
        }
    }
}
