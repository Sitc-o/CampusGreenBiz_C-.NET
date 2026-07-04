namespace CampusGreenBiz.Application.DTOs.Payments;

public class VietQRRequestDto
{
    public Guid OrderId { get; set; }
}

public class VietQRResponseDto
{
    public string QRCodeUrl { get; set; } = string.Empty;
    public string BankAccount { get; set; } = string.Empty;
    public string BankName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string TransferContent { get; set; } = string.Empty;
    public string OrderCode { get; set; } = string.Empty;
}
