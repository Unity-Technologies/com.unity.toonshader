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
        EditorUtility.SetDirty(m);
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

    // Copies the old outline state (SRPDefaultUnlit pass or _DISABLE_OUTLINE keyword) into _OutlineEnabled.
    internal static void MigrateOutlineEnabled(Material m) {
        if (GetMaterialVersion(m) >= (int)ToonMaterialVersion.OutlineEnabledProperty)
            return;
        if (!m.HasProperty(ToonConstants.SHADER_PROP_OUTLINE_ENABLED_ID))
            return;

        //Built-in RP case
        bool outlineEnabled = !m.IsKeywordEnabled(ToonConstants.SHADER_KEYWORD_DISABLE_OUTLINE);

#if URP_IS_INSTALLED_FOR_UTS || HDRP_IS_INSTALLED_FOR_UTS
        // SRPDefaultUnlit did not reflect user's choice. It was enabled on both
        // 1. outline during opaque, and
        // 2.transparent (with or without outline)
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