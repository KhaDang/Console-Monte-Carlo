Simulation simulation = new Simulation(
    nominal: 50.0,
    tolerance: 0.1,
    sampleCount: 100_000
);

SimulationResult result = simulation.Run();

Console.WriteLine($" Mean: {result.Mean}");
Console.WriteLine($"Minimum: {result.Minimum}");
Console.WriteLine($"Maximum: {result.Maximum}");
