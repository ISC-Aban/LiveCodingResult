//Ejercicio 1
using ConsoleApp1;

int num1 = 0, num2 = 1, sum;
for (int i = 0; i < 11; i++)
{
    if (i < 2)
        Console.WriteLine(@"Iteracion {0}: {1}", i + 1, i);
    else
    {
        sum = num1 + num2;
        num1 = num2;
        num2 = sum;
        Console.WriteLine(@"Iteracion {0}: {1}", i + 1, sum);
    }
}

//Ejercicio 2
List<IVehicle> vehicles = new List<IVehicle>
{
    new Car("Toyota", "Corolla", 40, 3, 5),
    new Truck("Volvo", "FH16", 80, 2, 2),
    new Motorcycle("Yamaha", "R15", 30, 1, true)
};

foreach (var vehicle in vehicles)
{
    Console.WriteLine(vehicle.getDescription());
}
