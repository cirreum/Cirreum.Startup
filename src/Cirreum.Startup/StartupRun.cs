namespace Cirreum.Startup;

/// <summary>
/// Whether the application that owns the container has started. A singleton, so that each application has its own.
/// </summary>
internal sealed class StartupRun {

	private int _started;

	/// <summary>Returns <see langword="true"/> the first time, and <see langword="false"/> after that.</summary>
	public bool TryStart() => Interlocked.Exchange(ref this._started, 1) == 0;

}
