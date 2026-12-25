
namespace UnityEditor.Rendering.Toon {

internal enum ToonMaterialVersion {
    Initial = 0,  // Initial version 0.13.0-preview
    OutlineEnabledProperty = 1, // Outline on/off stored in _OutlineEnabled instead of pass state / keyword
}
}