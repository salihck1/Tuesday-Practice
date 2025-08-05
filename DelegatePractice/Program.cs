using System;

delegate int Operation(int a, int b);

class Calculator
{
    public int Add(int x, int y)
    {
        return x + y;
    }
    public int Substract(int x, int y)
    {
        return x - y;
    }
    public int Multiply(int x, int y)
    {
        return x * y;
    }
    public int Divide(int x, int y)
    {
        return y != 0 ? x / y : 0;
    }

    public void Calculate(Operation op, int a, int b)
    {
        int result = op(a, b);
        Console.WriteLine($"Result: {result}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Calculator calc = new Calculator();

        Operation op;

        //Add
        op = calc.Add;
        calc.Calculate(op, 10, 5);

        //Substract
        op = calc.Substract;
        calc.Calculate(op, 10, 5);

        //Multiply
        op = calc.Multiply;
        calc.Calculate(op, 10, 5);

        //Divide
        op = calc.Divide;
        calc.Calculate(op, 10, 5);
    }
}