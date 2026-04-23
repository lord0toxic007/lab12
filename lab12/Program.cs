using System;

class Program
{
    static void Main()
    {
        Console.Write("¿Cómo te llamas? ");
        string nombre = Console.ReadLine();
        Console.WriteLine("Hola, " + nombre + " ¡Bienvenido a C#!");

       
        Console.WriteLine("\n=== EJERCICIO 1 ===");

        int[,] m1 = new int[4, 4];
        llenarMatriz4x4(m1);

        Console.Write("Ingrese fila (0-3): ");
        int fila = int.Parse(Console.ReadLine());

        Console.Write("Ingrese columna (0-3): ");
        int col = int.Parse(Console.ReadLine());

        Console.WriteLine("Suma fila: " + sumaFila(m1, fila));
        Console.WriteLine("Suma columna: " + sumaColumna(m1, col));

       
        Console.WriteLine("\n=== EJERCICIO 2 ===");

        float[,] m2 = new float[3, 5];
        cargarMatriz(m2);

        Console.WriteLine("Mayor valor: " + mayorMatriz(m2));

   
        Console.WriteLine("\n=== EJERCICIO 3 ===");

        int[,] A = new int[3, 2];
        int[,] B = new int[2, 3];
        int[,] R = new int[3, 3];

        llenarMatrizA(A);
        llenarMatrizB(B);
        multiplicar(A, B, R);

        Console.WriteLine("Matriz resultante:");
        mostrarMatriz(R);

     
        Console.WriteLine("\n=== EJERCICIO 4 ===");

        int[,] m4 = new int[5, 5];
        llenar5x5(m4);

        Console.WriteLine("Suma diagonal principal: " + sumaDiagonalPrincipal(m4));
        Console.WriteLine("Suma diagonal secundaria: " + sumaDiagonalSecundaria(m4));
    }


    static void llenarMatriz4x4(int[,] m)
    {
        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                Console.Write("[" + i + "," + j + "]: ");
                m[i, j] = int.Parse(Console.ReadLine());
            }
        }
    }

    static int sumaFila(int[,] m, int fila)
    {
        int suma = 0;
        for (int j = 0; j < 4; j++)
            suma += m[fila, j];
        return suma;
    }

    static int sumaColumna(int[,] m, int col)
    {
        int suma = 0;
        for (int i = 0; i < 4; i++)
            suma += m[i, col];
        return suma;
    }

   
    static void cargarMatriz(float[,] m)
    {
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                Console.Write("[" + i + "," + j + "]: ");
                m[i, j] = float.Parse(Console.ReadLine());
            }
        }
    }

    static float mayorMatriz(float[,] m)
    {
        float mayor = m[0, 0];
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                if (m[i, j] > mayor)
                    mayor = m[i, j];
            }
        }
        return mayor;
    }

   
    static void llenarMatrizA(int[,] m)
    {
        Console.WriteLine("Llenar matriz A (3x2):");
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 2; j++)
            {
                Console.Write("A[" + i + "," + j + "]: ");
                m[i, j] = int.Parse(Console.ReadLine());
            }
        }
    }

    static void llenarMatrizB(int[,] m)
    {
        Console.WriteLine("Llenar matriz B (2x3):");
        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                Console.Write("B[" + i + "," + j + "]: ");
                m[i, j] = int.Parse(Console.ReadLine());
            }
        }
    }

    static void multiplicar(int[,] A, int[,] B, int[,] R)
    {
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                R[i, j] = 0;
                for (int k = 0; k < 2; k++)
                {
                    R[i, j] += A[i, k] * B[k, j];
                }
            }
        }
    }

    static void mostrarMatriz(int[,] m)
    {
        for (int i = 0; i < m.GetLength(0); i++)
        {
            for (int j = 0; j < m.GetLength(1); j++)
            {
                Console.Write(m[i, j] + " ");
            }
            Console.WriteLine();
        }
    }

    static void llenar5x5(int[,] m)
    {
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                Console.Write("[" + i + "," + j + "]: ");
                m[i, j] = int.Parse(Console.ReadLine());
            }
        }
    }

    static int sumaDiagonalPrincipal(int[,] m)
    {
        int suma = 0;
        for (int i = 0; i < 5; i++)
            suma += m[i, i];
        return suma;
    }

    static int sumaDiagonalSecundaria(int[,] m)
    {
        int suma = 0;
        for (int i = 0; i < 5; i++)
            suma += m[i, 4 - i];
        return suma;
    }
}