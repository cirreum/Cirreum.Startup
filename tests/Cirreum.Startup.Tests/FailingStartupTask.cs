namespace Cirreum.Startup.Tests;

/// <summary>Fails once when the container holds a <see cref="FailStartup"/>.</summary>
internal sealed class FailingStartupTask(IServiceProvider services) : IStartupTask {

	public int Order => 1;

	public ValueTask ExecuteAsync() => services.GetService(typeof(FailStartup)) is null
		? ValueTask.CompletedTask
		: throw new TimeoutException();

}
