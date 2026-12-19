namespace TourApplication.UI;

internal sealed record MenuOption(int Number, string Label, Action? Action = null)
{
    public string? Description { get; init; }
    public bool PauseAfterAction { get; init; } = true;
}

internal static class MenuScreen
{
    public static void Welcome()
    {
        Console.Clear();
        ConsoleUi.Heading("Tour Booking System");
        ConsoleUi.Write("  Opening application", ConsoleColor.Cyan);
        for (int step = 0; step < 6; step++)
        {
            Thread.Sleep(45);
            ConsoleUi.Write(" ▰", ConsoleColor.Cyan);
        }
        Console.WriteLine();
    }

    public static void Run(
        string path, string description, IReadOnlyList<MenuOption> options, int back, bool pauseAfterAction = true)
    {
        int selected = 0;
        while (true)
        {
            int? index = ReadChoice(path, description, options, back, selected);
            if (index is null)
                return;

            selected = index.Value;
            var option = options[selected];

            if (option.Action is null)
                return;

            if (!ConsoleUi.Interactive || !pauseAfterAction)
            {
                option.Action();
                continue;
            }

            Console.Clear();
            ConsoleUi.Heading($"{path} / {option.Label}");
            Console.WriteLine();

            if (ConsoleUi.RunMenuAction(option.Action) && option.PauseAfterAction)
            {
                Console.WriteLine();
                ConsoleUi.Write("  Press any key to return to the menu", ConsoleColor.DarkGray, newline: true);
                Console.ReadKey(intercept: true);
            }

        }
    }

   

    private static int? ReadChoice(
        string path, string description, IReadOnlyList<MenuOption> options, int back, int selected)
    {
        if (!ConsoleUi.Interactive)
            return ReadNumberedMenu(path, options);

        while (true)
        {
            Draw(path, description, options, selected);
            var key = Console.ReadKey(intercept: true);
            switch (key.Key)
            {
                case ConsoleKey.UpArrow:
                    selected = (selected + options.Count - 1) % options.Count;
                    break;
                case ConsoleKey.DownArrow:
                    selected = (selected + 1) % options.Count;
                    break;
                case ConsoleKey.Home:
                    selected = 0;
                    break;
                case ConsoleKey.End:
                    selected = options.Count - 1;
                    break;
                case ConsoleKey.Enter:
                case ConsoleKey.Spacebar:
                    return selected;
                case ConsoleKey.Escape:
                case ConsoleKey.Backspace:
                    return FindOption(options, back);
                default:
                    if (key.KeyChar is >= '0' and <= '9' &&
                        FindOption(options, key.KeyChar - '0') is int index)
                    {
                        return index;
                    }

                    continue;
            }
        }
    }

    private static void Draw(
        string path, string description, IReadOnlyList<MenuOption> options, int selected)
    {
        Console.Clear();
        ConsoleUi.Heading(path);
        ConsoleUi.Write("  " + description, ConsoleColor.Gray, newline: true);
        Console.WriteLine();

        int width = Math.Min(57, Math.Max(1, Console.WindowWidth - 4));
        for (int index = 0; index < options.Count; index++)
        {
            var option = options[index];
            bool active = index == selected;
            string text = $"{(active ? "›" : " ")}  {option.Number}   {option.Label}";
            Console.Write("  ");
            ConsoleUi.Write(ConsoleUi.Fit(text, width),
                active ? ConsoleColor.Black : ConsoleColor.White,
                active ? ConsoleColor.Cyan : null, newline: true);
        }

        Console.WriteLine();
        if (options[selected].Description is { } details)
            ConsoleUi.Write("  " + details, ConsoleColor.Gray, newline: true);

        string controls = "    Move: ↑ ↓  --  Select:  Enter  --   Back:  Esc";
        ConsoleUi.Write(controls, ConsoleColor.DarkGray, newline: true);
    }

    private static int? ReadNumberedMenu(string path, IReadOnlyList<MenuOption> options)
    {
        Console.WriteLine($"\n{path}");
        foreach (var option in options)
            Console.WriteLine($"{option.Number}. {option.Label}");

        while (true)
        {
            Console.Write("SELECT OPTION: ");
            string? input = Console.ReadLine()?.Trim();
            if (input is null || string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase))
                return null;

            if (int.TryParse(input, out int number) && FindOption(options, number) is int index)
                return index;

            ConsoleUi.Error("Please enter a menu number from the list.");
        }
    }

    private static int? FindOption(IReadOnlyList<MenuOption> options, int number)
    {
        for (int index = 0; index < options.Count; index++)
        {
            if (options[index].Number == number)
                return index;
        }
        return null;
    }
}