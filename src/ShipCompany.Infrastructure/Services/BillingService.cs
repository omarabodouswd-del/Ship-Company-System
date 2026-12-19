using Microsoft.EntityFrameworkCore;
using ShipCompany.Application.Models;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Entities;
using ShipCompany.Infrastructure.Persistence;

namespace ShipCompany.Infrastructure.Services;

public class BillingService : IBillingService
{
    private readonly ShipCompanyDbContext _db;

    public BillingService(ShipCompanyDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<InvoiceListRow>> ListInvoicesAsync(int? customerId, CancellationToken cancellationToken = default)
    {
        var query =
            from i in _db.Invoices.AsNoTracking()
            join b in _db.Bookings.AsNoTracking() on i.BookingId equals b.BookingId
            join c in _db.Customers.AsNoTracking() on b.CustomerId equals c.UserId
            join u in _db.Users.AsNoTracking() on c.UserId equals u.UserId
            where customerId == null || b.CustomerId == customerId
            orderby i.InvoiceId descending
            select new InvoiceListRow(i.InvoiceId, i.InvoiceCode, b.BookingCode, u.FullName, i.IssueDate, i.DueDate, i.TotalAmount, i.PaidAmount, i.Currency, i.Status);

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<InvoiceListRow?> GetInvoiceRowAsync(int invoiceId, CancellationToken cancellationToken = default)
    {
        return (await ListInvoicesAsync(null, cancellationToken)).FirstOrDefault(i => i.InvoiceId == invoiceId);
    }

    public async Task<Invoice> CreateInvoiceAsync(int bookingId, DateTime issueDate, DateTime dueDate, decimal totalAmount, string currency, CancellationToken cancellationToken = default)
    {
        var booking = await _db.Bookings.AsNoTracking().FirstOrDefaultAsync(b => b.BookingId == bookingId, cancellationToken)
            ?? throw new InvalidOperationException("Booking not found.");

        if (booking.Status == "Cancelled")
        {
            throw new InvalidOperationException("Invoices cannot be created for cancelled bookings.");
        }

        if (totalAmount <= 0)
        {
            throw new InvalidOperationException("Invoice total must be positive.");
        }

        if (dueDate < issueDate)
        {
            throw new InvalidOperationException("Due date must not precede the issue date.");
        }

        if (currency is not ("EGP" or "USD" or "EUR"))
        {
            throw new InvalidOperationException("Unknown currency.");
        }

        var now = DateTime.UtcNow;
        var nextSequence = (await _db.Invoices.MaxAsync(i => (int?)i.InvoiceId, cancellationToken) ?? 0) + 1;
        var invoice = new Invoice
        {
            InvoiceCode = $"INV-{now:yyyy}-{nextSequence:00000}",
            BookingId = bookingId,
            IssueDate = issueDate,
            DueDate = dueDate,
            TotalAmount = totalAmount,
            PaidAmount = 0m,
            Currency = currency,
            Status = "Unpaid"
        };

        _db.Invoices.Add(invoice);
        await _db.SaveChangesAsync(cancellationToken);
        return invoice;
    }

    public async Task CancelInvoiceAsync(int invoiceId, CancellationToken cancellationToken = default)
    {
        var invoice = await _db.Invoices.FirstOrDefaultAsync(i => i.InvoiceId == invoiceId, cancellationToken)
            ?? throw new InvalidOperationException("Invoice not found.");

        if (invoice.Status == "Cancelled")
        {
            throw new InvalidOperationException("Invalid invoice status transition.");
        }

        invoice.Status = "Cancelled";
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<PaymentListRow>> ListPaymentsAsync(int invoiceId, CancellationToken cancellationToken = default)
    {
        var query =
            from p in _db.Payments.AsNoTracking()
            join i in _db.Invoices.AsNoTracking() on p.InvoiceId equals i.InvoiceId
            where p.InvoiceId == invoiceId
            orderby p.PaymentDate, p.PaymentId
            select new PaymentListRow(p.PaymentId, p.PaymentCode, i.InvoiceCode, p.PaymentDate, p.Amount, p.Method, p.Reference);

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<Payment> RecordPaymentAsync(int invoiceId, DateTime paymentDate, decimal amount, string method, string? reference, CancellationToken cancellationToken = default)
    {
        var invoice = await _db.Invoices.FirstOrDefaultAsync(i => i.InvoiceId == invoiceId, cancellationToken)
            ?? throw new InvalidOperationException("Invoice not found.");

        if (invoice.Status == "Cancelled")
        {
            throw new InvalidOperationException("Payments are not accepted for cancelled invoices.");
        }

        if (amount <= 0)
        {
            throw new InvalidOperationException("Payment amount must be positive.");
        }

        if (method is not ("Cash" or "BankTransfer" or "CreditCard" or "Cheque"))
        {
            throw new InvalidOperationException("Unknown payment method.");
        }

        var alreadyPaid = await _db.Payments.AsNoTracking()
            .Where(p => p.InvoiceId == invoiceId)
            .SumAsync(p => (decimal?)p.Amount, cancellationToken) ?? 0m;

        if (alreadyPaid + amount > invoice.TotalAmount)
        {
            throw new InvalidOperationException("Payment would exceed the invoice total.");
        }

        var now = DateTime.UtcNow;
        var nextSequence = (await _db.Payments.MaxAsync(p => (int?)p.PaymentId, cancellationToken) ?? 0) + 1;
        var payment = new Payment
        {
            PaymentCode = $"PMT-{now:yyyy}-{nextSequence:00000}",
            InvoiceId = invoiceId,
            PaymentDate = paymentDate,
            Amount = amount,
            Method = method,
            Reference = string.IsNullOrWhiteSpace(reference) ? null : reference
        };

        _db.Payments.Add(payment);
        await _db.SaveChangesAsync(cancellationToken);

        var total = await _db.Payments.AsNoTracking()
            .Where(p => p.InvoiceId == invoiceId)
            .SumAsync(p => (decimal?)p.Amount, cancellationToken) ?? 0m;
        invoice.PaidAmount = total;
        invoice.Status = invoice.Status == "Cancelled"
            ? invoice.Status
            : total >= invoice.TotalAmount
                ? "FullyPaid"
                : total > 0
                    ? "PartiallyPaid"
                    : invoice.Status == "Overdue" ? "Overdue" : "Unpaid";
        await _db.SaveChangesAsync(cancellationToken);
        return payment;
    }
}
