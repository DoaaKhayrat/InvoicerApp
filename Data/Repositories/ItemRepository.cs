using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InvoicerApp.Data.Repositories
{
    class ItemRepository
    {
        private readonly InvoicingDBEntities _context;
        public ItemRepository() 
        {
            _context = new InvoicingDBEntities();
        }

        public List<Item> GetAllItems()
        {
            return _context.Items.ToList();
        }

        public decimal GetPrice(int itemId)
        {
            var item = _context.Items.FirstOrDefault(i => i.Id == itemId);
            if (item == null)
                return 0;
            return item.Price;
        }
    }
}
