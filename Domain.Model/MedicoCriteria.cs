namespace Domain.Model
{
    public class MedicoCriteria
    {
        public string Texto { get; private set; }

        public MedicoCriteria(string texto)
        {
            Texto = texto.Trim();
        }
    }
}