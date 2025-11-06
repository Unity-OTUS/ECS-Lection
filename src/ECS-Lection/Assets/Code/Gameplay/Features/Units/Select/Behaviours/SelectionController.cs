using System.Collections.Generic;
using Code._Core;
using Code.Gameplay.Features.Units.Behaviours;
using Code.LeoECS;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Code.Gameplay.Features.Units.Select.Behaviours
{
  public class SelectionController : MonoBehaviour
  {
    [Header("Selection Raycast")] [SerializeField]
    private LayerMask _selectableLayers = ~0;

    [SerializeField] private float _raycastMaxDistance = 500f;

    private Camera _cam;
    private Vector2 _startPosBL;
    private Vector2 _endPosBL;
    private bool _isSelecting;
    private readonly List<UnitFacade> _selectedUnits = new();

    private const float ClickDragThreshold = 10f; // внутренняя константа

    private void Awake()
    {
      _cam = Camera.main;
    }

    private void Update()
    {
      // не работаем, если курсор над UI
      if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        return;

      if (Input.GetMouseButtonDown(0))
      {
        _isSelecting = true;
        _startPosBL = Input.mousePosition;
        _endPosBL = _startPosBL;
      }

      if (_isSelecting && Input.GetMouseButton(0))
      {
        _endPosBL = Input.mousePosition;
      }

      if (Input.GetMouseButtonUp(0))
      {
        _isSelecting = false;

        var blRect = GetScreenRectBL(_startPosBL, _endPosBL);
        bool isClick = blRect.width < ClickDragThreshold && blRect.height < ClickDragThreshold;

        if (isClick)
          ClickSelect();
        else
          DragSelect(blRect);
      }
    }

    private void OnGUI()
    {
      if (!_isSelecting) return;

      var blRect = GetScreenRectBL(_startPosBL, _endPosBL);
      var guiRect = ToGuiRect(blRect);

      DrawFilled(guiRect, new Color(0f, 1f, 0f, 0.12f));
      DrawBorder(guiRect, 2f, Color.green);
    }

    // === ЛОГИКА ВЫДЕЛЕНИЯ ===

    private void DragSelect(Rect blRect)
    {
      // 1) прямоугольник в viewport [0..1]
      var vpRect = ToViewportRect(blRect);

      ClearSelection();

      // 2) строим AABB вокруг «выставленного» лучами near/far
      float nearD = Mathf.Max(0.01f, _cam.nearClipPlane);
      float farD = _raycastMaxDistance > 0 ? _raycastMaxDistance : _cam.farClipPlane;

      Vector3[] corners =
      {
        _cam.ViewportToWorldPoint(new Vector3(vpRect.xMin, vpRect.yMin, nearD)),
        _cam.ViewportToWorldPoint(new Vector3(vpRect.xMin, vpRect.yMax, nearD)),
        _cam.ViewportToWorldPoint(new Vector3(vpRect.xMax, vpRect.yMin, nearD)),
        _cam.ViewportToWorldPoint(new Vector3(vpRect.xMax, vpRect.yMax, nearD)),
        _cam.ViewportToWorldPoint(new Vector3(vpRect.xMin, vpRect.yMin, farD)),
        _cam.ViewportToWorldPoint(new Vector3(vpRect.xMin, vpRect.yMax, farD)),
        _cam.ViewportToWorldPoint(new Vector3(vpRect.xMax, vpRect.yMin, farD)),
        _cam.ViewportToWorldPoint(new Vector3(vpRect.xMax, vpRect.yMax, farD)),
      };

      Bounds aabb = new Bounds(corners[0], Vector3.zero);
      for (int i = 1; i < corners.Length; i++) aabb.Encapsulate(corners[i]);

      // 3) кандидаты из физики
      var hits = Physics.OverlapBox(
        aabb.center,
        aabb.extents,
        Quaternion.identity,
        _selectableLayers,
        QueryTriggerInteraction.Collide
      );

      // 4) финальная проверка: точка юнита в viewport должна лежать в выделенном прямоугольнике
      int added = 0;
      foreach (var col in hits)
      {
        var unit = col.GetComponentInParent<UnitFacade>();
        if (!unit) continue;

        var vp = _cam.WorldToViewportPoint(unit.transform.position);
        if (vp.z < 0f) continue; // за камерой

        var p = new Vector2(vp.x, vp.y);
        if (vpRect.Contains(p))
        {
          AddToSelection(unit);
          added++;
        }
      }

#if UNITY_EDITOR
      // наглядный лог — сколько нашли
      Debug.Log($"[Selection] Candidates: {hits.Length}, selected: {added}");
#endif
    }

    private void ClickSelect()
    {
      ClearSelection();

      Ray ray = _cam.ScreenPointToRay(_startPosBL);
      if (Physics.Raycast(ray, out var hit, _raycastMaxDistance, _selectableLayers, QueryTriggerInteraction.Collide))
      {
        var unit = hit.collider.GetComponentInParent<UnitFacade>();
        if (unit != null)
          AddToSelection(unit);
      }
    }

    // === УПРАВЛЕНИЕ СПИСКОМ ===

    private void AddToSelection(UnitFacade unit)
    {
      if (unit.OwnerId != OwnerId.Player) return;
      if (!_selectedUnits.Contains(unit))
      {
        unit.SetSelectedUnit(true);
        _selectedUnits.Add(unit);
      }
    }

    private void ClearSelection()
    {
      for (int i = 0; i < _selectedUnits.Count; i++)
        if (_selectedUnits[i])
          _selectedUnits[i].SetSelectedUnit(false);;

      _selectedUnits.Clear();
    }

    // === ХЕЛПЕРЫ КООРДИНАТ ===

    private static Rect GetScreenRectBL(Vector2 p1, Vector2 p2)
    {
      float xMin = Mathf.Min(p1.x, p2.x);
      float yMin = Mathf.Min(p1.y, p2.y);
      return new Rect(xMin, yMin, Mathf.Abs(p2.x - p1.x), Mathf.Abs(p2.y - p1.y));
    }

    private static Rect ToGuiRect(Rect blRect)
    {
      return new Rect(
        blRect.xMin,
        Screen.height - blRect.yMax, // инвертируем Y
        blRect.width,
        blRect.height
      );
    }

    private static Rect ToViewportRect(Rect blRect)
    {
      return new Rect(
        blRect.xMin / Screen.width,
        blRect.yMin / Screen.height,
        blRect.width / Screen.width,
        blRect.height / Screen.height
      );
    }

    // === РИСОВАНИЕ РАМКИ ===

    private static void DrawFilled(Rect r, Color c)
    {
      var prev = GUI.color;
      GUI.color = c;
      GUI.DrawTexture(r, Texture2D.whiteTexture);
      GUI.color = prev;
    }

    private static void DrawBorder(Rect r, float thickness, Color c)
    {
      var prev = GUI.color;
      GUI.color = c;
      GUI.DrawTexture(new Rect(r.xMin, r.yMin, r.width, thickness), Texture2D.whiteTexture); // top
      GUI.DrawTexture(new Rect(r.xMin, r.yMax - thickness, r.width, thickness), Texture2D.whiteTexture); // bottom
      GUI.DrawTexture(new Rect(r.xMin, r.yMin, thickness, r.height), Texture2D.whiteTexture); // left
      GUI.DrawTexture(new Rect(r.xMax - thickness, r.yMin, thickness, r.height), Texture2D.whiteTexture); // right
      GUI.color = prev;
    }
    
#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
      if (!_isSelecting) return;
      var blRect = GetScreenRectBL(_startPosBL, _endPosBL);
      var vpRect = ToViewportRect(blRect);

      float nearD = Mathf.Max(0.01f, _cam ? _cam.nearClipPlane : 0.1f);
      float farD  = _raycastMaxDistance > 0 ? _raycastMaxDistance : (_cam ? _cam.farClipPlane : 1000f);

      Vector3[] corners = {
        Camera.main.ViewportToWorldPoint(new Vector3(vpRect.xMin, vpRect.yMin, nearD)),
        Camera.main.ViewportToWorldPoint(new Vector3(vpRect.xMin, vpRect.yMax, nearD)),
        Camera.main.ViewportToWorldPoint(new Vector3(vpRect.xMax, vpRect.yMin, nearD)),
        Camera.main.ViewportToWorldPoint(new Vector3(vpRect.xMax, vpRect.yMax, nearD)),
        Camera.main.ViewportToWorldPoint(new Vector3(vpRect.xMin, vpRect.yMin, farD )),
        Camera.main.ViewportToWorldPoint(new Vector3(vpRect.xMin, vpRect.yMax, farD )),
        Camera.main.ViewportToWorldPoint(new Vector3(vpRect.xMax, vpRect.yMin, farD )),
        Camera.main.ViewportToWorldPoint(new Vector3(vpRect.xMax, vpRect.yMax, farD )),
      };
      Bounds aabb = new Bounds(corners[0], Vector3.zero);
      for (int i = 1; i < corners.Length; i++) aabb.Encapsulate(corners[i]);

      Gizmos.color = Color.yellow;
      Gizmos.DrawWireCube(aabb.center, aabb.size);
    }
#endif
  }
}