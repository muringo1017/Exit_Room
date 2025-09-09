using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UI_Toast : UI_Popup
{
    enum Texts
    {
        ToastText
    }

    private void Awake()
    {
        Init();
   
    }


    public override void Init()
    {
        base.Init();
        Bind<Text>(typeof(Texts));
    }

    public void SetText(string message, float duration = 1.0f)
    {
        GetText((int)Texts.ToastText).text = message;
        StartCoroutine(CloseAfterSeconds(duration));
    }

    IEnumerator CloseAfterSeconds(float sec)
    {
        yield return new WaitForSeconds(sec);
        ClosePopupUI();
    }


}
