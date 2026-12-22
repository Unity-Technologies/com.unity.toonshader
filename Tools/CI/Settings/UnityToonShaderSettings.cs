using RecipeEngine.Api.Dependencies;
using RecipeEngine.Api.Settings;
using RecipeEngine.Modules.Wrench.Models;
using RecipeEngine.Modules.Wrench.Platforms;
using RecipeEngine.Modules.Wrench.Settings;
using UnityToonShader.Cookbook.Recipes;

namespace UnityToonShader.Cookbook.Settings;

public class UnityToonShaderSettings : AnnotatedSettingsBase
{
    // Path from the root of the repository where packages are located.
    readonly string[] PackagesRootPaths = { "." };

    const string ReleasingPackage = "com.unity.toonshader";

    static readonly StandalonePlatformType[] MobilePlatforms =
    {
        StandalonePlatformType.AndroidDevice,
        StandalonePlatformType.IOSDevice,
    };

    // Only com.unity.toonshader releases. The other packages support the test projects.
    Dictionary<string, PackageOptions> PackageOptions = new()
    {
        {
            ReleasingPackage,
            new PackageOptions()
            {
                ReleaseOptions = new ReleaseOptions() { IsReleasing = true },
                PackJobOptions = new PackJobOptions() { PackWithPvp = true },
                CustomChecks = new HashSet<Dependency>()
                {
                    new Dependency("unity-toon-shader-test-projects", "test_trigger"),
                    new Dependency("trigger-jobs", TriggerJobs.MobileTestsJobId),
                },
            }
        },
        {
            "com.unity.toon-graphics-test",
            new PackageOptions() { ReleaseOptions = new ReleaseOptions() { IsReleasing = false } }
        },
        {
            "com.unity.toon-reference-images",
            new PackageOptions() { ReleaseOptions = new ReleaseOptions() { IsReleasing = false } }
        },
    };

    public UnityToonShaderSettings()
    {
        Wrench = new WrenchSettings(
            PackagesRootPaths,
            PackageOptions
        );

        AddMobileTests(Wrench.Packages[ReleasingPackage]);
    }

    // Device testing is costly, so it runs only on the oldest and newest editors.
    void AddMobileTests(WrenchPackage package)
    {
        List<UnityEditor> sorted = package.UnityEditors.OrderBy(e => e.Version).ToList();
        UnityEditor[] editors = { sorted.First(), sorted.Last() };
        foreach (UnityEditor editor in editors.Distinct())
        {
            foreach (StandalonePlatformType platform in MobilePlatforms)
            {
                editor.StandalonePlatforms.Add(
                    new StandalonePlatform(platform),
                    new StandaloneTestingOptions(platform));

                // Wrench does not list player jobs in WrenchJobs, so match its job naming.
                MobileTestJobs.Add(new Dependency("wrench/PlayerTest",
                    $"Test Player - {ReleasingPackage} - {platform} - {editor.Version}"));
            }
        }
    }

    public WrenchSettings Wrench { get; private set; }

    public List<Dependency> MobileTestJobs { get; } = new();
}
