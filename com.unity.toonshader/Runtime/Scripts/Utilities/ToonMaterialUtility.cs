using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Unity.Rendering.Toon {

internal static class ToonMaterialUtility {
    internal static bool IsOutlineEnabled(Material m) {
        int id = ToonConstants.SHADER_PROP_OUTLINE_ENABLED_ID;
        return !m.HasProperty(id) || m.GetFloat(id) != 0;
    }

    // Outline on opaque materials: drawn by the "Outline" pass (LightMode SRPDefaultUnlit).
    // Outline on transparent materials (URP only): drawn by the "OutlineTransparent" pass (LightMode UniversalForward),
    // while the SRPDefaultUnlit pass becomes a depth pre-pass.
    //
    //  transparent | outline | SRPDefaultUnlit pass | UniversalForward pass | ColorMask | Cull  | _UTS_OUTLINE_TRANSPARENT_MODE (URP) | _DISABLE_OUTLINE (BiRP)
    //  ------------+---------+----------------------+-----------------------+-----------+-------+-------------------------------------+------------------------
    //  off         | off     | disabled             | disabled              | 15        | Front | off                                 | on
    //  off         | on      | enabled              | disabled              | 15        | Front | off                                 | off
    //  on          | off     | enabled (pre-pass)   | disabled              | 0         | Back  | on                                  | on
    //  on          | on      | enabled (pre-pass)   | enabled               | 0         | Back  | on                                  | off
    internal static void ApplyOutlineSettings(Material m) {
        bool outlineEnabled = IsOutlineEnabled(m);
        int transparentId = ToonConstants.SHADER_PROP_TRANSPARENT_ENABLED_ID;
        bool isTransparent = m.HasProperty(transparentId) && (int)m.GetFloat(transparentId) != 0;

#if !(URP_IS_INSTALLED_FOR_UTS || HDRP_IS_INSTALLED_FOR_UTS)
        if (outlineEnabled) {
            m.DisableKeyword(ToonConstants.SHADER_KEYWORD_DISABLE_OUTLINE);
        } else {
            m.EnableKeyword(ToonConstants.SHADER_KEYWORD_DISABLE_OUTLINE);
        }
#endif

#if URP_IS_INSTALLED_FOR_UTS || HDRP_IS_INSTALLED_FOR_UTS
        // Material.GetTag() reads SubShader tags and LightMode is a Pass tag, so this normally returns the default.
        if (m.GetTag("LightMode", false, ToonConstants.SHADER_LIGHT_MODE_NAME_FOR_OUTLINE) != ToonConstants.SHADER_LIGHT_MODE_NAME_FOR_OUTLINE)
            return;
#endif

        if (isTransparent) {
            m.SetShaderPassEnabled(ToonConstants.SHADER_LIGHT_MODE_NAME_FOR_OUTLINE, true);
#if URP_IS_INSTALLED_FOR_UTS
            m.SetShaderPassEnabled(ToonConstants.SHADER_LIGHT_MODE_NAME_FOR_TRANSPARENT_OUTLINE, outlineEnabled);
            m.EnableKeyword(ToonConstants.SHADER_KEYWORD_OUTLINE_TRANSPARENT_MODE);
#endif
            m.SetFloat(ToonConstants.SHADER_PROP_OUTLINE_COLOR_MASK_ID, 0);
            m.SetFloat(ToonConstants.SHADER_PROP_OUTLINE_CULL_MODE_ID, (int)CullMode.Back);
        } else {
            m.SetShaderPassEnabled(ToonConstants.SHADER_LIGHT_MODE_NAME_FOR_OUTLINE, outlineEnabled);
#if URP_IS_INSTALLED_FOR_UTS
            m.SetShaderPassEnabled(ToonConstants.SHADER_LIGHT_MODE_NAME_FOR_TRANSPARENT_OUTLINE, false);
            m.DisableKeyword(ToonConstants.SHADER_KEYWORD_OUTLINE_TRANSPARENT_MODE);
#endif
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