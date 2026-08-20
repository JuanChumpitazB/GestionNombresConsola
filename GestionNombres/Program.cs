
List<string> equipo = new List<string>();
bool salir = false;

while (!salir)
{
    Console.Clear();
    Console.WriteLine("=== GESTIÓN DE TEAM MEMBERS ===");
    Console.WriteLine("1. Agregar un nombre");
    Console.WriteLine("2. Eliminar un nombre");
    Console.WriteLine("3. Buscar un nombre");
    Console.WriteLine("4. Mostrar lista ordenada alfabéticamente");
    Console.WriteLine("5. Salir");
    Console.Write("\nSeleccione una opción: ");

    string opcion = Console.ReadLine();
    Console.WriteLine();

    switch (opcion)
    {
        case "1":
            Console.Write("Ingrese el nombre del nuevo integrante: ");
            string nuevoNombre = Console.ReadLine().Trim();

            if (!string.IsNullOrWhiteSpace(nuevoNombre))
            {
                equipo.Add(nuevoNombre);
                Console.WriteLine($"\n¡Éxito! '{nuevoNombre}' fue agregado al equipo.");
            }
            else
            {
                Console.WriteLine("\nEl nombre no puede estar vacío.");
            }
            break;

        case "2":
            if (equipo.Count == 0)
            {
                Console.WriteLine("La lista del equipo está vacía.");
                break;
            }

            Console.Write("Ingrese el nombre del integrante a eliminar: ");
            string nombreEliminar = Console.ReadLine().Trim();

            // .Remove() devuelve true si lo encontró y eliminó
            bool eliminado = equipo.RemoveAll(n => n.Equals(nombreEliminar, StringComparison.OrdinalIgnoreCase)) > 0;

            if (eliminado)
            {
                Console.WriteLine($"\n¡Éxito! '{nombreEliminar}' fue eliminado de la lista.");
            }
            else
            {
                Console.WriteLine($"\nNo se encontró a '{nombreEliminar}' en el equipo.");
            }
            break;

        case "3":
            if (equipo.Count == 0)
            {
                Console.WriteLine("La lista del equipo está vacía.");
                break;
            }

            Console.Write("Ingrese el nombre a buscar: ");
            string nombreBuscar = Console.ReadLine().Trim();

            // Búsqueda sin importar mayúsculas/minúsculas
            bool existe = equipo.Exists(n => n.Equals(nombreBuscar, StringComparison.OrdinalIgnoreCase));

            if (existe)
            {
                Console.WriteLine($"\n¡Encontrado! '{nombreBuscar}' sí forma parte del equipo.");
            }
            else
            {
                Console.WriteLine($"\n'{nombreBuscar}' no se encuentra en el equipo.");
            }
            break;

        case "4":
            if (equipo.Count == 0)
            {
                Console.WriteLine("La lista está vacía. Agregue integrantes primero.");
            }
            else
            {
                // Se realiza una copia para ordenar sin alterar el orden de inserción original
                List<string> listaOrdenada = new List<string>(equipo);
                listaOrdenada.Sort();

                Console.WriteLine("--- INTEGRANTES DEL EQUIPO (A-Z) ---");
                for (int i = 0; i < listaOrdenada.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {listaOrdenada[i]}");
                }
            }
            break;

        case "5":
            salir = true;
            Console.WriteLine("Saliendo del sistema...");
            break;

        default:
            Console.WriteLine("Opción no válida. Intente nuevamente.");
            break;
    }

    if (!salir)
    {
        Console.WriteLine("\nPresione cualquier tecla para continuar...");
        Console.ReadKey();
    }
}