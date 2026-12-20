namespace Cirreum.Startup.Tests;

/// <summary>Found by the scan in every test that runs it.</summary>
internal sealed class CountingStartupTask : IStartupTask {

	public int ExecuteCount;

	public int Order => 0;

	public ValueTask ExecuteAsync() {
		this.ExecuteCount++;
		return ValueTask.CompletedTask;
	}

}
