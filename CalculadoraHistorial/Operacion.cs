namespace Operacion;
public enum TipoOperacion{        
    Suma,       
    Resta,        
    Multiplicacion,       
    Division,        
    Limpiar  
}

public class Operacion
    {
        private double resultadoAnterior;
        private double nuevoValor;
        private TipoOperacion problema;
        public double ResultadoAnterior{
            get => resultadoAnterior;
            set => resultadoAnterior = value;
        }
        public double NuevoValor{
            get => nuevoValor;
            set => nuevoValor = value;
        }
        public TipoOperacion Problema{
            get => problema;
            set => problema = value;
        }
    }