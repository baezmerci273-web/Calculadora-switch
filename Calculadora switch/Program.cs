using System;

namespace CALCULADORA_SWITCH
{
    class program
    {
        static void Main(string[] args)
        {
            double a;
            double b;
            double suma;
            double resta;
            int opc=0;

            Console.WriteLine("inserte el primer numero ");
            a= double.Parse(Console.ReadLine());
            Console.WriteLine("inserte el segundo numero ");
            b= double.Parse(Console.ReadLine());

            Console.WriteLine("elija 1 o 2");
            opc= int.Parse(Console.ReadLine());

            suma = a + b;
            resta = a - b;

            switch (opc)
            {
                case 1:
                    Console.WriteLine("el resultadod de su suma es:" + suma);

                    break;
                case 2:
                    Console.WriteLine("El resultadod su resta es:" + resta);
                    break;
                default:
                    break;
                    
                    Console.ReadKey();




            }
        }
    }
}
