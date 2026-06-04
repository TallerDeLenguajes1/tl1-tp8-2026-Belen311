namespace Tareas;
public class Tarea{
    private int tareaId;
    private string descripcion;
    private int duracion;

    public int TareaId{
        get => tareaId;
        set => tareaId = value;
    }

    public string Descripcion{
        get => descripcion;
        set => descripcion = value;
    }

    public int Duracion {
        get => duracion;
        set => duracion = value;
    }

    public int inter(){
        if(Duracion > 10 && Duracion < 100){
            return 1;
        } else {
            return 0;
        }
    }
    
}