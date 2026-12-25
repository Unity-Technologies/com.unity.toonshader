
namespace UnityEditor.Rendering.Toon {

internal enum ToonMaterialVersion {
    Initial = 0,  // Initial version 0.13.0-preview
    OutlineEnabledProperty = 1, // Outline on/off stored in _OutlineEnabled instead of pass state / keyword
    OutlineTransparentModeKeyword = 2, // _UTS_OUTLINE_TRANSPARENT_MODE keyword selects the URP outline pass variants of transparent materials
}
}