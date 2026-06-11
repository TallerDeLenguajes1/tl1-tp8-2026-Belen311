namespace EspacioCalculadora;
using Operacion;
    public class Calculadora{
    private double dato;
    private List<Operacion> listaHistorial = new();
    private Operacion historial;
    public Calculadora(){
        dato = 0;
    }

    public void Sumar(double x){
        dato += x;
    }
    public void Restar(double x){
        dato -= x;
    }
    public void Multiplicar(double x){
        dato *= x;
    }
    public void Dividir(double x){
        dato /= x;
    }
    public void Limpiar(){
        dato = 0;

    }
    public double Resultado{
        get => dato;
    }

    public void CrearHistorial(double anterior, double num, int problem){
        historial = new();
        historial.NuevoValor = num;
        historial.ResultadoAnterior = anterior;
        historial.Problema = (TipoOperacion)problem;
        listaHistorial.Add(historial);
    }

    public void BorrarHistorial()
    {
        listaHistorial.Clear();
    }

    public void MostrarHistorial()
    {
        foreach (var item in listaHistorial)
        {
            Console.WriteLine($"Resultado Anterior: {item.ResultadoAnterior}");
            Console.WriteLine($"Nuevo Valor: {item.NuevoValor}");
            Console.WriteLine($"Tipo de Operacion: {item.Problema}");
        }
    }

}