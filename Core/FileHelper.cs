namespace Core
{
    public class FileHelper
    {
        /// <summary>
        /// Reads all lines from a file and returns them as an array of strings.
        /// </summary>
        /// <param name="filePath">The path to the file to read.</param>
        /// <returns>An array of strings, where each element is a line from the file.</returns>
        /// <exception cref="FileNotFoundException">Thrown when the file does not exist.</exception>
        /// <exception cref="IOException">Thrown when an I/O error occurs.</exception>
        public static string[] ReadAllLines(string filePath)
        {
            return File.ReadAllLines(filePath);
        }

        /// <summary>
        /// Reads all lines from a file asynchronously and returns them as an array of strings.
        /// </summary>
        /// <param name="filePath">The path to the file to read.</param>
        /// <returns>A task that represents the asynchronous operation, containing an array of strings.</returns>
        /// <exception cref="FileNotFoundException">Thrown when the file does not exist.</exception>
        /// <exception cref="IOException">Thrown when an I/O error occurs.</exception>
        public static async Task<string[]> ReadAllLinesAsync(string filePath)
        {
            return await File.ReadAllLinesAsync(filePath);
        }

        /// <summary>
        /// Exports lines to a text file.
        /// </summary>
        /// <param name="filePath">The path to the text file to write.</param>
        /// <param name="lines">The lines of text to write.</param>
        /// <exception cref="IOException">Thrown when an I/O error occurs.</exception>
        public static void ExportToTxt(string filePath, IEnumerable<string> lines)
        {
            EnsureDirectoryExists(filePath);
            File.WriteAllLines(filePath, lines);
        }

        /// <summary>
        /// Exports lines to a text file asynchronously.
        /// </summary>
        /// <param name="filePath">The path to the text file to write.</param>
        /// <param name="lines">The lines of text to write.</param>
        /// <exception cref="IOException">Thrown when an I/O error occurs.</exception>
        public static async Task ExportToTxtAsync(string filePath, IEnumerable<string> lines)
        {
            EnsureDirectoryExists(filePath);
            await File.WriteAllLinesAsync(filePath, lines);
        }

        /// <summary>
        /// Exports data to a CSV file.
        /// </summary>
        /// <param name="filePath">The path to the CSV file to write.</param>
        /// <param name="rows">The rows of data to write, where each row is an array of values.</param>
        /// <param name="delimiter">The delimiter to use (default is comma).</param>
        /// <exception cref="IOException">Thrown when an I/O error occurs.</exception>
        public static void ExportToCsv(string filePath, IEnumerable<string[]> rows, string delimiter = ",")
        {
            EnsureDirectoryExists(filePath);
            var lines = rows.Select(row => string.Join(delimiter, row.Select(EscapeCsvValue)));
            File.WriteAllLines(filePath, lines);
        }

        /// <summary>
        /// Exports data to a CSV file asynchronously.
        /// </summary>
        /// <param name="filePath">The path to the CSV file to write.</param>
        /// <param name="rows">The rows of data to write, where each row is an array of values.</param>
        /// <param name="delimiter">The delimiter to use (default is comma).</param>
        /// <exception cref="IOException">Thrown when an I/O error occurs.</exception>
        public static async Task ExportToCsvAsync(string filePath, IEnumerable<string[]> rows, string delimiter = ",")
        {
            EnsureDirectoryExists(filePath);
            var lines = rows.Select(row => string.Join(delimiter, row.Select(EscapeCsvValue)));
            await File.WriteAllLinesAsync(filePath, lines);
        }

        /// <summary>
        /// Ensures the directory for the specified file path exists.
        /// </summary>
        private static void EnsureDirectoryExists(string filePath)
        {
            var directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }

        /// <summary>
        /// Escapes a CSV value by wrapping it in quotes if necessary.
        /// </summary>
        private static string EscapeCsvValue(string value)
        {
            if (string.IsNullOrEmpty(value))
                return value;

            // If the value contains comma, quote, or newline, wrap it in quotes
            if (value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
            {
                // Escape existing quotes by doubling them
                return $"\"{value.Replace("\"", "\"\"")}\"";
            }

            return value;
        }
    }
}
