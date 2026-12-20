namespace Cirreum.Startup.Tests;

using Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Starting an application runs its startup services once, whatever other applications do.
/// </summary>
public sealed class InitializeApplicationTests {

	private static ServiceProvider NewApp(Action<IServiceCollection>? register = null) {
		var services = new ServiceCollection();
		services.AddLogging();
		register?.Invoke(services);
		services.AddApplicationInitializers();
		return services.BuildServiceProvider();
	}

	private static CountingStartupTask[] TasksOf(IServiceProvider app) =>
		[.. app.GetServices<IStartupTask>().OfType<CountingStartupTask>()];

	[Fact]
	public async Task Two_applications_in_one_process_both_start() {
		using var first = NewApp();
		using var second = NewApp();

		await first.InitializeApplicationAsync();
		await second.InitializeApplicationAsync();

		TasksOf(first).Should().ContainSingle().Which.ExecuteCount.Should().Be(1);
		TasksOf(second).Should().ContainSingle().Which.ExecuteCount.Should().Be(1);
	}

	[Fact]
	public async Task Two_containers_built_from_one_collection_both_start() {
		var services = new ServiceCollection();
		services.AddLogging();
		services.AddApplicationInitializers();
		using var first = services.BuildServiceProvider();
		using var second = services.BuildServiceProvider();

		await first.InitializeApplicationAsync();
		await second.InitializeApplicationAsync();

		TasksOf(second)[0].ExecuteCount.Should().Be(1);
	}

	[Fact]
	public async Task An_application_starts_after_another_one_failed() {
		using var failing = NewApp(s => s.AddSingleton<FailStartup>());
		var start = async () => await failing.InitializeApplicationAsync();
		await start.Should().ThrowAsync<TimeoutException>();

		using var app = NewApp();
		await app.InitializeApplicationAsync();

		TasksOf(app)[0].ExecuteCount.Should().Be(1);
	}

	[Fact]
	public async Task The_same_application_cannot_start_twice_even_from_another_scope() {
		using var app = NewApp();
		await app.InitializeApplicationAsync();
		using var scope = app.CreateScope();

		var again = async () => await scope.ServiceProvider.InitializeApplicationAsync();

		await again.Should().ThrowAsync<InvalidOperationException>().WithMessage("*already been initialized*");
	}

	[Fact]
	public async Task A_task_registered_with_a_factory_runs_once_and_the_registration_wins() {
		var mine = new CountingStartupTask();
		using var app = NewApp(s => s.AddSingleton<IStartupTask>(_ => mine));

		await app.InitializeApplicationAsync();

		mine.ExecuteCount.Should().Be(1);
		TasksOf(app).Sum(t => t.ExecuteCount).Should().Be(1);
	}

	[Fact]
	public async Task Every_task_an_application_registers_itself_runs() {
		CountingStartupTask[] mine = [new(), new()];
		using var app = NewApp(s => s
			.AddSingleton<IStartupTask>(_ => mine[0])
			.AddSingleton<IStartupTask>(_ => mine[1]));

		await app.InitializeApplicationAsync();

		mine.Should().OnlyContain(t => t.ExecuteCount == 1);
	}

}
