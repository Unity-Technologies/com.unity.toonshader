using RecipeEngine.Api.Jobs;

namespace UnityToonShader.Cookbook.Transformers;

// Wrench names jobs after the exact agent image (e.g. "ubuntu2204", "macos13arm").
// Show the OS family instead. Only the display name changes; job IDs stay the same.
public class ShortPlatformNames : IThreadSafeJobTransformer
{
    static readonly (string From, string To)[] Suffixes =
    {
        (" - ubuntu2204", " - linux"),
        (" - macos13arm", " - mac"),
        (" - macos13", " - mac"),
    };

    public bool AppliesTo(Job job) => job.Name is { } name && Suffixes.Any(s => name.EndsWith(s.From));

    public IJobBuilder Transform(IJobBuilder jobBuilder)
    {
        string name = jobBuilder.Name!;
        (string from, string to) = Suffixes.First(s => name.EndsWith(s.From));
        string id = jobBuilder.Id;
        return jobBuilder
            .WithName(name[..^from.Length] + to)
            .WithId(id);
    }
}
