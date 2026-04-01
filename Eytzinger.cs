using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;

if(false)
{
    for(var length = 1; length < 10_000; length ++)
    {
        var soredSource = Tests.GenerateSortedArray(length);

        var orig   = new int[length + 1];
        var orig_2 = new int[length + 1];
        var orig_3 = new int[length + 1];
        var orig_4 = new int[length + 1];
        var orig_5 = new int[length + 1];
        Eytzinger.CreateBase2<int>(ref soredSource[0], soredSource.Length, ref orig[0]);
        Eytzinger.CreateBase2_2<int>(ref soredSource[0], soredSource.Length, ref orig_2[0]);
        Eytzinger.CreateBase2_3<int>(ref soredSource[0], soredSource.Length, ref orig_3[0]);
        Eytzinger.CreateBase2_4<int>(ref soredSource[0], soredSource.Length, ref orig_4[0]);
        Eytzinger.CreateBase2_5<int>(ref soredSource[0], soredSource.Length, ref orig_5[0]);

        if( ! orig.AsSpan().SequenceEqual(orig_2))
        {
            Console.WriteLine(length);
        }

        if( ! orig.AsSpan().SequenceEqual(orig_3))
        {
            Console.WriteLine(length);
        }

        if( ! orig.AsSpan().SequenceEqual(orig_4))
        {
            Console.WriteLine(length);
        }

        if( ! orig.AsSpan().SequenceEqual(orig_5))
        {
            Console.WriteLine(length);
        }
    }

    return;
}

{
    Bench_Create.Run();
    return;
}

{
    var table = new EytTableAny<int, int>(basenum: 5);

    for(var i = 1; i < 100; i ++)
    {
        table.Add(i * 2, i * 4);
    }

    const int from = 98;
    var span = table.LowerBound(from * 2);

    var cursor = 0;
    for(var i = from; i < 100; i ++)
    {
        if(span[cursor] != i * 4)
        {
            Console.WriteLine("jhkflhjgkfl");
        }

        cursor++;
    }
}


if(false)
{
    const int length = 1_000;

    var rand = new Random(768594);

    var sortedSource = Tests.GenerateSortedArray(length);
    var list = new List<int>(sortedSource);
    
    var eytset = new EytSet5<int>();
    eytset._array = Eytzinger.CreateBase5<int>(sortedSource);
    eytset.Length = eytset._array.Length;
    eytset.Count  = list.Count;

    while(list.Count > 0)
    {
        var indexToRemove = rand.Next(0, list.Count);

        var removedItem = list[indexToRemove];

        list.RemoveAt(indexToRemove);
        
        eytset.Remove(removedItem, out _);

        var erray = Eytzinger.CreateBase5<int>(list);

        if(!erray.AsSpan().SequenceEqual( eytset._array.AsSpan(0, eytset.Count + 1) ))
        {
            Console.WriteLine("NOGGIJGOJF {0}, {1}", list.Count + 1, indexToRemove);
            eytset._array = erray;
        }
    }

    return;
}


if(false)
{
    const int maxlenght = 10_000;
    const int basenum = 4;

    for(var length = 1; length < maxlenght; length++)
    {
        var sortedsource = Tests.GenerateSortedArray(length);
        var erray = Eytzinger.CreateBase4(sortedsource);

        for(var i = 0; i < length; i++)
        {
            var destindex = Eytzinger.CalculateDestinationIndexInEytzingerArrayBase4(i, length);
            var revi = Eytzinger.ReverseBase4(destindex, length);

            var dest = Eytzinger.CalculateDestinationIndexInEytzingerArrayBase(basenum, i, length);
            var rev = Eytzinger.ReverseBase(basenum, destindex, length);

            if (erray[destindex] != i)
            {
                Console.WriteLine("FUCHGJFGHJFKJGGJHJHHJHJHJH");
            }

            if(revi != i)
            {
                Console.WriteLine("AAHGJG FYYYYCKKH");
            }


            if(dest != destindex || rev != revi)
            {

            }
        }
    }

    return;
}


{
    const int length = 10_000;
    const int basenum = 4;

    var rand = new Random(768594);

    var sortedSource = Tests.GenerateSortedArray(length);
    var list = new List<int>(sortedSource);
    
    var eytset = new EytSetAny<int>(basenum);
    eytset._array = Eytzinger.CreateBase<int>(basenum, sortedSource);
    eytset.Length = eytset._array.Length;
    eytset.Count  = list.Count;

    while(list.Count > 0)
    {
        var indexToRemove = rand.Next(0, list.Count);

        var removedItem = list[indexToRemove];

        list.RemoveAt(indexToRemove);
        
        eytset.Remove(removedItem, out _);

        var erray = Eytzinger.CreateBase<int>(basenum, list);

        if(!erray.AsSpan().SequenceEqual( eytset._array.AsSpan(0, eytset.Count + 1) ))
        {
            Console.WriteLine("NOGGIJGOJF {0}, {1}", list.Count + 1, indexToRemove);
            eytset._array = erray;
        }
    }

    return;
}


{
    const int maxlength = 1024;

    const int basenum = 4;

    for(var length = 1; length <= maxlength; length ++)
    {
        var erray = Eytzinger.CreateBase<int>(basenum, Tests.GenerateSortedArray(length));
        for(var i = 1; i < erray.Length; i ++) erray[i] *= 2;

        for (var i = -1; i < (length - 1) * 2; i++)
        {
            var index = Eytzinger.SearchBase(basenum, ref erray[0], erray.Length, i, Comparer<int>.Default, out var compared);


            if(i % 2 == 0)
            {
                if (compared != 0)
                {
                    Console.WriteLine("WHAAAATTTA");
                }
            }
            else
            {
                if(erray[index] != (i + 1))
                {
                    Console.WriteLine("FUUUUUCJGHJ");
                }
            }
        }
    }


    return;
}


{
    const int maxlegth = 1000;
    for(var length = 1; length <= maxlegth; length++)
    {
        var erray = Eytzinger.CreateBase4(Tests.GenerateSortedArray(length));
        var eytset = new EytSetAny<int>(basenum: 4);

        for(var i = 0; i < length; i ++)
        {
            eytset.Add(i, out _);
        }

        if(!erray.AsSpan().SequenceEqual( eytset._array.AsSpan(0, eytset.Count + 1) ))
        {
            Console.WriteLine("GHJGKLF");
        }
    }

    return;
}

{
    const int length = 10_000;

    var rand = new Random(768594);

    var sortedSource = Tests.GenerateSortedArray(length);
    var list = new List<int>(sortedSource);
    
    var eytset = new EytSet5<int>();
    eytset._array = Eytzinger.CreateBase5<int>(sortedSource);
    eytset.Length = eytset._array.Length;
    eytset.Count  = list.Count;

    while(list.Count > 0)
    {
        var indexToRemove = rand.Next(0, list.Count);

        var removedItem = list[indexToRemove];

        list.RemoveAt(indexToRemove);
        
        eytset.Remove(removedItem, out _);

        var erray = Eytzinger.CreateBase5<int>(list);

        if(!erray.AsSpan().SequenceEqual( eytset._array.AsSpan(0, eytset.Count + 1) ))
        {
            Console.WriteLine("NOGGIJGOJF {0}, {1}", list.Count + 1, indexToRemove);
            eytset._array = erray;
        }
    }

    return;
}

if(true)
{
    const int maxlegth = 1000;
    for(var length = 1; length <= maxlegth; length++)
    {
        var erray = Eytzinger.CreateBase5<int>(Tests.GenerateSortedArray(length));
        var eytset5 = new EytSet5<int>();

        for(var i = 0; i < length; i ++)
        {
            eytset5.Add(i, out _);
        }

        if(!erray.AsSpan().SequenceEqual( eytset5._array.AsSpan(0, eytset5.Count + 1) ))
        {
            Console.WriteLine("GHJGKLF");
        }
    }

    return;
}

{
    const int maxlength = 5000;

    for(var length = 1; length <= maxlength; length ++)
    {
        var erray = Eytzinger.CreateBase5<int>(Tests.GenerateSortedArray(length));
        for(var i = 1; i < erray.Length; i ++) erray[i] *= 2;

        for (var i = -1; i < (length - 1) * 2; i++)
        {
            var index = Eytzinger.SearchBase5<int>(ref erray[0], erray.Length, i, Comparer<int>.Default, out var compared);


            if(i % 2 == 0)
            {
                if (compared != 0)
                {
                    Console.WriteLine("WHAAAATTTA");
                }
            }
            else
            {
                if(erray[index] != (i + 1))
                {
                    _ = Eytzinger.SearchBase5<int>(ref erray[0], erray.Length, i, Comparer<int>.Default, out _);

                    Console.WriteLine("FUUUUUCJGHJ");
                }
            }
        }
    }


    return;
}

{
    const int maxlenght = 100;
    for(var length = 1; length < maxlenght; length++)
    {
        var erray = Eytzinger.CreateBase5<int>(Tests.GenerateSortedArray(length));

        for(var i = 0; i < length; i ++)
        {
            var index = Eytzinger.SearchBase5<int>(ref erray[0], erray.Length, i, Comparer<int>.Default, out var compared);

            if(compared != 0)
            {
                Console.WriteLine("WHAAAATTTA");
            }

            if (erray[index] != i)
            {
                Console.WriteLine("FUUUUUCJGHJ");
            }
        }
    }

    return;
}

{
    const int maxlenght = 1000;
    for(var length = 1; length < maxlenght; length++)
    {
        var sortedsource = Tests.GenerateSortedArray(length);
        var erray = Eytzinger.CreateBase5<int>(sortedsource);

        for(var i = 0; i < length; i++)
        {
            var destindex = Eytzinger.CalculateDestinationIndexInEytzingerArrayBase5(i, length);
            var revi = Eytzinger.ReverseBase5(destindex, length);

            if (erray[destindex] != i)
            {
                Console.WriteLine("FUCHGJFGHJFKJGGJHJHHJHJHJH");
            }

            if(revi != i)
            {
                Console.WriteLine("AAHGJG FYYYYCKKH");
            }
        }
    }

    return;
}


{
    const int maxlenght = 10_000;
    for(var length  = 0; length < maxlenght; length++)
    {
        var sortedsource = Tests.GenerateSortedArray(length);

        var correct = Eytzinger.Create<int>(sortedsource, n: 5);
        var erray   = Eytzinger.CreateBase5<int>(sortedsource);

        if(!correct.AsSpan().SequenceEqual( erray ))
        {
            Console.WriteLine("FUCKGHJFJGFFJGH");
        }
    }
    return;
}

{
    Experiments.CalculatingCoefficientForExtra(5);
    return;
}

{
    Tests.Run();
    return;
}

if (true)
{
    Bench4_Comparisons.Run();
    return;

    /*
    | Method  | Count  | Mean            | Error        | StdDev       || Method  | Count  | Mean            | Error         | StdDev        |
    |-------- |------- |----------------:|-------------:|-------------:||-------- |------- |----------------:|--------------:|--------------:|
    | Generic | 10     |        68.62 ns |     0.439 ns |     0.410 ns || Generic | 10     |        64.56 ns |      0.860 ns |      0.805 ns |
    | Generic | 1000   |    25,938.11 ns |   220.506 ns |   195.473 ns || Generic | 1000   |    20,886.07 ns |     63.344 ns |     56.152 ns |
    | Generic | 10000  |   366,334.25 ns | 1,534.160 ns | 1,359.993 ns || Generic | 10000  |   447,544.61 ns |  3,112.473 ns |  2,911.409 ns |
    | Generic | 100000 | 4,282,796.32 ns | 9,262.881 ns | 8,211.303 ns || Generic | 100000 | 4,910,103.33 ns | 34,298.303 ns | 32,082.654 ns |
     */
}

if (true)
{
    Experiments.EytzingerRangeOfArraysPrinter(args);
    return;
}

if (true)
{
    Bench4.Run();
    return;
}

if(false)
{
    Bench_Remove.Run();
    return;
}

if(false)
{
    Bench_Searh.Run();
    return;
}

if(false)
{
    Bench_Add.Run();
    return;
}

if(true)
{
    Tests.Run();
    return;
}

public sealed class EytTableAny<TKey, TValue>
{
    public int _basenum;

    public int Count;
    public int Length;

    public TKey[]       _keys;
    public List<TValue> _values;

    public IComparer<TKey> _comparer;

    public EytTableAny(int basenum)
    {
        _basenum = basenum;
        _keys = [];
        _values = [];
        _comparer = Comparer<TKey>.Default;
    }

    public Span<TValue> LowerBound(TKey key)
    {
        var indexFrom = Eytzinger.SearchBase<TKey>(_basenum, ref _keys[0], Count + 1, key, _comparer, out var compared);

        if(indexFrom > Count)
        {
            return [];
        }

        indexFrom = Math.Min(indexFrom, Count);

        var indexInSortedArray = Eytzinger.ReverseBase(_basenum, indexFrom, Count);
        var length = Count - indexInSortedArray;

        return CollectionsMarshal.AsSpan(_values).Slice(indexInSortedArray, length);
    }

    public void Add(TKey key, TValue v)
    {
        if (Length == 0) Grow(5);

        var destinationIndex = Eytzinger.SearchBase<TKey>(_basenum, ref _keys[0], Count + 1, key, _comparer, out var compared);
        var existed = compared == 0;

        if(existed) return;

        if(Count + 1 >= Length)
        {
            if(Grow(Count + 1) == 0)
            {
                // todo: add unable to grow err
                return;
            }
        }

        if (Count == 0)
        {
            Count ++;

            _keys[1] = key;
            _values.Add(v);

            return;
        }

        if(_comparer.Compare(key, _keys[destinationIndex]) > 0)
        {
            // calculating destination index as if the value would be at the end of imaginary sorted array
            destinationIndex = Eytzinger.CalculateDestinationIndexInEytzingerArrayBase(_basenum, Count, Count + 1);
        }

        var indexInSortedArray2 = Eytzinger.ReverseBase(_basenum, destinationIndex, Count + 1);
        _values.Insert(indexInSortedArray2, v);

        // note: source index as if it would be an index in sorted array,
        //       because we assume, that we adding new biggest value,
        //       then we assume we are at the end of the imaginable sorted array
        var prevLength  = Count;

        Count ++;

        var newLength   = Count;

        var valueToInsert = key;
        var resultIndex = (int)destinationIndex;

        do
        {
             Debug.Assert(destinationIndex <= newLength);

            var replaced = _keys[destinationIndex];
            _keys[destinationIndex] = valueToInsert;

            if (destinationIndex == newLength)
            {
                return;
            }

            // todo: find a way to avoid comparison in this loop
            var shiftIfSmallerThanDestination = 1;
            if(_comparer.Compare(valueToInsert, replaced) > 0)
            {
                shiftIfSmallerThanDestination = 0;
            }

            // todo: is replaced value always less than value being replaced by?
            //       if so it would allow avoid comparison
            // note: moving imaginary index
            Debug.Assert(_comparer.Compare(replaced, valueToInsert) != 0, "Correct search behaviour relys on lack of collisions");

            var indexInSortedArray = Eytzinger.ReverseBase(_basenum, destinationIndex, prevLength);
            indexInSortedArray    += shiftIfSmallerThanDestination;
            destinationIndex       = Eytzinger.CalculateDestinationIndexInEytzingerArrayBase(_basenum, indexInSortedArray, newLength);
            
            valueToInsert    = replaced;

        } while(true);
    }

    public int Grow(int minimalSize)
    {
        var minsizePower2 = 32 - BitOperations.LeadingZeroCount((uint)minimalSize);
        uint newLength    = 1u << minsizePower2;
        newLength         = Math.Min(newLength, (uint)Array.MaxLength);

        if (newLength > (uint)Array.MaxLength)
        {
            return 0;
        }

        var newKeys   = new TKey  [newLength];
        var newValues = new TValue[newLength];

        Length = (int)newLength;
        _keys  .AsSpan().CopyTo(newKeys  );
        _keys = newKeys;

        return Length;
    }
}

public sealed class EytSetAny<T>
{
    public int _basenum;

    public int Count;
    public int Length;

    public T[] _array;
    public IComparer<T> _comparer;

    public EytSetAny(int basenum, T[] array, IComparer<T> comparer)
    {
        _basenum  = basenum;
        _array    = array;
        _comparer = comparer;
    }

    public EytSetAny(int basenum) : this(basenum, [], Comparer<T>.Default) {}

    public EytSetAny() : this(8) { }

    public int Add(T value, out bool existed)
    {
        if (Length == 0) Grow(5);

        var destinationIndex = Eytzinger.SearchBase<T>(_basenum, ref _array[0], Count + 1, value, _comparer, out var compared);

        existed = compared == 0;
        if(existed) return (int)destinationIndex;

        if(Count + 1 >= Length)
        {
            if(Grow(Count + 1) == 0)
            {
                // todo: add unable to grow err
                return -1;
            }
        }

        if (Count == 0)
        {
            Count ++;

            _array[1] = value;
            return 1;
        }

        // note: the largest values, AFAIK due to calculation from searchPath always pointing at 3
        //       but actually bigger than the value at the position
        //       in other cases it can only reference to that index if it equals or less than
        //       because it's the way the algorithm works:
        //          it should point to position of closest item which is bigger than the value
        if(_comparer.Compare(value, _array[destinationIndex]) > 0)
        {
            // calculating destination index as if the value would be at the end of imaginary sorted array
            destinationIndex = Eytzinger.CalculateDestinationIndexInEytzingerArrayBase(_basenum, Count, Count + 1);
        }

        // note: source index as if it would be an index in sorted array,
        //       because we assume, that we adding new biggest value,
        //       then we assume we are at the end of the imaginable sorted array
        var prevLength  = Count;

        Count ++;

        var newLength   = Count;

        var valueToInsert = value;
        var resultIndex = (int)destinationIndex;

        // @Speed: 2 values before "extra" could be easily memmoved
        do
        {
             Debug.Assert(destinationIndex <= newLength);

            var replaced = _array[destinationIndex];
            _array[destinationIndex] = valueToInsert;

            if (destinationIndex == newLength)
            {
                return resultIndex;
            }

            // todo: find a way to avoid comparison in this loop
            var shiftIfSmallerThanDestination = 1;
            if(_comparer.Compare(valueToInsert, replaced) > 0)
            {
                shiftIfSmallerThanDestination = 0;
            }

            // todo: is replaced value always less than value being replaced by?
            //       if so it would allow avoid comparison
            // note: moving imaginary index
            Debug.Assert(_comparer.Compare(replaced, valueToInsert) != 0, "Correct search behaviour relys on lack of collisions");

            var indexInSortedArray = Eytzinger.ReverseBase(_basenum, destinationIndex, prevLength);
            indexInSortedArray    += shiftIfSmallerThanDestination;
            destinationIndex       = Eytzinger.CalculateDestinationIndexInEytzingerArrayBase(_basenum, indexInSortedArray, newLength);
            
            valueToInsert    = replaced;

        } while(true);
    }

    
    public int Grow(int minimalSize)
    {
        var minsizePower2 = 32 - BitOperations.LeadingZeroCount((uint)minimalSize);
        uint newLength    = 1u << minsizePower2;
        newLength         = Math.Min(newLength, (uint)Array.MaxLength);

        if (newLength > (uint)Array.MaxLength)
        {
            return 0;
        }

        var newArray = new T[newLength];

        Length = (int)newLength;
        _array.AsSpan().CopyTo(newArray);

        _array = newArray;

        return Length;
    }

    public bool Remove(T item, out int index)
    {
        index = -1;

        if(Count == 0) return false;

        var destinationIndex = Eytzinger.SearchBase<T>(_basenum, ref _array[0], Length, item, _comparer, out int compared);
        if(compared != 0) return false;

        index = destinationIndex;

        var placeInSortedArray = Eytzinger.ReverseBase(_basenum, destinationIndex, Count);

        Debug.Assert(placeInSortedArray <= Count);
        var direction = placeInSortedArray != Count ? 1 : -1;

        //if(false)
        {
            var maxDepth   = 1;
            int multiplier = 1;
            var balance    = _basenum;
            var length     = Count;
            for(; balance <= length; balance *= _basenum)
            {
                multiplier = multiplier * _basenum + 1;
                maxDepth ++;
            }

            var extraBefore = length - ((balance - 1) / _basenum);
            extraBefore     = (int)(extraBefore + (extraBefore * (long)multiplier / balance));

            // note: changing direction cause items after "extraBefore" going to take a place in highest levels
            if(placeInSortedArray >= extraBefore) direction = -1;
        }

        _array[destinationIndex] = default!;

        while(destinationIndex != Count)
        {
            placeInSortedArray += direction;
            int destinationIndex2 = Eytzinger.CalculateDestinationIndexInEytzingerArrayBase(_basenum, placeInSortedArray, Count);

            _array[destinationIndex]  = _array[destinationIndex2];
            _array[destinationIndex2] = default!;

            destinationIndex = destinationIndex2;
        }

        // TODO
        // @Speed: it seems like this would be much better in terms of performance
        //         cause this way we aren't writing to the same place twice in cases when we moving items (first for writing zeros, second to copy item)
        //_array[destinationIndex] = default;

        Count--;
        return true;
    }
}

public sealed class EytSet5<T>
{
    public int Count;
    public int Length;

    public T[] _array;
    public IComparer<T> _comparer;

    public EytSet5(int capacity)
    {
        if(capacity > 0)
        {
            _array = new T[capacity];
            Length = capacity;
        }
        else
        {
            _array = [];
        }

        _comparer = Comparer<T>.Default;
    }

    public EytSet5()
    {
        _array = [];
        _comparer = Comparer<T>.Default;
    }

    public int Add(T value, out bool existed)
    {
        if (Length == 0) Grow(5);

        var destinationIndex = Eytzinger.SearchBase5<T>(ref _array[0], Count + 1, value, _comparer, out var compared);

        existed = compared == 0;
        if(existed) return (int)destinationIndex;

        if(Count + 1 >= Length)
        {
            if(Grow(Count + 1) == 0)
            {
                // todo: add unable to grow err
                return -1;
            }
        }

        if (Count == 0)
        {
            Count ++;

            _array[1] = value;
            return 1;
        }

        // note: the largest values, AFAIK due to calculation from searchPath always pointing at 3
        //       but actually bigger than the value at the position
        //       in other cases it can only reference to that index if it equals or less than
        //       because it's the way the algorithm works:
        //          it should point to position of closest item which is bigger than the value
        if(_comparer.Compare(value, _array[destinationIndex]) > 0)
        {
            // calculating destination index as if the value would be at the end of imaginary sorted array
            destinationIndex = Eytzinger.CalculateDestinationIndexInEytzingerArrayBase5(Count, Count + 1);
        }

        // note: source index as if it would be an index in sorted array,
        //       because we assume, that we adding new biggest value,
        //       then we assume we are at the end of the imaginable sorted array
        var prevLength  = Count;

        Count ++;

        var newLength   = Count;

        var valueToInsert = value;
        var resultIndex = (int)destinationIndex;

        // @Speed: 2 values before "extra" could be easily memmoved
        do
        {
             Debug.Assert(destinationIndex <= newLength);

            var replaced = _array[destinationIndex];
            _array[destinationIndex] = valueToInsert;

            if (destinationIndex == newLength)
            {
                return resultIndex;
            }

            // todo: find a way to avoid comparison in this loop
            var shiftIfSmallerThanDestination = 1;
            if(_comparer.Compare(valueToInsert, replaced) > 0)
            {
                shiftIfSmallerThanDestination = 0;
            }

            // todo: is replaced value always less than value being replaced by?
            //       if so it would allow avoid comparison
            // note: moving imaginary index
            Debug.Assert(_comparer.Compare(replaced, valueToInsert) != 0, "Correct search behaviour relys on lack of collisions");

            var indexInSortedArray = Eytzinger.ReverseBase5(destinationIndex, prevLength);
            indexInSortedArray    += shiftIfSmallerThanDestination;
            destinationIndex       = Eytzinger.CalculateDestinationIndexInEytzingerArrayBase5(indexInSortedArray, newLength);
            
            valueToInsert    = replaced;

        } while(true);
    }

    
    public int Grow(int minimalSize)
    {
        var minsizePower2 = 32 - BitOperations.LeadingZeroCount((uint)minimalSize);
        uint newLength    = 1u << minsizePower2;
        newLength         = Math.Min(newLength, (uint)Array.MaxLength);

        if (newLength > (uint)Array.MaxLength)
        {
            return 0;
        }

        var newArray = new T[newLength];

        Length = (int)newLength;
        _array.AsSpan().CopyTo(newArray);

        _array = newArray;

        return Length;
    }

    public bool Remove(T item, out int index)
    {
        index = -1;

        if(Count == 0) return false;

        var destinationIndex = Eytzinger.SearchBase5<T>(ref _array[0], Length, item, _comparer, out int compared);
        if(compared != 0) return false;

        index = destinationIndex;

        var placeInSortedArray = Eytzinger.ReverseBase5(destinationIndex, Count);

        Debug.Assert(placeInSortedArray <= Count);
        var direction = placeInSortedArray != Count ? 1 : -1;

        //if(false)
        {
            const int basenum = 5;

            var maxDepth   = 1;
            int multiplier = 1;
            var balance    = basenum;
            var length     = Count;
            for(; balance <= length; balance *= basenum)
            {
                multiplier = multiplier * basenum + 1;
                maxDepth ++;
            }

            var extraBefore = length - ((balance - 1) / basenum);
            extraBefore     = (int)(extraBefore + (extraBefore * (long)multiplier / balance));

            // note: changing direction cause items after "extraBefore" going to take a place in highest levels
            if(placeInSortedArray >= extraBefore) direction = -1;
        }

        _array[destinationIndex] = default!;

        while(destinationIndex != Count)
        {
            placeInSortedArray += direction;
            int destinationIndex2 = Eytzinger.CalculateDestinationIndexInEytzingerArrayBase5(placeInSortedArray, Count);

            _array[destinationIndex]  = _array[destinationIndex2];
            _array[destinationIndex2] = default!;

            destinationIndex = destinationIndex2;
        }

        // TODO
        // @Speed: it seems like this would be much better in terms of performance
        //         cause this way we aren't writing to the same place twice in cases when we moving items (first for writing zeros, second to copy item)
        //_array[destinationIndex] = default;

        Count--;
        return true;
    }
}

public sealed class EytSet4<T>
{
    public int Count;
    public int Length;

    public T[] _array;
    public IComparer<T> _comparer;

    public EytSet4(int capacity)
    {
        if(capacity > 0)
        {
            _array = new T[capacity];
            Length = capacity;
        }
        else
        {
            _array = [];
        }

        _comparer = Comparer<T>.Default;
    }

    public EytSet4()
    {
        _array = [];
        _comparer = Comparer<T>.Default;
    }

    public void Add(IEnumerable<T> items)
    {
        foreach(var item in items)
        {
            Add(item, out _);
        }
    }

    // TODO
    // @Speed: initially compare to smallest and largest values, based on which more optimized path could be picked
    public int Add(T value, out bool existed)
    {
        if (Length == 0) Grow(4);

        var destinationIndex = Eytzinger.SearchBase4<T>(ref _array[0], Count + 1, value, _comparer, out var compared);

        existed = compared == 0;
        if(existed) return (int)destinationIndex;

        if(Count + 1 >= Length)
        {
            if(Grow(Count + 1) == 0)
            {
                // todo: add unable to grow err
                return -1;
            }
        }

        if (Count == 0)
        {
            Count ++;

            _array[1] = value;
            return 1;
        }

        // note: the largest values, AFAIK due to calculation from searchPath always pointing at 3
        //       but actually bigger than the value at the position
        //       in other cases it can only reference to that index if it equals or less than
        //       because it's the way the algorithm works:
        //          it should point to position of closest item which is bigger than the value
        if(_comparer.Compare(value, _array[destinationIndex]) > 0)
        {
            // calculating destination index as if the value would be at the end of imaginary sorted array
            destinationIndex = Eytzinger.CalculateDestinationIndexInEytzingerArrayBase4(Count, Count + 1);
        }

        // note: source index as if it would be an index in sorted array,
        //       because we assume, that we adding new biggest value,
        //       then we assume we are at the end of the imaginable sorted array
        var prevLength  = Count;

        Count ++;

        var newLength   = Count;

        var valueToInsert = value;
        var resultIndex = (int)destinationIndex;

        // @Speed: 2 values before "extra" could be easily memmoved
        do
        {
             Debug.Assert(destinationIndex <= newLength);

            var replaced = _array[destinationIndex];
            _array[destinationIndex] = valueToInsert;

            if (destinationIndex == newLength)
            {
                return resultIndex;
            }

            // todo: find a way to avoid comparison in this loop
            var shiftIfSmallerThanDestination = 1;
            if(_comparer.Compare(valueToInsert, replaced) > 0)
            {
                shiftIfSmallerThanDestination = 0;
            }

            // todo: is replaced value always less than value being replaced by?
            //       if so it would allow avoid comparison
            // note: moving imaginary index
            Debug.Assert(_comparer.Compare(replaced, valueToInsert) != 0, "Correct search behaviour relys on lack of collisions");

            var indexInSortedArray = Eytzinger.ReverseBase4(destinationIndex, prevLength);
            indexInSortedArray    += shiftIfSmallerThanDestination;
            destinationIndex       = Eytzinger.CalculateDestinationIndexInEytzingerArrayBase4(indexInSortedArray, newLength);
            
            valueToInsert    = replaced;

        } while(true);
    }

    public int Grow(int minimalSize)
    {
        var minsizePower2 = 32 - BitOperations.LeadingZeroCount((uint)minimalSize);
        uint newLength    = 1u << minsizePower2;
        newLength         = Math.Min(newLength, (uint)Array.MaxLength);

        if (newLength > (uint)Array.MaxLength)
        {
            return 0;
        }

        var newArray = new T[newLength];

        Length = (int)newLength;
        _array.AsSpan().CopyTo(newArray);

        _array = newArray;

        return Length;
    }

    public bool Remove(T item, out int index)
    {
        index = -1;

        if(Count == 0) return false;

        var destinationIndex = Eytzinger.SearchBase4<T>(ref _array[0], Length, item, _comparer, out int compared);
        if(compared != 0) return false;

        index = destinationIndex;

        var placeInSortedArray = Eytzinger.ReverseBase4(destinationIndex, Count);

        Debug.Assert(placeInSortedArray <= Count);
        var direction = placeInSortedArray != Count ? 1 : -1;

        //if(false)
        {
            const int multiplier = 0b01010101010101010101010101010101;

            var maxDepth = 32 - BitOperations.LeadingZeroCount((uint)Count);
            maxDepth = maxDepth + (maxDepth & 1);

            var balance = 1 << maxDepth;
            var extraBefore = Count - ((balance - 1) >> 2);
            extraBefore     = (int)(extraBefore + (((long)extraBefore * (multiplier >> (32 - maxDepth))) >> maxDepth));


            // note: changing direction cause items after "extraBefore" going to take a place in highest levels
            if(placeInSortedArray >= extraBefore) direction = -1;
        }

        _array[destinationIndex] = default!;

        while(destinationIndex != Count)
        {
            placeInSortedArray += direction;
            int destinationIndex2 = Eytzinger.CalculateDestinationIndexInEytzingerArrayBase4(placeInSortedArray, Count);

            _array[destinationIndex]  = _array[destinationIndex2];
            _array[destinationIndex2] = default!;

            destinationIndex = destinationIndex2;
        }

        // TODO
        // @Speed: it seems like this would be much better in terms of performance
        //         cause this way we aren't writing to the same place twice in cases when we moving items (first for writing zeros, second to copy item)
        //_array[destinationIndex] = default;

        Count--;
        return true;
    }
}

public static class Eytzinger
{
    public static int SearchBase<T>(int basenum, ref T array, int length, T comparand, IComparer<T> comparer, out int compared)
    {
        var maxDepth = 1;
        var balance  = basenum;
        for(; balance < length; balance *= basenum)
        {
            maxDepth ++;
        }

        var needsToShift = maxDepth - 1;

        var offset = 0;
        var topLayer = Math.Min(length, basenum);

        int index = 1;
        compared  = 1;

        for(; index < topLayer && compared > 0; index ++)
        {
            compared = comparer.Compare( comparand, Unsafe.Add(ref array, (nuint)index) );
            offset ++;
        }

        offset -= compared <= 0 ? 1 : 0;
        index  -= compared <= 0 ? 1 : 0;

        if (compared == 0)
        {
            return index;
        }

        index = (index * (basenum - 1)) + 1;

        var searchPath = offset + 1;

        int maxoffset = basenum - 2;

        while (index + maxoffset < length)
        {
            -- needsToShift;

            offset = 0;

            do
            {
                compared = comparer.Compare( comparand, Unsafe.Add(ref array, index + offset) );
                if(compared == 0) return index + offset;
                if(compared < 0) break;

                offset ++;
            }
            while (offset != (basenum - 1));

            searchPath = (searchPath       * basenum) + offset;

            index      = ((index + offset) * basenum) - offset;
        }

        offset = 0;
        for(; index + offset < length; offset ++)
        {
            compared = comparer.Compare(comparand, Unsafe.Add(ref array, index + offset));
            if (compared == 0) return index + offset;
            if (compared < 0) break;
        }

        if (compared == 0) return index + offset;

        if(needsToShift != 0)
        {
            searchPath = (searchPath * basenum);

            if (index + offset >= length)
            {
                searchPath += (basenum - 1);
            }
            else
            {
                searchPath += offset;
            }
        }

        var mask = balance / basenum;
        var completed = 1;

        var part = searchPath % mask;

        // note: Counting full chunks (chunks where all comparisons were in favor of comparand)
        //       this means that each chunk (which is separated from others via multiplication to basenum) gonna have value of basenum - 1 - the maximum amount of items in one chunk
        //       so if mod operation returns basenum - 1, then it's a full chunk which raises layer of the position
        //       therefore shift the position closer to the start via dividing by basenum as many times as "completed" chunks were sequentially presented
        while (part % basenum == (basenum - 1))
        {
            part      /= basenum;
            completed *= basenum;
        }

        var higherlayers = (searchPath - (mask - 1)) / (completed * basenum);
        var destination  = (searchPath / completed) - higherlayers;

        return destination;
    }

    public static int ReverseBase(int basenum, int placeInLayer, int length)
    {
        var maxDepth   = 1;
        int multiplier = 1;
        var balance    = basenum;
        for(; balance <= length; balance *= basenum)
        {
            multiplier = multiplier * basenum + 1;
            maxDepth ++;
        }

        var extra = length - ((balance - 1) / basenum);
        extra     = (int)(extra + (extra * (long)multiplier / balance));

        var layerStartDepth = 0;
        var layerStart      = 1;
        var placeInLayer2 = placeInLayer;

        for (; placeInLayer2 > 0; )
        {
            placeInLayer2   /= basenum;
            layerStartDepth += (placeInLayer2 > 0 ? 1 : 0);
        }

        for(var i = 0; i < layerStartDepth; i ++)
        {
            layerStart *= basenum;
        }

        var counterStartDepth = maxDepth - 1 - layerStartDepth;
            
        var layerOffset = placeInLayer - (layerStart - 1);

        var counter = (basenum * layerOffset / (basenum - 1) + ((basenum * layerOffset % (basenum - 1)) != 0 ? 1 : 0 ) - 1);
        for(var i = 0; i < counterStartDepth; i ++)
        {
            counter *= basenum;
        }

        var sourceIndex = counter - 1;
        if (counter > extra)
        {
            // note: & (~1) could be a problem
            //       counter = (sourceIndex & (~1)) + (sourceIndex - extra);
            sourceIndex = extra + ((counter - extra) / basenum);
        }

        return sourceIndex;
    }

    public static int CalculateDestinationIndexInEytzingerArrayBase(int basenum, int sourceIndex, int length)
    {
        var maxDepth   = 1;
        int multiplier = 1;
        var balance    = basenum;
        for(; balance <= length; balance *= basenum)
        {
            multiplier = multiplier * basenum + 1;
            maxDepth ++;
        }

        var extra = length - ((balance - 1) / basenum);
        extra     = (int)(extra + (extra * (long)multiplier / balance));

        int counter = 1 + sourceIndex;
        if(counter > extra)
        {
            counter = (extra - (extra % basenum)) + ((counter - extra) * basenum);
        }

        var counter2 = counter;

        var completedLayers = 0;
        while(counter2 > 0 && counter2 % basenum == 0)
        {
            completedLayers ++;
            counter2 /= basenum;
        }

        var overflowedAmount = counter2 / basenum;
        var writtenInLayer   = counter2 - overflowedAmount;

        var destinationLayer = maxDepth - completedLayers - 1;
        var destinaitonIndex = 1;

        for (var powerTime = 0; powerTime < destinationLayer; ++powerTime)
        {
            destinaitonIndex *= basenum;
        }

        destinaitonIndex -= 1;

        destinaitonIndex += writtenInLayer;

        return destinaitonIndex;
    }

    public static T[] CreateBase<T>(int basenum, List<T> sortedSource)
    {
        return CreateBase<T>(basenum, CollectionsMarshal.AsSpan(sortedSource) );
    }

    public static T[] CreateBase<T>(int basenum, ReadOnlySpan<T> sortedSource)
    {
        var result = new T[sortedSource.Length + 1];
        CreateBase(basenum, sortedSource, result);
        return result;
    }

    public static void CreateBase<T>(int basenum, ReadOnlySpan<T> sortedSource, Span<T> result)
    {
        var length = sortedSource.Length;

        var maxDepth   = 1;
        int multiplier = 1;
        var balance    = basenum;
        for(; balance <= length; balance *= basenum)
        {
            multiplier = multiplier * basenum + 1;
            maxDepth ++;
        }

        var extra = length - ((balance - 1) / basenum);
        extra     = (int)(extra + (extra * (long)multiplier / balance));

        int counter = 0;
        int increment = 1;

        for (int i = 0; i < length; i++)
        {
            if (i == extra)
            {
                increment = basenum;
                counter  -= counter % basenum;
            }

            counter += increment;

            var counter2 = counter;

            var completedLayers = 0;
            while(counter2 > 0 && counter2 % basenum == 0)
            {
                completedLayers ++;
                counter2 /= basenum;
            }

            var overflowedAmount = counter2 / basenum;
            var writtenInLayer   = counter2 - overflowedAmount;

            var destinationLayer = maxDepth - completedLayers - 1;
            var destinaitonIndex = 1;

            for (var powerTime = 0; powerTime < destinationLayer; ++powerTime)
            {
                destinaitonIndex *= basenum;
            }

            destinaitonIndex -= 1;

            destinaitonIndex += writtenInLayer;

            result[destinaitonIndex] = sortedSource[i];
        }
    }

    public static int SearchBase5<T>(ref T array, int length, T comparand, IComparer<T> comparer, out int compared)
    {
        const int basenum = 5;

        var maxDepth = 1;
        var balance  = basenum;
        for(; balance < length; balance *= basenum)
        {
            maxDepth ++;
        }

        var needsToShift = maxDepth - 1;

        var offset = 0;
        var topLayer = Math.Min(length, basenum);

        int index = 1;
        compared  = 1;

        for(; index < topLayer && compared > 0; index ++)
        {
            compared = comparer.Compare( comparand, Unsafe.Add(ref array, (nuint)index) );
            offset ++;
        }

        offset -= compared <= 0 ? 1 : 0;
        index  -= compared <= 0 ? 1 : 0;

        if (compared == 0)
        {
            return index;
        }

        index = (index * (basenum - 1)) + 1;

        var searchPath = offset + 1;

        const int maxoffset = basenum - 2;

        while (index + maxoffset < length)
        {
            -- needsToShift;

            offset = 0;

            do
            {
                compared = comparer.Compare( comparand, Unsafe.Add(ref array, index + offset) );
                if(compared == 0) return index + offset;
                if(compared < 0) break;

                offset ++;
            }
            while (offset != (basenum - 1));

            searchPath = (searchPath       * basenum) + offset;

            index      = ((index + offset) * basenum) - offset;
        }

        offset = 0;
        for(; index + offset < length; offset ++)
        {
            compared = comparer.Compare(comparand, Unsafe.Add(ref array, index + offset));
            if (compared == 0) return index + offset;
            if (compared < 0) break;
        }

        if (compared == 0) return index + offset;

        if(needsToShift != 0)
        {
            searchPath = (searchPath * basenum);

            if (index + offset >= length)
            {
                searchPath += (basenum - 1);
            }
            else
            {
                searchPath += offset;
            }
        }

        var mask = balance / basenum;
        var completed = 1;

        var part = searchPath % mask;

        // note: Counting full chunks (chunks where all comparisons were in favor of comparand)
        //       this means that each chunk (which is separated from others via multiplication to basenum) gonna have value of basenum - 1 - the maximum amount of items in one chunk
        //       so if mod operation returns basenum - 1, then it's a full chunk which raises layer of the position
        //       therefore shift the position closer to the start via dividing by basenum as many times as "completed" chunks were sequentially presented
        while (part % basenum == (basenum - 1))
        {
            part      /= basenum;
            completed *= basenum;
        }

        var higherlayers = (searchPath - (mask - 1)) / (completed * basenum);
        var destination  = (searchPath / completed) - higherlayers;

        return destination;
    }

    public static int ReverseBase5(int placeInLayer, int length)
    {
        const int basenum = 5;

        var maxDepth   = 1;
        int multiplier = 1;
        var balance    = basenum;
        for(; balance <= length; balance *= basenum)
        {
            multiplier = multiplier * basenum + 1;
            maxDepth ++;
        }

        var extra = length - ((balance - 1) / basenum);
        extra     = (int)(extra + (extra * (long)multiplier / balance));

        var layerStartDepth = 0;
        var layerStart      = 1;
        var placeInLayer2 = placeInLayer;

        for (; placeInLayer2 > 0; )
        {
            placeInLayer2   /= basenum;
            layerStartDepth += (placeInLayer2 > 0 ? 1 : 0);
        }

        for(var i = 0; i < layerStartDepth; i ++)
        {
            layerStart *= basenum;
        }

        var counterStartDepth = maxDepth - 1 - layerStartDepth;
            
        var layerOffset = placeInLayer - (layerStart - 1);

        var counter = (basenum * layerOffset / (basenum - 1) + ((basenum * layerOffset % (basenum - 1)) != 0 ? 1 : 0 ) - 1);
        for(var i = 0; i < counterStartDepth; i ++)
        {
            counter *= basenum;
        }

        var sourceIndex = counter - 1;
        if (counter > extra)
        {
            // note: & (~1) could be a problem
            //       counter = (sourceIndex & (~1)) + (sourceIndex - extra);
            sourceIndex = extra + ((counter - extra) / basenum);
        }

        return sourceIndex;
    }

    public static int CalculateDestinationIndexInEytzingerArrayBase5(int sourceIndex, int length)
    {
        const int basenum = 5;

        var maxDepth   = 1;
        int multiplier = 1;
        var balance    = basenum;
        for(; balance <= length; balance *= basenum)
        {
            multiplier = multiplier * basenum + 1;
            maxDepth ++;
        }

        var extra = length - ((balance - 1) / basenum);
        extra     = (int)(extra + (extra * (long)multiplier / balance));

        int counter = 1 + sourceIndex;
        if(counter > extra)
        {
            counter = (extra - (extra % basenum)) + ((counter - extra) * basenum);
        }

        var counter2 = counter;

        var completedLayers = 0;
        while(counter2 > 0 && counter2 % basenum == 0)
        {
            completedLayers ++;
            counter2 /= basenum;
        }

        var overflowedAmount = counter2 / basenum;
        var writtenInLayer   = counter2 - overflowedAmount;

        var destinationLayer = maxDepth - completedLayers - 1;
        var destinaitonIndex = 1;

        for (var powerTime = 0; powerTime < destinationLayer; ++powerTime)
        {
            destinaitonIndex *= basenum;
        }

        destinaitonIndex -= 1;

        destinaitonIndex += writtenInLayer;

        return destinaitonIndex;
    }

    public static T[] CreateBase5<T>(List<T> sortedSource)
    {
        return CreateBase5<T>( CollectionsMarshal.AsSpan(sortedSource) );
    }

    public static T[] CreateBase5<T>(ReadOnlySpan<T> sortedSource)
    {
        var result = new T[sortedSource.Length + 1];
        CreateBase5(sortedSource, result);
        return result;
    }

    public static void CreateBase5<T>(ReadOnlySpan<T> sortedSource, Span<T> result)
    {
        var length = sortedSource.Length;

        const int basenum = 5;

        var maxDepth   = 1;
        int multiplier = 1;
        var balance    = basenum;
        for(; balance <= length; balance *= basenum)
        {
            multiplier = multiplier * basenum + 1;
            maxDepth ++;
        }

        var extra = length - ((balance - 1) / basenum);
        extra     = (int)(extra + (extra * (long)multiplier / balance));

        int counter = 0;
        int increment = 1;

        // @Speed: huge performance boost may be achieved via unrolling the loop for 4 values that going to be written directly one after another and special handling for the 5th one
        for (int i = 0; i < length; i++)
        {
            if (i == extra)
            {
                increment = basenum;
                counter  -= counter % basenum;
            }

            counter += increment;

            var counter2 = counter;

            var completedLayers = 0;
            while(counter2 > 0 && counter2 % basenum == 0)
            {
                completedLayers ++;
                counter2 /= basenum;
            }

            var overflowedAmount = counter2 / basenum;
            var writtenInLayer   = counter2 - overflowedAmount;

            var destinationLayer = maxDepth - completedLayers - 1;
            var destinaitonIndex = 1;

            for (var powerTime = 0; powerTime < destinationLayer; ++powerTime)
            {
                destinaitonIndex *= basenum;
            }

            destinaitonIndex -= 1;

            destinaitonIndex += writtenInLayer;

            result[destinaitonIndex] = sortedSource[i];
        }
    }


    public static T[] CreateBase2<T>(List<T> sortedSource)
    {
        ReadOnlySpan<T> sourceSpan = CollectionsMarshal.AsSpan(sortedSource);
        return CreateBase2(sourceSpan);
    }

    public static T[] CreateBase2<T>(ReadOnlySpan<T> sortedSource)
    {
        var result = new T[sortedSource.Length + 1];
        CreateBase2(sortedSource, result.AsSpan());

        return result;
    }

    public static void CreateBase2<T>(ReadOnlySpan<T> sortedSource, Span<T> result)
    {
        ref var sourceReference      = ref MemoryMarshal.GetReference(sortedSource);
        ref var destinationReference = ref MemoryMarshal.GetReference(result);
        CreateBase2(ref sourceReference, sortedSource.Length, ref destinationReference);
    }


    public static int CalculateDestinationIndexInEytzingerArrayBase4(int sourceIndex, int length)
    {
        const int multiplier = 0b01010101010101010101010101010101;

        var maxDepth = 32 - BitOperations.LeadingZeroCount((uint)length);
        maxDepth = maxDepth + (maxDepth & 1);

        var balance = 1 << maxDepth;
        var extra = length - ((balance - 1) >> 2);
        extra     = (int)(extra + (((long)extra * (multiplier >> (32 - maxDepth))) >> maxDepth));

        int counter = 1 + sourceIndex;
        if(counter > extra)
        {
            counter = (extra & (~3)) + ((counter - extra) << 2);
        }

        int completedLayers = BitOperations.TrailingZeroCount(counter);
        completedLayers -= completedLayers & 1;

        int layerStart = 1 << (maxDepth - 2 - completedLayers);
        int placeInLayer = (layerStart - 1) + ((counter >> completedLayers) - (counter >> (completedLayers + 2)));

        return placeInLayer;
    }

    public static bool IsDivisibleBy3(uint x)
    {
        return x * 0xAAAAAAABu <= 0x55555555u;
    }

    public static int[] CreateBase4(ReadOnlySpan<int> sortedSource)
    {
        var result = new int[sortedSource.Length + 1];

        CreateBase4(sortedSource, result.AsSpan());

        return result;
    }

    public static int SearchBase4<T>(ReadOnlySpan<T> array, T comparand, out int compared)
    {
        return SearchBase4<T>(
            array    : ref MemoryMarshal.GetReference(array),
            length   : array.Length,
            comparand: comparand,
            comparer : Comparer<T>.Default,
            compared : out compared
        );
    }

    public static int SearchBase4<T>(ref T array, int length, T comparand, IComparer<T> comparer, out int compared)
    {
        var maxDepth = 32 - BitOperations.LeadingZeroCount((uint)length);
        maxDepth = maxDepth + (maxDepth & 1);

        var needsToShift = maxDepth - 2;

        compared = 1;

        var offset = 0;
        var topLayer = Math.Min(length, 4);

        int index = 1;

        for(; index < topLayer && compared > 0; index ++)
        {
            compared = comparer.Compare( comparand, Unsafe.Add(ref array, (nuint)index) );
            offset ++;
        }

        offset -= compared <= 0 ? 1 : 0;
        index  -= compared <= 0 ? 1 : 0;

        if (compared == 0)
        {
            return index;
        }

        index = (index * 3) + 1;

        var searchPath = offset + 1;

        while (index + 2 < length)
        {
            needsToShift -= 2;

            offset = 0;

            // may be store sub Eytzinger arrays of base 2 in each "node"?

            // compared to local binary search
            // slower a little bit before ~5k +- 2k, but much faster at larger arrays
            compared = comparer.Compare( comparand, Unsafe.Add(ref array, index) );
            if(compared == 0) return index;
            if(compared <  0) goto NextStep;

            offset ++;

            compared = comparer.Compare( comparand, Unsafe.Add(ref array, index + offset) );
            if(compared == 0) return index + offset;
            if(compared <  0) goto NextStep;

            offset ++;

            compared = comparer.Compare( comparand, Unsafe.Add(ref array, index + offset) );
            if(compared == 0) return index + offset;
            if(compared <  0) goto NextStep;

            offset ++;

        NextStep:

            searchPath = (searchPath << 2) + offset;

            //index = (index + offset) * 4 - offset;
            index = ((index + offset) << 2) - offset;
        }

        offset = 0;
        for(; index + offset < length; offset ++)
        {
            compared = comparer.Compare(comparand, Unsafe.Add(ref array, index + offset));
            if (compared <= 0) break;
        }

        if (compared == 0) return index + offset;

        if(needsToShift != 0)
        {
            searchPath <<= 2;

            if (index + offset >= length)
            {
                searchPath += 3;
            }
            else
            {
                searchPath += offset;
            }
        }

        var mask = (1 << (maxDepth - 2)) - 1;

        var completed = BitOperations.TrailingZeroCount(~(searchPath & mask));
        completed    -= completed & 1;

        var countTopLayers = (searchPath - mask) >> (2 + completed);
        var destination    = (searchPath >> completed) - countTopLayers;

        return destination;
    }

    public static int SearchBase4LLL<T>(ref T array, int length, T comparand, IComparer<T> comparer)
    {
        var compared = 1;

        var offset = 0;
        var topLayer = Math.Min(length, 4);

        int index = 1;

        for(; index < topLayer && compared > 0; index ++)
        {
            compared = comparer.Compare( comparand, Unsafe.Add(ref array, (nuint)index) );
            offset ++;
        }

        index  -= compared <= 0 ? 1 : 0;

        if (compared == 0)
        {
            return index;
        }

        index = (index * 3) + 1;

        if(index + 2 < length)
        {
            do
            {
                offset = 0;

                // may be store sub Eytzinger arrays of base 2 in each "node"?

                // compared to local binary search
                // slower a little bit before ~5k +- 2k, but much faster at larger arrays
                compared = comparer.Compare( comparand, Unsafe.Add(ref array, index) );
                if(compared == 0) return index;
                if(compared <  0) goto NextStep;

                offset ++;

                compared = comparer.Compare( comparand, Unsafe.Add(ref array, index + offset) );
                if(compared == 0) return index + offset;
                if(compared <  0) goto NextStep;

                offset ++;

                compared = comparer.Compare( comparand, Unsafe.Add(ref array, index + offset) );
                if(compared == 0) return index + offset;
                if(compared <  0) goto NextStep;

                offset ++;

            NextStep:

                //index = (index + offset) * 4 - offset;
                index = ((index + offset) << 2) - offset;

            } while (index + 2 < length);

            if (index < length)
            {
                offset = 0;
                for (; index + offset < length; offset++)
                {
                    compared = comparer.Compare(comparand, Unsafe.Add(ref array, index + offset));
                    if (compared == 0) return index + offset;
                    if (compared < 0) break;
                }
            }

            return -1;
        }

        offset = 0;
        for(; index < length; offset ++)
        {
            compared = comparer.Compare(comparand, Unsafe.Add(ref array, index + offset));
            if (compared == 0) return index + offset;
            if (compared < 0) break;
        }

        return -1;
    }

    public static int SearchBase4(ReadOnlySpan<int> array, int comparand)
    {
        return SearchBase4(
            array    : ref MemoryMarshal.GetReference(array),
            length   : array.Length,
            comparand: comparand
        );
    }

    public static int SearchBase4(ref int array, int length, int comparand)
    {
        var index = 1;

        if (length >= 3) goto Three;
        if (length == 2) goto Two;
        if (length == 1) goto One;
        return -1;

    Three:
        index += comparand > Unsafe.Add(ref array, (nuint)3) ? 1 : 0;

    Two:
        index += comparand > Unsafe.Add(ref array, (nuint)2) ? 1 : 0;

    One:
        index += comparand > Unsafe.Add(ref array, (nuint)1) ? 1 : 0;

        if (comparand == Unsafe.Add(ref array, index))
        {
            return index;
        }

        var newindex = (index * 3) + 1;
        index = newindex;

        var comparandVec = Vector128.Create(comparand);

        while (index + 4 < length)
        {
            var data     = Vector128.LoadUnsafe(ref Unsafe.Add(ref array, index));
            var compared = Vector128.GreaterThan(comparandVec, data);

            var msb = Vector128.ExtractMostSignificantBits(compared);

            const uint mask = ((1 << 3) - 1);

            var childOffset = 32 - BitOperations.LeadingZeroCount(msb & mask);

            if (Unsafe.Add(ref array, index + childOffset) == comparand)
            {
                return index + childOffset;
            }

            index = (index + childOffset) * 4 - childOffset;
            //index = ((childOffset << 1) + childOffset) + (index << 2);
        }

        while (index < length)
        {
            if (Unsafe.Add(ref array, index) == comparand)
            {
                return index;
            }

            index++;
        }

        return -1;
    }

    public static void CreateBase4(ReadOnlySpan<int> sortedSource, Span<int> result)
    {
        var length = sortedSource.Length;

        const int multiplier = 0b01010101010101010101010101010101;

        var maxDepth = 32 - BitOperations.LeadingZeroCount((uint)length);
        maxDepth = maxDepth + (maxDepth & 1);

        var balance = 1 << (maxDepth);
        var extra = length - ((balance - 1) >> 2);
        extra     = (int)(extra + (((long)extra * (multiplier >> (32 - maxDepth))) >> maxDepth));

        int counter = 0;
        int increment = 1;

        for (int i = 0; i < length; i++)
        {
            if (i == extra)
            {
                increment = 4;
                counter   = counter & (~3);
            }

            counter += increment;

            int completedLayers = BitOperations.TrailingZeroCount(counter);
            completedLayers -= completedLayers & 1;

            int layerStart   = 1 << (maxDepth - 2 - completedLayers);
            int placeInLayer = (layerStart - 1) + ((counter >> completedLayers) - (counter >> (completedLayers + 2)));

            result[placeInLayer] = sortedSource[i];
        }
    }

    public static void CreateBase2<T>(ref T sortedSource, nint length, ref T result)
    {
        int maxDepth = unchecked(32 - BitOperations.LeadingZeroCount((uint)length));
        int topllvl  = (maxDepth - 1);

        nint extra = length + length - ((1 << maxDepth) - 1);

        nint counter = 0;

        nint increment = 1;

        for (nint i = 0; i < length; i++)
        {
            if (i == extra)
            {
                increment = 2;
                counter   = counter & (~1);
            }

            counter += increment;

            int completedLayers = BitOperations.TrailingZeroCount(counter);

            nint layerStart   = 1 << (topllvl - completedLayers);
            nint placeInLayer = layerStart + (counter >> (completedLayers + 1));

            Unsafe.Add(ref result, placeInLayer) = Unsafe.Add(ref sortedSource, i);
        }
    }

    public static void CreateBase2_2<T>(ref T sortedSource, nint length, ref T result)
    {
        int maxDepth = unchecked(32 - BitOperations.LeadingZeroCount((uint)length));
        int topllvl  = (maxDepth - 1);

        nint extra = length + length - ((1 << maxDepth) - 1);

        nint counter = 0;

        nint i = 0;
        for (; i < extra; i++)
        {
            counter ++;

            int completedLayers = BitOperations.TrailingZeroCount(counter);

            nint layerStart   = 1 << (topllvl - completedLayers);
            nint placeInLayer = layerStart + (counter >> (completedLayers + 1));

            Unsafe.Add(ref result, placeInLayer) = Unsafe.Add(ref sortedSource, i);
        }

        counter   = counter & (~1);

        for (; i < length; i++)
        {
            counter += 2;

            int completedLayers = BitOperations.TrailingZeroCount(counter);

            nint layerStart   = 1 << (topllvl - completedLayers);
            nint placeInLayer = layerStart + (counter >> (completedLayers + 1));

            Unsafe.Add(ref result, placeInLayer) = Unsafe.Add(ref sortedSource, i);
        }
    }

    public static void CreateBase2_3<T>(ref T sortedSource, nint length, ref T result)
    {
        int maxDepth = unchecked(32 - BitOperations.LeadingZeroCount((uint)length));

        int topllvl  = (maxDepth - 1);
        var bottomStart = 1 << topllvl;

        nint extra = length + length - ((1 << maxDepth) - 1);

        nint counter = 0;

        nint i = 0;

        var extraBound = extra & (~1);

        for (; i < extraBound; )
        {
            {
                nint placeInBottomLayer = bottomStart + (counter >> 1);
                Unsafe.Add(ref result, placeInBottomLayer) = Unsafe.Add(ref sortedSource, i++);
            }

            counter += 2;

            {
                int completedLayers = BitOperations.TrailingZeroCount(counter);

                nint layerStart   = 1 << (topllvl - completedLayers);
                nint placeInLayer = layerStart + (counter >> (completedLayers + 1));

                Unsafe.Add(ref result, placeInLayer) = Unsafe.Add(ref sortedSource, i++);
            }
        }

        if((extra & 1) != 0)
        {
            counter ++;

            nint placeInBottomLayer = bottomStart + (counter >> 1);
            Unsafe.Add(ref result, placeInBottomLayer) = Unsafe.Add(ref sortedSource, i);

            i ++;

        }

        counter &= ~1;

        if(i < length - 1)
        {
            var completedLayers = BitOperations.TrailingZeroCount(counter + 2);
            if(completedLayers == 1)
            {
                counter += 2;

                nint layerStart   = 1 << (topllvl - completedLayers);
                nint placeInLayer = layerStart + (counter >> (completedLayers + 1));

                Unsafe.Add(ref result, placeInLayer) = Unsafe.Add(ref sortedSource, i++);
            }
        }

        var lengthBounded = length - ( (length & 1) ^ (i & 1) );

        bottomStart >>= 1;
        for (; i < lengthBounded; )
        {
            counter += 2;

            int completedLayers = BitOperations.TrailingZeroCount(counter);
            {
                nint layerStart = 1 << (topllvl - completedLayers);
                nint placeInLayer = layerStart + (counter >> (completedLayers + 1));

                Unsafe.Add(ref result, placeInLayer) = Unsafe.Add(ref sortedSource, i++);
            }

            counter += 2;
            {
                nint placeInLayer = bottomStart + (counter >> 2);
                Unsafe.Add(ref result, placeInLayer) = Unsafe.Add(ref sortedSource, i++);
            }
        }

        if(i < length)
        {
            counter += 2;

            int completedLayers = BitOperations.TrailingZeroCount(counter);
            nint layerStart   = 1 << (topllvl - completedLayers);
            nint placeInLayer = layerStart + (counter >> (completedLayers + 1));

            Unsafe.Add(ref result, placeInLayer) = Unsafe.Add(ref sortedSource, i++);
        }
    }

    public static void CreateBase2_4<T>(ref T sortedSource, nint length, ref T result)
    {
        int maxDepth = unchecked(32 - BitOperations.LeadingZeroCount((uint)length));

        int topllvl  = (maxDepth - 1);
        var bottomStart = 1 << topllvl;

        nint extra = length + length - ((1 << maxDepth) - 1);

        nint counter = 0;

        nint i = 0;

        var extraBound = extra & (~3);

        while(i < extraBound)
        {
            nint placeInBottomLayer = bottomStart + (counter >> 1);

            {
                Unsafe.Add(ref result, placeInBottomLayer) = Unsafe.Add(ref sortedSource, i ++);
            }

            {
                nint placeInLayer = (bottomStart >> 1) + (counter >> 2);
                Unsafe.Add(ref result, placeInLayer) = Unsafe.Add(ref sortedSource, i ++);
            }

            {
                Unsafe.Add(ref result, placeInBottomLayer + 1) = Unsafe.Add(ref sortedSource, i ++);
            }

            counter += 4;

            {
                int completedLayers = BitOperations.TrailingZeroCount(counter);

                nint layerStart   = 1 << (topllvl - completedLayers);
                nint placeInLayer = layerStart + (counter >> (completedLayers + 1));

                Unsafe.Add(ref result, placeInLayer) = Unsafe.Add(ref sortedSource, i ++);
            }
        }

        {
            var extraRemainder = (extra & 3);
            nint placeInBottomLayer = bottomStart + (counter >> 1) + (counter & 1);

            if (extraRemainder == 0) goto Exit;
            if (extraRemainder == 1) goto If1;
            if (extraRemainder == 2) goto If2;

            {
                counter ++;
                Unsafe.Add(ref result, placeInBottomLayer++) = Unsafe.Add(ref sortedSource, i ++);
            }

        If2:
            {
                counter ++;
                Unsafe.Add(ref result, (bottomStart >> 1) + (counter >> 2)) = Unsafe.Add(ref sortedSource, i ++);
            }

        If1:
            {
                counter ++;
                Unsafe.Add(ref result, placeInBottomLayer) = Unsafe.Add(ref sortedSource, i ++);
            }

        Exit: ;
        }

        counter &= ~1;

        bottomStart >>= 1;

        if(i < length - 3)
        {
            const int mask = 7;

            var masked = mask & (counter + 2);

            if (masked == 0) goto Exit;
            if (masked == 6) goto Step1;
            if (masked == 4) goto Step2;

            {
                counter += 2;

                nint placeInLayer = bottomStart + (counter >> 2);
                Unsafe.Add(ref result, placeInLayer) = Unsafe.Add(ref sortedSource, i++);
            }

        Step2:
            {
                counter += 2;

                nint placeInLayer = (bottomStart >> 1) + (counter >> 3);
                Unsafe.Add(ref result, placeInLayer) = Unsafe.Add(ref sortedSource, i++);
            }

        Step1:
            {
                counter += 2;

                nint placeInLayer = bottomStart + (counter >> 2);
                Unsafe.Add(ref result, placeInLayer) = Unsafe.Add(ref sortedSource, i++);
            }

        Exit:;
        }

        while(i + 3 < length)
        {
            counter += 2;

            int completedLayers = BitOperations.TrailingZeroCount(counter);
            {
                nint layerStart = 1 << (topllvl - completedLayers);
                nint placeInLayer = layerStart + (counter >> (completedLayers + 1));

                Unsafe.Add(ref result, placeInLayer) = Unsafe.Add(ref sortedSource, i++);
            }

            counter += 2;
            {
                nint placeInLayer = bottomStart + (counter >> 2);
                Unsafe.Add(ref result, placeInLayer) = Unsafe.Add(ref sortedSource, i++);
            }

            counter += 2;
            {
                nint placeInLayer = (bottomStart >> 1) + (counter >> 3);
                Unsafe.Add(ref result, placeInLayer) = Unsafe.Add(ref sortedSource, i++);
            }

            counter += 2;
            {
                nint placeInLayer = bottomStart + (counter >> 2);
                Unsafe.Add(ref result, placeInLayer) = Unsafe.Add(ref sortedSource, i++);
            }
        }

        while(i < length)
        {
            counter += 2;

            int completedLayers = BitOperations.TrailingZeroCount(counter);
            nint layerStart   = 1 << (topllvl - completedLayers);
            nint placeInLayer = layerStart + (counter >> (completedLayers + 1));

            Unsafe.Add(ref result, placeInLayer) = Unsafe.Add(ref sortedSource, i++);
        }
    }

    public static void CreateBase2_5<T>(ref T sortedSource, nint length, ref T result)
    {
        int maxDepth = unchecked(32 - BitOperations.LeadingZeroCount((uint)length));

        int topllvl  = (maxDepth - 1);
        var bottomStart = 1 << topllvl;

        nint extra = length + length - ((1 << maxDepth) - 1);

        nint counter = 0;

        nint i = 0;

        var extraBound = extra & (~7);

        while (i < extraBound)
        {
            nint placeInBottomLayer = bottomStart + (counter >> 1);

            {
                Unsafe.Add(ref result, placeInBottomLayer ++) = Unsafe.Add(ref sortedSource, i ++);
            }

            counter += 2;

            {
                // 2
                {
                    nint placeInLayer = (bottomStart >> 1) + (counter >> 2);
                    Unsafe.Add(ref result, placeInLayer) = Unsafe.Add(ref sortedSource, i ++);
                }
            }

            {
                Unsafe.Add(ref result, placeInBottomLayer ++) = Unsafe.Add(ref sortedSource, i ++);
            }

            counter += 2;

            {
                // 4
                {
                    {
                        nint placeInLayer = (bottomStart >> 2) + (counter >> 3);
                        Unsafe.Add(ref result, placeInLayer) = Unsafe.Add(ref sortedSource, i ++);
                    }
                }
            }

            {
                Unsafe.Add(ref result, placeInBottomLayer ++) = Unsafe.Add(ref sortedSource, i ++);
            }

            counter += 2;

            {
                // 2
                {
                    nint placeInLayer = (bottomStart >> 1) + (counter >> 2);
                    Unsafe.Add(ref result, placeInLayer) = Unsafe.Add(ref sortedSource, i ++);
                }
            }

            {
                Unsafe.Add(ref result, placeInBottomLayer ++) = Unsafe.Add(ref sortedSource, i ++);
            }

            counter += 2;

            {
                int completedLayers = BitOperations.TrailingZeroCount(counter);

                nint layerStart   = 1 << (topllvl - completedLayers);
                nint placeInLayer = layerStart + (counter >> (completedLayers + 1));

                Unsafe.Add(ref result, placeInLayer) = Unsafe.Add(ref sortedSource, i ++);
            }
        }

        {
            var extraRemainder = (extra & 7);
            nint placeInBottomLayer = bottomStart + (counter >> 1) + (counter & 1);

            if (extraRemainder == 0) goto Exit;
            
            {
                counter ++;
                Unsafe.Add(ref result, placeInBottomLayer++) = Unsafe.Add(ref sortedSource, i ++);
            }

            if (extraRemainder == 1) goto Exit;

            {
                counter ++;
                Unsafe.Add(ref result, (bottomStart >> 1) + (counter >> 2)) = Unsafe.Add(ref sortedSource, i ++);
            }

            if (extraRemainder == 2) goto Exit;

            {
                counter ++;
                Unsafe.Add(ref result, placeInBottomLayer++) = Unsafe.Add(ref sortedSource, i ++);
            }

            if (extraRemainder == 3) goto Exit;

            {
                counter ++;
                Unsafe.Add(ref result, (bottomStart >> 2) + (counter >> 3)) = Unsafe.Add(ref sortedSource, i ++);
            }

            if (extraRemainder == 4) goto Exit;

            {
                counter ++;
                Unsafe.Add(ref result, placeInBottomLayer++) = Unsafe.Add(ref sortedSource, i ++);
            }

            if (extraRemainder == 5) goto Exit;

            {
                counter ++;
                Unsafe.Add(ref result, (bottomStart >> 1) + (counter >> 2)) = Unsafe.Add(ref sortedSource, i ++);
            }

            if (extraRemainder == 6) goto Exit;

            {
                counter ++;
                Unsafe.Add(ref result, placeInBottomLayer++) = Unsafe.Add(ref sortedSource, i ++);
            }

        Exit: ;
        }

        counter &= ~1;

        bottomStart >>= 1;

        if(i < length - 7)
        {
            const int mask = 15;

            var masked = mask & (counter + 2);

            if (masked ==  0) goto Exit;
            if (masked == 14) goto Step1;
            if (masked == 12) goto Step2;
            if (masked == 10) goto Step3;
            if (masked ==  8) goto Step4;
            if (masked ==  6) goto Step5;
            if (masked ==  4) goto Step6;

            {
                counter += 2;

                nint placeInLayer = bottomStart + (counter >> 2);
                Unsafe.Add(ref result, placeInLayer) = Unsafe.Add(ref sortedSource, i++);
            }

        Step6:
            {
                counter += 2;

                nint placeInLayer = (bottomStart >> 1) + (counter >> 3);
                Unsafe.Add(ref result, placeInLayer) = Unsafe.Add(ref sortedSource, i++);
            }

        Step5:
            {
                counter += 2;

                nint placeInLayer = bottomStart + (counter >> 2);
                Unsafe.Add(ref result, placeInLayer) = Unsafe.Add(ref sortedSource, i++);
            }

        Step4:
            {
                counter += 2;

                nint placeInLayer = (bottomStart >> 2) + (counter >> 4);
                Unsafe.Add(ref result, placeInLayer) = Unsafe.Add(ref sortedSource, i++);
            }

        Step3:
            {
                counter += 2;

                nint placeInLayer = bottomStart + (counter >> 2);
                Unsafe.Add(ref result, placeInLayer) = Unsafe.Add(ref sortedSource, i++);
            }

        Step2:
            {
                counter += 2;

                nint placeInLayer = (bottomStart >> 1) + (counter >> 3);
                Unsafe.Add(ref result, placeInLayer) = Unsafe.Add(ref sortedSource, i++);
            }

        Step1:
            {
                counter += 2;

                nint placeInLayer = bottomStart + (counter >> 2);
                Unsafe.Add(ref result, placeInLayer) = Unsafe.Add(ref sortedSource, i++);
            }

        Exit:;
        }

        while(i + 8 < length)
        {
            counter += 2;

            int completedLayers = BitOperations.TrailingZeroCount(counter);
            {
                nint layerStart = 1 << (topllvl - completedLayers);
                nint placeInLayer = layerStart + (counter >> (completedLayers + 1));

                Unsafe.Add(ref result, placeInLayer) = Unsafe.Add(ref sortedSource, i++);
            }

            counter += 2;
            {
                nint placeInLayer = bottomStart + (counter >> 2);
                Unsafe.Add(ref result, placeInLayer) = Unsafe.Add(ref sortedSource, i++);
            }

            {
                counter += 2;
                {
                    nint placeInLayer = (bottomStart >> 1) + (counter >> 3);
                    Unsafe.Add(ref result, placeInLayer) = Unsafe.Add(ref sortedSource, i++);
                }
            }

            counter += 2;
            {
                nint placeInLayer = bottomStart + (counter >> 2);
                Unsafe.Add(ref result, placeInLayer) = Unsafe.Add(ref sortedSource, i++);
            }

            {
                counter += 2;
                {
                    nint placeInLayer = (bottomStart >> 2) + (counter >> 4);
                    Unsafe.Add(ref result, placeInLayer) = Unsafe.Add(ref sortedSource, i++);
                }
            }

            counter += 2;
            {
                nint placeInLayer = bottomStart + (counter >> 2);
                Unsafe.Add(ref result, placeInLayer) = Unsafe.Add(ref sortedSource, i++);
            }

            {
                counter += 2;
                {
                    nint placeInLayer = (bottomStart >> 1) + (counter >> 3);
                    Unsafe.Add(ref result, placeInLayer) = Unsafe.Add(ref sortedSource, i++);
                }
            }

            counter += 2;
            {
                nint placeInLayer = bottomStart + (counter >> 2);
                Unsafe.Add(ref result, placeInLayer) = Unsafe.Add(ref sortedSource, i++);
            }
        }

        while(i < length)
        {
            counter += 2;

            int completedLayers = BitOperations.TrailingZeroCount(counter);
            nint layerStart   = 1 << (topllvl - completedLayers);
            nint placeInLayer = layerStart + (counter >> (completedLayers + 1));

            Unsafe.Add(ref result, placeInLayer) = Unsafe.Add(ref sortedSource, i++);
        }
    }


    public static T[] Create<T>(ReadOnlySpan<T> source, int n)
    {
        var length = source.Length;
        var result = new T[length + 1];

        var maxDepth = 0;
        int balancedCount;
        for (balancedCount = 1; balancedCount <= length; balancedCount *= n)
        {
            maxDepth += 1;
        }

        var leftovers = 0;
        var stepSize = 1;

        var extraa2 = length - ((balancedCount - 1) / n);
        var extraa = 0;

        for (var step = 0; step <= maxDepth; step++)
        {
            leftovers += extraa2 % stepSize;
            extraa += extraa2 / stepSize;

            leftovers *= n;
            stepSize *= n;
        }

        var leftoversAssembled = leftovers / stepSize;
        var extra = leftoversAssembled + extraa;

        var increment = 1;

        var counter = 0;
        for (var i = 0; i < length; i++)
        {
            counter += increment;
            var counter2 = counter;

            if (i == extra)
            {
                counter--;
                counter -= counter % n;

                increment = n;

                if (extra % n != 0)
                {
                    counter2 = counter + increment;
                    counter += increment;
                }
            }

            int layer = 0;
            while ((counter2 % n) == 0)
            {
                ++layer;
                counter2 /= n;
            }

            var overflowedAmount = counter2 / n;
            var writtenInLayer = counter2 - overflowedAmount;

            var destinationLayer = maxDepth - layer - 1;
            var destinaitonIndex = 1;

            for (var powerTime = 0; powerTime < destinationLayer; ++powerTime)
            {
                destinaitonIndex *= n;
            }

            destinaitonIndex -= 1;

            destinaitonIndex += writtenInLayer;

            result[destinaitonIndex] = source[i];
        }

        return result;
    }

    public static nint CalculateDestinationIndexInEytzingerArrayBase2(nint sourceIndex, nint length)
    {
        int maxDepth = 32 - BitOperations.LeadingZeroCount((uint)length);

        nint extra = length - (((nint)1 << maxDepth) - 1) + length;

        nint counter = 1 + sourceIndex;
        if(sourceIndex > extra)
        {
            var remainderless = (extra & (~1));
            counter = remainderless + (sourceIndex - remainderless) * 2;
        }

        int completedLayers = BitOperations.TrailingZeroCount(counter);

        nint layerStart = (nint)1 << (maxDepth - 1 - completedLayers);
        nint placeInLayer = layerStart + (counter >> (completedLayers + 1));

        return placeInLayer;
    }

    public static nint DestinationIndexInErray(nint sourceIndex, nint length)
    {
        int maxDepth = 32 - BitOperations.LeadingZeroCount((uint)length);
        int topllvl  = (maxDepth - 1);

        nint extra = length + length - ((1 << maxDepth) - 1);

        nint counter = 0;

        nint increment = 1;

        for (nint i = 0; i <= sourceIndex; i++)
        {
            if (i == extra)
            {
                increment = 2;
                counter   = counter & (~1);
            }

            counter += increment;
        }

        int completedLayers = BitOperations.TrailingZeroCount(counter);
        nint layerStart   = 1 << (topllvl - completedLayers);
        nint placeInLayer = layerStart + (counter >> (completedLayers + 1));

        return placeInLayer;
    }

    public static int ReverseBase4(int placeInLayer, int length)
    {
        unchecked
        {
            var maxDepth = 32 - BitOperations.LeadingZeroCount((uint)length);
            maxDepth += maxDepth & 1;

            const int multiplier = 0b01010101010101010101010101010101;

            var balance = 1 << maxDepth;
            var extra = length - ((balance - 1) >> 2);
            extra     = (int)(extra + (((long)extra * (multiplier >> (32 - maxDepth))) >> maxDepth));

            var layerStartDepth = 32 - 1 - BitOperations.LeadingZeroCount((uint)placeInLayer);
            layerStartDepth -= layerStartDepth & 1;

            var completedLayers1 = maxDepth - 2 - layerStartDepth;

            var layerOffset = placeInLayer - ((1 << layerStartDepth) - 1);

            var counter = (4 * layerOffset / 3 + ((4 * layerOffset % 3) != 0 ? 1 : 0) - 1) << completedLayers1;

            var sourceIndex = counter - 1;
            if (counter > extra)
            {
                // note: & (~1) could be a problem
                //       counter = (sourceIndex & (~1)) + (sourceIndex - extra);
                sourceIndex = extra + ((counter - extra) >> 2);
            }

            return sourceIndex;
        }
    }

    public static int ReverseBase2(int destIndex, int length)
    {unchecked{

        var maxDepth = 32 - BitOperations.LeadingZeroCount((uint)length);
        var extra = length - ((1 << maxDepth) - 1) + length;

        // todo: correct this to return closest completed power of 2
        var layerStartDepth = 32 - 1 - BitOperations.LeadingZeroCount((uint)destIndex);

        var completedLayers = maxDepth - 1 - layerStartDepth;
        var counterStart    = 1 << completedLayers;

        var layerOffset = destIndex & ((1 << layerStartDepth) - 1);
        var counter     = counterStart + (layerOffset << (completedLayers + 1));

        var sourceIndex = counter - 1;
        if(counter > extra)
        {
            // note: & (~1) could be a problem
            //       counter = (sourceIndex & (~1)) + (sourceIndex - extra);
            sourceIndex = extra + ((counter - extra) >> 1);
        }

        return sourceIndex;
    }}

    public enum FoundItemFlags
    {
        None     = 0,
        Biggest  = 1, // should be 1 for multiplication trick
        Smallest = 2,
        All      = 3,
    }

    public static nint SearchBranchless(
        nint length,
        bool isBigger,
        out FoundItemFlags flags
    )
    {
        flags = 0;
        nint index = 1;

        while (index < length)
        {
            var compared = isBigger ? -1 : 1;
            index = index + index + (compared < 0 ? (nint)1 : 0);
        }

        // alternative way of finding whether the comparand is the smallest one
#if false
        var remainderMask = ~(index2 - 1);
        var isPowerOf2 = (index2 & remainderMask) == index2;
        var remainderMaskAdjusted = remainderMask | (index2 >> 1);
        var isSmallest = isPowerOf2 && (remainderMaskAdjusted & length) == (index2 >> 1);
#endif
        var isSmallest = (32 - BitOperations.LeadingZeroCount((uint)length)) == BitOperations.TrailingZeroCount(index);
        flags |= isSmallest ? FoundItemFlags.Smallest : 0;

        index >>= 1 + BitOperations.TrailingZeroCount(~index);

        var isBiggest = index == 0;
        flags |= isBiggest ? FoundItemFlags.Biggest : 0;

        return index;
    }

    public static int SearchBase2(ReadOnlySpan<int> array, int comparand)
    {
        ref var arrayRef = ref MemoryMarshal.GetReference(array);

        nint index  = 1;
        nint length = array.Length;

        while (index < length)
        {
            var value = Unsafe.Add(ref arrayRef, index);

            var compared = value.CompareTo(comparand);

            if (compared == 0)
            {
                return (int)index;
            }

            index = index + index + (compared < 0 ? (nint)1 : 0);
        }

        return -1;
    }

    public static int SearchBranchlessBase2(ReadOnlySpan<int> array, int comparand)
    {
        ref int arrayRef = ref MemoryMarshal.GetReference(array);

        nint index  = 1;
        nint length = array.Length;

        while (index < length)
        {
            var value = Unsafe.Add(ref arrayRef, index);
            index = index + index + (value.CompareTo(comparand) < 0 ? (nint)1 : 0);
        }

        index >>= 1 + BitOperations.TrailingZeroCount(~index);

        return (int)index;
    }

    public static nint SearchBranchless<T>(
        ReadOnlySpan<T> array,
        T comparand,
        out bool alreadyExists,
        out FoundItemFlags flags,
        IComparer<T>? comparer = default
    )
    {
        flags = 0;
        alreadyExists = false;

        comparer ??= Comparer<T>.Default;

        ref T arrayRef = ref MemoryMarshal.GetReference(array);

        nint index = 1;
        nint length = array.Length;

        while (index < length)
        {
            var value = Unsafe.Add(ref arrayRef, index);
            var compared = comparer.Compare(value, comparand);

            alreadyExists = compared == 0;
            if (alreadyExists)
            {
                return index;
            }

            index = index + index + (compared < 0 ? (nint)1 : 0);
        }

        // alternative way of finding whether the comparand is the smallest one
#if false
        var remainderMask = ~(index2 - 1);
        var isPowerOf2 = (index2 & remainderMask) == 0;
        var remainderMaskAdjusted = remainderMask | (index2 >> 1);
        var isSmallest = isPowerOf2 && (remainderMaskAdjusted & length) == (index2 >> 1);
#endif
        var isSmallest = (32 - BitOperations.LeadingZeroCount((uint)length)) == BitOperations.TrailingZeroCount(index);
        flags |= isSmallest ? FoundItemFlags.Smallest : 0;

        index >>= 1 + BitOperations.TrailingZeroCount(~index);

        var isBiggest = index == 0;
        flags |= isBiggest ? FoundItemFlags.Biggest : 0;

        return index;
    }
}

// @Speed: swap BranchlessSearch with branched one, as in benchmarks branched one is faster due to inability to memory prefetch
public sealed class EytSet2<T>
{
    public int Count;
    public int Length;

    public IComparer<T> _comparer;
    public T[] _array;

    public EytSet2(int capacity)
    {
        _comparer = Comparer<T>.Default;

        if (capacity > 0)
        {
            _array = new T[capacity];
            Length = capacity;
        }
        else
        {
            _array = [];
        }
    }

    public EytSet2()
    {
        _array = [];
        _comparer = Comparer<T>.Default;
    }

    public void SoftClear()
    {
        Count = 0;
    }

    public int Search(T value, out bool found)
    {
        nint destinationIndex = Eytzinger.SearchBranchless<T>(_array.AsSpan(0, Count + 1), value, out found, out var flags);
        return (int)destinationIndex;
    }

    public int Add(T value, out bool existed)
    {
        if (Length == 0) Grow(2);

        var comparer = _comparer ?? Comparer<T>.Default;

        nint destinationIndex = Eytzinger.SearchBranchless<T>(_array.AsSpan(0, Count + 1), value, out existed, out var flags, comparer);
        if(existed) return (int)destinationIndex;

        if(Count + 1 >= Length)
        {
            if(Grow(Count + 1) == 0)
            {
                // todo: add unable to grow err
                return -1;
            }
        }

        if(flags != 0)
        {
            const int biggestFlag = (int)Eytzinger.FoundItemFlags.Biggest;
            Debug.Assert(biggestFlag == 1);

            var positionInSortedArray = ((int)flags & biggestFlag) * Count;

            destinationIndex = Eytzinger.CalculateDestinationIndexInEytzingerArrayBase2(positionInSortedArray, Count + 1);
        }

        // note: source index as if it would be an index in sorted array,
        //       because we assume, that we adding new biggest value,
        //       then we assume we are at the end of the imaginable sorted array
        var prevLength  = Count;

        Count ++;

        var newLength   = Count;

        var valueToInsert = value;
        var resultIndex = (int)destinationIndex;

        do
        {
             Debug.Assert(destinationIndex <= newLength);

            var replaced = _array[destinationIndex];
            _array[destinationIndex] = valueToInsert;

            if (destinationIndex == newLength)
            {
                return resultIndex;
            }

            // todo: find a way to avoid comparison in this loop
            var shiftIfSmallerThanDestination = 1;
            if(comparer.Compare(valueToInsert, replaced) > 0)
            {
                shiftIfSmallerThanDestination = 0;
            }

            // todo: is replaced value always less than value being replaced by?
            //       if so it would allow avoid comparison
            // note: moving imaginary index
            Debug.Assert(comparer.Compare(replaced, valueToInsert) != 0, "Correct search behaviour relys on lack of collisions");

            var indexInSortedArray = Eytzinger.ReverseBase2((int)destinationIndex, prevLength);
            indexInSortedArray    += shiftIfSmallerThanDestination;
            destinationIndex       = Eytzinger.CalculateDestinationIndexInEytzingerArrayBase2(indexInSortedArray, newLength);
            
            valueToInsert    = replaced;

        } while(true);
    }

    public int Grow(int minimalSize)
    {
        var minsizePower2  = 32 - BitOperations.LeadingZeroCount((uint)minimalSize);
        uint newLength = 1u << minsizePower2;
        newLength      = Math.Min(newLength, (uint)Array.MaxLength);

        if(newLength > (uint)Array.MaxLength)
        {
            return 0;
        }

        var newArray = new T[newLength];

        Length = (int)newLength;
        _array.AsSpan().CopyTo(newArray);

        // todo: add internal buffer grow info report?
        _array = newArray;

        return Length;
    }

    public bool Remove(T value, out int index)
    {
        index = -1;

        if(Count == 0) return false;

        var destinationIndex = (int)Eytzinger.SearchBranchless(_array.AsSpan(0, Count + 1), value, out var existed, out _);
        if(!existed) return false;

        index = destinationIndex;

        var placeInSortedArray = Eytzinger.ReverseBase2(destinationIndex, Count);

        Debug.Assert(placeInSortedArray <= Count);
        var direction = placeInSortedArray != Count ? 1 : -1;

        {
            int maxDepth = 32 - BitOperations.LeadingZeroCount((uint)Count);
            var extraBefore = Count - ((1 << maxDepth) - 1) + Count;

            if(placeInSortedArray >= extraBefore) direction = -1;
        }

        _array[destinationIndex] = default;

        while(destinationIndex != Count)
        {
            placeInSortedArray += direction;
            var destinationIndex2 = (int)Eytzinger.CalculateDestinationIndexInEytzingerArrayBase2(placeInSortedArray, Count);

            _array[destinationIndex]  = _array[destinationIndex2];
            _array[destinationIndex2] = default;

            destinationIndex = destinationIndex2;
        }

        Count --;
        return true;
    }
}
