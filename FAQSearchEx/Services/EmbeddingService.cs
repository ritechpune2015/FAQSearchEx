using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using Microsoft.ML.Tokenizers;

namespace FAQSearchEx.Services
{
    public class EmbeddingService : IEmbeddingService
    {
        private readonly InferenceSession _session;
        private readonly BertTokenizer _tokenizer;

        public EmbeddingService()
        { 
          _session=new InferenceSession("AIModels/model.onnx");
          _tokenizer =BertTokenizer.Create("AIModels/vocab.txt");
        }
        public float[] GenerateEmbedding(
          string text)
        {
            // Tokenization

            var ids =
                _tokenizer.EncodeToIds(text);

            // Add [CLS] and [SEP]

            var tokenIds =
                _tokenizer.BuildInputsWithSpecialTokens(
                    ids);

            // Attention Mask

            long[] attentionMask =
                Enumerable
                    .Repeat(
                        1L,
                        tokenIds.Count)
                    .ToArray();

            // Token Type IDs

            long[] tokenTypeIds =
                _tokenizer
                    .CreateTokenTypeIdsFromSequences(
                        ids)
                    .Select(x => (long)x)
                    .ToArray();

            // ==================================
            // CREATE TENSORS
            // ==================================

            var inputIdsTensor =
                new DenseTensor<long>(
                    tokenIds
                        .Select(x => (long)x)
                        .ToArray(),
                    new[] { 1, tokenIds.Count });

            var attentionTensor =
                new DenseTensor<long>(
                    attentionMask,
                    new[] { 1, attentionMask.Length });

            var tokenTypeTensor =
                new DenseTensor<long>(
                    tokenTypeIds,
                    new[] { 1, tokenTypeIds.Length });

            // ==================================
            // CREATE ONNX INPUTS
            // ==================================

            var inputs =
                new List<NamedOnnxValue>
                {
             NamedOnnxValue.CreateFromTensor(
                 "input_ids",
                 inputIdsTensor),

             NamedOnnxValue.CreateFromTensor(
                 "attention_mask",
                 attentionTensor),

             NamedOnnxValue.CreateFromTensor(
                 "token_type_ids",
                 tokenTypeTensor)
                };

            // ==================================
            // RUN MODEL
            // ==================================

            using var results =
                _session.Run(inputs);

            var output =
                results
                    .First()
                    .AsTensor<float>();

            Console.WriteLine(
                output.Dimensions[0]);

            Console.WriteLine(
                output.Dimensions[1]);

            Console.WriteLine(
                output.Dimensions[2]);

            // Temporary

            int seqLength = output.Dimensions[1];

            int hiddenSize = output.Dimensions[2];

            float[] sentenceEmbedding =
                new float[hiddenSize];

            for (int token = 0; token < seqLength; token++)
            {
                for (int dim = 0; dim < hiddenSize; dim++)
                {
                    sentenceEmbedding[dim] +=
                        output[0, token, dim];
                }
            }

            for (int dim = 0; dim < hiddenSize; dim++)
            {
                sentenceEmbedding[dim] /= seqLength;
            }

            return sentenceEmbedding;
        }

    }
}
