using UnityToonShader.Cookbook.Settings;
using UnityToonShader.Cookbook.Transformers;
using RecipeEngine;
using RecipeEngine.Modules.Wrench.Helpers;


// ReSharper disable once CheckNamespace
public static class Program
{
    public static int Main(string[] args)
    {
        var settings = new UnityToonShaderSettings();

        // ReSharper disable once UnusedVariable
        var engine = EngineFactory
            .Create()
            .ScanAll()
            .WithWrenchModule(settings.Wrench)
            .WithJobTransformer(new ShortPlatformNames())
            .GenerateAsync().Result;
        return engine;
    }
}
