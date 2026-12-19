using ShipCompany.Application.Models;
using ShipCompany.Domain.Entities;

namespace ShipCompany.Application.Services;

public interface IBillingService
{
    Task<IReadOnlyList<InvoiceListRow>> ListInvoicesAsync(int? customerId, CancellationToken cancellationToken = default);
    Task<InvoiceListRow?> GetInvoiceRowAsync(int invoiceId, CancellationToken cancellationToken = default);
    Task<Invoice> CreateInvoiceAsync(int bookingId, DateTime issueDate, DateTime dueDate, decimal totalAmount, string currency, CancellationToken cancellationToken = default);
    Task CancelInvoiceAsync(int invoiceId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PaymentListRow>> ListPaymentsAsync(int invoiceId, CancellationToken cancellationToken = default);
    Task<Payment> RecordPaymentAsync(int invoiceId, DateTime paymentDate, decimal amount, string method, string? reference, CancellationToken cancellationToken = default);
}
