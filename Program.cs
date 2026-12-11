using System;
namespace CS8
{
    class Program
    {
        //Funcion principal
        static void Main(string []args)
        {
            //Sesion 25: Introduccion a la recursividad
            //Inicializacion
            int producto = 1;
            int i = 4;
            while (i >= 1)
            {
                producto *= i;
                i -= 1;
            }
            Console.WriteLine($"Factorial: {producto}");


            //Recursividad: Cualidad de recursivo.
            //                         -----^-----
            //Recursivo: [Algo] que se contiene a si mismo un numero indefinido de veces.
            //Funcion recursiva: Funcion que se contiene a si misma.
            //Sintaxis: Funcion recursiva
            /*
            tipo_dato_devuelto identificador_funcion(parametros)
            {
                caso base
                caso recursivo
            }
            */
            //Ejemplo 1: Funcion recursiva
            int Factorial(int n)
            {
                if (n == 0)  //caso base
                {
                    return 1;
                }
                else  //caso recursivo
                {
                    return n * Factorial(n - 1);
                }
            }
            Console.WriteLine($"Factorial {Factorial(5)}");
            // invocaciones    devoluciones          Evaluaciones
            // Factorial (5)   5 * Factorial (4)    5 * 24 = 120
            // Factorial (4)   4 * Factorial (3)    4 * 6 = 24
            // Factorial (3)   3 * Factorial (2)    3 * 2 = 6
            // Factorial (2)   2 * Factorial (1)    2 * 1 = 2
            // Factorial (1)   1 * Factorial (0)    1 * 1 = 1
            // Factorial (0)   1

            // Sesion 26: Funciones recursivas
            int m = 8;
            // Definicion
            int FuncionR(int m, int i)
            {
                //Bloque de instrucciones
                if (i == 1) //Caso base
                {
                    return 1;
                }
                else //Caso recursivo
                {
                    if (m % i == 0)
                    {
                        return 1 + FuncionR(m, i - 1);
                    }
                    else
                    {
                        return 0 + FuncionR(m, i - 1);
                    }
                }
            }
            //Invocacion e impresion
            Console.WriteLine($"Devolucion: {FuncionR(m, m)}");
            // Invocaciones    Devoluciones              Evaluaciones
            // FuncionR(8, 8)  1 + FuncionR(8, 7)        1 + 3 = 4
            // FuncionR(8, 7)  0 + FuncionR(8, 6)        0 + 3 = 3
            // FuncionR(8, 6)  0 + FuncionR(8, 5)        0 + 3 = 3
            // FuncionR(8, 5)  0 + FuncionR(8, 4)        0 + 3 = 3
            // FuncionR(8, 4)  1 + FuncionR(8, 3)        1 + 2 = 3
            // FuncionR(8, 3)  0 + FuncionR(8, 2)        0 + 2 = 2
            // FuncionR(8, 2)  1 + FuncionR(8, 1)        1 + 1 = 2
            // FuncionR(8, 1)  1
            
            //Sesion 2&: Invocaciones, devoluciones y evaluaciones
            int a = 8, b = 9;
            int FuncionS(int a, int b)
            {
                if (a == 0 && b == 0)
                {
                    return 0;
                }
                else //Caso recursivo
                {
                    if (a > 0)
                    {
                        return a + FuncionS(a - 1, b);
                    }
                    else
                    {
                        return b + FuncionS(a, b - 1);
                    }
                }
            }
            Console.WriteLine($"Devolucion:{FuncionS(a, b)}");
            // Invocaciones    Devoluciones             Evaluaciones
            // FuncionS(8, 9)  8 + FuncionS(7, 9)       8 + 73 = 81
            // FuncionS(7, 9)  7 + FuncionS(6, 9)       7 + 66 = 73
            // FuncionS(6, 9)  6 + FuncionS(5, 9)       6 + 60 = 66
            // FuncionS(5, 9)  5 + FuncionS(4, 9)       5 + 55 = 60
            // FuncionS(4, 9)  4 + FuncionS(3, 9)       4 + 51 = 55
            // FuncionS(3, 9)  3 + FuncionS(2, 9)       3 + 48 = 51
            // FuncionS(2, 9)  2 + FuncionS(1, 9)       2 + 46 = 48
            // FuncionS(1, 9)  1 + FuncionS(0, 9)       1 + 45 = 46
            // FuncionS(0, 9)  9 + FuncionS(0, 8)       9 + 36 = 45
            // FuncionS(0, 8)  8 + FuncionS(0, 7)       8 + 28 = 36
            // FuncionS(0, 7)  7 + FuncionS(0, 6)       7 + 21 = 28
            // FuncionS(0, 6)  6 + FuncionS(0, 5)       6 + 15 = 21
            // FuncionS(0, 5)  5 + FuncionS(0, 4)       5 + 10 = 15
            // FuncionS(0, 4)  4 + FuncionS(0, 3)       4 + 6 = 10
            // FuncionS(0, 3)  3 + FuncionS(0, 2)       3 + 3 = 6
            // FuncionS(0, 2)  2 + FuncionS(0, 1)       2 + 1 = 3
            // FuncionS(0, 1)  1 + FuncionS(0, 0)       1 + 0 = 1
            // FuncionS(0, 0)  0



            //Ejercitacion Proyecto
            int NumeroPerfecto(int n, int p)
            {
                if (n - 1 == 1)
                {
                    return n -1;
                }
                else
                {
                    if (p % (n-1) == 0)
                    {
                        return (n-1) + NumeroPerfecto(n-1, p);
                    }
                    else
                    {
                        return (n - n) + NumeroPerfecto(n-1, p);
                    }
                }
            }
            Console.WriteLine($"Numero Perfecto: {NumeroPerfecto(28,28)}");

        /*
        Invocacion              Devolucion                      Evaluacion
        NumeroPerfecto(28,28)   0 + NumeroPerfecto(27,28)       0 + 28 = 28
        NumeroPerfecto(27,28)   0 + NumeroPerfecto(26,28)       0 + 28 = 28
        NumeroPerfecto(26,28)   0 + NumeroPerfecto(25,28)       0 + 28 = 28
        NumeroPerfecto(25,28)   0 + NumeroPerfecto(24,28)       0 + 28 = 28
        NumeroPerfecto(24,28)   0 + NumeroPerfecto(23,28)       0 + 28 = 28
        NumeroPerfecto(23,28)   0 + NumeroPerfecto(22,28)       0 + 28 = 28
        NumeroPerfecto(22,28)   0 + NumeroPerfecto(21,28)       0 + 28 = 28
        NumeroPerfecto(21,28)   0 + NumeroPerfecto(20,28)       0 + 28 = 28
        NumeroPerfecto(20,28)   0 + NumeroPerfecto(19,28)       0 + 28 = 28
        NumeroPerfecto(19,28)   0 + NumeroPerfecto(18,28)       0 + 28 = 28
        NumeroPerfecto(18,28)   0 + NumeroPerfecto(17,28)       0 + 28 = 28
        NumeroPerfecto(17,28)   0 + NumeroPerfecto(16,28)       0 + 28 = 28
        NumeroPerfecto(16,28)   0 + NumeroPerfecto(15,28)       0 + 28 = 28
        NumeroPerfecto(15,28)   14 + NumeroPerfecto(14,28)      14 + 14 = 28
        NumeroPerfecto(14,28)   0 + NumeroPerfecto(13,28)       0 + 14 = 14
        NumeroPerfecto(13,28)   0 + NumeroPerfecto(12,28)       0 + 14 = 14
        NumeroPerfecto(12,28)   0 + NumeroPerfecto(11,28)       0 + 14 = 14
        NumeroPerfecto(11,28)   0 + NumeroPerfecto(10,28)       0 + 14 = 14
        NumeroPerfecto(10,28)   0 + NumeroPerfecto(9,28)        0 + 14 = 14
        NumeroPerfecto(9,28)    0 + NumeroPerfecto(8,28)        0 + 14 = 14
        NumeroPerfecto(8,28)    7 + NumeroPerfecto(7,28)        7 + 7 = 14
        NumeroPerfecto(7,28)    0 + NumeroPerfecto(6,28)        0 + 7 = 7
        NumeroPerfecto(6,28)    0 + NumeroPerfecto(5,28)        0 + 7 = 7
        NumeroPerfecto(5,28)    4 + NumeroPerfecto(4,28)        4 + 3 = 7
        NumeroPerfecto(4,28)    0 + NumeroPerfecto(3,28)        0 + 3 = 3
        NumeroPerfecto(3,28)    2 + NumeroPerfecto(2,28)        2 + 1 = 3
        NumeroPerfecto(2,28)    1
        */
        }
    }
}