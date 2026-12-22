namespace Engine.Input;

enum InputAction
{
    MoveLeft,
    MoveRight,
    Jump
}

interface IInput
{
    bool IsDown (InputAction action);
    bool IsPressed (InputAction action);
}