using ShipCompany.Application.Models;
using ShipCompany.Domain.Entities;

namespace ShipCompany.Application.Services;

public interface IBillingService
{
    Task<IReadOnlyList<InvoiceListRow>> ListInvoicesAsync(int? customerId, CancellationToken cancellationToken = default);
    Task<InvoiceListRow?> GetInvoiceRowAsync(int invoiceId, CancellationToken cancellationToken = default);
    Task<Invoice> CreateInvoiceAsync(int bookingId, DateTime issueDate, DateTime dueDate, decimal amount, CancellationToken cancellationToken = default);
    Task RecordPaymentAsync(int invoiceId, DateTime paymentDate, decimal amount, string method, CancellationToken cancellationToken = default);
}
