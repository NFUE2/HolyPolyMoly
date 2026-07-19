using UnityEngine.InputSystem;
using UnityEngine;
using System.Collections.Generic;

public class CreateInput : IInputAction
{
    private BoardCreator boardCreator;
    private CustomCreate customCreate;
    private Stack<GameObject> stack = new(); //Undo Stack

    public CreateInput(BoardCreator boardCreator, CustomCreate customCreate) //생성자
    {
        this.boardCreator = boardCreator; 
        this.customCreate = customCreate;
    }

    public void Arrow(InputAction.CallbackContext context) //생성 오브젝트 변경
    {
        if (!context.started) return;

        int num = (int)context.ReadValue<float>();
        if (num == 0) return;

        int index = boardCreator.indexs[(int)IndexType.Grid];
        int count = customCreate.prefabs.Count;

        boardCreator.indexs[(int)IndexType.Grid] = (index + num + count) % count;
    }

    public void BackSpace(InputAction.CallbackContext context) //Undo
    {
        if (context.started)
        {
            if (stack.Count == 0) return;

            var obj = stack.Pop();
            Object.Destroy(obj);
            CustomCreate.nodes.Remove(obj.GetComponent<BaseNode>());
        }
    }

    public void Enter(InputAction.CallbackContext context) //오브젝트 생성
    {
        if (context.started)
        {
            int index = boardCreator.indexs[(int)IndexType.Grid];

            var prefab = customCreate.prefabs[index];
            var obj = Object.Instantiate(prefab, boardCreator.transform.position, Quaternion.identity);
            stack.Push(obj);
            CustomCreate.nodes.Add(obj.GetComponent<BaseNode>());
        }
    }

    public void WASD(InputAction.CallbackContext context) //커서 위치 이동
    {
        boardCreator.dir = context.ReadValue<Vector3>();
    }

    public void InputEnter() //입력 진입
    {
        boardCreator.actions[(int)InputType.WASD] += WASD;
        boardCreator.actions[(int)InputType.Arrow] += Arrow;
        boardCreator.actions[(int)InputType.BackSpace] += BackSpace;
        boardCreator.actions[(int)InputType.Enter] += Enter;
    }

    public void InputExit() //입력 해제
    {
        boardCreator.dir = Vector3.zero;

        boardCreator.actions[(int)InputType.WASD] -= WASD;
        boardCreator.actions[(int)InputType.Arrow] -= Arrow;
        boardCreator.actions[(int)InputType.BackSpace] -= BackSpace;
        boardCreator.actions[(int)InputType.Enter] -= Enter;
    }
}