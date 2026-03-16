using System.Runtime.InteropServices;

internal static class Experiments
{
    public static void CalculatingCoefficientForExtra(int basenum)
    {
        long c = 1;

        for(long num = basenum; ; num *= basenum)
        {
            if(num != basenum)
            {
                c = c * basenum + 1;
            }

            var padding  = Math.Max(0, 10 - (int)Math.Ceiling(Math.Log10(num)) );
            var padding2 = Math.Max(0, 10 - (int)Math.Ceiling(Math.Log10(c)) - (c is 1 or 10 ? 1 : 0) );

            Console.WriteLine("{0}{1} - {2}{3} - {4}", num, new string(' ', padding), c, new string(' ', padding2), c.ToString("b32"));

            if(num >= int.MaxValue)
            {
                if(c <= int.MaxValue)
                {
                    Console.WriteLine("IN RANGE OF INT");
                }
                else
                if (c <= uint.MaxValue)
                {
                    Console.WriteLine("IN RANGE OF UINT");
                }
                else
                {
                    Console.WriteLine("MAXVALUE REACHED BY: {0} or {1} times", c - uint.MaxValue, c / uint.MaxValue);
                }
                break;
            }
        }
    }

    public static void EytzingerRangeOfArraysPrinter(string[] args)
    {
        var resultPrinter = new System.Text.StringBuilder(1000);
        for (var argIndex = 0; argIndex < args.Length; argIndex++)
        {
            var size1 = int.Parse(args[argIndex]);
            var size2 = size1;
            if (argIndex + 1 < args.Length)
            {
                size2 = int.Parse(args[++argIndex]);
            }

            for (var size = size1; size <= size2; size++)
            {
                if (argIndex != 0)
                {
                    resultPrinter.Append('\n');
                }

                var sortedArray = GenerateSortedArray(size);
                var erray = Eytzinger.Create<int>(sortedArray, n: 4);

                var result = PrintErray(erray);
                resultPrinter.Append(result);
            }
        }

        Console.WriteLine(resultPrinter.ToString());
    }

    public static void CompareGenericBase4ToCreateBase4()
    {
        const int maxLength = 10_000;

        var sortedArray = Tests.GenerateSortedArray(maxLength);
    
        for (var length = 1; length < maxLength; length++)
        {
            var bulletproofed = Eytzinger.Create<int>(sortedArray.AsSpan(0, length), n: 4);
            var eyt4 = Eytzinger.CreateBase4(sortedArray.AsSpan(0, length));

            if(!bulletproofed.AsSpan().SequenceEqual(eyt4))
            {
                for(var i = 0; i < length; i++)
                {
                    var index = Eytzinger.SearchBase4(bulletproofed, i);
                    if(index < 0)
                    {
                        Console.WriteLine("Bulletproofed is not what it seems it is. {0}", i);
                    }
                }

                for(var i = 0; i < length; i++)
                {
                    var index = Eytzinger.SearchBase4(eyt4, i);
                    if(index < 0)
                    {
                        Console.WriteLine("CreateBase4 is really bad and missing stuff. {0}", i);
                    }
                }

                Console.WriteLine(length);
            }
        }
    }

    public static void RemoveFromBase4()
    {
        const int size = 30;
        const int bottom = 20;

        var sortedArray = Tests.GenerateSortedArray(size);

        var list = new List<int>(sortedArray);

        {
            var erray = Eytzinger.CreateBase4(CollectionsMarshal.AsSpan(list));
            Console.WriteLine("00 - {0}", PrintErray(erray));
        }

        while (list.Count > bottom)
        {
            var middle = list.Count / 2;
            var removed = list[middle];

            list.RemoveAt(middle);

            var erray = Eytzinger.CreateBase4(CollectionsMarshal.AsSpan(list));
            Console.WriteLine("{0} - {1}", removed, PrintErray(erray));
        }
    }

    public static int[] GenerateSortedArray(int size)
    {
        var result = new int[size];
        while (--size > 0) result[size] = size;
        return result;
    }

    public static string PrintErray(IEnumerable<int> erray)
    {
        return PrintArray(erray.Skip(1));
    }

    public static string PrintArray(IEnumerable<int> array)
    {
        return new System.Text.StringBuilder("[ ").AppendJoin(", ", array).Append(" ]").ToString();
    }
}
