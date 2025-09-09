using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [System.Serializable]
    public class PlayerAbility
    {
        public int a = 10;
        public int b = 10;
        public int c = 10;
        public int d = 10;
    }

    public PlayerAbility ability = new PlayerAbility();
    private PlayerStat _stat;

    private enum PlayerState
    {
        None = -1,
        Idle = 0,
        Move,
        Interact,
        MovingInteract,
        Num
    }

    [SerializeField]
    private PlayerState _currentState = PlayerState.None;



    void Start()
    {
        _stat = GetComponent<PlayerStat>();
        _currentState = PlayerState.Idle;

      
    }

    void Update()
    {
      

        // ªÛ≈¬ ¿¸¿Ã ∆«¥‹¿∫ StateMachine ≥ª∫Œø°º≠ √≥∏Æ
        StateMachine();
    }

    
    void StateMachine()
    {
        switch (_currentState)
        {
            case PlayerState.Idle:
                //anim, color, sound
                this.GetComponentInChildren<Renderer>().material.color = Color.white;

                //-> move
                Vector3 moveVector = GetMoveVector();
                if (moveVector.magnitude > 0.01f)
                {
                    _currentState = PlayerState.Move;
                }
                break;

        

            case PlayerState.Move:
                //anim, color, sound
                this.GetComponentInChildren<Renderer>().material.color = Color.blue;

                //-> idle
                Vector3 move = GetMoveVector();
                if (move.magnitude <= 0.01f)
                {
                    _currentState = PlayerState.Idle;
                    break;
                }

                move.Normalize();
                transform.position += move * Time.deltaTime * _stat.MoveSpeed;

                Quaternion targetRot = Quaternion.LookRotation(move, Vector3.up);
                transform.rotation = Quaternion.Lerp(transform.rotation, targetRot, 0.1f);

               
                break;
        }
    }

    Vector3 GetMoveVector()
    {
        Vector3 dir = Vector3.zero;

        if (Managers.InputManager.Up)
            dir += Vector3.forward;
        if (Managers.InputManager.Down)
            dir += Vector3.back;
        if (Managers.InputManager.Left)
            dir += Vector3.left;
        if (Managers.InputManager.Right)
            dir += Vector3.right;

        return dir;
    }


    public AudioClip effect;
    public AudioSource source;
    private void OnTriggerEnter(Collider other)
    {
       
        switch (other.tag)
        {
           

            case "TypeA":
                ability.a += 1;

                Debug.Log($"»πµÊ: A +1 °Ê «ˆ¿Á A: {ability.a}");
                Destroy(other.gameObject);
                source.PlayOneShot(effect);
                break;
            case "TypeB":
                ability.b += 1;

                Debug.Log($"»πµÊ: B +1 °Ê «ˆ¿Á B: {ability.b}");
                Destroy(other.gameObject);
                source.PlayOneShot(effect);
                break;
            case "TypeC":
                ability.c += 1;

                Debug.Log($"»πµÊ: C +1 °Ê «ˆ¿Á C: {ability.c}");
                Destroy(other.gameObject);
                source.PlayOneShot(effect);
                break;
            case "TypeD":
                ability.d += 1;

                Debug.Log($"»πµÊ: D +1 °Ê «ˆ¿Á D: {ability.d}");
                Destroy(other.gameObject);
                source.PlayOneShot(effect);
                break;
        }
    }

}
