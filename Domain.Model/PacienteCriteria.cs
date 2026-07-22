namespace Domain.Model
{
    public class PacienteCriteria
    {
        public string Texto { get; private set; }

        public PacienteCriteria(string texto)
        {
            Texto = texto.Trim();
        }
    }
}