using RecipeEngine.Api.Dependencies;
using RecipeEngine.Api.Settings;
using RecipeEngine.Modules.Wrench.Models;
using RecipeEngine.Modules.Wrench.Settings;

namespace UnityToonShader.Cookbook.Settings;

public class UnityToonShaderSettings : AnnotatedSettingsBase
{
    // Path from the root of the repository where packages are located.
    readonly string[] PackagesRootPaths = { "." };

    // Only com.unity.toonshader releases. The other packages support the test projects.
    Dictionary<string, PackageOptions> PackageOptions = new()
    {
        {
            "com.unity.toonshader",
            new PackageOptions()
            {
                ReleaseOptions = new ReleaseOptions() { IsReleasing = true },
                PackJobOptions = new PackJobOptions() { PackWithPvp = true },
                CustomChecks = new HashSet<Dependency>()
                {
                    new Dependency("unity-toon-shader-test-projects", "test_trigger"),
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
    }

    public WrenchSettings Wrench { get; private set; }
}
