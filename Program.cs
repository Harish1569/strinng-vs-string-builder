using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace strinng_vs_string_builder
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string messages = "hello";
            messages += "rajesh";
            messages += "welcome";
            Console.WriteLine(messages);
            //here each+=creates a new string object which is costly in loops 

            //using string builder
      
            StringBuilder sb = new StringBuilder("hello");
            sb.Append("rajesh kumar");
            sb.Append("welcomes you");
            Console.WriteLine(sb.ToString());
            //here string buuilder modifere the same object making it ideal for performance heavy tasks like 
            //logging ,templating building

        }
    }
}
