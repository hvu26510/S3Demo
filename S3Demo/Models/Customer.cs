namespace S3Demo.Models
{
    public class Customer
    {
        public int CustomerID { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public Customer()
        {
            CustomerID = 1;
            Name = "Thepv";
            Address = "Tphcm";
        }

    }
}
