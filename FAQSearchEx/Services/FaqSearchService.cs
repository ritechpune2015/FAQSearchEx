using CsvHelper;
using FAQSearchEx.Models;
using System.Globalization;

namespace FAQSearchEx.Services
{
    public class FaqSearchService
    {
        private readonly List<FaqItem> _faqs;

        private readonly IEmbeddingService _embeddingService;

        public FaqSearchService(IEmbeddingService embeddingService)
        {
            _embeddingService = embeddingService;
            _faqs = LoadFaqs();
            foreach (var faq in _faqs)
            {
                faq.Embedding =
                    _embeddingService
                    .GenerateEmbedding(
                        faq.Question);
            }
        }


        private List<FaqItem> LoadFaqs()
        {
            using var reader =
                new StreamReader("Data/faq.csv");

            using var csv =
                new CsvReader(
                    reader,
                    CultureInfo.InvariantCulture);

            return csv.GetRecords<FaqItem>()
                      .ToList();
        }

    private double CosineSimilarity(
      float[] a,
      float[] b)
        {
            double dot = 0;

            double magA = 0;

            double magB = 0;

            for (int i = 0; i < a.Length; i++)
            {
                dot += a[i] * b[i];

                magA += a[i] * a[i];

                magB += b[i] * b[i];
            }

            double denominator =
                Math.Sqrt(magA) *
                Math.Sqrt(magB);

            if (denominator == 0)
                return 0;

            return dot / denominator;
        }

     public string Search( string question)
        {
            var queryEmbedding =
                _embeddingService
                    .GenerateEmbedding(
                        question);

            double bestScore = -1;

            string answer =
                "No answer found";

            foreach (var faq in _faqs)
            {
                double score =
                    CosineSimilarity(
                        queryEmbedding,
                        faq.Embedding);

                Console.WriteLine(
                    $"{faq.Question} => {score}");

                if (score > bestScore)
                {
                    bestScore = score;
                    answer = faq.Answer;
                }
            }

            Console.WriteLine(
                $"Best Score = {bestScore}");

            return answer;
        }

    }
}
