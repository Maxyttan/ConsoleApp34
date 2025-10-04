using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyArr
{
    internal class Program
    {
        // 22 з ЭТА М**** ТРЕБУЕТ НЕ БЫТЬ ПОД PUBLIC 
        static Dictionary<int, int> frequencies(int[] arr)
        {
            Dictionary<int, int> WHEREISTHISDAMN4THCHAOSEMERALD = new Dictionary<int, int>();
            foreach (var item in arr)
            {
                if (WHEREISTHISDAMN4THCHAOSEMERALD.ContainsKey(item))
                    WHEREISTHISDAMN4THCHAOSEMERALD[item]++;
                else
                    WHEREISTHISDAMN4THCHAOSEMERALD[item] = 1;
            }
            return WHEREISTHISDAMN4THCHAOSEMERALD;
        }
        public static void Main(string[] args)
        {
            int[] myArray = new int[10]; // 1 з
            int[] myArray2 = new int[5] { 17, 20, 7, 3, -5 }; // 2 з (инициализация массива из 5 элементов)
            int[] myArray3 = new int[9] { 17, 0, 3, 4, -5, 90, 23, 2, 0 };
            int min = myArray2.Min(); // 4 з
            int max = myArray2.Max(); // 5 з
            int sum = 0;
            foreach (int Arr in myArray2) // 6 з
            {
                sum += Arr;
            }
            double avr = (double)sum / myArray2.Length; // 7 з
            for (int i = 0; i < 5; i++)  
            {
                Console.WriteLine(myArray2[i]);
            }
            int l = 0;
            foreach (int Arr in myArray2) // 8 з (подсчет положительных)
            {
                if (Arr > 0)
                {
                    l++;
                }
            }
            int p = 0;
            foreach (int Arr in myArray2) // 9 з (подсчет отрицательных)
            {
                if (Arr < 0)
                {
                    p++;
                }
            }
            int[] sortedballs = myArray2.OrderByDescending(o => o).ToArray();
            if (sortedballs.Length >= 2)
            {
                int secondbig = sortedballs[1]; // 15 з
                Console.WriteLine($"15 task = {secondbig}");
            }
            // 17 з (циклический сдвиг вправо)
            void ShiftRight(int[] arr) //хотел ass вместо arr :/
            {
                if (arr.Length == 0) return;
                int last = arr[arr.Length - 1];
                for (int i = arr.Length - 1; i > 0; i--)
                    arr[i] = arr[i - 1];
                arr[0] = last;
            }
            // 18 з (циклический сдвиг влево)
            void ShiftLeft(int[] arr)
            {
                if (arr.Length == 0) return;
                int first = arr[0];
                for (int i = 0; i < arr.Length - 1; i++)
                    arr[i] = arr[i + 1];
                arr[arr.Length - 1] = first;
            }
            // 19 з (конкатенация двух массивов)
            int[] ConcatArrays(int[] arr1, int[] arr2)
            {
                int[] res = new int[arr1.Length + arr2.Length];
                Array.Copy(arr1, 0, res, 0, arr1.Length);
                Array.Copy(arr2, 0, res, arr1.Length, arr2.Length);
                return res;
            }
            // 20 з (пересечение двух массивов)
            int[] Intersection(int[] arr1, int[] arr2)
            {
                HashSet<int> set2 = new HashSet<int>(arr2);
                HashSet<int> added = new HashSet<int>();
                List<int> res = new List<int>();
                foreach (var item in arr1)
                {
                    if (set2.Contains(item) && !added.Contains(item))
                    {
                        res.Add(item);
                        added.Add(item);
                    }
                }
                return res.ToArray();
            }
            // 21 з (уникальные элементы)
            int[] UniqueElements(int[] arr)
            {
                HashSet<int> seen = new HashSet<int>();
                List<int> res = new List<int>();
                foreach (var item in arr)
                {
                    if (!seen.Contains(item))
                    {
                        res.Add(item);
                        seen.Add(item);
                    }
                }
                return res.ToArray();
            }
            // 23 з (только четные элементы)
            int[] EvenElements(int[] arr)
            {
                return arr.Where(x => x % 2 == 0).ToArray();
            }
            // 24 з (сложение двух массивов поэлементно)
            int[] SumArrays(int[] arr1, int[] arr2)
            {
                int minLen = Math.Min(arr1.Length, arr2.Length);
                int[] res = new int[minLen];
                for (int i = 0; i < minLen; i++)
                {
                    res[i] = arr1[i] + arr2[i];
                }
                return res;
            }
            // 25 з
            void BubbleSort(int[] arr)
            {
                int n = arr.Length;
                for (int i = 0; i < n - 1; i++)
                {
                    for (int j = 0; j < n - i - 1; j++)
                    {
                        if (arr[j] > arr[j + 1])
                        {
                            int temp = arr[j];
                            arr[j] = arr[j + 1];
                            arr[j + 1] = temp;
                        }
                    }
                }
            }
            Array.Sort(myArray2, (a, b) => a.CompareTo(b)); // 13 з
            int[] clonedArray = (int[])myArray2.Clone(); // 12 з
            int balltickler = 3;
            bool containsBalls = myArray2.Contains(balltickler); // 10 з
            Console.WriteLine(string.Join(" ", myArray2));  
            Console.WriteLine(myArray2.Min()); // 4 з
            Console.WriteLine(myArray2.Max()); // 5 з
            Console.WriteLine(avr); // 7 з
            Console.WriteLine(l); // 8 з
            Console.WriteLine(p); // 9 з
            Console.WriteLine(containsBalls); // 10 з
            Array.Sort(myArray2); // 13 з
            Console.WriteLine(string.Join(" ", myArray2));  // 13 з (вывод)
            Array.Reverse(myArray2); // 14 з
            Console.WriteLine(string.Join(" ", myArray2));   
            Console.WriteLine(string.Join(" ", clonedArray)); // 12 з (вывод клона)
            foreach (int y in myArray2)  // 3 з (вывод построчно)
            {
                Console.WriteLine(string.Join(" ", y));
            }
            Array.Reverse(myArray3); // 11 з
            Console.WriteLine(string.Join(" ", myArray3));  
            int[] result = myArray3.Where(x => x != 0).ToArray(); // 16 з 
            Console.WriteLine(string.Join(", ", result));  
            ShiftRight(myArray2); // 17 з
            Console.WriteLine(" " + string.Join(" ", myArray2));  
            ShiftLeft(myArray3); // 18 з
            Console.WriteLine(" " + string.Join(" ", myArray2));   
            int[] concatenated = ConcatArrays(myArray2, myArray3); // 19 з
            Console.WriteLine(" " + string.Join(" ", concatenated));  
            int[] intersected = Intersection(myArray2, myArray3); // 20 з
            Console.WriteLine(" " + string.Join(" ", intersected));  
            int[] unique = UniqueElements(concatenated); // 21 з
            Console.WriteLine(" " + string.Join(" ", unique));  
            var WHEREISTHISDAMN4THCHAOSEMERALD = frequencies(myArray3); // 22 з
            Console.WriteLine(" ");
            foreach (var kys in WHEREISTHISDAMN4THCHAOSEMERALD)
                Console.WriteLine($"   {kys.Key}: {kys.Value}");
            int[] evens = EvenElements(myArray3); // 23 з
            Console.WriteLine(" " + string.Join(" ", evens));  
            int[] sumArr = SumArrays(myArray2, myArray3); // 24 з
            Console.WriteLine(" " + string.Join(" ", sumArr));  
            int[] unsorted = new int[5] { 5, 3, 8, 1, 4 };
            BubbleSort(unsorted); // 25 з
            Console.WriteLine(" " + string.Join(" ", unsorted));  
        }
    }
}
//да я оставил комментарии на задания ибо я запутался пока писал, bruh