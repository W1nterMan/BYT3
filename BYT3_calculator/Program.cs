using BYT3_calculator;

var calcdiv = new Calculator(100,3,"/");
Console.WriteLine(calcdiv.Calculate());

var calcmul = new Calculator(100,3,"*");
Console.WriteLine(calcmul.Calculate());

var calcminus = new Calculator(100,3,"-");
Console.WriteLine(calcminus.Calculate());

var calcplus = new Calculator(100,3,"+");
Console.WriteLine(calcplus.Calculate());

var calcdivzero = new Calculator(100,0,"/");
Console.WriteLine(calcdivzero.Calculate());
