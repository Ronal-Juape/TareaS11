using System;

using System.Collections.Generic;

using System.Linq;

using System.Text;

using System.Threading.Tasks;



namespace TareaS11
{
    internal class Program
    {
        // Array como variable global
        public static int[] notas = { 20, 11, 05, 10, 14, 11, 12, 18, 20, 11, 07, 12, 13, 00 };

        static void Main(string[] args)
        {
            menu();
        }

        // Metodo Menu Opciones
        static void menu()
        {
            //Agregar array predeterminado segun tipo de datos
            int[] base_array = new int[10]; //Array manual
            int[] base_array1 = new int[10]; //Array aleatorio
            int op;

            do
            {
                Console.WriteLine("Ronal Gustavo Juape Altamirano");
                Console.WriteLine(DateTime.Now.AddHours(0));
                Console.WriteLine("-- Menu de Arrays --");
                Console.WriteLine("1. Definir (Leer) Array");
                Console.WriteLine("2. Longitud Array");
                Console.WriteLine("3. Tipo Dato Array");
                Console.WriteLine("4. Mostrar Array");
                Console.WriteLine("5. Estudiantes Aprobados");
                Console.WriteLine("6. Estudiantes para Sustitutorio");
                Console.WriteLine("7. Estudiantes Desaprobados");
                Console.WriteLine("8. Promedio Nota Estudiantes");
                Console.WriteLine("9. Nota Mayor y Menor");
                Console.WriteLine("10. Reemplazar Nota 00 por 10");
                Console.WriteLine("0. Salir");
                Console.Write("Seleccione una Opcion: ");
                op = int.Parse(Console.ReadLine());
                Console.Clear();

                // Condicional Multiple
                switch (op)
                {
                    case 0:
                        Console.WriteLine("... Saliendo ...");
                        break;

                    case 1:
                        Console.WriteLine("Creando Array Manualmente");
                        leerarraymanual(base_array);
                        generar_array(base_array1);
                        break;

                    case 2:
                        Console.WriteLine("Hallando la longitud array");
                        Console.WriteLine(longitudarray(notas));
                        Console.WriteLine(longitudarray(base_array));
                        Console.WriteLine(longitudarray(base_array1));
                        break;

                    case 3:
                        Console.WriteLine("Tipo de Dato del Array");
                        tipodatoarray(notas);
                        tipodatoarray(base_array);
                        tipodatoarray(base_array1);
                        break;

                    case 4:
                        Console.WriteLine("Mostrando elementos del Array");
                        mostrararray(notas);
                        mostrararray(base_array);
                        mostrararray(base_array1);
                        break;

                    case 5:
                        Console.WriteLine("Estudiantes Aprobados (nota > 12):");
                        mostrarEstudiantesAprobados(notas);
                        break;

                    case 6:
                        Console.WriteLine("Estudiantes para sustitutorio (10 < nota < 12):");
                        mostrarEstudiantesSustitutorio(notas);
                        break;

                    case 7:
                        Console.WriteLine("Estudiantes Desaprobados (nota < 10):");
                        mostrarEstudiantesDesaprobados(notas);
                        break;

                    case 8:
                        Console.WriteLine("Promedio Nota Estudiantes:");
                        calcularPromedio(notas);
                        break;

                    case 9:
                        Console.WriteLine("Nota Mayor y Menor:");
                        mostrarNotaMayorYMenor(notas);
                        break;

                    case 10:
                        Console.WriteLine("Reemplazar Nota 00 por 10:");
                        reemplazarNotaCero(notas);
                        break;

                    default:
                        Console.WriteLine("Seleccione opción correcta");
                        break;
                }

                Console.ReadKey();
                Console.Clear();
            } while (op != 0);
        }

        // Leer o generar Vector
        static void leerarraymanual(int[] z)
        {
            for (int i = 0; i < z.Length; i++)
            {
                Console.Write($"Valor {i + 1}: ");
                z[i] = int.Parse(Console.ReadLine());
            }
        }

        static void generar_array(int[] z)
        {
            Random genera = new Random();
            for (int i = 0; i < z.Length; i++)
            {
                z[i] = genera.Next(0, 21); // Genera un número entre 0 y 20
            }
        }

        // Longitud Array
        static int longitudarray(int[] n)
        {
            return n.Length;
        }

        // Metodo para mostrar el tipo de dato del array
        static void tipodatoarray(int[] n)
        {
            Console.WriteLine(n.GetType());
        }

        // Metodo para mostrar elementos del array
        static void mostrararray(int[] n)
        {
            for (int i = 0; i < n.Length; i++)
            {
                Console.WriteLine($"Indice {i}: Valor: {n[i]}");
            }
        }

        // Operaciones Adicionales

        // Estudiantes Aprobados
        static void mostrarEstudiantesAprobados(int[] n)
        {
            foreach (int nota in n)
            {
                if (nota > 12)
                {
                    Console.WriteLine(nota);
                }
            }
        }

        // Estudiantes para sustitutorio
        static void mostrarEstudiantesSustitutorio(int[] n)
        {
            foreach (int nota in n)
            {
                if (nota > 10 && nota <= 12)
                {
                    Console.WriteLine(nota);
                }
            }
        }

        // Estudiantes Desaprobados
        static void mostrarEstudiantesDesaprobados(int[] n)
        {
            foreach (int nota in n)
            {
                if (nota < 10)
                {
                    Console.WriteLine(nota);
                }
            }
        }

        // Calcular Promedio
        static void calcularPromedio(int[] n)
        {
            double suma = 0;
            foreach (int nota in n)
            {
                suma += nota;
            }
            double promedio = suma / n.Length;
            Console.WriteLine($"Promedio: {promedio}");
        }

        // Nota Mayor y Menor
        static void mostrarNotaMayorYMenor(int[] n)
        {
            int mayor = n[0];
            int menor = n[0];
            foreach (int nota in n)
            {
                if (nota > mayor)
                {
                    mayor = nota;
                }
                if (nota < menor)
                {
                    menor = nota;
                }
            }
            Console.WriteLine($"Nota Mayor: {mayor}");
            Console.WriteLine($"Nota Menor: {menor}");
        }

        // Reemplazar Nota 00 por 10
        static void reemplazarNotaCero(int[] n)
        {
            for (int i = 0; i < n.Length; i++)
            {
                if (n[i] == 0)
                {
                    n[i] = 10;
                }
            }
            Console.WriteLine("Array con reemplazo de 00 por 10:");
            mostrararray(n);
        }
    }
}
