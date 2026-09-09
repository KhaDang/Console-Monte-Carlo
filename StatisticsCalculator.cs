public class StatisticsCalculator
{
    public double CalculateMean(List<double> samples)
    {
        double sum = 0;

        foreach (double sample in samples)
        {
            sum += sample;
        }

        return sum / samples.Count;
    }

    public double CalculateMinimum(List<double> samples)
    {
        double minimum = samples[0];

        foreach (double sample in samples)
        {
            if (sample < minimum)
            {
                minimum = sample;
            }
        }

        return minimum;
    }

    public double CalculateMaximum(List<double> samples)
    {
        double maximum = samples[0];

        foreach (double sample in samples)
        {
            if (sample > maximum)
            {
                maximum = sample;
            }
        }

        return maximum;
    }

    public double CalculateStandardDeviation(
        List<double> samples,
        double mean)
    {
        double sumOfSquaredDifferences = 0;

        foreach (double sample in samples)
        {
            double difference = sample - mean;
            double squaredDifference = difference * difference;

            sumOfSquaredDifferences += squaredDifference;
        }

        double variance =
            sumOfSquaredDifferences / samples.Count;

        return Math.Sqrt(variance);
    }
}