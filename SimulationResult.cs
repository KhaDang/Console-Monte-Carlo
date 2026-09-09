public class SimulationResult
{

    public double Mean {get;}
    public double Minimum {get;}
    public double Maximum {get;}

    public double StandardDeviation {get;}

    public List<double> Samples { get; }

    public SimulationResult(
        List<double> samples,
        double mean,
        double maximum,
        double minimum,
        double standarDeviation
        )
    {
        Samples = samples;
        Maximum = maximum;
        Minimum = minimum;
        StandardDeviation = standarDeviation;
    }
    
}
