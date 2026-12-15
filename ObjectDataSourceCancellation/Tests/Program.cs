using ObjectDataSourceCancellation.CarsLibrary;
using Telerik.Reporting;

await Verify("TRDP preserves the Cars business-object binding", () =>
{
    using var stream = File.OpenRead(Path.Combine(AppContext.BaseDirectory, "Reports", "Cars.trdp"));
    using var report = (Report)new ReportPackager().Unpackage(stream);
    if (report.DataSource is not ObjectDataSource source ||
        source.DataSource is not Type type || type != typeof(CarsDataSource) ||
        source.DataMember != nameof(CarsDataSource.GetCars))
    {
        throw new InvalidOperationException("The packaged report lost its Cars data-source binding.");
    }

    return Task.CompletedTask;
});

await Verify("Normal retrieval returns all seven cars", async () =>
{
    var cars = await Task.Run(() => new CarsDataSource().GetCars(Guid.NewGuid().ToString()).ToList());
    if (cars.Count != 7 || cars[0].Manufacturer != "Honda" || cars[^1].Manufacturer != "Lotus")
    {
        throw new InvalidOperationException("The Cars data does not match the sample.");
    }
});

await Verify("Pre-canceled token prevents retrieval", async () =>
{
    using var cancellation = new CancellationTokenSource();
    cancellation.Cancel();
    var source = new CarsDataSource { CancellationToken = cancellation.Token };
    await ExpectCancellation(Task.Run(() => source.GetCars(Guid.NewGuid().ToString()).ToList()), cancellation.Token);
});

await Verify("Cancellation interrupts retrieval", async () =>
{
    using var cancellation = new CancellationTokenSource();
    var source = new CarsDataSource { CancellationToken = cancellation.Token };
    var retrieval = Task.Run(() => source.GetCars(Guid.NewGuid().ToString()).ToList());
    await Task.Delay(TimeSpan.FromMilliseconds(100));
    if (retrieval.IsCompleted)
    {
        throw new InvalidOperationException("Retrieval did not reach the simulated I/O.");
    }

    cancellation.Cancel();
    await ExpectCancellation(retrieval.WaitAsync(TimeSpan.FromSeconds(5)), cancellation.Token);
});

await Verify("Cancellation stops enumeration after the first car", async () =>
{
    using var cancellation = new CancellationTokenSource();
    var source = new CarsDataSource { CancellationToken = cancellation.Token };
    using var cars = source.GetCars(Guid.NewGuid().ToString()).GetEnumerator();
    if (!await Task.Run(cars.MoveNext) || cars.Current.Manufacturer != "Honda")
    {
        throw new InvalidOperationException("The first car was not returned.");
    }

    cancellation.Cancel();
    await ExpectCancellation(Task.Run(cars.MoveNext).WaitAsync(TimeSpan.FromSeconds(5)), cancellation.Token);
});

static async Task ExpectCancellation(Task task, CancellationToken expectedToken)
{
    try
    {
        await task;
    }
    catch (OperationCanceledException exception) when (exception.CancellationToken == expectedToken)
    {
        return;
    }

    throw new InvalidOperationException("Retrieval did not propagate the assigned cancellation token.");
}

static async Task Verify(string name, Func<Task> test)
{
    await test();
    Console.WriteLine("PASS: " + name);
}
