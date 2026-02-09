using System;

class Program
{
    static void Main()
    {
        
        Console.WriteLine("Dame el primer numero:");
        double num1 = double.Parse(Console.ReadLine());

      
        Console.WriteLine("Dame el segundo numero:");
        double num2 = double.Parse(Console.ReadLine());

       
        Console.WriteLine("Escribe el operador (+, -, *, /, %):");
        string op = Console.ReadLine();

       
        double resultado = 0;

       
        if (op == "+")
        {
            resultado = num1 + num2;
        }
        else if (op == "-")
        {
            resultado = num1 - num2;
        }
        else if (op == "*")
        {
            resultado = num1 * num2;
        }
        else if (op == "/")
        {
         
            if (num2 != 0)
            {
                resultado = num1 / num2;
            }
            else
            {
                Console.WriteLine("No se puede dividir entre 0, da infinito o algo raro");
                return;
            }
        }
        else if (op == "%")
        {
            resultado = num1 % num2;
        }
        else
        {
         
            Console.WriteLine("Ese operador no es valido, revisa lo que escribiste");
            return;
        }

       
        Console.WriteLine("El resultado es: " + resultado);
    }
}
