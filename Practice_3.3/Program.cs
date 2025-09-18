
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_3._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Declare and Initialize jagged array

            int[][] intjagged = new int[4][];
            intjagged[0] = new int[3];
            intjagged[1] = new int[4];
            intjagged[2] = new int[5];
            intjagged[3] = new int[1];

            for (int i = 0; i < intjagged.Length; i++)
            {
                for (int x = 0; x < intjagged[i].Length; x++)
                {
                    Console.WriteLine($"Enter elements of array{i + 1},{x + 1}]: ");
                    intjagged[i][x] = Convert.ToInt32(Console.ReadLine());                
                }
            }
            for (int i = 0; i < intjagged.Length; i++)
            {   
                for (int x = 0; x < intjagged[i].Length; x++)
                {
                    Console.Write($"[{intjagged[i][x]}]");
               
                }
                Console.WriteLine("");
            }

           
            Console.ReadKey();  

                }
            }
        }
    
    