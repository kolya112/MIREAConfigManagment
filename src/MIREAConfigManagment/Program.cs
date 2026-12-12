namespace MIREAConfigManagment
{
    internal class Program
    {
        private const int MaxArguments = 4;

        static void Main(string[] args)
        {
            Console.Title = "REPL";
            Configure(args);

            var terminal = new Terminal();
            terminal.Start();
        }

        /// <summary>
        /// Настраивает терминал и выводит переданные параметры.
        /// </summary>
        /// <param name="args">Путь к VFS, приглашение, путь к журналу и путь к стартовому скрипту.</param>
        private static void Configure(string[] args)
        {
            if (args.Length > MaxArguments)
                throw new ArgumentOutOfRangeException(nameof(args), "Ожидалось не более 4 параметров");

            if (args.Length == 0)
                return;

            for (int i = 0; i < args.Length; i++)
            {
                string param = args[i];

                switch (i)
                {
                    case 0:
                        Global.VFSPath = param;
                        break;
                    case 1:
                        Global.Prompt = param;
                        break;
                    case 2:
                        Global.LogPath = param;
                        break;
                    case 3:
                        if (!File.Exists(param))
                            throw new FileNotFoundException("Указанный стартовый скрипт не найден");

                        Global.StartupPath = param;
                        break;
                }
            }

            Console.WriteLine($"Parameters: {string.Join(' ', args)}");
        }
    }
}
