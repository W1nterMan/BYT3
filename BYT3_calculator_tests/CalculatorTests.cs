using BYT3_calculator;

namespace BYT3_calculator_tests;

public class CalculatorTests
{
    private readonly Calculator calcPlus = new Calculator(100,3,"+");
    private readonly Calculator calcMinus = new Calculator(100,3,"-");
    private readonly Calculator calcMult = new Calculator(100,3,"*");
    private readonly Calculator calcMultZero = new Calculator(100,0,"*");
    private readonly Calculator calcDiv = new Calculator(100,3,"/");
    private readonly Calculator calcDivZero = new Calculator(100,0,"/");
   
    
    [Test]
    public void AdditionTest()
    {
        Assert.That(calcPlus.Calculate(), Is.EqualTo(103));
    }
    
    [Test]
    public void SubtractionTest()
    {
        Assert.That(calcMinus.Calculate(), Is.EqualTo(97));
    }
    
    [Test]
    public void DivisionTest()
    {
        Assert.That(calcDiv.Calculate(), Is.EqualTo(33.333).Within(0.001));
    }
    
    [Test]
    public void DivisionZeroTest()
    {
        Assert.Throws<DivideByZeroException>(() => calcDivZero.Calculate());
    }
    
    [Test]
    public void MultiplicationTest()
    {
        Assert.That(calcMult.Calculate(), Is.EqualTo(300));
    }
    
    [Test]
    public void MultiplicationZeroTest()
    {
        Assert.That(calcMultZero.Calculate(), Is.EqualTo(0));
    }
}