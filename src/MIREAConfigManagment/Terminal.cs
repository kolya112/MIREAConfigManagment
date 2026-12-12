using System;
using System.Text.RegularExpressions;

namespace MIREAConfigManagment
{
    internal class Terminal
    {
        /// <summary>
        /// Метод запуска терминала
        /// </summary>
        internal void Start()
        {
            LogsHandler.InitLogFile();
            VFS.InitVFSFile();
            HandleStartupFile();

            while (true)
            {
                Console.Write(Global.Prompt);

                string? input = Console.ReadLine();

                if (input == null)
                    return;

                if (input.Length == 0)
                    continue;

                input = ResolveEnvVariables(input);

                Commands.CommandsEngine.Parse(input);
            }
        }

        /// <summary>
        /// Метод разрешения переменных окружения
        /// </summary>
        /// <param name="input">Входная строка</param>
        /// <returns>Измененная строка</returns>
        internal static string ResolveEnvVariables(string input)
        {
            return Regex.Replace(input, "\\$([^\\s]+)", match =>
            {
                return Environment.GetEnvironmentVariable(match.Groups[1].Value) ?? "";
            });
        }

        /// <summary>
        /// Обработка стартового скрипта
        /// </summary>
        private static void HandleStartupFile()
        {
            if (!string.IsNullOrEmpty(Global.StartupPath))
            {
                if (File.Exists(Global.StartupPath))
                {
                    string[] startupCommands = File.ReadAllLines(Global.StartupPath);
                    foreach (string command in startupCommands)
                    {
                        Console.Write(Global.Prompt);
                        Console.WriteLine(command);
                        try
                        {
                            Commands.CommandsEngine.Parse(ResolveEnvVariables(command));
                        }
                        catch (ArgumentException ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                    }
                }
            }
        }
    }
}
