namespace DSW1_T2_GARCIA_MAGALLANES_ADRIANA.Frontend.Models
{
    public class LoanDto
    {
        public int Id { get; set; }

        public int BookId { get; set; }
        public string BookTitle { get; set; }

        public string StudentName { get; set; }   // <- CLAVE

        public DateTime LoanDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        public string Status
        {
            get
            {
                return ReturnDate == null ? "Prestado" : "Devuelto";
            }
        }
    }
}
