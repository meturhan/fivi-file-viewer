using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using RaFiGe;

namespace FiVi
{
    class Program
    {
        static unsafe void Main(string[] args)
        {
            Format_Oku fO = new Format_Oku();
            string[,] format_matrisi = fO.oku(args[0]);
            int kacinci_kayit = Convert.ToInt32(args[2]);
            int tB = 0; // toplam boyut
            FileStream fiSt = new FileStream(args[1], FileMode.Open);
            for (int i = 0; i < format_matrisi.GetLength(0); i++)
            {
                tB += Convert.ToInt32(format_matrisi[i,2]); 
            }
            byte[] tum_kayit = new byte[tB];
            fiSt.Seek(kacinci_kayit * tB,SeekOrigin.Begin);
            fiSt.Read(tum_kayit, 0, tum_kayit.Length);
            int B = 0; // byte dizisinin index i
            for (int i = 0; i < format_matrisi.GetLength(0); i++)
            {
                int iB = B; // baþlangýç
                B += Convert.ToInt32(format_matrisi[i, 2]);
                byte[] current = new byte[B - iB];
                
                Array.Copy(tum_kayit, iB , current, 0, B - iB);
                if (format_matrisi[i, 1] == "String")
                {
                    char[] currentChar = Array.ConvertAll<byte, char>(current, Convert.ToChar);
                    Console.WriteLine(currentChar);
                    Console.WriteLine(BitConverter.ToString(current));
                }
                else
                {
                    int currentInt;
                    int* iPtr;
                    fixed (void* ptr = &current[0]){
                        iPtr = (int*)ptr;
                    }                    
                    currentInt = *iPtr;
                    Console.WriteLine(currentInt);
                    Console.WriteLine(BitConverter.ToString(current));
                }
               
            }
            fiSt.Close();
        }
    }
}
