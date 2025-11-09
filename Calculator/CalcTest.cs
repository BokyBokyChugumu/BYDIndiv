using NUnit.Framework;

namespace Calculator;

[TestFixture]
public class CalculatorTests
{
    

    [Test]
    public void Calculate_Addition_ReturnsCorrectSum()
    {
        
        var calculator = new Calculator(5, 10, '+');
        
        var result = calculator.Calculate();
        
        Assert.That(result, Is.EqualTo(15));
    }

    [Test]
    public void Calculate_Subtraction_ReturnsCorrectDifference()
    {
        var calculator = new Calculator(20, 8, '-');
        var result = calculator.Calculate();
        Assert.That(result, Is.EqualTo(12));
    }

    [Test]
    public void Calculate_Multiplication_ReturnsCorrectProduct()
    {
        var calculator = new Calculator(7, 6, '*');
        var result = calculator.Calculate();
        Assert.That(result, Is.EqualTo(42));
    }

    [Test]
    public void Calculate_Division_ReturnsCorrectQuotient()
    {
        var calculator = new Calculator(100, 10, '/');
        var result = calculator.Calculate();
        Assert.That(result, Is.EqualTo(10));
    }

    

    [Test]
    public void Calculate_DivisionByZero_ThrowsDivideByZeroException()
    {
        
        var calculator = new Calculator(10, 0, '/');

        
        Assert.Throws<DivideByZeroException>(() => calculator.Calculate());
    }

    [Test]
    public void Calculate_InvalidOperation_ThrowsArgumentException()
    {
        
        var calculator = new Calculator(10, 5, '^'); // Неподдерживаемая операция

        
        Assert.Throws<ArgumentException>(() => calculator.Calculate());
    }

    

    [Test]
    public void Calculate_SubtractionWithNegativeResult_ReturnsCorrectNegative()
    {
        var calculator = new Calculator(5, 15, '-');
        var result = calculator.Calculate();
        Assert.That(result, Is.EqualTo(-10));
    }

    [Test]
    public void Calculate_AdditionWithNegativeNumbers_ReturnsCorrectSum()
    {
        var calculator = new Calculator(-5, -10, '+');
        var result = calculator.Calculate();
        Assert.That(result, Is.EqualTo(-15));
    }

    [Test]
    public void Calculate_MultiplicationWithDecimalNumbers_ReturnsCorrectProduct()
    {
        var calculator = new Calculator(2.5, 4, '*');
        var result = calculator.Calculate();
        Assert.That(result, Is.EqualTo(10.0));
    }
}