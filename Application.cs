namespace Static2
{
    public class Application
    {
        private View _view;
        private string _addCommand;
        private string _subtractCommand;
        private string _multiplyCommand;
        private string _divideCommand;

        public Application()
        {
            _view = new View();
            _addCommand = _view.AddCommand;
            _subtractCommand = _view.SubtractCommand;
            _multiplyCommand = _view.MultiplyCommand;
            _divideCommand = _view.DivideCommand;
        }

        public void Run()
        {
            const string NullOperationSymbol = "";
            const string AddOperationSymbol = "+";
            const string SubstractOperationSymbol = "-";
            const string MyltiplyOperationSymbol = "*";
            const string DivideOperationSymbol = "/";

            while (true)
            {
                _view.ShowMenu();
                string userCommandInput = _view.GetUserInput();

                double num1 = _view.GetNumber("Введите первое число: ");
                double num2 = _view.GetNumber("Введите второе число: ");

                double? result = null;
                string operationSymbol = NullOperationSymbol;

                if (userCommandInput == _addCommand)
                {
                    result = Calculator.Add(num1, num2);
                    operationSymbol = AddOperationSymbol;
                }
                else if (userCommandInput == _subtractCommand)
                {
                    result = Calculator.Subtract(num1, num2);
                    operationSymbol = SubstractOperationSymbol;
                }
                else if (userCommandInput == _multiplyCommand)
                {
                    result = Calculator.Multiply(num1, num2);
                    operationSymbol = MyltiplyOperationSymbol;
                }
                else if (userCommandInput == _divideCommand)
                {
                    result = Calculator.Divide(num1, num2);
                    operationSymbol = DivideOperationSymbol;
                }

                _view.ShowResult(operationSymbol, num1, num2, result);
            }
        }
    }
}
