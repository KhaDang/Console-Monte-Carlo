Simulation simulation = new Simulation(
    nominal: 50.0,
    tolerance: 0.1,
    sampleCount: 100_000
);

SimulationResult result = simulation.Run();
Console.WriteLine($"Number of samples: {result.Samples.Count}");
Console.WriteLine($"Mean: {result.Mean}");
Console.WriteLine($"Maximum: {result.Maximum}");
Console.WriteLine($"Minimum: {result.Minimum}");
Console.WriteLine($"Standard Deviation: {result.StandardDeviation}");
