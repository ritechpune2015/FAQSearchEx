namespace FAQSearchEx.Services
{
    public interface IEmbeddingService
    {
        float[] GenerateEmbedding(string text);
    }

}
