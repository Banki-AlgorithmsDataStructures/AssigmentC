namespace AssigmentC
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double x;
            bool isxgood = true;
            do 
            {
                Console.Write("Enter a value for x: ");
                string xstring=Console.ReadLine();
                if (!double.TryParse(xstring, out x) || 
                    x==-3 || (25-x)/(x+3)<0 )
                {
                    isxgood = false;
                }
            }while (!isxgood);
            Console.WriteLine("y= " + CalculateY(x));
            int n;
            string nstring;
            do
            {
                Console.Write("Enter an integer value greater than 7: ");
                nstring = Console.ReadLine();
            } while (!int.TryParse(nstring, out n) || n < 7);
            int g = Generate(n, out int attempts);
            Console.WriteLine($"Attempts: {attempts}\t{g}");

            /*task3*/
            int min = 0;
            int max = 0;
            do
            {
                do
                {
                    Console.WriteLine("Enter a minimum value: ");

                } while (!int.TryParse(Console.ReadLine(), out min));
                do
                {
                    Console.WriteLine("Enter a maximum value: ");
                } while (!int.TryParse(Console.ReadLine(), out max));
            } while (max < min);
            int [] array = CreateArray(min, max);
            GetMinMax(array,out int min1, out int max1);
            Console.WriteLine($"The maximum value of the array is {max1} and the minimum value is {min1}");
            GetAverage(array, out double avg);
            Console.WriteLine("The average value of the array is " + avg);
              

        }
        static double CalculateY(double x)
        {
            return Math.Sqrt( (25-x)/(x+3) );
        }
        static int Generate(int n, out int attempts)
        {
            Random rand = new Random();
            int x;
            attempts = 0;
            do 
            {
                x= rand.Next();
                attempts++;
                Console.WriteLine($"{attempts}\t{x}");
            } while (x%n!=7);
            return x;
        }
        static int [] CreateArray(int min, int max)
        {
            int[] array = new int[30];
            Random rnd = new Random();
            for (int i=0; i<30; i++)
            {
                array[i] = rnd.Next(min, max + 1);
            }
            return array;
        }

        static void GetMinMax(int[] array, out int min, out int max)
        {
             min = array[0];
             max = array[0];
            for (int i=1; i<array.Length;i++)
            {
                if (array[i] < min)
                    min = array[i];
                if (array[i] > max)
                    max = array[i];
            }
           
        }
        static void GetAverage(int[] array , out double avg)
        {
            int sum = 0;
            for (int i=0; i< array.Length; i++)
            {
                sum += array[i];
            }
            avg = sum * 1.0 / array.Length;
        }

    }
}
