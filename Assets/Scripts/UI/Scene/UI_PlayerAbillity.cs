using UnityEngine;
using UnityEngine.UI;

public class UI_PlayerAbility : UI_Scene
{
    
    public Text aText;
    public Text bText;
    public Text cText;
    public Text dText;


    private PlayerController player;

    void Start()
    {
       player = GameObject.FindWithTag("Player").GetComponent<PlayerController>();
        Init();
    }

    void Update()
    {
        
        if (player == null) return;

        aText.text = $"A : {player.ability.a}";
        bText.text = $"B : {player.ability.b}";
        cText.text = $"C : {player.ability.c}";
        dText.text = $"D : {player.ability.d}";
        
    }


    enum Texts
    {
        PlayerAbilityText
    }

    string _name;


    public override void Init()
    {
        Bind<Text>(typeof(Texts));
        Get<Text>((int)Texts.PlayerAbilityText).GetComponent<Text>().text = _name;
    }

    public void SetInfo(string name)
    {
        _name = name;
    }

}
