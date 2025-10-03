using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace UnderFirePeritaje.Utils
{
    public class FileSystem
    {
        public static String GetExecutablePath()
        {
            string assemblyLocation = Assembly.GetExecutingAssembly().Location;

            string executablePath = Path.GetDirectoryName(assemblyLocation)!;

            return executablePath;
        }


        public static void BackupCloudFile(string sourceFilePath)
        {
            string backupFolderPath = Path.Combine("C:\\", "cloudbackup");

            if (!Directory.Exists(backupFolderPath))
            {
                Directory.CreateDirectory(backupFolderPath);
            }

            string fileName = Path.GetFileNameWithoutExtension(sourceFilePath);

            string fileExtension = Path.GetExtension(sourceFilePath);

            string newFileName = $"{fileName}_{DateTime.Now:yyyyMMdd_HHmmss}{fileExtension}";

            string destinationFilePath = Path.Combine(backupFolderPath, newFileName);

            File.Copy(sourceFilePath, destinationFilePath);

            File.SetLastWriteTime(destinationFilePath, DateTime.Now);

            string[] oldFiles = Directory.GetFiles(backupFolderPath);
            foreach (string file in oldFiles)
            {
                string fileNameOnly = Path.GetFileNameWithoutExtension(file);
                Match match = Regex.Match(fileNameOnly, @"_(\d{8}_\d{6})$");
                if (match.Success)
                {
                    string dateString = match.Groups[1].Value;
                    if (DateTime.TryParseExact(dateString, "yyyyMMdd_HHmmss", null,
                            System.Globalization.DateTimeStyles.None, out DateTime fileDate))
                    {
                        if (DateTime.Now - fileDate > TimeSpan.FromDays(3))
                        {
                            File.Delete(file);
                        }
                    }
                }
            }
        }


        public static string GetPrintPath()
        {
            // Obtén la ruta completa de la carpeta de logs en el directorio de inicio del usuario
            string printPath =
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "informes_underfire");

            // Si la carpeta de logs no existe, créala
            if (!Directory.Exists(printPath))
            {
                Directory.CreateDirectory(printPath);
            }

            return printPath;
        }
        public static string GetPrintPath(string fileName)
        {
            return Path.Combine(GetPrintPath(), fileName);
        }

        //método para generar el documento de vista previa
        public static string GetPrintPathPreview()
        {
            // Obtén la ruta completa de la carpeta de logs en el directorio de inicio del usuario
            string printPath =
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "informes_underfire_preview");

            // Si la carpeta de logs no existe, créala
            if (!Directory.Exists(printPath))
            {
                Directory.CreateDirectory(printPath);
            }

            return printPath;
        }
        public static string GetPrintPathPreview(string fileName)
        {
            return Path.Combine(GetPrintPathPreview(), fileName);
        }



        public static bool StringAtTheEndOfFileName(string filePath, string searchString)
        {
            if (File.Exists(filePath))
            {
                string fileName = Path.GetFileNameWithoutExtension(filePath);

                if (fileName.EndsWith(searchString, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
