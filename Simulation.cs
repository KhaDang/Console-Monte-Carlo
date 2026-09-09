
public class Simulation
{
    private readonly double _nominal;
    private readonly double _tolerance;
    private readonly int _sampleCount;

    public Simulation(double nominal, double tolerance, int sampleCount)
    {
        _nominal = nominal;
        _tolerance = tolerance;
        _sampleCount = sampleCount;
    }

    public SimulationResult Run()
    {
        double lowerLimit = _nominal - _tolerance;
        double upperLimit = _nominal + _tolerance;

        Random random = new Random();

        List<double> samples = new List<double>();
        // double sum = 0;
        for (int i = 0; i < _sampleCount; i++)
        {
            double sample = lowerLimit +
                            random.NextDouble() *
                            (upperLimit - lowerLimit);
            // sum += sum;
            samples.Add(sample);
        }

        StatisticsCalculator calculator = new StatisticsCalculator();
        double mean = calculator.CalculateMean(samples);
        double minimum = calculator.CalculateMinimum(samples);
        double maximum = calculator.CalculateMaximum(samples);
        double standarDeviation = calculator.CalculateStandardDeviation(samples, mean);


        return new SimulationResult(
            samples: samples,
            mean,
            
            maximum: maximum,
            minimum: minimum,
            standarDeviation
        );


    }
}