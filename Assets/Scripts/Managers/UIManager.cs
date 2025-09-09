using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{

    int _order = 0;

    Stack<UI_Popup> _popupStack = new Stack<UI_Popup>();
    UI_Scene _sceneUI = null;

    public GameObject Root
    {
        get 
        {
            GameObject root = GameObject.Find("UI_Root");

            if (root == null)
            {
                root = new GameObject { name = "UI_Root" };
            }

            return root;
        }
    }


    public void SetCanvas(GameObject gameObject, bool sort = true)
    {
        Canvas canvas = Util.GetOrAddComponent<Canvas>(gameObject);
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.overrideSorting = true;

        if (sort)
        {
            canvas.sortingOrder = _order;
            _order++;
        }

        else
        {
            canvas.sortingOrder = 0;
        }
    }

    public T MakeSubItem<T>(Transform parent = null, string name = null) where T : UI_Base
    {
        if (string.IsNullOrEmpty(name))
            name = typeof(T).Name;

        GameObject gameObject = Managers.ResourceManager.Instantiate($"UI/SubItem/{name}");

        if (parent != null)
            gameObject.transform.SetParent(parent);

        return gameObject.GetOrAddComponent<T>();
    }

    public T ShowSceneUI<T>(string name = null) where T : UI_Scene
    {
        if (string.IsNullOrEmpty(name))
            name = typeof(T).Name;

        GameObject gameObject = Managers.ResourceManager.Instantiate($"UI/Scene/{name}");

        T sceneUI = Util.GetOrAddComponent<T>(gameObject);
        _sceneUI = sceneUI;


        gameObject.transform.SetParent(Root.transform);

        return sceneUI;

    }

    public T ShowPopupUI<T>(string name = null) where T : UI_Popup
    {
        if (string.IsNullOrEmpty(name))
            name = typeof(T).Name;

        GameObject gameObject = Managers.ResourceManager.Instantiate($"UI/Popup/{name}");

        T popup = Util.GetOrAddComponent<T>(gameObject);
        _popupStack.Push(popup);


        gameObject.transform.SetParent(Root.transform);

        return popup;

    }

    public void ClosePopupUI(UI_Popup popup)
    {
        if (_popupStack.Count == 0) return;

        _popupStack.Pop();
        Destroy(popup.gameObject); // ✅ 이거 꼭 필요!
    }

    public void ClosePopupUI()
    {
        if (_popupStack.Count == 0)
            return;

        UI_Popup popup = _popupStack.Pop();
        Managers.ResourceManager.Destroy(popup.gameObject);
        popup = null;

        _order--;
    }



    public void CloseAllPopupUI()
    {
        while (_popupStack.Count > 0 )
        {
            ClosePopupUI();
        }
    }
}

