using UnityEngine;
using UnityEngine.InputSystem;

public static class TestPlayerControlGetter
{
    public static Vector2 DirectionalInput()
    {
        int x = 0;
        if(Keyboard.current.dKey.isPressed) ++x;
        if(Keyboard.current.aKey.isPressed) --x;

        int y = 0;
        if(Keyboard.current.wKey.isPressed) ++y;
        if(Keyboard.current.sKey.isPressed) --y;

        return new Vector2(x, y).normalized;
    }
}
