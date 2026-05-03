using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_22_EfCore01.Model
{
    public class Book
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string Isbn { get; set; } = null!;

        public decimal Price { get; set; }

        public int NumberOfPages { get; set; }

        public int PublishedYear { get; set; }

        public bool IsInStock { get; set; }

      
    }
}
