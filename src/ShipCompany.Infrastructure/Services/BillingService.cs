using Microsoft.EntityFrameworkCore;
using ShipCompany.Application.Models;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Entities;
using ShipCompany.Infrastructure.Persistence;

namespace ShipCompany.Infrastructure.Services;

public sealed class BillingService : IBillingService
{
    private readonly ShipCompanyDbContext _db;

    public BillingService(ShipCompanyDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<InvoiceListRow>> ListInvoicesAsync(int? customerId, CancellationToken cancellationToken = default)
    {
        var query = _db.Invoices.AsNoTracking()
            .Join(_db.Bookings, i => i.BookingId, b => b.BookingId, (i, b) => new { i, b })
            .Join(_db.Customers, x => x.b.CustomerId, c => c.UserId, (x, c) => new { x.i, x.b, c })
            .Join(_db.Users, x => x.c.UserId, u => u.UserId, (x, u) => new { x.i, x.b, x.c, u });
        if (customerId is > 0)
        {
            query = query.Where(x => x.b.CustomerId == customerId);
        }

        return await query
            .OrderByDescending(x => x.i.IssueDate)
            .Select(x => new InvoiceListRow(
                x.i.InvoiceId,
                x.i.BookingId,
                x.u.FullName,
                x.i.Amount,
                x.i.IssueDate,
                x.i.DueDate,
                x.i.PaymentStatus,
                x.i.PaymentMethod,
                x.i.PaymentDate))
            .ToListAsync(cancellationToken);
    }

    public async Task<InvoiceListRow?> GetInvoiceRowAsync(int invoiceId, CancellationToken cancellationToken = default)
    {
        return await _db.Invoices.AsNoTracking()
            .Where(i => i.InvoiceId == invoiceId)
            .Join(_db.Bookings, i => i.BookingId, b => b.BookingId, (i, b) => new { i, b })
            .Join(_db.Customers, x => x.b.CustomerId, c => c.UserId, (x, c) => new { x.i, x.b, c })
            .Join(_db.Users, x => x.c.UserId, u => u.UserId, (x, u) => new { x.i, u })
            .Select(x => new InvoiceListRow(
                x.i.InvoiceId,
                x.i.BookingId,
                x.u.FullName,
                x.i.Amount,
                x.i.IssueDate,
                x.i.DueDate,
                x.i.PaymentStatus,
                x.i.PaymentMethod,
                x.i.PaymentDate))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Invoice> CreateInvoiceAsync(int bookingId, DateTime issueDate, DateTime dueDate, decimal amount, CancellationToken cancellationToken = default)
    {
        if (!await _db.Bookings.AnyAsync(b => b.BookingId == bookingId, cancellationToken))
        {
            throw new InvalidOperationException("Booking not found.");
        }

        if (await _db.Invoices.AnyAsync(i => i.BookingId == bookingId, cancellationToken))
        {
            throw new InvalidOperationException("That booking already has an invoice.");
        }

        if (dueDate.Date < issueDate.Date)
        {
            throw new InvalidOperationException("The due date must be on or after the issue date.");
        }

        if (amount < 0)
        {
            throw new InvalidOperationException("The amount must be zero or more.");
        }

        var invoice = new Invoice
        {
            BookingId = bookingId,
            Amount = amount,
            IssueDate = issueDate.Date,
            DueDate = dueDate.Date,
            PaymentStatus = "Unpaid"
        };
        _db.Invoices.Add(invoice);
        await _db.SaveChangesAsync(cancellationToken);
        return invoice;
    }

    public async Task RecordPaymentAsync(int invoiceId, DateTime paymentDate, decimal amount, string method, CancellationToken cancellationToken = default)
    {
        var invoice = await _db.Invoices.FirstOrDefaultAsync(i => i.InvoiceId == invoiceId, cancellationToken)
            ?? throw new InvalidOperationException("Invoice not found.");

        if (amount <= 0)
        {
            throw new InvalidOperationException("The payment amount must be greater than 0.");
        }

        if (string.IsNullOrWhiteSpace(method))
        {
            throw new InvalidOperationException("The payment method is required.");
        }

        invoice.PaymentMethod = method;
        invoice.PaymentDate = paymentDate.Date;
        invoice.PaymentStatus = amount >= invoice.Amount ? "Paid" : "Partial";
        await _db.SaveChangesAsync(cancellationToken);
    }
}
