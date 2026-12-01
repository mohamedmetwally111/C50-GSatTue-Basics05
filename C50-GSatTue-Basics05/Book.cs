using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C50_GSatTue_Basics05
{
    internal class Book
    {
        private string Password = "secret";
        internal int copiesInStock = 5;
        public string Title;
        public EnumGenre EnumGenre { get; set; }
    }
}
