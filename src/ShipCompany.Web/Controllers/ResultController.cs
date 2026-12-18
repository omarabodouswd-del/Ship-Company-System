using Microsoft.AspNetCore.Mvc;
using ShipCompany.Web.ViewModels;

namespace ShipCompany.Web.Controllers;

public class ResultController : Controller
{
    [HttpGet]
    public IActionResult Index(string? demo)
    {
        ViewData["Title"] = "Result";
        ViewData["Breadcrumb"] = new List<BreadcrumbItemViewModel>
        {
            new("Result", null)
        };

        return View(BuildDemo(demo));
    }

    private static ResultPageViewModel BuildDemo(string? demo)
    {
        return demo switch
        {
            "validation" => BuildValidationDemo(),
            "search" => BuildSearchDemo(),
            _ => BuildConfirmationDemo()
        };
    }

    private static ResultPageViewModel BuildConfirmationDemo()
    {
        return new ResultPageViewModel
        {
            PageTitle = "Booking Confirmation",
            PageSubtitle = "Sample transaction confirmation rendered by the standardized result page.",
            Result = new OperationResultViewModel
            {
                Status = OperationResultStatus.Success,
                Title = "Booking confirmed",
                Message = "The booking was recorded successfully. This page demonstrates the confirmation layout with sample data only.",
                ReferenceNumber = "BK-DEMO-2026-0142",
                Timestamp = new DateTime(2026, 12, 18, 10, 45, 0, DateTimeKind.Utc)
            },
            Summary = new List<KeyValuePair<string, string?>>
            {
                new("Booking code", "BK-DEMO-2026-0142"),
                new("Customer", "Nile Delta Trading"),
                new("Vessel", "MV Northern Star"),
                new("Route", "Alexandria to Rotterdam"),
                new("Departure window", "2027-01-12 to 2027-01-14"),
                new("Cargo", "Mixed pallets, 240 t"),
                new("Service level", "Port to port"),
                new("Account manager", null)
            },
            Kpis = new List<KpiCardViewModel>
            {
                new() { Label = "Containers reserved", Value = "6", Hint = "40 ft equivalent" },
                new() { Label = "Total weight", Value = "240 t", Hint = "Gross" },
                new() { Label = "Estimated volume", Value = "980 m3", Hint = "Stowed" },
                new() { Label = "Status", Value = "Confirmed", Hint = "Awaiting documentation", Tone = "success" }
            },
            Table = new ResultTableViewModel
            {
                Title = "Reserved containers",
                Columns = new List<string> { "Container code", "Type", "Weight", "Status" },
                Rows = new List<IReadOnlyList<ResultCellViewModel>>
                {
                    new List<ResultCellViewModel>
                    {
                        new() { Text = "MSCU-DEMO-482136" }, new() { Text = "40 ft high cube" }, new() { Text = "27.4 t" },
                        new() { Text = "Confirmed", Tone = "success" }
                    },
                    new List<ResultCellViewModel>
                    {
                        new() { Text = "TGHU-DEMO-771029" }, new() { Text = "40 ft standard" }, new() { Text = "25.9 t" },
                        new() { Text = "Confirmed", Tone = "success" }
                    },
                    new List<ResultCellViewModel>
                    {
                        new() { Text = "CMAU-DEMO-330184" }, new() { Text = "20 ft standard" }, new() { Text = "21.2 t" },
                        new() { Text = "Pending docs", Tone = "warning" }
                    }
                },
                EmptyMessage = "No containers were reserved for this booking."
            },
            Chart = new ResultChartViewModel
            {
                Title = "Bookings per month (sample)",
                Type = "bar",
                Labels = new List<string> { "Aug", "Sep", "Oct", "Nov", "Dec" },
                Values = new List<decimal> { 12, 18, 15, 22, 19 },
                ValueLabel = "Bookings"
            },
            Actions = new List<ActionButtonViewModel>
            {
                new() { Text = "Back to dashboard", Url = "/Home/Index", Variant = "primary" },
                new() { Text = "Download summary", Url = null, Variant = "secondary", ConfirmMessage = "Download the sample summary now?" },
                new() { Text = "Print", IsPrint = true, Variant = "secondary" }
            }
        };
    }

    private static ResultPageViewModel BuildValidationDemo()
    {
        return new ResultPageViewModel
        {
            PageTitle = "Operation Result",
            PageSubtitle = "Sample failure state rendered by the standardized result page.",
            Result = new OperationResultViewModel
            {
                Status = OperationResultStatus.ValidationError,
                Title = "Validation failed",
                Message = "The operation was not completed. Review the issues below and try again.",
                ReferenceNumber = "OP-DEMO-2026-0087",
                Timestamp = new DateTime(2026, 12, 18, 11, 20, 0, DateTimeKind.Utc)
            },
            Summary = new List<KeyValuePair<string, string?>>
            {
                new("Operation", "Update voyage assignment"),
                new("Voyage", "VG-DEMO-0093"),
                new("Vessel", "MV Cedar Point"),
                new("Requested by", "Crew Manager demo account")
            },
            Issues = new List<ValidationIssueViewModel>
            {
                new() { Field = "Departure date", Message = "Departure date must fall inside the voyage window.", Severity = "error" },
                new() { Field = "Crew member", Message = "The selected certification expires before the assignment ends.", Severity = "error" },
                new() { Field = "Notes", Message = "Notes are optional but recommended for handover.", Severity = "warning" }
            },
            Actions = new List<ActionButtonViewModel>
            {
                new() { Text = "Back to dashboard", Url = "/Home/Index", Variant = "primary" },
                new() { Text = "Discard changes", Url = null, Variant = "danger", ConfirmMessage = "Discard all changes for this operation?" },
                new() { Text = "Print", IsPrint = true, Variant = "secondary" }
            }
        };
    }

    private static ResultPageViewModel BuildSearchDemo()
    {
        return new ResultPageViewModel
        {
            PageTitle = "Shipment Search Result",
            PageSubtitle = "Sample search and report result rendered by the standardized result page.",
            Result = new OperationResultViewModel
            {
                Status = OperationResultStatus.Info,
                Title = "Search completed",
                Message = "12 shipments match the applied filters.",
                ReferenceNumber = "SR-DEMO-2026-0031",
                Timestamp = new DateTime(2026, 12, 18, 12, 5, 0, DateTimeKind.Utc)
            },
            Filters = new List<FilterSummaryViewModel>
            {
                new() { Label = "Route", Value = "Alexandria to Rotterdam" },
                new() { Label = "Period", Value = "2026-10-01 to 2026-12-31" },
                new() { Label = "Status", Value = "In transit, Delivered" }
            },
            Kpis = new List<KpiCardViewModel>
            {
                new() { Label = "Shipments found", Value = "12", Hint = "Matching filters" },
                new() { Label = "In transit", Value = "7", Hint = "Active legs", Tone = "info" },
                new() { Label = "Delivered", Value = "5", Hint = "Completed", Tone = "success" },
                new() { Label = "Claims open", Value = "1", Hint = "Follow-up required", Tone = "warning" }
            },
            Table = new ResultTableViewModel
            {
                Title = "Matching shipments",
                Columns = new List<string> { "Shipment code", "Customer", "Vessel", "Route", "Status" },
                Rows = new List<IReadOnlyList<ResultCellViewModel>>
                {
                    new List<ResultCellViewModel>
                    {
                        new() { Text = "SHP-DEMO-10041" }, new() { Text = "Nile Delta Trading" }, new() { Text = "MV Northern Star" },
                        new() { Text = "Alexandria to Rotterdam" }, new() { Text = "In transit", Tone = "info" }
                    },
                    new List<ResultCellViewModel>
                    {
                        new() { Text = "SHP-DEMO-10042" }, new() { Text = "Suez Logistics Group" }, new() { Text = "MV Harbor Light" },
                        new() { Text = "Port Said to Hamburg" }, new() { Text = "Delivered", Tone = "success" }
                    },
                    new List<ResultCellViewModel>
                    {
                        new() { Text = "SHP-DEMO-10043" }, new() { Text = "Delta Agro Export" }, new() { Text = "MV Cedar Point" },
                        new() { Text = "Damietta to Piraeus" }, new() { Text = "Delayed", Tone = "warning" }
                    },
                    new List<ResultCellViewModel>
                    {
                        new() { Text = "SHP-DEMO-10044" }, new() { Text = "Red Sea Freight Co." }, new() { Text = "MV Northern Star" },
                        new() { Text = "Suez to Jeddah" }, new() { Text = "Claim open", Tone = "danger" }
                    }
                },
                EmptyMessage = "No shipments match the applied filters. Adjust the filters and search again."
            },
            Chart = new ResultChartViewModel
            {
                Title = "Shipments per month (sample)",
                Type = "line",
                Labels = new List<string> { "Aug", "Sep", "Oct", "Nov", "Dec" },
                Values = new List<decimal> { 6, 9, 8, 14, 12 },
                ValueLabel = "Shipments"
            },
            Pagination = new PaginationViewModel
            {
                PageIndex = 1,
                TotalPages = 3,
                TotalItems = 12
            },
            Actions = new List<ActionButtonViewModel>
            {
                new() { Text = "Back to dashboard", Url = "/Home/Index", Variant = "primary" },
                new() { Text = "Export result", Url = null, Variant = "secondary", ConfirmMessage = "Export the sample search result now?" },
                new() { Text = "Print", IsPrint = true, Variant = "secondary" }
            }
        };
    }
}
