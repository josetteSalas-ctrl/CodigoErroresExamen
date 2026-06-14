using System;

class Program
{
    static void Main()
    {
        string[] catalogo = { "A", "B", "C", "D", "E" };
        double[] precios = { 10.0, 15.0, 20.0, 25.0, 30.0 };

        int[,] registros = new int[50, 3];

        int contador = 0;
        int opcion = 0;

        do
        {
            Console.WriteLine("\n1. Registrar evento");
            Console.WriteLine("2. Mostrar registros");
            Console.WriteLine("3. Salir");
            Console.Write("Digite una opcion: ");

            // Error 1 corregido: se usa TryParse para evitar que el programa falle si el usuario escribe texto.
            bool opcionValida = int.TryParse(Console.ReadLine(), out opcion);

            if (opcionValida == false)
            {
                Console.WriteLine("Opcion no valida.");
                opcion = 0;
            }
            else
            {
                switch (opcion)
                {
                    case 1:
                        // Error 2 corregido: se agrega ref para que el contador se actualice fuera del metodo.
                        RegistrarEvento(registros, catalogo, precios, ref contador);
                        break;

                    case 2:
                        // Error 3 corregido: se envia la matriz correctamente al metodo MostrarRegistros.
                        MostrarRegistros(registros, catalogo, precios, contador);
                        break;

                    case 3:
                        // Error 4 corregido: se agrega mensaje de salida.
                        Console.WriteLine("Saliendo del programa...");
                        break;

                    default:
                        // Error 5 corregido: se agrega control para opciones no validas.
                        Console.WriteLine("Opcion no valida.");
                        break;
                }
            }

        } while (opcion != 3);
    }

    // Error 6 corregido: el contador se recibe con ref para conservar su incremento.
    static void RegistrarEvento(int[,] matriz, string[] catalogo, double[] precios, ref int contador)
    {
        // Error 7 corregido: se valida que la matriz no este llena antes de guardar.
        if (contador > 49)
        {
            Console.WriteLine("No se pueden registrar mas eventos.");
            return;
        }

        string codigo;

        Console.Write("Ingrese codigo (ej: A, B, C...): ");
        codigo = Console.ReadLine();

        // Error 8 corregido: se limpia el texto y se convierte a mayuscula para evitar errores con espacios o minusculas.
        codigo = codigo.Trim().ToUpper();

        // Error 9 corregido: se valida que el usuario no deje el codigo vacio.
        if (codigo == "")
        {
            Console.WriteLine("El codigo no puede estar vacio.");
            return;
        }

        int pos = -1;

        // Error 10 corregido: se cambia <= por < para no salir del rango del arreglo.
        for (int i = 0; i < catalogo.Length; i++)
        {
            if (catalogo[i] == codigo)
            {
                pos = i;

                // Error 11 corregido: se agrega break para detener la busqueda cuando ya encontro el codigo.
                break;
            }
        }

        if (pos == -1)
        {
            Console.WriteLine("Codigo no encontrado.");
        }
        else
        {
            Console.Write("Cantidad: ");

            int cantidad;

            // Error 12 corregido: se usa TryParse para validar que la cantidad sea numerica.
            bool cantidadValida = int.TryParse(Console.ReadLine(), out cantidad);

            if (cantidadValida == false)
            {
                Console.WriteLine("Cantidad no valida.");
                return;
            }

            // Error 13 corregido: se valida que la cantidad sea mayor que cero.
            if (cantidad < 1)
            {
                Console.WriteLine("La cantidad debe ser mayor que cero.");
                return;
            }

            matriz[contador, 0] = pos;
            matriz[contador, 1] = cantidad;
            matriz[contador, 2] = 1;

            double total = precios[pos] * cantidad;

            contador++;

            Console.WriteLine("Registro guardado correctamente.");
            Console.WriteLine("Total: " + total);
        }
    }

    // Error corregido: se cambia int[] por int[,] porque registros es una matriz de dos dimensiones.
    static void MostrarRegistros(int[,] matriz, string[] catalogo, double[] precios, int contador)
    {
        if (contador == 0)
        {
            Console.WriteLine("No hay registros.");
        }
        else
        {
            for (int i = 0; i < contador; i++)
            {
                int itemGuardado = matriz[i, 0];
                int cantidadGuardada = matriz[i, 1];
                int estadoGuardado = matriz[i, 2];

                Console.WriteLine("Item: " + catalogo[itemGuardado]);
                Console.WriteLine("Precio: " + precios[itemGuardado]);
                Console.WriteLine("Cantidad: " + cantidadGuardada);
                Console.WriteLine("Total: " + (precios[itemGuardado] * cantidadGuardada));
                Console.WriteLine("Estado: " + estadoGuardado);
                Console.WriteLine("----------------------");
            }
        }
    }
}

