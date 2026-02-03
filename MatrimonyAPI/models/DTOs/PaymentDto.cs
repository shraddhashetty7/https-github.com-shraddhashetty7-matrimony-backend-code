public class PaymentDto
{
    public int UserId { get; set; }
    public decimal Amount { get; set; }

    public required string PaymentMethod { get; set; }
    public required string TransactionId { get; set; }
}
