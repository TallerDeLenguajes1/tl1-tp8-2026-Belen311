using Tareas;
List<Tarea> TareasPendientes = new();
List<Tarea> TareasRealizadas = new();

Console.WriteLine("Desea ingresar una tarea? ");
string fin = Console.ReadLine();
int cont = 0;

while(fin != "0"){
    Tarea nuevaClase = new();
    cont++;
    nuevaClase.TareaId = cont;
    Console.WriteLine("Ingrese la descripcion: ");
    nuevaClase.Descripcion = Console.ReadLine();
    Console.WriteLine("Ingrese la duracion: ");
    nuevaClase.Duracion = int.Parse(Console.ReadLine());

    while(nuevaClase.inter() == 0){
        Console.WriteLine("Ingrese otra duracion: ");
        nuevaClase.Duracion = int.Parse(Console.ReadLine());
    }

    TareasPendientes.Add(nuevaClase);
    Console.WriteLine("Desea ingresar una tarea? ");
    fin = Console.ReadLine();
}

Console.WriteLine("Ingrese el ID: ");
int id = int.Parse(Console.ReadLine());

foreach (Tarea item  in TareasPendientes)
{
    if (id == item.TareaId)
    {
        TareasPendientes.Remove(item);
        if (item != null)
        {
            TareasRealizadas.Add(item);
        }
        
    }
}

foreach (Tarea i in TareasRealizadas)
{
    Console.WriteLine($"{i.TareaId} {i.Descripcion} {i.Duracion}");
}


