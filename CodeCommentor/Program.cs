using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Collections.Generic;

namespace CodeCommenter
{
    /// <summary>
    /// Main program class for the C# Code Commenter application
    /// </summary>
    class Program
    {
        /// <summary>
        /// Entry point of the application
        /// </summary>
        /// <param name="args">Command line arguments</param>
        static void Main(string[] args)
        {
            Console.WriteLine("C# Code Commenter v1.1");
            Console.WriteLine("========================");

            // Check for restore command
            if (args.Length > 0 && args[0].ToLower() == "--restore")
            {
                string restoreDirectory = args.Length > 1 ? args[1] : GetDirectoryFromUser("Enter the directory path to restore from backups: ");
                RestoreFromBackups(restoreDirectory);
                return;
            }

            // Check for help command
            if (args.Length > 0 && (args[0].ToLower() == "--help" || args[0].ToLower() == "-h"))
            {
                ShowHelp();
                return;
            }

            // Show menu if no arguments provided
            if (args.Length == 0)
            {
                ShowMenu();
                return;
            }

            // Default behavior - comment files
            string directory = args[0];
            if (!Directory.Exists(directory))
            {
                Console.WriteLine($"Error: Directory '{directory}' does not exist.");
                return;
            }

            var commenter = new CSharpCodeCommenter();
            commenter.ProcessDirectory(directory);

            Console.WriteLine("Code commenting completed!");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }

        /// <summary>
        /// Displays the interactive menu for user selection
        /// </summary>
        private static void ShowMenu()
        {
            while (true)
            {
                Console.WriteLine("\nSelect an option:");
                Console.WriteLine("1. Comment C# files in a directory");
                Console.WriteLine("2. Restore files from backup");
                Console.WriteLine("3. List backup files in a directory");
                Console.WriteLine("4. Clean up backup files");
                Console.WriteLine("5. Exit");
                Console.Write("\nEnter your choice (1-5): ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CommentFiles();
                        break;
                    case "2":
                        RestoreFiles();
                        break;
                    case "3":
                        ListBackupFiles();
                        break;
                    case "4":
                        CleanupBackupFiles();
                        break;
                    case "5":
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }

        /// <summary>
        /// Handles the comment files workflow
        /// </summary>
        private static void CommentFiles()
        {
            string directory = GetDirectoryFromUser("Enter the directory path containing C# files: ");
            if (directory == null) return;

            var commenter = new CSharpCodeCommenter();
            commenter.ProcessDirectory(directory);
            Console.WriteLine("Code commenting completed!");
        }

        /// <summary>
        /// Handles the restore files workflow
        /// </summary>
        private static void RestoreFiles()
        {
            string directory = GetDirectoryFromUser("Enter the directory path to restore from backups: ");
            if (directory == null) return;

            RestoreFromBackups(directory);
        }

        /// <summary>
        /// Lists all backup files in a directory
        /// </summary>
        private static void ListBackupFiles()
        {
            string directory = GetDirectoryFromUser("Enter the directory path to list backup files: ");
            if (directory == null) return;

            var backupManager = new BackupManager();
            backupManager.ListBackupFiles(directory);
        }

        /// <summary>
        /// Handles cleanup of backup files
        /// </summary>
        private static void CleanupBackupFiles()
        {
            string directory = GetDirectoryFromUser("Enter the directory path to clean up backup files: ");
            if (directory == null) return;

            Console.Write("Are you sure you want to delete all backup files? (y/N): ");
            var confirmation = Console.ReadLine();

            if (confirmation?.ToLower() == "y" || confirmation?.ToLower() == "yes")
            {
                var backupManager = new BackupManager();
                backupManager.CleanupBackupFiles(directory);
            }
            else
            {
                Console.WriteLine("Cleanup cancelled.");
            }
        }

        /// <summary>
        /// Gets directory path from user input with validation
        /// </summary>
        /// <param name="prompt">Prompt message to display</param>
        /// <returns>Valid directory path or null if cancelled</returns>
        private static string GetDirectoryFromUser(string prompt)
        {
            Console.Write(prompt);
            string directory = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(directory))
            {
                Console.WriteLine("Operation cancelled.");
                return null;
            }

            if (!Directory.Exists(directory))
            {
                Console.WriteLine($"Error: Directory '{directory}' does not exist.");
                return null;
            }

            return directory;
        }

        /// <summary>
        /// Restores files from backup in the specified directory
        /// </summary>
        /// <param name="directory">Directory containing backup files</param>
        private static void RestoreFromBackups(string directory)
        {
            if (!Directory.Exists(directory))
            {
                Console.WriteLine($"Error: Directory '{directory}' does not exist.");
                return;
            }

            var backupManager = new BackupManager();
            backupManager.RestoreFromBackups(directory);
        }

        /// <summary>
        /// Displays help information
        /// </summary>
        private static void ShowHelp()
        {
            Console.WriteLine("C# Code Commenter - Usage:");
            Console.WriteLine();
            Console.WriteLine("Interactive mode:");
            Console.WriteLine("  CodeCommenter.exe");
            Console.WriteLine();
            Console.WriteLine("Comment files:");
            Console.WriteLine("  CodeCommenter.exe <directory_path>");
            Console.WriteLine();
            Console.WriteLine("Restore from backups:");
            Console.WriteLine("  CodeCommenter.exe --restore <directory_path>");
            Console.WriteLine();
            Console.WriteLine("Show help:");
            Console.WriteLine("  CodeCommenter.exe --help");
            Console.WriteLine();
            Console.WriteLine("Examples:");
            Console.WriteLine("  CodeCommenter.exe C:\\MyProject");
            Console.WriteLine("  CodeCommenter.exe --restore C:\\MyProject");
        }
    }

    /// <summary>
    /// Manages backup operations for C# files
    /// </summary>
    public class BackupManager
    {
        /// <summary>
        /// Restores all C# files from their backup versions in the specified directory
        /// </summary>
        /// <param name="directoryPath">Directory path containing backup files</param>
        public void RestoreFromBackups(string directoryPath)
        {
            try
            {
                // Find all backup files
                var backupFiles = Directory.GetFiles(directoryPath, "*.cs.backup", SearchOption.AllDirectories);

                if (backupFiles.Length == 0)
                {
                    Console.WriteLine("No backup files found in the specified directory.");
                    return;
                }

                Console.WriteLine($"Found {backupFiles.Length} backup files.");
                Console.Write("Do you want to restore all files? (y/N): ");

                var response = Console.ReadLine();
                if (response?.ToLower() != "y" && response?.ToLower() != "yes")
                {
                    Console.WriteLine("Restore operation cancelled.");
                    return;
                }

                int restoredCount = 0;
                int errorCount = 0;

                foreach (var backupFile in backupFiles)
                {
                    try
                    {
                        // Get the original file path by removing .backup extension
                        var originalFile = backupFile.Substring(0, backupFile.Length - 7); // Remove ".backup"

                        // Restore the file
                        File.Copy(backupFile, originalFile, true);
                        Console.WriteLine($"Restored: {Path.GetFileName(originalFile)}");
                        restoredCount++;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error restoring {backupFile}: {ex.Message}");
                        errorCount++;
                    }
                }

                Console.WriteLine($"\nRestore completed!");
                Console.WriteLine($"Files restored: {restoredCount}");
                if (errorCount > 0)
                {
                    Console.WriteLine($"Errors encountered: {errorCount}");
                }

                // Ask if user wants to delete backup files after successful restore
                if (restoredCount > 0 && errorCount == 0)
                {
                    Console.Write("\nDo you want to delete the backup files? (y/N): ");
                    var deleteResponse = Console.ReadLine();
                    if (deleteResponse?.ToLower() == "y" || deleteResponse?.ToLower() == "yes")
                    {
                        DeleteBackupFiles(backupFiles);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during restore operation: {ex.Message}");
            }
        }

        /// <summary>
        /// Lists all backup files in the specified directory
        /// </summary>
        /// <param name="directoryPath">Directory path to search for backup files</param>
        public void ListBackupFiles(string directoryPath)
        {
            try
            {
                var backupFiles = Directory.GetFiles(directoryPath, "*.cs.backup", SearchOption.AllDirectories);

                if (backupFiles.Length == 0)
                {
                    Console.WriteLine("No backup files found in the specified directory.");
                    return;
                }

                Console.WriteLine($"\nFound {backupFiles.Length} backup files:");
                Console.WriteLine(new string('-', 80));

                foreach (var backupFile in backupFiles.OrderBy(f => f))
                {
                    var fileInfo = new FileInfo(backupFile);
                    var originalFile = backupFile.Substring(0, backupFile.Length - 7);
                    var relativePath = Path.GetRelativePath(directoryPath, backupFile);

                    Console.WriteLine($"Backup: {relativePath}");
                    Console.WriteLine($"  Created: {fileInfo.CreationTime:yyyy-MM-dd HH:mm:ss}");
                    Console.WriteLine($"  Size: {fileInfo.Length:N0} bytes");
                    Console.WriteLine($"  Original exists: {File.Exists(originalFile)}");
                    Console.WriteLine();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error listing backup files: {ex.Message}");
            }
        }

        /// <summary>
        /// Cleans up (deletes) all backup files in the specified directory
        /// </summary>
        /// <param name="directoryPath">Directory path containing backup files to delete</param>
        public void CleanupBackupFiles(string directoryPath)
        {
            try
            {
                var backupFiles = Directory.GetFiles(directoryPath, "*.cs.backup", SearchOption.AllDirectories);

                if (backupFiles.Length == 0)
                {
                    Console.WriteLine("No backup files found to clean up.");
                    return;
                }

                Console.WriteLine($"Deleting {backupFiles.Length} backup files...");
                DeleteBackupFiles(backupFiles);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during cleanup: {ex.Message}");
            }
        }

        /// <summary>
        /// Deletes the specified backup files
        /// </summary>
        /// <param name="backupFiles">Array of backup file paths to delete</param>
        private void DeleteBackupFiles(string[] backupFiles)
        {
            int deletedCount = 0;
            int errorCount = 0;

            foreach (var backupFile in backupFiles)
            {
                try
                {
                    File.Delete(backupFile);
                    Console.WriteLine($"Deleted: {Path.GetFileName(backupFile)}");
                    deletedCount++;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error deleting {backupFile}: {ex.Message}");
                    errorCount++;
                }
            }

            Console.WriteLine($"\nCleanup completed!");
            Console.WriteLine($"Files deleted: {deletedCount}");
            if (errorCount > 0)
            {
                Console.WriteLine($"Errors encountered: {errorCount}");
            }
        }
    }

    /// <summary>
    /// Main class responsible for processing and commenting C# code files
    /// </summary>
    public class CSharpCodeCommenter
    {
        private readonly List<string> _processedFiles;
        private readonly Dictionary<string, string> _commonPatterns;
        private readonly BackupManager _backupManager;

        /// <summary>
        /// Initializes a new instance of the CSharpCodeCommenter class
        /// </summary>
        public CSharpCodeCommenter()
        {
            _processedFiles = new List<string>();
            _commonPatterns = InitializeCommonPatterns();
            _backupManager = new BackupManager();
        }

        /// <summary>
        /// Initializes common code patterns and their corresponding comments
        /// </summary>
        /// <returns>Dictionary containing pattern-comment mappings</returns>
        private Dictionary<string, string> InitializeCommonPatterns()
        {
            return new Dictionary<string, string>
            {
                { @"Console\.WriteLine\(", "Write output to console" },
                { @"Console\.ReadLine\(\)", "Read input from console" },
                { @"\.ToList\(\)", "Convert to List collection" },
                { @"\.ToString\(\)", "Convert to string representation" },
                { @"\.Length", "Get length/count of collection" },
                { @"\.Count", "Get count of items" },
                { @"new\s+\w+\(", "Create new instance" },
                { @"throw new", "Throw exception" },
                { @"try\s*{", "Begin exception handling block" },
                { @"catch\s*\(", "Handle exceptions" },
                { @"finally\s*{", "Execute cleanup code" },
                { @"using\s*\(", "Ensure proper resource disposal" }
            };
        }

        /// <summary>
        /// Processes all C# files in the specified directory and subdirectories
        /// </summary>
        /// <param name="directoryPath">Path to the directory to process</param>
        public void ProcessDirectory(string directoryPath)
        {
            try
            {
                // Get all C# files in directory and subdirectories
                var csFiles = Directory.GetFiles(directoryPath, "*.cs", SearchOption.AllDirectories);

                Console.WriteLine($"Found {csFiles.Length} C# files to process...\n");

                // Show warning about backup creation
                Console.WriteLine("Note: Backup files (.backup) will be created for all modified files.");
                Console.Write("Continue? (Y/n): ");
                var response = Console.ReadLine();
                if (response?.ToLower() == "n" || response?.ToLower() == "no")
                {
                    Console.WriteLine("Operation cancelled.");
                    return;
                }

                foreach (var file in csFiles)
                {
                    ProcessFile(file);
                }

                Console.WriteLine($"\nProcessed {_processedFiles.Count} files successfully.");
                Console.WriteLine("Use --restore option to restore files from backup if needed.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing directory: {ex.Message}");
            }
        }

        /// <summary>
        /// Processes a single C# file and adds comments
        /// </summary>
        /// <param name="filePath">Path to the C# file to process</param>
        private void ProcessFile(string filePath)
        {
            try
            {
                Console.WriteLine($"Processing: {Path.GetFileName(filePath)}");

                // Read the original file content
                var lines = File.ReadAllLines(filePath);
                var commentedLines = new List<string>();

                bool inMultiLineComment = false;
                bool inStringLiteral = false;
                int indentLevel = 0;

                for (int i = 0; i < lines.Length; i++)
                {
                    var line = lines[i];
                    var trimmedLine = line.Trim();

                    // Track if we're inside multi-line comments or string literals
                    UpdateContextFlags(trimmedLine, ref inMultiLineComment, ref inStringLiteral);

                    // Skip if already commented or empty
                    if (string.IsNullOrWhiteSpace(trimmedLine) ||
                        trimmedLine.StartsWith("//") ||
                        trimmedLine.StartsWith("/*") ||
                        trimmedLine.StartsWith("*") ||
                        inMultiLineComment)
                    {
                        commentedLines.Add(line);
                        continue;
                    }

                    // Update indentation level
                    indentLevel = UpdateIndentLevel(trimmedLine, indentLevel);

                    // Generate and add comment if needed
                    var comment = GenerateComment(trimmedLine, i, lines);
                    if (!string.IsNullOrEmpty(comment))
                    {
                        var indent = GetIndentation(line);
                        commentedLines.Add($"{indent}// {comment}");
                    }

                    commentedLines.Add(line);
                }

                // Create backup of original file
                CreateBackup(filePath);

                // Write commented version
                File.WriteAllLines(filePath, commentedLines, Encoding.UTF8);
                _processedFiles.Add(filePath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing file {filePath}: {ex.Message}");
            }
        }

        /// <summary>
        /// Updates flags tracking multi-line comments and string literals
        /// </summary>
        /// <param name="line">Current line being processed</param>
        /// <param name="inMultiLineComment">Flag indicating if inside multi-line comment</param>
        /// <param name="inStringLiteral">Flag indicating if inside string literal</param>
        private void UpdateContextFlags(string line, ref bool inMultiLineComment, ref bool inStringLiteral)
        {
            if (line.Contains("/*") && !inStringLiteral)
                inMultiLineComment = true;
            if (line.Contains("*/") && inMultiLineComment)
                inMultiLineComment = false;
        }

        /// <summary>
        /// Updates the current indentation level based on braces
        /// </summary>
        /// <param name="line">Current line being processed</param>
        /// <param name="currentLevel">Current indentation level</param>
        /// <returns>Updated indentation level</returns>
        private int UpdateIndentLevel(string line, int currentLevel)
        {
            int level = currentLevel;
            level += line.Count(c => c == '{');
            level -= line.Count(c => c == '}');
            return Math.Max(0, level);
        }

        /// <summary>
        /// Generates appropriate comment for a line of code
        /// </summary>
        /// <param name="line">Line of code to comment</param>
        /// <param name="lineIndex">Index of the current line</param>
        /// <param name="allLines">All lines in the file</param>
        /// <returns>Generated comment string</returns>
        private string GenerateComment(string line, int lineIndex, string[] allLines)
        {
            // Class declaration
            if (Regex.IsMatch(line, @"(public|private|internal|protected)?\s*(static)?\s*class\s+\w+"))
            {
                var className = ExtractClassName(line);
                return $"Class definition for {className}";
            }

            // Interface declaration
            if (Regex.IsMatch(line, @"(public|private|internal|protected)?\s*interface\s+\w+"))
            {
                var interfaceName = ExtractInterfaceName(line);
                return $"Interface definition for {interfaceName}";
            }

            // Method declaration
            if (Regex.IsMatch(line, @"(public|private|internal|protected|static|virtual|override|abstract).*\w+\s*\([^)]*\)\s*{?"))
            {
                var methodName = ExtractMethodName(line);
                var returnType = ExtractReturnType(line);

                if (methodName == "Main")
                    return "Application entry point";
                else if (line.Contains("get;") || line.Contains("set;"))
                    return $"Property accessor for {methodName}";
                else
                    return $"Method: {methodName} - Returns {returnType}";
            }

            // Property declaration
            if (Regex.IsMatch(line, @"(public|private|internal|protected).*\w+\s*{\s*(get|set)"))
            {
                var propertyName = ExtractPropertyName(line);
                return $"Property: {propertyName}";
            }

            // Field/Variable declaration
            if (Regex.IsMatch(line, @"(public|private|internal|protected|static|readonly|const).*\w+\s*[=;]"))
            {
                var fieldName = ExtractFieldName(line);
                if (line.Contains("const"))
                    return $"Constant: {fieldName}";
                else if (line.Contains("static"))
                    return $"Static field: {fieldName}";
                else
                    return $"Field: {fieldName}";
            }

            // Control structures
            if (line.StartsWith("if") || line.Contains(" if "))
                return "Conditional logic check";
            if (line.StartsWith("else"))
                return "Alternative execution path";
            if (line.StartsWith("for") || line.Contains(" for "))
                return "Loop iteration";
            if (line.StartsWith("while") || line.Contains(" while "))
                return "Conditional loop";
            if (line.StartsWith("foreach") || line.Contains(" foreach "))
                return "Iterate through collection";
            if (line.StartsWith("switch") || line.Contains(" switch "))
                return "Multi-way branch logic";
            if (line.StartsWith("case") || line.Contains(" case "))
                return "Switch case condition";
            if (line.StartsWith("return"))
                return "Return value from method";

            // Exception handling
            if (line.StartsWith("try"))
                return "Begin exception handling";
            if (line.StartsWith("catch"))
                return "Handle specific exceptions";
            if (line.StartsWith("finally"))
                return "Execute cleanup code";
            if (line.Contains("throw"))
                return "Throw exception";

            // Common patterns
            foreach (var pattern in _commonPatterns)
            {
                if (Regex.IsMatch(line, pattern.Key))
                    return pattern.Value;
            }

            // Assignment operations
            if (line.Contains("=") && !line.Contains("==") && !line.Contains("!="))
                return "Assign value to variable";

            // Method calls
            if (Regex.IsMatch(line, @"\w+\.\w+\(.*\)"))
                return "Method call";

            return string.Empty;
        }

        /// <summary>
        /// Extracts class name from class declaration line
        /// </summary>
        /// <param name="line">Line containing class declaration</param>
        /// <returns>Class name</returns>
        private string ExtractClassName(string line)
        {
            var match = Regex.Match(line, @"class\s+(\w+)");
            return match.Success ? match.Groups[1].Value : "Unknown";
        }

        /// <summary>
        /// Extracts interface name from interface declaration line
        /// </summary>
        /// <param name="line">Line containing interface declaration</param>
        /// <returns>Interface name</returns>
        private string ExtractInterfaceName(string line)
        {
            var match = Regex.Match(line, @"interface\s+(\w+)");
            return match.Success ? match.Groups[1].Value : "Unknown";
        }

        /// <summary>
        /// Extracts method name from method declaration line
        /// </summary>
        /// <param name="line">Line containing method declaration</param>
        /// <returns>Method name</returns>
        private string ExtractMethodName(string line)
        {
            var match = Regex.Match(line, @"(\w+)\s*\([^)]*\)");
            return match.Success ? match.Groups[1].Value : "Unknown";
        }

        /// <summary>
        /// Extracts return type from method declaration line
        /// </summary>
        /// <param name="line">Line containing method declaration</param>
        /// <returns>Return type</returns>
        private string ExtractReturnType(string line)
        {
            var parts = line.Trim().Split(' ');
            for (int i = 0; i < parts.Length - 1; i++)
            {
                if (parts[i + 1].Contains("("))
                {
                    return parts[i];
                }
            }
            return "void";
        }

        /// <summary>
        /// Extracts property name from property declaration line
        /// </summary>
        /// <param name="line">Line containing property declaration</param>
        /// <returns>Property name</returns>
        private string ExtractPropertyName(string line)
        {
            var match = Regex.Match(line, @"(\w+)\s*{");
            return match.Success ? match.Groups[1].Value : "Unknown";
        }

        /// <summary>
        /// Extracts field name from field declaration line
        /// </summary>
        /// <param name="line">Line containing field declaration</param>
        /// <returns>Field name</returns>
        private string ExtractFieldName(string line)
        {
            var match = Regex.Match(line, @"(\w+)\s*[=;]");
            return match.Success ? match.Groups[1].Value : "Unknown";
        }

        /// <summary>
        /// Gets the indentation (whitespace) from the beginning of a line
        /// </summary>
        /// <param name="line">Line to extract indentation from</param>
        /// <returns>Indentation string</returns>
        private string GetIndentation(string line)
        {
            var match = Regex.Match(line, @"^(\s*)");
            return match.Success ? match.Groups[1].Value : "";
        }

        /// <summary>
        /// Creates a backup of the original file before modification
        /// </summary>
        /// <param name="filePath">Path to the file to backup</param>
        private void CreateBackup(string filePath)
        {
            try
            {
                var backupPath = filePath + ".backup";
                if (!File.Exists(backupPath))
                {
                    File.Copy(filePath, backupPath);
                    Console.WriteLine($"  Created backup: {Path.GetFileName(backupPath)}");
                }
                else
                {
                    Console.WriteLine($"  Backup already exists: {Path.GetFileName(backupPath)}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Warning: Could not create backup for {filePath}: {ex.Message}");
            }
        }
    }
}
