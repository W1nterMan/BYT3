namespace BYT3_calculator;

public class Calculator
{
    private double a;
    private double b;
    private string operation;

    public Calculator(double a, double b, string operation)
    {
        this.a = a;
        this.b = b;
        this.operation = operation;
    }

    public double Calculate()
    {
        double result = 0.0;
        switch (operation)
        {
            case "+":
                result = a + b;
                break;
            case "-":
                result = a - b;
                break;
            case "*":
                result = a * b;
                break;
            case "/":
                if (b == 0)
                {
                    throw new DivideByZeroException("Cannot divide by 0");
                }
                else
                {
                    result = a / b;
                    break;
                }
            default:
                throw new Exception("Unknown operation");
        }

        return result;

    }
}