namespace Tapahtumakalenteri.Models
{
    public class EventFKFree
    {
        public int Id { get; set; }

        public string? Title { get; set; }

        public string? Description { get; set; }

        public DateOnly StartDate { get; set; }

        public DateOnly EndDate { get; set; }

        public string? Location { get; set; }

        public string? Category { get; set; }

        public string? CreatedBy { get; set; }
    }
}
