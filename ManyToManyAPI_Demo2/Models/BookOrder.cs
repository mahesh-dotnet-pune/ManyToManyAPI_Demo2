using ManyToManyAPI_Demo2.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace ManyToManyAPI_Demo2.Models
{
    public class BookOrder
    {
        public int BookId { get; set; }
        public Book Book { get; set; }

        public int OrderId { get; set; }
        public Order Order { get; set; }

        public int Quantity { get; set; }
    }
}
