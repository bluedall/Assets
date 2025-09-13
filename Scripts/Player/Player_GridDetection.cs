using System.Collections.Generic;
using UnityEngine;

public class Player_GridDetection : MonoBehaviour
{
    [SerializeField] LayerMask layerMask;
    [SerializeField] float rayDistance = 100f;
    [SerializeField] Camera camera;

    Grid_Highlighter lastHighlighter;
    Ray ray;
    RaycastHit hit;
    bool detected;
    #region AccessToAllGrids
    Dictionary<string, Grid_Highlighter> allGrids = new Dictionary<string, Grid_Highlighter>();
    private void Start()
    {
        if (camera == null)
            camera = Camera.main;

        AccessToAllGrids();
    }
    void AccessToAllGrids()
    {
        var grids = GameObject.FindObjectsByType<Grid_Highlighter>(FindObjectsSortMode.None);
        foreach (var grid in grids)
        {
            if (!allGrids.ContainsKey(grid.gameObject.name))
                allGrids.Add(grid.gameObject.name, grid);
        }
    }
    #endregion
    public bool RayToDetectGrid(ref RaycastHit hitInfo)
    {
        detected = false;

        if (Player_State.Instance.PlayerState == E_PlayerState.SelectPredefinedGrids)
        {
            ray = camera.ScreenPointToRay(Input.mousePosition);

            detected = Physics.Raycast(ray, out hit, rayDistance, layerMask);
            if (detected)
            {
                hitInfo = hit;
                ChangeGridColor(hit, true);
            }
            else
            {
                ResetLastHighlight(); // دیگه نباید از hit.transform استفاده کنی
            }
        }
        return detected;
    }

    void ChangeGridColor(RaycastHit hit, bool canPlace)
    {
        string name = hit.transform.name;

        if (allGrids.TryGetValue(name, out Grid_Highlighter gridHighlighter))
        {
            // اگه گرید جدید باشه → قبلی رو ریست کن
            if (lastHighlighter != null && lastHighlighter != gridHighlighter)
                lastHighlighter.ResetHighlight();

            gridHighlighter.Highlight(canPlace);
            lastHighlighter = gridHighlighter;
        }
    }

    void ResetLastHighlight()
    {
        if (lastHighlighter != null)
        {
            lastHighlighter.ResetHighlight();
            lastHighlighter = null;
        }
    }

    private void OnDrawGizmos()
    {
        if (camera != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(camera.transform.position, hit.point);
        }
    }
}
