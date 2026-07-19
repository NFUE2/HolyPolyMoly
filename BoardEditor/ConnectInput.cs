using UnityEngine.InputSystem;
using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System;

//노드 간 경로 설정 클래스
public class ConnectInput : IInputAction
{
    private BoardCreator boardCreator;
    private Stack<Action> stack = new(); //Undo 기능 Stack
    private bool isperformed = false; //입력중인지 여부
    private int performCount; //현재 선택된 프리펩 번호

    public ConnectInput(BoardCreator boardCreator) //생성자 기본 세팅
    {
        this.boardCreator = boardCreator;
    }

    public void Arrow(InputAction.CallbackContext context) //연결될 노드 탐색
    {
        if (context.canceled)
        {
            isperformed = false;
            return;
        }

        if (CustomCreate.nodes.Count == 0) return;

        int num = (int)context.ReadValue<float>();
        if (num == 0) return;

        if (context.started)
        {
            int index = boardCreator.indexs[(int)IndexType.NextNode];
            int count = CustomCreate.nodes.Count;

            boardCreator.indexs[(int)IndexType.NextNode] = (index + num + count) % count;
        }

        if(context.performed)
        {
            isperformed = true;
            boardCreator.StartCoroutine(Arrow(num));
        }
    }

    public IEnumerator Arrow(int num)
    {
        float time = 0.0f;
        while(isperformed)
        {
            time += Time.deltaTime;

            if(time > 0.2f)
            {
                int index = boardCreator.indexs[(int)IndexType.NextNode];
                int count = CustomCreate.nodes.Count;

                boardCreator.indexs[(int)IndexType.NextNode] = (index + num + count) % count;
                time = 0.0f;
            }

            yield return null;
        }
    }

    public void BackSpace(InputAction.CallbackContext context) //Undo
    {
        if (context.started)
        {
            if (stack.Count == 0) return;

            Action action = stack.Pop();
            action?.Invoke();
        }
    }

    public void Enter(InputAction.CallbackContext context) //노드간 연결
    {
        if (context.started)
        {
            int i = boardCreator.indexs[(int)IndexType.Prefab];
            int j = boardCreator.indexs[(int)IndexType.NextNode];

            BaseNode cur = CustomCreate.nodes[i];
            BaseNode next = CustomCreate.nodes[j];

            cur.nodes.Add(next.transform);
            stack.Push(() => { cur.nodes.Remove(next.transform); });
        }
    }

    public void WASD(InputAction.CallbackContext context) //기준 노드 변경
    {
        if(context.performed)
        {
            Vector3 input = context.ReadValue<Vector3>();
            int num = 0;

            if (input == Vector3.right) num = 1;
            else if (input == Vector3.left) num = -1;

            performCount = (performCount + 1) % 2;

            if (performCount == 1)
            {
                int index = boardCreator.indexs[(int)IndexType.Prefab];
                int count = CustomCreate.nodes.Count;

                boardCreator.indexs[(int)IndexType.Prefab] = (index + num + count) % count;

                boardCreator.StartCoroutine(WASD(num));
            }
        }
    }

    public IEnumerator WASD(int num)
    {
        float time = 0.0f;

        while (performCount == 1)
        {
            time += Time.deltaTime;

            if (time > 0.2f)
            {
                int index = boardCreator.indexs[(int)IndexType.Prefab];
                int count = CustomCreate.nodes.Count;

                boardCreator.indexs[(int)IndexType.Prefab] = (index + num + count) % count;
                time = 0.0f;
            }

            yield return null;
        }
    }
    
    public void InputEnter() //입력 진입
    {
        performCount = 0;

        boardCreator.actions[(int)InputType.WASD] += WASD;
        boardCreator.actions[(int)InputType.Arrow] += Arrow;
        boardCreator.actions[(int)InputType.BackSpace] += BackSpace;
        boardCreator.actions[(int)InputType.Enter] += Enter;
    }

    public void InputExit() //입력 해제
    {
        boardCreator.actions[(int)InputType.WASD] -= WASD;
        boardCreator.actions[(int)InputType.Arrow] -= Arrow;
        boardCreator.actions[(int)InputType.BackSpace] -= BackSpace;
        boardCreator.actions[(int)InputType.Enter] -= Enter;
    }
}
