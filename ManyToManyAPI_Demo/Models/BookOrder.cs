using System.ComponentModel.DataAnnotations.Schema;

namespace ManyToManyAPI_Demo.Models
{
    public class BookOrder
    {
        // Composite Key: BookId + OrderId (Configured in DbContext)
        public int BookId { get; set; }
        public Book Book { get; set; }

        public int OrderId { get; set; }
        public Order Order { get; set; }

        public int Quantity { get; set; }
    }
}
