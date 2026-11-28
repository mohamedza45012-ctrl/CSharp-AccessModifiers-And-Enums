using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CSharp__AccessModifiers_And_Enums
{
    public class Book
    {
        private string password = "secret";
        //The field cannot be accessed outside the class because its access modifier is private.
        public void printPassword()
        {
            Console.WriteLine(password);
        }
        internal int copiesInStock = 5;
        //Yes, it compiles successfully because internal allows access from anywhere within the same Assembly (Project).
        public string? title;
        public Genre Genre {get; set;}
    }
}