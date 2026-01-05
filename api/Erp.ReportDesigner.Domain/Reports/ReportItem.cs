using System;
using Volo.Abp.Domain.Entities;

namespace Erp.ReportDesigner.Reports;

public class ReportItem : Entity<int>
{
    public string Name { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public byte[] LayoutData { get; set; } = Array.Empty<byte>();
}
