namespace DSW1_T2_GARCIA_MAGALLANES_ADRIANA.Frontend.Models
{
    public class CreateBookDto
    {
        public string Title { get; set; } = null!;
        public string Author { get; set; } = null!;
        public string ISBN { get; set; } = null!;
        public int Stock { get; set; }
        public object Year { get; internal set; }
    }
}
