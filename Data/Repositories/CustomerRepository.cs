using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InvoicerApp.Data.Repositories
{
    class CustomerRepository
    {
        private readonly InvoicingDBEntities _context;
        public CustomerRepository()
        {
            _context = new InvoicingDBEntities();
        }

        public List<Customer> GetAllCustomers()
        {
            return _context.Customers.ToList();
        }
    }
}
