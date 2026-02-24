namespace leadFlows.Models
{
    public class Lead
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string Company { get; set; } = null!;

    }
}
