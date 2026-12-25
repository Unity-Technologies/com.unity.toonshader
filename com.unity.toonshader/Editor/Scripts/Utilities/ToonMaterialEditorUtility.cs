using Unity.Rendering.Toon;
using UnityEngine;

namespace UnityEditor.Rendering.Toon {

internal static class ToonMaterialEditorUtility {
    internal static void UpgradeMaterial(Material m) {
        ApplyRenderPipelineKeyword(m);

        if (GetMaterialVersion(m) >= ToonEditorConstants.CUR_MATERIAL_VERSION)
            return;

        MigrateOutlineEnabled(m);
        ToonMaterialUtility.ApplyOutlineSettings(m);
        SetMaterialVersion(m, ToonEditorConstants.CUR_MATERIAL_VERSION);
    }

    internal static void ApplyRenderPipelineKeyword(Material m) {
#if (HDRP_IS_INSTALLED_FOR_UTS || URP_IS_INSTALLED_FOR_UTS)
        m.DisableKeyword(ToonConstants.SHADER_KEYWORD_RP_BUILTIN);
#else
        m.EnableKeyword(ToonConstants.SHADER_KEYWORD_RP_BUILTIN);
#endif
    }

    internal static int GetMaterialVersion(Material m) {

        int curVersion = 0;

        int id = ToonConstants.SHADER_PROPERTY_MATERIAL_VERSION;
        if (m.HasProperty(id)) {
            curVersion = m.GetInteger(id);
        }
        return curVersion;
    }

    internal static void SetMaterialVersion(Material m, int version) {
        int id = ToonConstants.SHADER_PROPERTY_MATERIAL_VERSION;
        if (m.HasProperty(id)) {
            m.SetInteger(id, version);
        }
    }

    // Materials older than ToonMaterialVersion.OutlineEnabledProperty stored the outline on/off state in the
    // SRPDefaultUnlit pass state (URP/HDRP) or in the _DISABLE_OUTLINE keyword (Built-in).
    // Copies that state into _OutlineEnabled. Does not change the pass state or the keyword.
    internal static void MigrateOutlineEnabled(Material m) {
        if (GetMaterialVersion(m) >= (int)ToonMaterialVersion.OutlineEnabledProperty)
            return;
        if (!m.HasProperty(ToonConstants.SHADER_PROP_OUTLINE_ENABLED_ID))
            return;

        // Built-in GUI wrote the keyword. URP/HDRP GUI never wrote it, so it is normally off there.
        bool outlineEnabled = !m.IsKeywordEnabled(ToonConstants.SHADER_KEYWORD_DISABLE_OUTLINE);

#if URP_IS_INSTALLED_FOR_UTS || HDRP_IS_INSTALLED_FOR_UTS
        // URP/HDRP GUI wrote the pass state. Transparent materials had the pass forced on (depth pre-pass),
        // so the pass state says nothing about the user's choice there: keep the keyword-based value.
        bool isTransparent = m.HasProperty(UTS3GUI.ShaderPropTransparentEnabled)
            && UTS3GUI.MaterialGetInt(m, UTS3GUI.ShaderPropTransparentEnabled) == (int)UTS3GUI.UTS_TransparentMode.On;
        if (!isTransparent) {
            outlineEnabled = m.GetShaderPassEnabled(ToonConstants.SHADER_LIGHT_MODE_NAME_FOR_OUTLINE);
        }
#endif

        m.SetFloat(ToonConstants.SHADER_PROP_OUTLINE_ENABLED_ID, outlineEnabled ? 1.0f : 0.0f);
    }

}
}