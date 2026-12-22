using Raylib_cs;
using static Raylib_cs.Raylib;

namespace Engine.Input;

class RaylibInput : IInput
{
    public bool IsDown(InputAction action) => action switch
    {
        InputAction.MoveLeft => IsKeyDown(KeyboardKey.A),
        InputAction.MoveRight => IsKeyDown(KeyboardKey.D),
        InputAction.Jump => IsKeyDown(KeyboardKey.Space),
        _ => false
    };

    public bool IsPressed(InputAction action) => action switch
    {
        InputAction.MoveLeft => IsKeyPressed(KeyboardKey.A),
        InputAction.MoveRight => IsKeyPressed(KeyboardKey.D),
        InputAction.Jump => IsKeyPressed(KeyboardKey.Space),
        _ => false
    };
}