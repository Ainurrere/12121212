using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using System.Runtime.InteropServices;
namespace first
{
    internal class Program
    {
        static void swap (ref int a, ref int b)
        {
            int temp = a;
            a = b;
            b = temp;
        }

        static void PrintArray(int[] arr, int size)
        {
            for (int i = 0; i < size; i++)
            {

                if (i % 10 == 0 && i != 0)
                {
                    Console.WriteLine();
                }

                Console.Write(arr[i].ToString().PadRight(6));

            }
        }
        static void InsertSort(int[] arr, int size)
        {
            for (int i = 0; i < size; i+=5)
            {
                
                    for (int j = i; j > 0 && arr[j] < arr[j - 5]; j-=5)
                    {
                        swap(ref arr[j - 5], ref arr[j]);
                    }                                
            }
        }

        static void BubbleSort(int[] arr, int size)
        {
            bool f = true;
            int j = 0;

            while (f)
            {
                f = false;

                for(int i = 0; i + j + 5 < size; i+=5)
                {                   
                        if (arr[i] > arr[i + 5])
                        {
                            swap(ref arr[i], ref arr[i + 5]);
                            f = true;
                        }
                }
                   
                }
                j+=5;
        }
        
        

        static void SelectSort(int[] arr,int size)
        {
            for (int i = 0; i < size; i+=5)
            {               
                    int jmin = i;
                    for (int j = i + 5; j < size; j+=5)
                    {
                        if (arr[j] < arr[jmin])
                        {
                            jmin = j;
                        }
                    }
                    swap(ref arr[i], ref arr[jmin]);                            
            }
        }

        static int[] CopyArray(int[] arr, int size)
        {
            int [] copy = new int[size];
            for (int i = 0; i < size; i++)
            {
                copy[i] = arr[i];
                
            }
            return copy;
        }

        


        static void Main(string[] args)
        {
            Random random = new Random();
            int size = 100;
            int[] arr = new int[size];
            for (int i = 0; i < size; i++)
            {
                arr[i] = random.Next(0, 10000);

            }

            int[] CopyArr1 = new int[size];
            CopyArr1 = CopyArray(arr, size);
            int[] CopyArr2 = new int[size];
            CopyArr2 = CopyArray(arr, size);
            int[] CopyArr3 = new int[size];
            CopyArr3 = CopyArray(arr, size);
       
            Console.WriteLine("Исходный массив: \n");

            PrintArray(arr, size);

            SelectSort(arr, size);

            Console.WriteLine("\n");
            Console.WriteLine("Отсортированный массив (сортировка поиском): \n");

            for (int i = 0;i < size; i++)
            {
                if (i % 10 == 0 && i != 0)
                {
                    Console.WriteLine();
                }

             

                if (arr[i] != CopyArr1[i])
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write(arr[i].ToString().PadRight(6));
                    Console.ResetColor();
                }
                else
                {
                    Console.Write(arr[i].ToString().PadRight(6));
                }
                


            }           

            InsertSort(CopyArr2, size);

            Console.WriteLine("\n");
            Console.WriteLine("Отсортированный массив (сортировка вставками): \n");

            for (int i = 0; i < size; i++)
            {
                if (i % 10 == 0 && i != 0)
                {
                    Console.WriteLine();
                }



                if (CopyArr2[i] != CopyArr1[i])
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write(arr[i].ToString().PadRight(6));
                    Console.ResetColor();
                }
                else
                {
                    Console.Write(arr[i].ToString().PadRight(6));
                }



            }

            BubbleSort(CopyArr3, size);

            Console.WriteLine("\n");
            Console.WriteLine("Отсортированный массив (сортировка пузырьком): \n");

            for (int i = 0; i < size; i++)
            {
                if (i % 10 == 0 && i != 0)
                {
                    Console.WriteLine();
                }



                if (CopyArr3[i] != CopyArr1[i])
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write(arr[i].ToString().PadRight(6));
                    Console.ResetColor();
                }
                else
                {
                    Console.Write(arr[i].ToString().PadRight(6));
                }



            }






        }
    }
}
