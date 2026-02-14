using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InvoicerApp.Data.Repositories
{
    class InvoiceRepository
    {
        private readonly InvoicingDBEntities _context;
        public InvoiceRepository()
        {
            _context = new InvoicingDBEntities();
        }
        public List<Invoice> GetAllInvoices()
        {
            return _context.Invoices.ToList();
        }
        public int GetNextInvoiceNumber()
        {
            var lastInvoice = _context.Invoices.OrderByDescending(i => i.Id).FirstOrDefault();
            if (lastInvoice == null)
                return 260001;

            // Fix: Parse the numeric part of the InvoiceNumber string to an integer
            int nextInvoiceNumber = int.Parse(lastInvoice.InvoiceNumber.Split('-')[1]);
            return nextInvoiceNumber + 1;
        }
    }
}
