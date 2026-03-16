| Method        | Job        | MaxIterationCount | Count | Mean               | Error           | StdDev          | Gen0    | Gen1    | Gen2    | Allocated |
|-------------- |----------- |------------------ |------ |-------------------:|----------------:|----------------:|--------:|--------:|--------:|----------:|
| EytSet2_Add   | DefaultJob | Default           | 10000 | 182,408,320.000 ns | 263,302.2661 ns | 246,293.1032 ns |       - |       - |       - |  131408 B |
| EytSet2_Add   | DefaultJob | Default           | 1000  |   1,262,373.800 ns |     699.0146 ns |     619.6582 ns |  1.9531 |       - |       - |    8432 B |
| SortedSet_Add | DefaultJob | Default           | 10000 |     549,680.916 ns |   1,586.6496 ns |   1,238.7517 ns | 78.1250 | 38.0859 |       - |  400048 B |
| HashSet_Add   | Job-RUIMLP | 50                | 10000 |     135,066.703 ns |   1,091.1539 ns |     911.1629 ns | 95.2148 | 95.2148 | 95.2148 |  538656 B |
| SortedSet_Add | DefaultJob | Default           | 1000  |      41,001.870 ns |      73.2739 ns |      61.1870 ns |  9.5215 |  1.0376 |       - |   40048 B |
| HashSet_Add   | Job-RUIMLP | 50                | 1000  |       9,251.347 ns |      19.8883 ns |      24.4246 ns | 14.0076 |       - |       - |   58664 B |
| EytSet2_Add   | DefaultJob | Default           | 10    |         266.825 ns |       2.3930 ns |       1.8683 ns |  0.0534 |       - |       - |     224 B |
| SortedSet_Add | DefaultJob | Default           | 10    |         136.329 ns |       0.3363 ns |       0.3145 ns |  0.1070 |       - |       - |     448 B |
| HashSet_Add   | Job-RUIMLP | 50                | 10    |         124.997 ns |       0.6415 ns |       0.5687 ns |  0.1585 |       - |       - |     664 B |
| HashSet_Add   | Job-RUIMLP | 50                | 1     |          17.748 ns |       0.1625 ns |       0.1357 ns |  0.0401 |       - |       - |     168 B |
| EytSet2_Add   | DefaultJob | Default           | 1     |          14.762 ns |       0.0700 ns |       0.1130 ns |  0.0191 |       - |       - |      80 B |
| SortedSet_Add | DefaultJob | Default           | 1     |           9.361 ns |       0.0861 ns |       0.0763 ns |  0.0210 |       - |       - |      88 B |



| Method   | Count  | Mean            | Error        | StdDev       |
|--------- |------- |----------------:|-------------:|-------------:|
| Generic  | 10     |        53.93 ns |     0.223 ns |     0.197 ns |
| Int_Simd | 10     |        28.16 ns |     0.058 ns |     0.051 ns |
| Generic  | 1000   |    13,812.19 ns |   127.849 ns |   106.759 ns |
| Int_Simd | 1000   |     9,107.18 ns |     5.644 ns |     5.003 ns |
| Generic  | 10000  |   353,950.21 ns | 4,164.435 ns | 3,895.415 ns |
| Int_Simd | 10000  |   147,498.43 ns |    75.268 ns |    70.406 ns |
| Generic  | 100000 | 3,751,932.35 ns | 7,777.221 ns | 6,494.332 ns |
| Int_Simd | 100000 | 2,050,964.00 ns | 1,403.955 ns | 1,096.116 ns |

| Method   | Count  | Mean            | Error        | StdDev       |
|--------- |------- |----------------:|-------------:|-------------:|
| Generic  | 10     |        52.07 ns |     0.265 ns |     0.221 ns |
| Int_Simd | 10     |        28.44 ns |     0.087 ns |     0.077 ns |
| Generic  | 1000   |    19,240.52 ns |   101.537 ns |    94.978 ns |
| Int_Simd | 1000   |     9,108.44 ns |    10.895 ns |    10.191 ns |
| Generic  | 10000  |   343,905.06 ns | 2,314.067 ns | 2,164.580 ns |
| Int_Simd | 10000  |   147,369.40 ns |    69.511 ns |    58.045 ns |
| Generic  | 100000 | 3,747,311.56 ns | 6,654.502 ns | 6,224.625 ns |
| Int_Simd | 100000 | 2,050,667.91 ns | 1,430.994 ns | 1,194.944 ns |