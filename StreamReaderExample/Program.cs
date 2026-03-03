using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StreamReaderExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //check the file exists or not
            FileInfo f = new FileInfo(@"D:\CSharp\file1.txt");
            if (f.Exists == true)
            {
                //open the file
                FileStream fs = new FileStream(@"D:\CSharp\file1.txt", FileMode.Open, FileAccess.Read);

                //StreamReader CLASS read the file content.
                StreamReader sr = new StreamReader(fs);
                string s = sr.ReadToEnd();

                //close the file
                sr.Close();
                //here printing the file1.txt content.
                Console.WriteLine(s);
            }
            else
            {
                Console.WriteLine("File not found");
            }
            Console.ReadKey();
        }
    }
}
/* output:
 * Hai
Hello
How are you
I am in Hyderabaded.Going to charminar
chandu and venkat will go to charminar today


*/