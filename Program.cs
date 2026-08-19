Simulation simulation = new Simulation(
    nominal: 50.0,
    tolerance: 0.1,
    sampleCount: 100_000
);

List<double> samples = simulation.Run();

Console.WriteLine($"Number of samples: {samples.Count}");

double sum = 0;

foreach (double sample in samples)
{
    sum += sample;
}

double mean = sum / samples.Count;

Console.WriteLine($"Mean: {mean}");