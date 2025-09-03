namespace SimpleClinic.Model
{
    public class Payment
    {
        public int PaymentID { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentMethod { get; set; } = "cash";
        public decimal AmountPaid { get; set; }
        public string AdditionalNotes { get; set; } = string.Empty;
       
    }
}
