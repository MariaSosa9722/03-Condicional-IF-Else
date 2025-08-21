
#region --Condicional If, else y ELSE IF---

//Console.WriteLine("Hello, World!");
//Console.WriteLine("Favor de ingresar la edad");

//int Edad = int.Parse(Console.ReadLine());

//Console.WriteLine("La que ingresaste es " + Edad);


//        if (Edad > 18 && Edad < 30)
//        {
//            Console.WriteLine("Eres mayor de edad");
//        }
//        else if (Edad > 30 && Edad < 45)
//        {
//             Console.WriteLine("Estas algo viejo");
//        }
//        else if (Edad > 45 && Edad < 60)
//        {
//                Console.WriteLine("Ya eres de la tercera edad");
//        }
//        else if (Edad > 60 && Edad < 150)
//        {
//            Console.WriteLine("Eres un mortal");
//        }

//        else

//        {
//            Console.WriteLine("No ha sido configurado");
//        }


#endregion


Console.WriteLine(  "Ingresa un dia de la semana");
string Dia = Console.ReadLine();

if (Dia == "Lu")
{
    Console.WriteLine("Has seleccionado el día Lunes");
}
else if (Dia == "Ma" || Dia == "MA") // Condicional OR cualquiera de las dos se debe cumplir
{
    Console.WriteLine("Has seleccionado el día Martes");
}
else if (Dia == "Mi")
{
    Console.WriteLine("Has seleccionado el día Miercoles");
}
else if (Dia == "Ju")
{
    Console.WriteLine("Has seleccionado el día Jueves");
}
else if (Dia == "Vi")
{
    Console.WriteLine("Has seleccionado el día Viernes");
}
else
{
    Console.WriteLine("Ingresa un dia valido");
}

