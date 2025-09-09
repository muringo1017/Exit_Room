using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputManager
{
    struct Key
    { // 키 조작 정보 구조체.
        public bool up;
        public bool left; // ←.
        public bool down; // ↓.
        public bool right; // →.

    };

    Key _key;

    
    public bool Up => _key.up;
    public bool Down => _key.down;
    public bool Left => _key.left;
    public bool Right => _key.right;


    public void OnUpdate()
    {
        //W A S D 
        _key.up = false;
        _key.left = false;
        _key.down = false;
        _key.right = false;

        // ↑키가 눌렸으면 true를 대입.
        _key.up |= Input.GetKey(KeyCode.UpArrow);
        _key.up |= Input.GetKey(KeyCode.Keypad8);
        _key.up |= Input.GetKey(KeyCode.W);
        // ←키가 눌렸으면 true를 대입..
        _key.left |= Input.GetKey(KeyCode.LeftArrow);
        _key.left |= Input.GetKey(KeyCode.Keypad4);
        _key.left |= Input.GetKey(KeyCode.A);
        // ↓키가 눌렸으면 true를 대입.
        _key.down |= Input.GetKey(KeyCode.DownArrow);
        _key.down |= Input.GetKey(KeyCode.Keypad2);
        _key.down |= Input.GetKey(KeyCode.S);
        // →키가 눌렸으면 true를 대입.
        _key.right |= Input.GetKey(KeyCode.RightArrow);
        _key.right |= Input.GetKey(KeyCode.Keypad6);
        _key.right |= Input.GetKey(KeyCode.D);

    }
}