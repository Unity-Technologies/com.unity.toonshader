using RecipeEngine.Api.Dependencies;
using RecipeEngine.Api.Extensions;
using RecipeEngine.Api.Jobs;
using RecipeEngine.Api.Recipes;
using RecipeEngine.Modules.Wrench.Models;
using UnityToonShader.Cookbook.Settings;

namespace UnityToonShader.Cookbook.Recipes;

// Wrench only triggers on release branches, so PRs and master need their own triggers.
public class TriggerJobs : RecipeBase
{
    const string MainBranch = "master";

    // PRs run every platform on this editor, and only Ubuntu on the others.
    const string PrFullPlatformEditor = "6000.0";

    // Gates PRs, master and promotion on the Android and iOS player tests.
    public const string MobileTestsJobId = "mobile_tests";

    readonly UnityToonShaderSettings _settings;

    public TriggerJobs(UnityToonShaderSettings settings)
    {
        _settings = settings;
    }

    protected override ISet<Job> LoadJobs()
        => Combine.Collections(GetTriggers()).SelectJobs();

    ISet<IJobBuilder> GetTriggers()
    {
        HashSet<IJobBuilder> builders = new();

        builders.Add(JobBuilder.Create("Mobile Tests")
            .WithDependencies(_settings.MobileTestJobs));
        Dependency mobileTests = new(this, MobileTestsJobId);

        foreach (string packageName in _settings.Wrench.PackagesToRelease)
        {
            ISet<Dependency> validationJobs = _settings.Wrench.WrenchJobs[packageName][JobTypes.Validation];

            IEnumerable<Dependency> prJobs = validationJobs.Where(d =>
                d.JobId.Contains($" {PrFullPlatformEditor} ") || d.JobId.Contains("ubuntu"));

            builders.Add(JobBuilder.Create($"Trigger {packageName} PR Validation")
                .WithDependencies(prJobs.Append(mobileTests))
                .WithPullRequestTrigger(pr => pr.WithTargetBranch(MainBranch).And().ExcludeDraft(), cancelOldCi: true));

            builders.Add(JobBuilder.Create($"Trigger {packageName} All Validation")
                .WithDependencies(validationJobs.Append(mobileTests))
                .WithPushTrigger(push => push.WithBranch(MainBranch)));
        }

        return builders;
    }
}
