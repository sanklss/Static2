namespace Static2
{
    public class View
    {
        public string AddCommand { get; } = "1";
        public string SubtractCommand { get; } = "2";
        public string MultiplyCommand { get; } = "3";
        public string DivideCommand { get; } = "4";

        private Dictionary<string, string> _commands;

        public View()
        {
            _commands = new Dictionary<string, string>()
            {
                {AddCommand, "Сложение"},
                {SubtractCommand, "Вычитание"},
                {MultiplyCommand, "Умножение"},
                {DivideCommand, "Деление"}
            };
        }

        public void ShowMenu()
        {
            foreach (KeyValuePair<string, string> command in _commands)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"{command.Key}. {command.Value}");
                Console.ResetColor();
            }
        }

        public void ShowResult(string operation, double num1, double num2, double? result)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            if (result.HasValue)
            {
                Console.WriteLine($"{num1} {operation} {num2} = {result.Value:F2}");
            }
            else
            {
                Console.WriteLine($"{num1} {operation} {num2} = Ошибка: деление на ноль!");
            }

            Console.ResetColor();
        }

        public string GetUserInput()
        {
            Console.Write("\nВыберите операцию: ");

            return Console.ReadLine();
        }

        public double GetNumber(string prompt)
        {
            Console.Write(prompt);
            string input;
            double number;

            while (true)
            {
                input = Console.ReadLine();

                if (double.TryParse(input, out number))
                {
                    return number;
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("Ошибка! Введите число: ");
                Console.ResetColor();
            }
        }
    }
}