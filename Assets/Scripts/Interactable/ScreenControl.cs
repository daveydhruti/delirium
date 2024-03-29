using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScreenControl : MonoBehaviour
{
    [SerializeField] private Material staticMat;
    [SerializeField] private Material greenMat;
    private SkinnedMeshRenderer skinnedRenderer;

    void Awake()
    {
        skinnedRenderer = GetComponent<SkinnedMeshRenderer>();
    }

    public void setStatic()
    {
        Material[] materials = skinnedRenderer.materials;
        if (materials.Length > 1) // Check if there are at least two materials
        {
            materials[1] = staticMat; // Change the second material
            skinnedRenderer.materials = materials; // Apply the changes back
        }
    }

    public void setGreen()
    {
        Material[] materials = skinnedRenderer.materials;
        if (materials.Length > 1) // Check if there are at least two materials
        {
            materials[1] = greenMat; // Change the second material
            skinnedRenderer.materials = materials; // Apply the changes back
        }
    }
}
