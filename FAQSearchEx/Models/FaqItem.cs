namespace FAQSearchEx.Models
{
    public class FaqItem
    {
        public string Question { get; set; }
        public string Answer { get; set; }
        public float[] Embedding { get; set; }
    }

}
