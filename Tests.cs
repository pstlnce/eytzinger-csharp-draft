using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using System.Text;

#pragma warning disable IDE0079
#pragma warning disable CA1050

// TODO
// this was a bad idea, think of better api later...
public static class Tests
{
    public static void Run()
    {
        const int addLengthFrom = 0;
        const int addLengthTo = 512;

        const int removeLengthFrom = 0;
        const int removeLengthTo = addLengthTo;

        var maxSize = Math.Max(addLengthTo, removeLengthTo);

        var testsStart = Stopwatch.GetTimestamp();

        var sortedSource = GenerateSortedArray(maxSize);
        var eytzingerArray = new int[sortedSource.Length + 1];
        var internalBuffer = new int[sortedSource.Length + 1];

        var report = new StringBuilder(8192);

        // zeroing quick benchmark
        {
            var start = Stopwatch.GetTimestamp();
            SetZeros(eytzingerArray);
            var elapsed = Stopwatch.GetElapsedTime(start);

            report.Append($"Zeroing {addLengthTo} items");
            PrintMessage(report, "Zeroing benchmark", elapsed);
        }

        // base 2
        {
            // sorted array index recovering
            {
                TestSortedArrayIndexRecoveringBase2(report, addLengthFrom, addLengthTo, out var elapsed);
                PrintMessage(report, $"Sorted Array Index Recovering Base 2. ({addLengthFrom} - {addLengthTo})", elapsed);
            }

            // calculating destination index
            {
                TestDestinationCalculatingBase2(report, sortedSource, eytzingerArray, addLengthFrom, addLengthTo, out var elapsed);
                PrintMessage(report, $"Calculating Index In Eytzinger Layout Base 2. ({addLengthFrom} - {addLengthTo})", elapsed);
            }

            // array
            {
                TestBase2(report, sortedSource, eytzingerArray, addLengthFrom, addLengthTo, out var elapsed);
                PrintMessage(report, $"Base2 Create & Search (Branched|Branchless). ({addLengthFrom} - {addLengthTo})", elapsed);
            }

            // set Add & Search
            {
                TestEytzingerSetBase2AddAndSearch(report, sortedSource, eytzingerArray, internalBuffer, addLengthFrom, addLengthTo, out var elapsed);
                PrintMessage(report, $"Eytzinger Set Base 2 Add & Search. ({addLengthFrom} - {addLengthTo})", elapsed);
            }

            // set Remove beginning
            {
                TestEytzingerSetBase2RemoveBeginning(report, sortedSource, eytzingerArray, internalBuffer, removeLengthFrom, removeLengthTo, out var elapsed);
                PrintMessage(report, $"Etzinger Set Base 2 Remove Beginning. ({removeLengthFrom} - {removeLengthTo})", elapsed);
            }

            // set Remove Middle
            {
                TestEytzingerSetBase2RemoveMiddle(report, sortedSource, eytzingerArray, internalBuffer, removeLengthFrom, removeLengthTo, out var elapsed);
                PrintMessage(report, $"Etzinger Set Base 2 Remove Middle. ({removeLengthFrom} - {removeLengthTo})", elapsed);
            }

            // set Remove End
            {
                TestEytzingerSetBase2RemoveEnd(report, sortedSource, eytzingerArray, internalBuffer, removeLengthFrom, removeLengthTo, out var elapsed);
                PrintMessage(report, $"Etzinger Set Base 2 Remove End. ({removeLengthFrom} - {removeLengthTo})", elapsed);
            }

            // set Remove Random
            {
                TestEytzingerSetBase2RemoveRandom(report, sortedSource, eytzingerArray, internalBuffer, removeLengthFrom, removeLengthTo, out var elapsed);
                PrintMessage(report, $"Etzinger Set Base 2 Remove Random. ({removeLengthFrom} - {removeLengthTo})", elapsed);
            }
        }

        // base 4
        {
            {
                TestDestinationCalculationBase4(report, addLengthFrom, addLengthTo, out var elapsed);
                PrintMessage(report, $"Base4 destination calculation. ({addLengthFrom} - {addLengthTo})", elapsed);
            }

            // array, create & search
            {
                TestBase4(report, sortedSource, eytzingerArray, lengthFrom: addLengthFrom, lengthTo: addLengthTo, out var elapsed);
                PrintMessage(report, $"Base4 Create & Search. ({addLengthFrom} - {addLengthTo})", elapsed);
            }
        }

        var testsElapsed = Stopwatch.GetElapsedTime(testsStart);
        Console.WriteLine("Tests execution took - {0}s", testsElapsed.TotalSeconds);
    }

    public static void PrintMessage(StringBuilder report, string testName, TimeSpan elapsed)
    {
        var message = report.Length > 0 ? report : (object)"Test successfully passed!";
        Console.WriteLine("Test: {0}, result: {1} \n\t\t|Elapsed time - {2}s|\n", testName, message, elapsed.TotalSeconds);

        report.Clear();
    }

    public static void TestSortedArrayIndexRecoveringBase2(StringBuilder report, int lengthFrom, int lengthTo, out TimeSpan elapsed)
    {
        var start = Stopwatch.GetTimestamp();

        for (var length = lengthFrom; length < lengthTo; length++)
        {
            for (var i = 0; i < length; i++)
            {
                var dest = Eytzinger.CalculateDestinationIndexInEytzingerArrayBase2(i, length);
                var source = Eytzinger.ReverseBase2((int)dest, length);

                if (i != source)
                {
                    report.Append(
                        $"Calculating index in sorted array from index in in Eytzinger layout produces wrong value. from index: {dest}, to index: {source}, expected: {i}\n"
                    );
                }
            }
        }

        elapsed = Stopwatch.GetElapsedTime(start);
    }

    public static void TestDestinationCalculatingBase2(StringBuilder report, int[] sortedSource, int[] eytzingerArray, int legnthFrom, int lengthTo, out TimeSpan elapsed)
    {
        var start = Stopwatch.GetTimestamp();

        for (var i = legnthFrom; i < lengthTo; i++)
        {
            SetZeros(eytzingerArray);

            Eytzinger.CreateBase2<int>(sortedSource.AsSpan(0, i + 1), eytzingerArray);

            var destinationIndex = Eytzinger.DestinationIndexInErray(i, i + 1);
            if (destinationIndex <= 0 || destinationIndex > i + 1)
            {
                report.Append(
                    $"Calculated destination index outside of allowed bounds. index: {destinationIndex}, bounds: ({0} - {i}), source index: {i}\n"
                );
            }
            else if (eytzingerArray[destinationIndex] != i)
            {
                var expectedIndex = Array.IndexOf(eytzingerArray, i);
                report.Append(
                    $"Calculated destination index in place of other item. index: {destinationIndex}, expected index: {expectedIndex}, source index: {i}\n"
                );
            }
        }


        elapsed = Stopwatch.GetElapsedTime(start);
    }

    public static void TestBase2(StringBuilder report, int[] sortedSource, int[] eytzingerArray, int lengthFrom, int lengthTo, out TimeSpan elapsed)
    {
        var start = Stopwatch.GetTimestamp();

        for (var length = lengthFrom; length < lengthTo; length++)
        {
            SetZeros(eytzingerArray);

            var source = sortedSource.AsSpan(0, length);
            var erraySpan = eytzingerArray.AsSpan(0, length + 1);

            Eytzinger.CreateBase2(source, erraySpan);

            for (var i = lengthFrom; i < length; i++)
            {
                var index1 = Eytzinger.SearchBase2(erraySpan, i);
                var index2 = Eytzinger.SearchBranchlessBase2(erraySpan, i);

                var index3 = (int)Eytzinger.CalculateDestinationIndexInEytzingerArrayBase2(i, length);
                var srcIndex = Eytzinger.ReverseBase2(index3, length);

                if (index1 <= 0 || index2 <= 0 || index3 <= 0)
                {
                    var foundAt = -1;
                    for (var ei = 1; ei < erraySpan.Length; ei++)
                    {
                        if (erraySpan[ei] == i)
                        {
                            foundAt = ei;
                            break;
                        }
                    }

                    report.Append($"Unable to find item: {i}, search: {index1}, branchless: {index2}, found at: {foundAt}\n");
                }

                if (index1 != index2 || index1 != index3 || index2 != index3)
                {
                    report.Append($"Index inconsistency for item: {i}. branched: {index1}, branchless: {index2}, calculated: {index3}\n");
                }

                if (srcIndex != i)
                {
                    report.Append($"Source index recovering error for item: {i}, recovered: {srcIndex}\n");
                }
            }
        }

        elapsed = Stopwatch.GetElapsedTime(start);
    }

    public static void TestEytzingerSetBase2AddAndSearch(StringBuilder report, int[] sortedSource, int[] eytzingerArray, int[] internalBuffer, int lengthFrom, int lengthTo, out TimeSpan elapsed)
    {
        var start = Stopwatch.GetTimestamp();

        var eytSet = new EytSet2<int>() { _array = internalBuffer, Length = internalBuffer.Length };

        SetZeros(eytSet._array);
        SetZeros(eytzingerArray);

        if (lengthFrom > 0)
        {
            Eytzinger.CreateBase2<int>(sortedSource.AsSpan(0, lengthFrom - 1), internalBuffer);
        }

        for (var i = lengthFrom; i < lengthTo; i++)
        {
            Eytzinger.CreateBase2<int>(sortedSource.AsSpan(0, i + 1), eytzingerArray);

            if (eytSet._array != internalBuffer)
            {
                if (eytSet._array.Length > eytzingerArray.Length)
                {
                    report.Append(
                        $"False internal buffer grow encountered: expected length: {eytzingerArray.Length}, new length: {eytSet._array.Length}\n"
                    );
                }
                else if (eytSet._array.Length < eytzingerArray.Length)
                {
                    report.Append(
                        $"Negative internal buffer grow encountered: expected length: {eytzingerArray.Length}, new length: {eytSet._array.Length}\n"
                    );
                }
                else if (eytSet._array.Length != eytzingerArray.Length)
                {
                    report.Append(
                        $"Internal buffer swap occured without grow encountered: expected length: {eytzingerArray.Length}, new length: {eytSet._array.Length}\n"
                    );
                }
            }

            if (eytSet.Length != eytSet._array.Length)
            {
                report.Append(
                    $"Internal buffer length and length cache desync encountered: length: {eytzingerArray.Length}, array length: {eytSet._array.Length}\n"
                );
            }

            if (eytSet.Count >= eytSet.Length)
            {
                report.Append(
                    $"Count value overgrew Length. count: {eytSet.Count}, length {eytSet.Length}\n"
                );
            }

            var index = eytSet.Add((int)i, out bool existed);
            if (existed)
            {
                report.Append($"False positive existence of item: {i}\n");
            }

            if (index <= 0 || index >= i + 2)
            {
                report.Append($"Invalid destination index for item: {i}, destination index: {index}, length: {i + 1}\n");
            }

            if (eytSet.Count != i + 1)
            {
                report.Append(
                    $"Invalid Count value. count: {eytSet.Count}, expected: {i}\n"
                );
            }

            for (var value = lengthFrom; value <= i; value++)
            {
                var atIndex = eytSet.Add(value, out var found);

                var expectedIndex = Eytzinger.SearchBase2(eytzingerArray, value);

                if (!found)
                {
                    if (atIndex >= 1)
                    {
                        var item = eytSet._array[atIndex];
                        if (item == value)
                        {
                            report.Append($"Found item but returned false negative for existence flag. item: {value}, index: {atIndex}\n");
                        }
                        else if (atIndex > i)
                        {
                            report.Append($"Retunred index outside of internal buffer upper bound with non-existence flag setted. item: {value}, index: {atIndex}\n");
                        }
                        else if (atIndex <= i)
                        {
                            report.Append($"Returned index to wrong item with non-existence flag setted. item: {value}, index: {atIndex}, point to item: {item}\n");
                        }
                        else { Debug.Assert(false); }
                    }

                    if (atIndex >= 1 && atIndex <= i)
                    {
                        var foundInstead = eytSet._array[expectedIndex];
                        report.Append(
                            $"Unable to find item added earlier: {value}, expected index: {expectedIndex}, found item instead: {foundInstead}\n"
                        );
                    }
                    else
                    {
                        report.Append(
                            $"Unable to find item added earlier: {value}, expected index: {expectedIndex}\n"
                        );
                    }
                }

                if (atIndex <= 0 || atIndex >= i + 2)
                {
                    report.Append(
                        $"Found item at index outside of array bounds. Index: {atIndex}, internal buffer length: {internalBuffer.Length}\n"
                    );
                }
                else if (eytSet._array[atIndex] != value)
                {
                    var pointingItem = eytSet._array[atIndex];
                    report.Append(
                        $"Found item at index where other item placed. item: {value}, point to index: {atIndex}, point to item: {pointingItem}, expected index: {expectedIndex}\n"
                    );
                }
                else if (atIndex != expectedIndex)
                {
                    var tookPlaceOf = eytzingerArray[atIndex];
                    report.Append(
                        $"Placed item {value} at wrong index. index: {atIndex}, expected index: {expectedIndex}, took place of item: {tookPlaceOf} \n"
                    );
                }
            }
        }

        elapsed = Stopwatch.GetElapsedTime(start);
    }

    public static void TestEytzingerSetBase2RemoveBeginning(StringBuilder report, int[] sortedSource, int[] eytzingerArray, int[] internalBuffer, int lengthFrom, int lengthTo, out TimeSpan elapsed)
    {
        var start = Stopwatch.GetTimestamp();

        var eytSet = new EytSet2<int>() { _array = internalBuffer, Length = internalBuffer.Length };

        SetZeros(eytSet._array);
        SetZeros(eytzingerArray);

        eytSet.Count = lengthFrom;
        Eytzinger.CreateBase2<int>(sortedSource.AsSpan(0, lengthFrom), eytSet._array);

        var sortedList = lengthFrom == sortedSource.Length
            ? new List<int>(sortedSource)
            : new List<int>(sortedSource.Take(lengthFrom));

        for (var length = lengthFrom; length > lengthTo; length--)
        {
            var deletingIndex = 0;
            TestEytSetRemoveBase2Internal(report, sortedList, eytzingerArray, internalBuffer, eytSet, length, deletingIndex);
        }

        elapsed = Stopwatch.GetElapsedTime(start);
    }

    public static void TestEytzingerSetBase2RemoveMiddle(StringBuilder report, int[] sortedSource, int[] eytzingerArray, int[] internalBuffer, int lengthFrom, int lengthTo, out TimeSpan elapsed)
    {
        var start = Stopwatch.GetTimestamp();

        var eytSet = new EytSet2<int>() { _array = internalBuffer, Length = internalBuffer.Length };

        SetZeros(eytSet._array);
        SetZeros(eytzingerArray);

        eytSet.Count = lengthFrom;
        Eytzinger.CreateBase2<int>(sortedSource.AsSpan(0, lengthFrom), eytSet._array);

        var sortedList = lengthFrom == sortedSource.Length
            ? new List<int>(sortedSource)
            : new List<int>(sortedSource.Take(lengthFrom));

        for (var length = lengthFrom; length > lengthTo; length--)
        {
            var deletingIndex = sortedList.Count / 2;
            TestEytSetRemoveBase2Internal(report, sortedList, eytzingerArray, internalBuffer, eytSet, length, deletingIndex);
        }

        elapsed = Stopwatch.GetElapsedTime(start);
    }

    public static void TestEytzingerSetBase2RemoveEnd(StringBuilder report, int[] sortedSource, int[] eytzingerArray, int[] internalBuffer, int lengthFrom, int lengthTo, out TimeSpan elapsed)
    {
        var start = Stopwatch.GetTimestamp();

        var eytSet = new EytSet2<int>() { _array = internalBuffer, Length = internalBuffer.Length };

        SetZeros(eytSet._array);
        SetZeros(eytzingerArray);

        eytSet.Count = lengthFrom;
        Eytzinger.CreateBase2<int>(sortedSource.AsSpan(0, lengthFrom), eytSet._array);

        var sortedList = lengthFrom == sortedSource.Length
            ? new List<int>(sortedSource)
            : new List<int>(sortedSource.Take(lengthFrom));

        for (var length = lengthFrom; length > lengthTo; length--)
        {
            var deletingIndex = sortedList.Count - 1;
            TestEytSetRemoveBase2Internal(report, sortedList, eytzingerArray, internalBuffer, eytSet, length, deletingIndex);
        }

        elapsed = Stopwatch.GetElapsedTime(start);
    }

    public static void TestEytzingerSetBase2RemoveRandom(StringBuilder report, int[] sortedSource, int[] eytzingerArray, int[] internalBuffer, int lengthFrom, int lengthTo, out TimeSpan elapsed)
    {
        var start = Stopwatch.GetTimestamp();

        var eytSet = new EytSet2<int>() { _array = internalBuffer, Length = internalBuffer.Length };

        SetZeros(eytSet._array);
        SetZeros(eytzingerArray);

        eytSet.Count = lengthFrom;
        Eytzinger.CreateBase2<int>(sortedSource.AsSpan(0, lengthFrom), eytSet._array);

        var sortedList = lengthFrom == sortedSource.Length
            ? new List<int>(sortedSource)
            : new List<int>(sortedSource.Take(lengthFrom));

        var rand = new Random(685493);

        for (var length = lengthFrom; length > lengthTo; length--)
        {
            var deletingIndex = rand.Next(0, sortedList.Count);
            TestEytSetRemoveBase2Internal(report, sortedList, eytzingerArray, internalBuffer, eytSet, length, deletingIndex);
        }

        elapsed = Stopwatch.GetElapsedTime(start);
    }


    public static void TestEytSetRemoveBase2Internal(
        StringBuilder report,
        List<int> sortedList,
        int[] eytzingerArray,
        int[] internalBuffer,
        EytSet2<int> eytSet,
        int length,
        int deletingIndex)
    {
        var valueToDelete = sortedList[deletingIndex];
        sortedList.RemoveAt(deletingIndex);

        var countBefore = eytSet.Count;
        var found = eytSet.Remove(valueToDelete, out int index);
        var countAfter = eytSet.Count;

        var eytzingerSpan = eytzingerArray.AsSpan(0, length);

        Eytzinger.CreateBase2(CollectionsMarshal.AsSpan(sortedList), eytzingerSpan);

        if (eytSet.Length > eytSet._array.Length)
        {
            report.Append(
                "Invalid capacity value. Internal buffer can contain less than what capacity shows\n"
            );
        }

        if (eytSet._array.Length > internalBuffer.Length)
        {
            report.Append(
                $"False internal buffer grow encountered: expected length: {internalBuffer.Length}, new length: {eytSet._array.Length}\n"
            );
        }
        else if (eytSet._array.Length < internalBuffer.Length)
        {
            report.Append(
                $"Negative internal buffer grow encountered: expected length: {internalBuffer.Length}, new length: {eytSet._array.Length}\n"
            );
        }
        else if (eytSet._array.Length != internalBuffer.Length)
        {
            report.Append(
                $"Internal buffer swap occured without grow encountered: expected length: {internalBuffer.Length}, new length: {eytSet._array.Length}\n"
            );
        }

        if (!found)
        {
            if (index <= 0)
            {
                report.Append(
                    $"Couldn't find existing item {valueToDelete} to delete\n"
                );
            }
            else if (index <= length)
            {
                report.Append(
                    $"Didn't find item {valueToDelete} to delete but returned index in bounds of internal buffer\n"
                );
            }
            else if (index > length)
            {
                report.Append(
                    $"Didn't find item {valueToDelete} to delete but returned index outsude of upper bound of internal buffer\n"
                );
            }
            else { Debug.Assert(false); }
        }
        else
        {
            if (!(countAfter < countBefore))
            {
                report.Append(
                    $"Expected Count of items to decrement after successfully deleting item {valueToDelete}. count before: {countBefore}, count after: {countAfter}\n"
                );
            }
            else if (eytzingerSpan.Length - 1 != countAfter)
            {
                report.Append(
                    $"After successfully deleting item {valueToDelete} expected Count of items to be: {eytzingerSpan.Length - 1}, but have: {countAfter}\n"
                );
            }
            else if (!eytzingerSpan.SequenceEqual(eytSet._array.AsSpan(0, eytzingerSpan.Length)))
            {
                report.Append(
                    $"Compositional mismatch between recreated array with length = {length} and internal buffer after deleting item {valueToDelete}\n"
                );
            }
        }
    }

    public static void TestBase4(StringBuilder report, int[] sortedSource, int[] eytzingerArray, int lengthFrom, int lengthTo, out TimeSpan elapsed)
    {
        var start = Stopwatch.GetTimestamp();

        for (var length = lengthFrom; length < lengthTo; length++)
        {
            SetZeros(eytzingerArray);

            var source = sortedSource.AsSpan(0, length);
            var erraySpan = eytzingerArray.AsSpan(0, length + 1);

            Eytzinger.CreateBase4(source, erraySpan);

            for (var i = 0; i < length; i++)
            {
                var index = Eytzinger.SearchBase4(
                    erraySpan,
                    i
                );

                if (index <= 0)
                {
                    var foundAt = -1;
                    for (var ei = 1; ei < erraySpan.Length; ei++)
                    {
                        if (erraySpan[ei] == i)
                        {
                            foundAt = ei;
                            break;
                        }
                    }

                    report.AppendFormat("Unable to find item: {0}, found at: {1}\n", i, foundAt);
                }
            }
        }

        elapsed = Stopwatch.GetElapsedTime(start);
    }

    public static void TestDestinationCalculationBase4(StringBuilder report, int lengthFrom, int lengthTo, out TimeSpan elapsed)
    {
        var start = Stopwatch.GetTimestamp();

        for(var length = lengthFrom; length < lengthTo; length++)
        {
            for(var i = 0; i < length; i++)
            {
                var dest1 = Eytzinger.CalculateDestinationIndexInEytzingerArrayBase4(i, length);
                var dest2 = CalculateEytDest4(i, length);

                var reverse = Eytzinger.ReverseBase4(dest1, length);

                if (dest1 != dest2)
                {
                    report.AppendFormat($"Uhmmm {dest1} {dest2}");
                }
                else if(reverse != i)
                {
                    report.AppendFormat($"mmmhU {dest1} {reverse}");
                }
            }
        }

        elapsed = Stopwatch.GetElapsedTime(start);
    }


    public static void RemoveFromEytSetBase4()
    {
        const int size = 10_000;
        const int bottom = 0;

        var sortedArray = Tests.GenerateSortedArray(size);

        var list = new List<int>(sortedArray);

        var eytset = new EytSet4<int>();
        {
            var erray = Eytzinger.CreateBase4(sortedArray);
            eytset._array = erray;
            eytset.Length = erray.Length;
            eytset.Count  = erray.Length - 1;
        }

        while(list.Count > bottom)
        {
            var middle = list.Count / 2;
            var removed = list[middle];

            list.RemoveAt(middle);

            eytset.Remove(removed, out _);

            var erray = Eytzinger.CreateBase4(CollectionsMarshal.AsSpan(list));
            if(!erray.AsSpan().SequenceEqual( eytset._array.AsSpan(0, eytset.Count + 1) ))
            {
                var bred = string.Format("gg - {0}", Experiments.PrintArray(eytset._array.Skip(1).Take(eytset.Count + 1) ));
                throw new Exception(bred);
            
                eytset = new EytSet4<int>();
                eytset.Add(list);
            }
        }
    }

    public static void LowerBoundBase4()
    {
        const int maxlength = 4096;

        for(var length = 1; length <= maxlength; length++)
        {
            var sortedArray = Tests.GenerateSortedArray(length);
            for(var i = 0; i < sortedArray.Length; sortedArray[i++] *= 2);

            var erray = Eytzinger.CreateBase4(sortedArray);

            for (var i = 0; i < (length - 1) * 2; i ++)
            {
                var dest = Eytzinger.SearchBase4<int>(ref erray[0], erray.Length, i, Comparer<int>.Default, out int compared3012313);

                if(i % 2 == 0)
                {
                    if (erray[dest] != i)
                    {
                        throw new Exception("Didn't found");
                    }
                }
                else
                {
                    if (erray[dest] != (i + 1))
                    {
                        throw new Exception("Lower bound don't point at next element");
                    }
                }
            }
        }
    }

    public static void AddEytSet4()
    {
        const int maxlength = 100;

        for(var length = 1; length <= maxlength; length ++)
        {
            var set = new EytSet4<int>();
            var erray = Eytzinger.CreateBase4(Tests.GenerateSortedArray(length));

            for(var i = 0; i < length; i++)
            {
                set.Add(i, out var existed);
                if(existed)
                {
                    throw new Exception();
                }
            }

            if(!erray.AsSpan().SequenceEqual( set._array.AsSpan(0, set.Count + 1) ))
            {
                throw new Exception();
            }
        }
    }

    public static int CalculateEytDest4(int sourceIndex, int length)
    {
        const int multiplier = 0b01010101010101010101010101010101;

        var maxDepth = 32 - BitOperations.LeadingZeroCount((uint)length);
        maxDepth = maxDepth + (maxDepth & 1);

        var balance = 1 << (maxDepth);
        var extra = length - ((balance - 1) >> 2);
        extra     = (int)(extra + (((long)extra * (multiplier >> (32 - maxDepth))) >> maxDepth));

        int counter = 0;
        int increment = 1;

        var c = 0;

        for (int i = 0; i < length; i++)
        {
            if (i == extra)
            {
                increment = 4;
                counter   = counter & (~3);
            }

            counter += increment;

            if (c++ == sourceIndex)
            {
                break;
            }
        }

        int completedLayers = BitOperations.TrailingZeroCount(counter);
        completedLayers -= completedLayers & 1;

        int layerStart   = 1 << (maxDepth - 2 - completedLayers);
        int placeInLayer = (layerStart - 1) + ((counter >> completedLayers) - (counter >> (completedLayers + 2)));

        return placeInLayer;
    }

    public static void SetZeros(int[] array)
    {
        ref var resultRef = ref array[0];

        var size = array.Length;

        nuint leftToWrite = (nuint)size;
        if (Vector.IsHardwareAccelerated)
        {
            if (Vector256<int>.IsSupported)
            {
                const nuint vectorSize = 8;

                while (leftToWrite >= vectorSize * 4)
                {
                    Vector256.StoreUnsafe(Vector256<int>.Zero, ref resultRef);

                    Vector256.StoreUnsafe(
                        Vector256<int>.Zero,
                        ref Unsafe.Add(ref resultRef, vectorSize)
                    );

                    Vector256.StoreUnsafe(
                        Vector256<int>.Zero,
                        ref Unsafe.Add(ref resultRef, vectorSize * 2)
                    );

                    Vector256.StoreUnsafe(
                        Vector256<int>.Zero,
                        ref Unsafe.Add(ref resultRef, vectorSize * 3)
                    );

                    resultRef = ref Unsafe.Add(ref resultRef, vectorSize * 4);
                    leftToWrite -= vectorSize * 4;
                }

                while (leftToWrite >= vectorSize)
                {
                    Vector256.StoreUnsafe(Vector256<int>.Zero, ref resultRef);
                    resultRef = ref Unsafe.Add(ref resultRef, vectorSize);
                    leftToWrite -= vectorSize;
                }
            }
            else
            if (Vector128<int>.IsSupported)
            {
                const nuint vectorSize = 4;

                while (leftToWrite >= vectorSize * 4)
                {
                    Vector128.StoreUnsafe(Vector128<int>.Zero, ref resultRef);

                    Vector128.StoreUnsafe(
                        Vector128<int>.Zero,
                        ref Unsafe.Add(ref resultRef, vectorSize)
                    );

                    Vector128.StoreUnsafe(
                        Vector128<int>.Zero,
                        ref Unsafe.Add(ref resultRef, vectorSize * 2)
                    );

                    Vector128.StoreUnsafe(
                        Vector128<int>.Zero,
                        ref Unsafe.Add(ref resultRef, vectorSize * 3)
                    );

                    resultRef = ref Unsafe.Add(ref resultRef, vectorSize * 4);

                    leftToWrite -= vectorSize * 4;
                }

                while (leftToWrite >= vectorSize)
                {
                    Vector128.StoreUnsafe(Vector128<int>.Zero, ref resultRef);
                    resultRef = ref Unsafe.Add(ref resultRef, vectorSize);

                    leftToWrite -= vectorSize;
                }
            }
        }

        for (var i = size - (int)leftToWrite; i < size; i++)
        {
            array[i] = i;
        }
    }

    public static void GenerateSortedArray(List<int> list, int size)
    {
        for(var i = 0; i < size; i++)
        {
            list.Add(i);
        }
    }

    public static void GenerateSortedArray(Span<int> span)
    {
        FillSortedNumbers(ref MemoryMarshal.GetReference(span), span.Length);
    }

    public static int[] GenerateSortedArray(int size)
    {
        var result = Array.Empty<int>();
        if(size > 0)
        {
            result = new int[size];
            FillSortedNumbers(ref result[0], size);
        }

        return result;
    }

    public static void FillSortedNumbers(ref int resultRef, int size)
    {
        nuint leftToWrite = (nuint)size;
        if(Vector.IsHardwareAccelerated)
        {
            if(Vector256<int>.IsSupported)
            {
                const nuint vectorSize = 8;
                const int   increment  = (int)vectorSize;

                var baseVec = Vector256.Create(0, 1, 2, 3, 4, 5, 6, 7);

                while(leftToWrite >= vectorSize * 4)
                {
                    Vector256.StoreUnsafe(baseVec, ref resultRef);

                    Vector256.StoreUnsafe(
                        Vector256.Add(baseVec, Vector256.Create(increment)),
                        ref Unsafe.Add(ref resultRef, vectorSize)
                    );

                    Vector256.StoreUnsafe(
                        Vector256.Add(baseVec, Vector256.Create(increment * 2)),
                        ref Unsafe.Add(ref resultRef, vectorSize * 2)
                    );

                    Vector256.StoreUnsafe(
                        Vector256.Add(baseVec, Vector256.Create(increment * 3)),
                        ref Unsafe.Add(ref resultRef, vectorSize * 3)
                    );

                    baseVec   = Vector256.Add(baseVec, Vector256.Create(increment * 4));
                    resultRef = ref Unsafe.Add(ref resultRef, vectorSize * 4);

                    leftToWrite -= vectorSize * 4;
                }

                while (leftToWrite >= vectorSize)
                {
                    Vector256.StoreUnsafe(baseVec, ref resultRef);

                    baseVec   = Vector256.Add(baseVec, Vector256.Create(increment));
                    resultRef = ref Unsafe.Add(ref resultRef, vectorSize);

                    leftToWrite -= vectorSize;
                }
            }
            else
            if(Vector128<int>.IsSupported)
            {
                const nuint vectorSize = 4;
                const int   increment  = (int)vectorSize;

                var baseVec = Vector128.Create(0, 1, 2, 3);

                while(leftToWrite >= vectorSize * 4)
                {
                    Vector128.StoreUnsafe(baseVec, ref resultRef);

                    Vector128.StoreUnsafe(
                        Vector128.Add(baseVec, Vector128.Create(increment)),
                        ref Unsafe.Add(ref resultRef, vectorSize)
                    );

                    Vector128.StoreUnsafe(
                        Vector128.Add(baseVec, Vector128.Create(increment * 2)),
                        ref Unsafe.Add(ref resultRef, vectorSize * 2)
                    );

                    Vector128.StoreUnsafe(
                        Vector128.Add(baseVec, Vector128.Create(increment * 3)),
                        ref Unsafe.Add(ref resultRef, vectorSize * 3)
                    );

                    baseVec   = Vector128.Add(baseVec, Vector128.Create(increment * 4));
                    resultRef = ref Unsafe.Add(ref resultRef, vectorSize * 4);

                    leftToWrite -= vectorSize * 4;
                }

                while(leftToWrite >= vectorSize)
                {
                    Vector128.StoreUnsafe(baseVec, ref resultRef);

                    baseVec   = Vector128.Add(baseVec, Vector128.Create(increment));
                    resultRef = ref Unsafe.Add(ref resultRef, vectorSize);

                    leftToWrite -= vectorSize;
                }
            }
        }

        var offset = 0;
        for(var i = size - (int)leftToWrite; i < size; i++)
        {
            Unsafe.Add(ref resultRef, offset++) = i;
        }
    }
}
