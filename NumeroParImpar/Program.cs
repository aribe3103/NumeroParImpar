//UN PROGRAMA QUE PIDA AL USUARIO UN NÚMERO E IMPRIMA SI ES PAR O IMPAR

//1. Inicio
//2. Crear la variable número
//3. Pedir al usuario un número

Console.Write("Ingrese un número mayor que cero> ");
int numero = int.Parse(Console.ReadLine());

//4. Creamos una condicionante que evalúe si el número es mayor que cero, de lo contrario imprimir error.
//5. Dentro de if, crear la variable residuo
// % = módulo, módulo indica el residuo
//6. Crear otar condicionante que evalúe si residuo es igual a 1, imprimir que el número es par
// De lo contrario imprimir que el número es impar
// 7.Fin

if (numero > 0)
    {
    int residuo = numero % 2;
    if (residuo ==1)
    {
        Console.WriteLine("El número es impar");
    }
    else
    {
        Console.WriteLine("El número es par");
    }
}else
{
    Console.WriteLine("Número invalido, el número debe ser mayor que cero");
}

