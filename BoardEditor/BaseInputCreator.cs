
using UnityEngine.InputSystem;

//입력 인터페이스
public interface IInputAction
{
    public void InputEnter(); //입력 모드 진입
    public void InputExit(); //입력 모드 해제
    public void WASD(InputAction.CallbackContext context); //WASD에 대한 작동
    public void Enter(InputAction.CallbackContext context); //Enter에 대한 작동
    public void Arrow(InputAction.CallbackContext context); //방향키에 대한 작동
    public void BackSpace(InputAction.CallbackContext context); //BackSpace에 대한 작동
}
