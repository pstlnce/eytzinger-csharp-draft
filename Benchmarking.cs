using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using BenchmarkDotNet.Running;
using System.Runtime.CompilerServices;

public class Bench4_Comparisons
{
    public static void Run()
    {
        BenchmarkRunner.Run<Bench4_Comparisons>();
    }

    public int[] base4;
    public int[] sortedArray;

    [Params(10, 1000, 10_000, 100_000)]
    public int Count;

    [GlobalSetup]
    public void Setup()
    {
        sortedArray = Tests.GenerateSortedArray(Count);
        base4 = Eytzinger.CreateBase4(sortedArray);
    }

#if false

    [Benchmark]
    public int Generic_SingleIter()
    {
        return Eytzinger.SearchBase4<int>(base4, (Count >> 1) + (Count >> 2) - 1, out _);
    }

    [Benchmark]
    public int Int_Simd_SingleIter()
    {
        return Eytzinger.SearchBase4(base4, (Count >> 1) + (Count >> 2) - 1);
    }

    [Benchmark]
    public int Span_BS_SingleIter()
    {
        return sortedArray.AsSpan().BinarySearch((Count >> 1) + (Count >> 2) - 1);
    }
#endif

    [Benchmark]
    public void Generic()
    {
        for(var i = 0; i < Count; i++)
        {
            Eytzinger.SearchBase4<int>(base4, i, out _);
        }
    }

    [Benchmark]
    public void Generic_LLL()
    {
        for (var i = 0; i < Count; i++)
        {
            Eytzinger.SearchBase4LLL<int>(ref base4[0], base4.Length, i, Comparer<int>.Default);
        }
    }

#if false

    [Benchmark]
    public void Int_Simd()
    {
        for(var i = 0; i < Count; i++)
        {
            Eytzinger.SearchBase4(base4, i);
        }
    }

#endif
    [Benchmark]
    public void Span_BS()
    {
        var span = sortedArray.AsSpan();
        for (var i = 0; i < Count; i++)
        {
            span.BinarySearch(i);
        }
    }
}

public class Bench4
{
    public static void Run()
    {
        BenchmarkRunner.Run<Bench4>();
    }

    public int[] sortedSource;
    public int[] base4;
    public int[] base2;

    public Random random;

    [Params(1000, 10_000, 1000_000)]
    public int Count;

    [GlobalSetup]
    public void Setup()
    {
        random = new(Count);

        sortedSource = Tests.GenerateSortedArray(Count);
        base4 = Eytzinger.CreateBase4(sortedSource);
        base2 = Eytzinger.CreateBase2<int>(sortedSource);
    }

    [Benchmark]
    public int Span_BinarySearch()
    {
        var val = random.Next(0, Count);
        return sortedSource.AsSpan().BinarySearch(val);
    }

    [Benchmark]
    public int CustomBinarySearch()
    {
        var val = random.Next(0, Count);
        return CustomBinarySearchImplementation.CustomBinarySearch(sortedSource, val);
    }

    [Benchmark]
    public int Eyt2_Search()
    {
        var val = random.Next(0, Count);
        return Eytzinger.SearchBase2(base2, val);
    }

    [Benchmark]
    public int Eyt4_Search()
    {
        var val = random.Next(0, Count);
        return Eytzinger.SearchBase4(base4, val);
    }
}

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.SlowestToFastest)]
public class Bench_Add
{
    public static void Run()
    {
        BenchmarkRunner.Run<Bench_Add>();
    }

    [Params(1, 10, 1000, 10_000)]
    public int Count;

    [Benchmark]
    public int HashSet_Add()
    {
        var hashSet = new HashSet<int>();

        for (var i = 0; i < Count; i++)
        {
            hashSet.Add(i);
        }

        return hashSet.Count;
    }

    [Benchmark]
    public int SortedSet_Add()
    {
        var sortedSet = new SortedSet<int>();

        for (var i = 0; i < Count; i++)
        {
            sortedSet.Add(i);
        }

        return sortedSet.Count;
    }

    [Benchmark]
    public int EytSet2_Add()
    {
        var eytSet = new EytSet2<int>();

        for (var i = 0; i < Count; i++)
        {
            eytSet.Add(i, out _);
        }

        return eytSet.Count;
    }
}

[Orderer(SummaryOrderPolicy.SlowestToFastest)]
public class Bench_Searh
{
    public static void Run()
    {
        BenchmarkRunner.Run<Bench_Searh>();
    }

    [Params(1, 10, 1000)]
    public int Count;

    public SortedSet<int> SortedSet;
    public HashSet<int> HashSet;
    public EytSet2<int> EytSet;

    [GlobalSetup]
    public void Setup()
    {
        SortedSet = [];
        EytSet    = new();

        var sortedArray = Tests.GenerateSortedArray(Count);

        EytSet.Count = Count;
        EytSet._array = Eytzinger.CreateBase2<int>(sortedArray);
        EytSet.Length = EytSet._array.Length;

        HashSet = new(sortedArray);

        for (var i = 0; i < sortedArray.Length; i++)
        {
            SortedSet.Add(sortedArray[i]);
        }
    }

    [Benchmark]
    public int HashSet_Search()
    {
        int found = 0;

        for (var i = 0; i < Count; i++)
        {
            HashSet.TryGetValue(i, out found);
        }

        return found;
    }

    [Benchmark]
    public int SortedSet_Search()
    {
        int found = 0;

        for(var i = 0; i < Count; i++)
        {
            SortedSet.TryGetValue(i, out found);
        }

        return found;
    }

    [Benchmark]
    public int EytSet_Search()
    {
        int found = 0;

        for (var i = 0; i < Count; i++)
        {
            found = EytSet.Search(i, out _);
        }

        return found;
    }
}

public class Bench_Remove
{
    public static void Run()
    {
        BenchmarkRunner.Run<Bench_Remove>();
    }

    const int seed = 584_930_495;

    public Random Random;

    public SortedSet<int> SortedSet;
    public HashSet<int> HashSet;
    public EytSet2<int> EytSet;

    [Params(100, 1000, 10_000)]
    public int Count;

    const int operationsPerIteration = 100;

    static int[] _previous;

    [IterationSetup]
    public void Setup()
    {
        Random = new(Count);

        SortedSet = [];
        EytSet = new();

        int[] sortedArray;
        if(_previous?.Length == Count)
        {
            sortedArray = _previous;
        }
        else
        {
            sortedArray = Tests.GenerateSortedArray(Count);
        }

        EytSet.Count = Count;
        EytSet._array = Eytzinger.CreateBase2<int>(sortedArray);
        EytSet.Length = EytSet._array.Length;

        HashSet = new(sortedArray);

        for (var i = 0; i < sortedArray.Length; i++)
        {
            SortedSet.Add(sortedArray[i]);
        }
    }

    [Benchmark(OperationsPerInvoke = operationsPerIteration)]
    public void HashSet_Remove()
    {
        for(var i = 0; i < operationsPerIteration; i++)
        {
            var val = Random.Next(0, Count);
            HashSet.Remove(val);
        }
    }

    [Benchmark(OperationsPerInvoke = operationsPerIteration)]
    public void SortedSet_Remove()
    {
        for (var i = 0; i < operationsPerIteration; i++)
        {
            var val = Random.Next(0, Count);
            SortedSet.Remove(val);
        }
    }

    [Benchmark(OperationsPerInvoke = operationsPerIteration)]
    public void EytSet_Remove()
    {
        for (var i = 0; i < operationsPerIteration; i++)
        {
            var val = Random.Next(0, Count);
            EytSet.Remove(val, out _);
        }
    }
}

public static class CustomBinarySearchImplementation
{
    public static int CustomBinarySearch(int[] arr, int comparand)
    {
        ref int array = ref arr[0];

        nint length = arr.Length;

        nint middleIndex = unchecked(length >> 1);
        nint nextStep = unchecked((length >> 2) | (((nint)4 - length) > (nint)0 ? (nint)1 : 0));

        while (nextStep != 0)
        {
            var middleValue = Unsafe.Add(ref array, middleIndex);

            if (middleValue == comparand)
            {
                return (int)middleIndex;
            }

            middleIndex = unchecked(middleIndex + (middleValue < comparand ? (nint)1 : -1) * nextStep);
            nextStep = unchecked((nextStep >> 1) | (nextStep & 1));
        }

        return -1;
    }
}