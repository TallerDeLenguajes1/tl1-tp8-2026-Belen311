﻿using EspacioCalculadora;

Calculadora calc = new Calculadora();
Console.WriteLine("Desea realizar una operacion: ");
string finalizar = Console.ReadLine();

while(finalizar == "1"){
    Console.WriteLine("Ingrese el Numero: ");
    string aux = Console.ReadLine();
    int num = int.Parse(aux);
    
    Console.WriteLine("Ingrese la operacion: ");
    string operacion = Console.ReadLine();

    double anterior = calc.Resultado;

    switch(operacion){
        case "1":
        calc.Sumar(num);
        calc.CrearHistorial(anterior, num, 0);
        break;
        case "2":
        calc.Restar(num);
        calc.CrearHistorial(anterior, num, 1);
        break;
        case "3":
        calc.Multiplicar(num);
        calc.CrearHistorial(anterior, num, 2);
        break;
        case "4":
        calc.Dividir(num);
        calc.CrearHistorial(anterior, num, 3);
        break;
    }

    Console.WriteLine("Desea limpiar dato: ");
    string limp = Console.ReadLine();

    if(limp == "1"){
        calc.Limpiar();
        calc.CrearHistorial(anterior, 0, 4);
    }

    Console.WriteLine("Desea borrar el historial: ");
    string hist = Console.ReadLine();

    if (hist == "1")
    {
        calc.BorrarHistorial();
    }

    Console.WriteLine($"Resultado: {calc.Resultado}");
    Console.WriteLine("Historial:");
    calc.MostrarHistorial();
    Console.WriteLine("Desea realizar una operacion: ");
    finalizar = Console.ReadLine();
}