using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using UnityEngine.EventSystems;

public class UI_Button : UI_Popup
{
    Dictionary<Type, UnityEngine.Object[]> _objects = new Dictionary<Type, UnityEngine.Object[]>();

    
    enum Texts
    {
        PointText,
        ScoreText,
    }

    enum Buttons
    {
        PointButton
    }

    enum Images
    {
        ItemIcon

    }
    enum GameObjects
    {
        TestObject
    }
    void Start()
    {
        Init();

    }

    public override void Init()
    {
        base.Init();

        Bind<Button>(typeof(Buttons));
        Bind<Text>(typeof(Texts));
        Bind<Image>(typeof(Images));
        Bind<GameObject>(typeof(GameObjects));

        GetText((int)Texts.ScoreText).text = "Bind test";

        GameObject gameObject = GetImage((int)Images.ItemIcon).gameObject;
        AddUIEvent(gameObject, (PointerEventData data) => { gameObject.transform.position = data.position; }, Define.UIEvent.Drag);

    }

    int _score = 0;
    public void OnButtonClicked()
    {

        _score++;
    }
    
}
