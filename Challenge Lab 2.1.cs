/* Challenge Lab 2.1
Write a C# Sharp program to read temperature in Fahrenheit and display a suitable message according to temperature state below :
Temp 0< 10 then Freezing weather
Temp 11-20 then Very Cold weather
Temp 21-35 then Cold weather
Temp 36-50 then Normal in Weather
Temp 51-65 then Its Hot
Temp 66-80 then Its Very Hot
Test Data :
67
Expected Output :
Its very hot.
*/
public class Program
{
    public static void Main(string[] args)
    {
        Console.Write("Input the temperature in Fahrenheit: ");
        int temp = Convert.ToInt32(Console.ReadLine());

        switch (temp)
        {
            case <= 10:
                Console.WriteLine("Freezing weather");
                break;
            case > 10 and <= 20:
                Console.WriteLine("Very Cold weather");
                break;
            case > 20 and <= 35:
                Console.WriteLine("Cold weather");
                break;
            case > 35 and <= 50:
                Console.WriteLine("Normal in Weather");
                break;
            case > 50 and <= 65:
                Console.WriteLine("It's Hot");
                break;
            case > 65 and <= 80:
                Console.WriteLine("It's Very Hot");
                break;
            default:
                Console.WriteLine("Temperature out of range");
                break;
        }
    }
}