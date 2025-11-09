namespace Calculator


{
    public class Calculator
    {
        private readonly double _operandA;
        private readonly double _operandB;
        private readonly char _operation;

        
        public Calculator(double operandA, double operandB, char operation)
        {
            _operandA = operandA;
            _operandB = operandB;
            _operation = operation;
        }

        
        public double Calculate()
        {
            switch (_operation)
            {
                case '+':
                    return _operandA + _operandB;
                case '-':
                    return _operandA - _operandB;
                case '*':
                    return _operandA * _operandB;
                case '/':
                    
                    if (_operandB == 0)
                    {
                        
                        throw new DivideByZeroException("Cannot divide by zero.");
                    }
                    return _operandA / _operandB;
                default:
                    
                    throw new ArgumentException("Invalid operation specified. Only '+', '-', '*', '/' are supported.");
            }
        }
    }
}