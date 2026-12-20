namespace Cirreum.Startup.Tests;

using Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Which assemblies are scanned, and which interface a service is registered under.
/// </summary>
public sealed class DiscoveryTests {

	private interface IUser;
	private interface IUserSessionCache;
	private interface IMarkedCache : IAutoInitialize;

	private sealed class UserSessionCache<T> : IUser, IUserSessionCache, IAutoInitialize {
		public ValueTask InitializeAsync() => default;
	}

	private sealed class DefaultUserSessionCache<T> : IUser, IUserSessionCache, IAutoInitialize {
		public ValueTask InitializeAsync() => default;
	}

	private sealed class UserSessionCacheMarkedCache<T> : IUserSessionCache, IMarkedCache {
		public ValueTask InitializeAsync() => default;
	}

	[Theory]
	[InlineData(typeof(UserSessionCache<int>), typeof(IUserSessionCache))]
	[InlineData(typeof(DefaultUserSessionCache<int>), typeof(IUserSessionCache))]
	[InlineData(typeof(UserSessionCacheMarkedCache<int>), typeof(IMarkedCache))]
	public void A_service_is_registered_under_the_interface_that_fits_its_name_best(Type implementation, Type expected) {
		var services = new ServiceCollection();

		services.RegisterAutoInitializeCandidate(implementation, ServiceLifetime.Singleton, new HashSet<ServiceDescriptor>());

		services.Single(d => d.ImplementationType == implementation).ServiceType.Should().Be(expected);
	}

	[Theory]
	[InlineData("Violations.Api", false)]
	[InlineData("AzureOps", false)]
	[InlineData("SystemsCo.Domain", false)]
	[InlineData("Azure.Core", true)]
	[InlineData("System", true)]
	[InlineData("microsoft.Extensions.Logging", true)]
	public void Only_whole_name_segments_are_excluded(string assemblyName, bool excluded) =>
		ServiceCollectionExtensions.IsExcludedName(assemblyName).Should().Be(excluded);

	[Fact]
	public void An_assembly_is_scanned_when_it_reaches_the_library_through_another() {
		var found = ServiceCollectionExtensions.FindDependents(new Dictionary<string, string[]> {
			["App"] = ["Seeding", "Unrelated"],
			["Seeding"] = ["Data.Base"],
			["Data.Base"] = ["Cirreum.Startup"],
			["Unrelated"] = ["System.Runtime"],
		}, "Cirreum.Startup");

		found.Should().BeEquivalentTo("App", "Seeding", "Data.Base");
	}

}
