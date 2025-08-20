namespace Trix
{
    public class Trix 
    {
      public static double Sin(double x)
      {
        return Math.Sin(x);
      }
      public static double Cos(double x)
      {
        return Math.Cos(x);
      } 
      public static double Tan(double x)
      {
        return Math.Tan(x);
      } 
    }
    public class About 
    {
      public static void DisplayVersion()
      {
        Console.WriteLine("trix 0.0.1");
      }
      public static void HelpMessages()
      {
        Console.Write("-v\t Display version");
      }
    }
    public class Program
    {
       public static void Main(String[] args)
       {
         if (args.Length == 0)
         {
            Console.WriteLine("Please enter something"); 
         }
         double degrees = Convert.ToDouble(args[0]); 
         const double pi = Math.PI;
         double radiant = degrees * pi / 180;
         double fsin = Trix.Sin(radiant);
         double fcos = Trix.Cos(radiant);
         double ftan = Trix.Tan(radiant);
         Console.WriteLine($"{fsin}");
         Console.WriteLine($"{fcos}");
         Console.WriteLine($"{ftan}");
       }
    }
}
