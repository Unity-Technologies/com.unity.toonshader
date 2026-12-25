
namespace UnityEditor.Rendering.Toon {

internal enum ToonMaterialVersion {
    Initial = 0,  // Initial version 0.13.0-preview
    OutlineEnabledProperty = 1, // Outline on/off stored in _OutlineEnabled instead of pass state / keyword
    TransparentKeyword = 2, // _UTS_TRANSPARENT keyword selects the depth pre-pass variant of the URP Outline pass
}
}