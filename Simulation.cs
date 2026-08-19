public class SimulationResult
{
    public List<double> Samples { get; }
    public double Mean { get; }
    public double Minimum { get; }
    public double Maximum { get; }

    public SimulationResult(
        List<double> samples,
        double mean,
        double minimum,
        double maximum)
    {
        Samples = samples;
        Mean = mean;
        Minimum = minimum;
        Maximum = maximum;
    }
}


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

    public List<double> Run()
    {
        double lowerLimit = _nominal - _tolerance;
        double upperLimit = _nominal + _tolerance;

        Random random = new Random();

        List<double> samples = new List<double>();
        double sum = 0;
        for (int i = 0; i < _sampleCount; i++)
        {
            double sample = lowerLimit +
                            random.NextDouble() *
                            (upperLimit - lowerLimit);
            sum += sum;
            samples.Add(sample);
        }

        double mean = sum / _sampleCount;


        return new SimulationResult(
            samples: samples,
            mean: mean,
            minimum: samples.Min(),
            maximum: samples.Max()
        );
    }
}