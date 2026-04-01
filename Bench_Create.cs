using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;

public class Bench_Create
{
    //[Params(8, 64, 128, 256, 512, 1024, 10_000, 50_000, 100_000, 500_000, 1000_000)]
    [Params(8, 64, 1024, 10_000, 100_000, 1000_000)]
    public int Count;
    public int[] SortedSource = null!;

    [GlobalSetup]
    public void Setup()
    {
        if(Count != SortedSource?.Length)
        {
            SortedSource = Tests.GenerateSortedArray(Count);
        }
    }

    public static void Run()
    {
        BenchmarkRunner.Run<Bench_Create>();
    }

    [Benchmark(Baseline = true)]
    public int[] Recursive()
    {
        return EytzingerRecursive(SortedSource);
    }

    [Benchmark]
    public int[] CreateBase2()
    {
        return Eytzinger.CreateBase2<int>(SortedSource);
    }

    [Benchmark]
    public int[] CreateBase2_2()
    {
        var dest = new int[SortedSource.Length + 1];
        Eytzinger.CreateBase2_2<int>(ref SortedSource[0], SortedSource.Length, ref dest[0]);
        return dest;
    }

    [Benchmark]
    public int[] CreateBase2_3()
    {
        var dest = new int[SortedSource.Length + 1];
        Eytzinger.CreateBase2_3<int>(ref SortedSource[0], SortedSource.Length, ref dest[0]);
        return dest;
    }

    [Benchmark]
    public int[] CreateBase2_4()
    {
        var dest = new int[SortedSource.Length + 1];
        Eytzinger.CreateBase2_4<int>(ref SortedSource[0], SortedSource.Length, ref dest[0]);
        return dest;
    }

    //[Benchmark]
    public int[] CreateBase2_5()
    {
        var dest = new int[SortedSource.Length + 1];
        Eytzinger.CreateBase2_5<int>(ref SortedSource[0], SortedSource.Length, ref dest[0]);
        return dest;
    }

    public static int[] EytzingerRecursive(int[] a)
    {
        var b = new int[a.Length + 1];
        eytzinger(b, a);

        return b;
    }

    static int eytzinger(int[] b, int[] a, int i = 0, int k = 1)
    {
        var n = a.Length;
        if (k <= n)
        {
            i = eytzinger(b, a, i, 2 * k);
            b[k] = a[i++];
            i = eytzinger(b, a, i, 2 * k + 1);
        }
        return i;
    }
}

/*
| Method        | Count   | Mean            | Error         | StdDev        | Ratio |
|-------------- |-------- |----------------:|--------------:|--------------:|------:|
| Recursive     | 8       |        23.16 ns |      0.048 ns |      0.043 ns |  1.00 |
| CreateBase2   | 8       |        12.12 ns |      0.088 ns |      0.073 ns |  0.52 |
| CreateBase2_2 | 8       |        11.05 ns |      0.078 ns |      0.070 ns |  0.48 |
| CreateBase2_3 | 8       |        11.03 ns |      0.046 ns |      0.038 ns |  0.48 |
| CreateBase2_4 | 8       |        10.43 ns |      0.045 ns |      0.035 ns |  0.45 |
|               |         |                 |               |               |       |
| Recursive     | 64      |       105.54 ns |      0.644 ns |      0.502 ns |  1.00 |
| CreateBase2   | 64      |        70.53 ns |      0.140 ns |      0.117 ns |  0.67 |
| CreateBase2_2 | 64      |        65.25 ns |      0.176 ns |      0.156 ns |  0.62 |
| CreateBase2_3 | 64      |        56.89 ns |      0.134 ns |      0.105 ns |  0.54 |
| CreateBase2_4 | 64      |        43.14 ns |      0.062 ns |      0.055 ns |  0.41 |
|               |         |                 |               |               |       |
| Recursive     | 1024    |     1,630.56 ns |      3.439 ns |      2.685 ns |  1.00 |
| CreateBase2   | 1024    |       938.20 ns |      2.072 ns |      1.939 ns |  0.58 |
| CreateBase2_2 | 1024    |       847.27 ns |     11.144 ns |      9.879 ns |  0.52 |
| CreateBase2_3 | 1024    |       703.30 ns |      2.382 ns |      2.228 ns |  0.43 |
| CreateBase2_4 | 1024    |       641.92 ns |      2.770 ns |      2.591 ns |  0.39 |
|               |         |                 |               |               |       |
| Recursive     | 10000   |    20,964.13 ns |     36.807 ns |     32.629 ns |  1.00 |
| CreateBase2   | 10000   |     9,202.53 ns |     13.731 ns |     11.466 ns |  0.44 |
| CreateBase2_2 | 10000   |     8,298.02 ns |     14.554 ns |     13.614 ns |  0.40 |
| CreateBase2_3 | 10000   |     6,919.79 ns |      9.821 ns |      9.186 ns |  0.33 |
| CreateBase2_4 | 10000   |     5,940.51 ns |     14.832 ns |     13.148 ns |  0.28 |
|               |         |                 |               |               |       |
| Recursive     | 100000  |   308,043.79 ns |  1,117.598 ns |    990.722 ns |  1.00 |
| CreateBase2   | 100000  |   184,381.44 ns |    311.310 ns |    275.968 ns |  0.60 |
| CreateBase2_2 | 100000  |   175,131.63 ns |    451.803 ns |    422.617 ns |  0.57 |
| CreateBase2_3 | 100000  |   161,052.82 ns |    501.428 ns |    469.036 ns |  0.52 |
| CreateBase2_4 | 100000  |   148,070.27 ns |    470.719 ns |    393.071 ns |  0.48 |
|               |         |                 |               |               |       |
| Recursive     | 1000000 | 2,088,050.34 ns | 17,486.946 ns | 16,357.300 ns |  1.00 |
| CreateBase2   | 1000000 | 1,410,505.43 ns |  7,333.002 ns |  6,859.294 ns |  0.68 |
| CreateBase2_2 | 1000000 | 1,324,482.77 ns |  9,017.775 ns |  8,435.233 ns |  0.63 |
| CreateBase2_3 | 1000000 | 1,186,853.08 ns |  9,464.615 ns |  8,390.135 ns |  0.57 |
| CreateBase2_4 | 1000000 | 1,054,904.45 ns |  7,688.972 ns |  7,192.269 ns |  0.51 |

| Method        | Count   | Mean            | Error         | StdDev        | Ratio | RatioSD |
|-------------- |-------- |----------------:|--------------:|--------------:|------:|--------:|
| Recursive     | 8       |        22.92 ns |      0.037 ns |      0.029 ns |  1.00 |    0.00 |
| CreateBase2   | 8       |        12.15 ns |      0.021 ns |      0.017 ns |  0.53 |    0.00 |
| CreateBase2_2 | 8       |        11.11 ns |      0.104 ns |      0.097 ns |  0.48 |    0.00 |
| CreateBase2_3 | 8       |        11.04 ns |      0.019 ns |      0.017 ns |  0.48 |    0.00 |
| CreateBase2_4 | 8       |        10.48 ns |      0.023 ns |      0.022 ns |  0.46 |    0.00 |
| CreateBase2_5 | 8       |        12.50 ns |      0.056 ns |      0.053 ns |  0.55 |    0.00 |
|               |         |                 |               |               |       |         |
| Recursive     | 64      |       105.30 ns |      0.106 ns |      0.089 ns |  1.00 |    0.00 |
| CreateBase2   | 64      |        70.28 ns |      0.095 ns |      0.089 ns |  0.67 |    0.00 |
| CreateBase2_2 | 64      |        65.38 ns |      0.121 ns |      0.101 ns |  0.62 |    0.00 |
| CreateBase2_3 | 64      |        56.97 ns |      1.010 ns |      0.944 ns |  0.54 |    0.01 |
| CreateBase2_4 | 64      |        43.14 ns |      0.052 ns |      0.049 ns |  0.41 |    0.00 |
| CreateBase2_5 | 64      |        43.15 ns |      0.041 ns |      0.036 ns |  0.41 |    0.00 |
|               |         |                 |               |               |       |         |
| Recursive     | 128     |       304.73 ns |      0.488 ns |      0.408 ns |  1.00 |    0.00 |
| CreateBase2   | 128     |       127.96 ns |      0.259 ns |      0.242 ns |  0.42 |    0.00 |
| CreateBase2_2 | 128     |       117.45 ns |      0.240 ns |      0.225 ns |  0.39 |    0.00 |
| CreateBase2_3 | 128     |       100.48 ns |      0.122 ns |      0.108 ns |  0.33 |    0.00 |
| CreateBase2_4 | 128     |        89.84 ns |      0.066 ns |      0.058 ns |  0.29 |    0.00 |
| CreateBase2_5 | 128     |        76.96 ns |      0.245 ns |      0.229 ns |  0.25 |    0.00 |
|               |         |                 |               |               |       |         |
| Recursive     | 256     |       408.88 ns |      0.768 ns |      0.681 ns |  1.00 |    0.00 |
| CreateBase2   | 256     |       243.50 ns |      0.448 ns |      0.374 ns |  0.60 |    0.00 |
| CreateBase2_2 | 256     |       221.04 ns |      0.570 ns |      0.533 ns |  0.54 |    0.00 |
| CreateBase2_3 | 256     |       186.37 ns |      0.272 ns |      0.213 ns |  0.46 |    0.00 |
| CreateBase2_4 | 256     |       168.76 ns |      0.253 ns |      0.236 ns |  0.41 |    0.00 |
| CreateBase2_5 | 256     |       145.12 ns |      0.568 ns |      0.474 ns |  0.35 |    0.00 |
|               |         |                 |               |               |       |         |
| Recursive     | 512     |     1,216.84 ns |      3.029 ns |      2.530 ns |  1.00 |    0.00 |
| CreateBase2   | 512     |       473.37 ns |      0.896 ns |      0.748 ns |  0.39 |    0.00 |
| CreateBase2_2 | 512     |       428.46 ns |      1.074 ns |      1.005 ns |  0.35 |    0.00 |
| CreateBase2_3 | 512     |       358.80 ns |      0.540 ns |      0.478 ns |  0.29 |    0.00 |
| CreateBase2_4 | 512     |       326.16 ns |      0.182 ns |      0.142 ns |  0.27 |    0.00 |
| CreateBase2_5 | 512     |       282.92 ns |      0.638 ns |      0.596 ns |  0.23 |    0.00 |
|               |         |                 |               |               |       |         |
| Recursive     | 1024    |     1,629.91 ns |      4.757 ns |      3.973 ns |  1.00 |    0.00 |
| CreateBase2   | 1024    |       939.35 ns |      1.406 ns |      1.097 ns |  0.58 |    0.00 |
| CreateBase2_2 | 1024    |       842.86 ns |      0.612 ns |      0.543 ns |  0.52 |    0.00 |
| CreateBase2_3 | 1024    |       704.57 ns |      1.261 ns |      1.118 ns |  0.43 |    0.00 |
| CreateBase2_4 | 1024    |       643.41 ns |      1.475 ns |      1.380 ns |  0.39 |    0.00 |
| CreateBase2_5 | 1024    |       552.41 ns |      0.729 ns |      0.682 ns |  0.34 |    0.00 |
|               |         |                 |               |               |       |         |
| Recursive     | 10000   |    20,963.22 ns |     33.009 ns |     30.877 ns |  1.00 |    0.00 |
| CreateBase2   | 10000   |     9,195.38 ns |     21.920 ns |     17.114 ns |  0.44 |    0.00 |
| CreateBase2_2 | 10000   |     8,295.45 ns |     16.173 ns |     15.128 ns |  0.40 |    0.00 |
| CreateBase2_3 | 10000   |     6,907.14 ns |      5.865 ns |      5.486 ns |  0.33 |    0.00 |
| CreateBase2_4 | 10000   |     5,926.67 ns |     17.036 ns |     15.935 ns |  0.28 |    0.00 |
| CreateBase2_5 | 10000   |     5,391.30 ns |      5.981 ns |      4.994 ns |  0.26 |    0.00 |
|               |         |                 |               |               |       |         |
| Recursive     | 50000   |   139,168.01 ns |    345.126 ns |    322.831 ns |  1.00 |    0.00 |
| CreateBase2   | 50000   |    91,880.42 ns |    225.100 ns |    210.559 ns |  0.66 |    0.00 |
| CreateBase2_2 | 50000   |    87,357.25 ns |    283.875 ns |    265.537 ns |  0.63 |    0.00 |
| CreateBase2_3 | 50000   |    81,176.92 ns |    512.826 ns |    479.698 ns |  0.58 |    0.00 |
| CreateBase2_4 | 50000   |    73,914.46 ns |    189.031 ns |    176.820 ns |  0.53 |    0.00 |
| CreateBase2_5 | 50000   |    72,997.93 ns |    257.921 ns |    241.259 ns |  0.52 |    0.00 |
|               |         |                 |               |               |       |         |
| Recursive     | 100000  |   308,107.54 ns |    624.410 ns |    487.498 ns |  1.00 |    0.00 |
| CreateBase2   | 100000  |   184,288.53 ns |    847.273 ns |    751.085 ns |  0.60 |    0.00 |
| CreateBase2_2 | 100000  |   175,259.18 ns |    511.869 ns |    453.758 ns |  0.57 |    0.00 |
| CreateBase2_3 | 100000  |   161,184.25 ns |    694.692 ns |    649.815 ns |  0.52 |    0.00 |
| CreateBase2_4 | 100000  |   148,497.42 ns |    442.441 ns |    392.212 ns |  0.48 |    0.00 |
| CreateBase2_5 | 100000  |   146,879.74 ns |    743.078 ns |    695.075 ns |  0.48 |    0.00 |
|               |         |                 |               |               |       |         |
| Recursive     | 500000  | 1,325,909.04 ns |  1,718.407 ns |  1,523.323 ns |  1.00 |    0.00 |
| CreateBase2   | 500000  |   663,234.19 ns | 12,979.358 ns | 12,140.900 ns |  0.50 |    0.01 |
| CreateBase2_2 | 500000  |   602,087.34 ns | 11,950.662 ns | 19,298.094 ns |  0.45 |    0.01 |
| CreateBase2_3 | 500000  |   496,547.15 ns |  9,499.116 ns | 21,246.136 ns |  0.37 |    0.02 |
| CreateBase2_4 | 500000  |   390,380.88 ns |  7,364.391 ns |  8,185.501 ns |  0.29 |    0.01 |
| CreateBase2_5 | 500000  |   377,213.93 ns |  7,534.858 ns |  9,253.484 ns |  0.28 |    0.01 |
|               |         |                 |               |               |       |         |
| Recursive     | 1000000 | 2,087,419.61 ns | 13,422.750 ns | 12,555.648 ns |  1.00 |    0.01 |
| CreateBase2   | 1000000 | 1,408,836.30 ns |  6,470.780 ns |  6,052.771 ns |  0.67 |    0.00 |
| CreateBase2_2 | 1000000 | 1,326,763.20 ns |  5,990.415 ns |  5,603.438 ns |  0.64 |    0.00 |
| CreateBase2_3 | 1000000 | 1,221,771.51 ns | 24,419.346 ns | 29,989.152 ns |  0.59 |    0.01 |
| CreateBase2_4 | 1000000 | 1,063,498.83 ns |  9,620.405 ns |  8,528.239 ns |  0.51 |    0.00 |
| CreateBase2_5 | 1000000 | 1,037,713.53 ns |  9,840.118 ns |  9,204.453 ns |  0.50 |    0.01 |
*/
