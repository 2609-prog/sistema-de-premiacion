using System;
using System.Collections.Generic;
using System.Linq;

/*
 ============================================================
  SISTEMA DE PREMIACIÓN DEPORTIVA
  Aplicación de teoría de conjuntos y mapas (Dictionary)
  
  Conjuntos:
  P = Conjunto de Deportistas
  D = Conjunto de Disciplinas
  
  Mapa (Función):
  f: P → D
  Implementado como:
  Dictionary<string, List<Deportista>>
 ============================================================
*/

// Clase que representa un elemento del conjunto P (Deportistas)
class Deportista
{
    // Propiedades del deportista
    public string Nombre { get; set; }
    public string Disciplina { get; set; }
    public double Puntaje { get; set; }

    // Constructor que inicializa los valores
    public Deportista(string nombre, string disciplina, double puntaje)
    {
        Nombre = nombre;
        Disciplina = disciplina;
        Puntaje = puntaje;
    }

    // Método que permite mostrar la información del deportista
    public override string ToString()
    {
        return $"Nombre: {Nombre}, Puntaje: {Puntaje}";
    }
}

class Program
{
    /*
     Diccionario que representa un MAPA matemático:
     Disciplina → Lista de deportistas

     Cada clave (string) pertenece al conjunto D (disciplinas)
     Cada valor (List<Deportista>) es un subconjunto de P
    */
    static Dictionary<string, List<Deportista>> disciplinas =
        new Dictionary<string, List<Deportista>>();

    static void Main()
    {
        int opcion;

        // Menú principal del sistema
        do
        {
            Console.WriteLine("\n--- SISTEMA DE PREMIACIÓN DEPORTIVA ---");
            Console.WriteLine("1. Registrar Deportista");
            Console.WriteLine("2. Ver Reporte General");
            Console.WriteLine("3. Ver Ganadores por Disciplina");
            Console.WriteLine("4. Salir");
            Console.Write("Seleccione una opción: ");

            opcion = int.Parse(Console.ReadLine());

            // Estructura de control para seleccionar opción
            switch (opcion)
            {
                case 1:
                    RegistrarDeportista();
                    break;
                case 2:
                    MostrarReporte();
                    break;
                case 3:
                    MostrarGanadores();
                    break;
            }

        } while (opcion != 4);
    }

    // Método para agregar un nuevo deportista al sistema
    static void RegistrarDeportista()
    {
        Console.Write("Nombre: ");
        string nombre = Console.ReadLine();

        Console.Write("Disciplina: ");
        string disciplina = Console.ReadLine();

        Console.Write("Puntaje: ");
        double puntaje = double.Parse(Console.ReadLine());

        // Se crea un nuevo objeto del conjunto P
        Deportista nuevo = new Deportista(nombre, disciplina, puntaje);

        /*
         Si la disciplina no existe en el diccionario,
         se crea una nueva entrada.
         
         Complejidad promedio: O(1)
        */
        if (!disciplinas.ContainsKey(disciplina))
        {
            disciplinas[disciplina] = new List<Deportista>();
        }

        // Se agrega el deportista a la disciplina correspondiente
        disciplinas[disciplina].Add(nuevo);

        Console.WriteLine("Deportista registrado correctamente.");
    }

    // Método que muestra todos los elementos del sistema
    static void MostrarReporte()
    {
        /*
         Recorre todo el diccionario:
         Complejidad O(n), donde n es el número total de deportistas
        */
        foreach (var disciplina in disciplinas)
        {
            Console.WriteLine($"\nDisciplina: {disciplina.Key}");

            foreach (var deportista in disciplina.Value)
            {
                Console.WriteLine(deportista);
            }
        }
    }

    // Método que determina el ganador por disciplina
    static void MostrarGanadores()
    {
        /*
         Se ordena la lista de cada disciplina
         OrderByDescending → O(n log n)
        */
        foreach (var disciplina in disciplinas)
        {
            if (disciplina.Value.Count > 0)
            {
                var ganador = disciplina.Value
                    .OrderByDescending(d => d.Puntaje)
                    .First();

                Console.WriteLine($"\n Disciplina: {disciplina.Key}");
                Console.WriteLine($" Ganador: {ganador.Nombre} con {ganador.Puntaje} puntos");
            }
        }
    }
}
