using UnityEngine;

public class Grid_Highlighter : MonoBehaviour
{
    [SerializeField] private Color highlightColor = Color.green;
    [SerializeField] private Color defaultColor = Color.white;

    [SerializeField] MeshRenderer meshRenderer;

    public void Highlight(bool isGreen)
    {
        if (isGreen)
        {
            meshRenderer.material.color = highlightColor;
        }
        else
        {
            ResetHighlight();
        }
    }

    public void ResetHighlight()
    {
        meshRenderer.material.color = defaultColor;
    }
}
