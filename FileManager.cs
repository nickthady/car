using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal class FileManager
    {
        public static List<Car> ReadFile(string FileName)
        {
            List<Car> list = new();
            try
            {
                StreamReader read = new StreamReader(FileName);
                read.ReadLine();
                while (!read.EndOfStream)
                {
                    list.Add(new Car(read.ReadLine().Split(';')));
                }
                read.Close();
            }
            catch (Exception e)
            {

                Console.WriteLine(e.Message);
            }
            return list;
        }

    }
}
