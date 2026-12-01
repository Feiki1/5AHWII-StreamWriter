namespace StreamWriter.Web
{
    public class FailingTextGenerator : IDailyChallengeTextGenerator
    {
        private readonly double _ratio;
        private readonly IDailyChallengeTextGenerator _inner;

        public FailingTextGenerator(double ratio, IDailyChallengeTextGenerator inner)
        {
            ArgumentNullException.ThrowIfNull(inner);

            if (double.IsNaN(ratio) || double.IsInfinity(ratio) || ratio < 0 || ratio > 1)
            {
                throw new ArgumentOutOfRangeException(nameof(ratio));
            }

            _ratio = ratio;
            _inner = inner;
        }

        public async Task<string> GetText()
        {
            if (Random.Shared.NextDouble() < _ratio)
            {
                throw new InvalidOperationException("The daily challenge text generator failed.");
            }

            return await _inner.GetText();
        }
    }
}
