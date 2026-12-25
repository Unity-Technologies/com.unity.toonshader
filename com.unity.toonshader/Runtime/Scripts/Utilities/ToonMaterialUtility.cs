using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Unity.Rendering.Toon {

internal static class ToonMaterialUtility {
    internal static bool IsOutlineEnabled(Material m) {
        int id = ToonConstants.SHADER_PROP_OUTLINE_ENABLED_ID;
        return !m.HasProperty(id) || m.GetFloat(id) != 0;
    }

    // The Outline pass (LightMode SRPDefaultUnlit) draws the inverted-hull outline on opaque materials,
    // and is used as a depth pre-pass on transparent materials.
    //
    //  transparent | outline | SRPDefaultUnlit pass | ColorMask | Cull  | _DISABLE_OUTLINE (BiRP)
    //  ------------+---------+----------------------+-----------+-------+------------------------
    //  off         | off     | disabled             | 15        | Front | on
    //  off         | on      | enabled              | 15        | Front | off
    //  on          | off     | enabled (pre-pass)   | 0         | Back  | on
    //  on          | on      | enabled (pre-pass)   | 0         | Back  | off
    //
    // The pass state (URP/HDRP) and the keyword (Built-in) are both written regardless of the installed
    // pipeline packages, so they stay consistent when the project switches pipelines.
    internal static void ApplyOutlineSettings(Material m) {
        bool outlineEnabled = IsOutlineEnabled(m);
        int transparentId = ToonConstants.SHADER_PROP_TRANSPARENT_ENABLED_ID;
        bool isTransparent = m.HasProperty(transparentId) && (int)m.GetFloat(transparentId) != 0;

        if (outlineEnabled) {
            m.DisableKeyword(ToonConstants.SHADER_KEYWORD_DISABLE_OUTLINE);
        } else {
            m.EnableKeyword(ToonConstants.SHADER_KEYWORD_DISABLE_OUTLINE);
        }

        const string OUTLINE_LIGHT_MODE = ToonConstants.SHADER_LIGHT_MODE_NAME_FOR_OUTLINE;
#if URP_IS_INSTALLED_FOR_UTS || HDRP_IS_INSTALLED_FOR_UTS
        // Material.GetTag() reads SubShader tags and LightMode is a Pass tag, so this normally returns the default.
        // Kept from the former SetupTransparentModeForOutline(): if the active SubShader declares another
        // LightMode, only apply the on/off state to the pass.
        if (m.GetTag("LightMode", false, OUTLINE_LIGHT_MODE) != OUTLINE_LIGHT_MODE) {
            m.SetShaderPassEnabled(OUTLINE_LIGHT_MODE, outlineEnabled);
            return;
        }
#endif

        if (isTransparent) {
            m.SetShaderPassEnabled(OUTLINE_LIGHT_MODE, true);
            m.SetFloat(ToonConstants.SHADER_PROP_OUTLINE_COLOR_MASK_ID, 0);
            m.SetFloat(ToonConstants.SHADER_PROP_OUTLINE_CULL_MODE_ID, (int)CullMode.Back);
        } else {
            m.SetShaderPassEnabled(OUTLINE_LIGHT_MODE, outlineEnabled);
            m.SetFloat(ToonConstants.SHADER_PROP_OUTLINE_COLOR_MASK_ID, (int)ColorWriteMask.All);
            m.SetFloat(ToonConstants.SHADER_PROP_OUTLINE_CULL_MODE_ID, (int)CullMode.Front);
        }
    }

    internal static Dictionary<string, MaterialPropertyValue> CaptureMaterialValues(Material mat) {
        
        Dictionary<string, MaterialPropertyValue> store = new Dictionary<string, MaterialPropertyValue>();
        Shader shader = mat.shader;
        int count = shader.GetPropertyCount();
        for (int i = 0; i < count; i++) {
            string name = shader.GetPropertyName(i);
            
            if (!mat.HasProperty(name)) 
                continue;
            MaterialPropertyValue value = MaterialPropertyValue.FromMaterial(mat, i);
            store[name] = value;
        }
        return store;
    }

}

}