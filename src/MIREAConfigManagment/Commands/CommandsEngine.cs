using System;

namespace MIREAConfigManagment.Commands
{
    internal static class CommandsEngine
    {
        internal const int TWO = 2;

        /// <summary>
        /// Метод запуска командного движка: парсит входную строку
        /// </summary>
        /// <param name="input">входная строка</param>
        internal static void Parse(string input)
        {
            string[] commandSplit = input.Split(' ',
                StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (commandSplit.Length == 0)
                return;

            string command = commandSplit[0];
            string[] args = commandSplit.Skip(1).ToArray();

            Execute(command, args);
        }

        /// <summary>
        /// Метод определения команды и запуск выполнения при обнаружении
        /// </summary>
        /// <param name="command">команда</param>
        /// <param name="args">аргументы</param>
        private static void Execute(string command, string[] args)
        {
            Global.CommandsHistory.Add($"{command} {string.Join(' ', args)}");
            switch (command)
            {
                case "ls":
                    LogsHandler.PushLog(command, args);
                    FSCommands.Ls(args);
                    break;
                case "cd":
                    LogsHandler.PushLog(command, args);
                    FSCommands.Cd(args);
                    break;
                case "du":
                    LogsHandler.PushLog(command, args);
                    FSCommands.Du(args);
                    break;
                case "mv":
                    LogsHandler.PushLog(command, args);
                    FSCommands.Mv(args);
                    break;
                case "history":
                    LogsHandler.PushLog(command, args);
                    PrintHistory();
                    break;
                case "exit":
                    LogsHandler.PushLog(command, args);
                    Environment.Exit(0);
                    break;
                case "echo":
                    Echo(command, args);
                    break;
                case "regvar":
                    RegisterVariable(command, args);
                    break;
                default:
                    Console.WriteLine("Command not found");
                    break;
            }
        }

        /// <summary>Выводит команды текущего сеанса.</summary>
        private static void PrintHistory()
        {
            foreach (string historyRecord in Global.CommandsHistory)
                Console.WriteLine(historyRecord);
        }

        /// <summary>Записывает команду в журнал и выводит её аргументы.</summary>
        private static void Echo(string command, string[] args)
        {
            if (args.Length == 0)
                return;

            LogsHandler.PushLog(command, args);
            Console.WriteLine(string.Join(' ', args));
        }

        /// <summary>Создаёт переменную окружения текущего процесса.</summary>
        private static void RegisterVariable(string command, string[] args)
        {
            if (args.Length != TWO)
                return;

            LogsHandler.PushLog(command, args);
            Environment.SetEnvironmentVariable(args[0], args[1]);
        }
    }
}
