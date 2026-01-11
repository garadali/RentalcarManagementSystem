namespace RentalcarManagementSystem.Models
{
    public class Payment
    {
        public int PaymentID { get; set; }
      

        public DateTime PaymentDate { get; set; }
        public decimal AmountPaid { get; set; }
        public string PaymentMethod { get; set; }
    }
}