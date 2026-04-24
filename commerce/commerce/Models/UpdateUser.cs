namespace commerce.Models
{
    public class UpdateUser
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string NameAndSurname { get; set; }
        public DateTime Birthday { get; set; } // tarih tipi
    }
}
