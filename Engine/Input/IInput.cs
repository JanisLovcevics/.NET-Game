namespace Engine.Input;

enum InputAction
{
    MoveLeft,
    MoveRight,
    Jump,
    Attack,
    ShowHitboxes
}

interface IInput
{
    bool IsDown (InputAction action);
    bool IsPressed (InputAction action);
}