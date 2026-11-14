using UnityEngine;
using System.Collections.Generic;

#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

public class MultiRendererFillController : MonoBehaviour
{
    [Header("Target Renderers")]
    [SerializeField] private List<Renderer> renderers = new List<Renderer>();

    [Header("Fill Settings")]
    [Range(0f, 1f)] [SerializeField] private float fillColor = 1f;
    [Range(0f, 1f)] [SerializeField] private float fillAlpha = 1f;

    private static readonly int FillColorId = Shader.PropertyToID("_FillColor");
    private static readonly int FillAlphaId = Shader.PropertyToID("_FillAlpha");

    private MaterialPropertyBlock propBlock;

    private void OnEnable()
    {
        UpdatePropertyBlock();
    }

    private void OnValidate()
    {
        UpdatePropertyBlock();
    }

    /// <summary>
    /// Cập nhật giá trị Fill Color và áp dụng lên các Renderer.
    /// </summary>
    public void ApplyFillColor(float fillValue)
    {
        fillColor = fillValue;
        UpdatePropertyBlock();
    }

    /// <summary>
    /// Cập nhật giá trị Fill Alpha và áp dụng lên các Renderer.
    /// </summary>
    public void ApplyFillAlpha(float fillValue)
    {
        fillAlpha = fillValue;
        UpdatePropertyBlock();
    }

    public void UpdatePropertyBlock()
    {
        if (renderers == null || renderers.Count == 0) return;

        if (propBlock == null)
        {
            propBlock = new MaterialPropertyBlock();
        }

        int count = renderers.Count;
        for (int i = 0; i < count; i++)
        {
            Renderer renderer = renderers[i];
            if (renderer == null) continue;

            renderer.GetPropertyBlock(propBlock);
            propBlock.SetFloat(FillColorId, fillColor);
            propBlock.SetFloat(FillAlphaId, fillAlpha);
            renderer.SetPropertyBlock(propBlock);
        }
    }

    [ContextMenu("Replace Shader To OmniShader - Fill : Standard")]
    public void ReplaceShaderToOmniFillStandard()
    {
#if UNITY_EDITOR
        Shader shader = Shader.Find("OmniShader - Fill : Standard");
        if (shader == null)
        {
            shader = AssetDatabase.LoadAssetAtPath<Shader>("Assets/_DaoDV/Shader/CustomOmniShaderStandard.shader");
        }

        if (shader == null)
        {
            Debug.LogWarning("ReplaceShaderToOmniFillStandard: shader not found at path or by name.");
            return;
        }

        if (renderers == null || renderers.Count == 0) return;

        for (int i = 0; i < renderers.Count; i++)
        {
            Renderer renderer = renderers[i];
            if (renderer == null) continue;

            Material[] mats = renderer.sharedMaterials;
            bool anyChanged = false;
            for (int m = 0; m < mats.Length; m++)
            {
                if (mats[m] == null) continue;
                mats[m].shader = shader;
                EditorUtility.SetDirty(mats[m]);
                anyChanged = true;
            }

            if (anyChanged)
            {
                renderer.sharedMaterials = mats;
            }
        }

        EditorSceneManager.MarkAllScenesDirty();
#else
        Debug.LogWarning("ReplaceShaderToOmniFillStandard can only be run in the Unity Editor.");
#endif
    }
}
