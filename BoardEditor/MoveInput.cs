using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public struct PrevMove //이전 위치를 가지고 있는 클래스
{
    public Transform transform;
    public Vector3 positon;

    public PrevMove(Transform transform, Vector3 positon)
    {
        this.transform = transform;
        this.positon = positon;
    }
}


public class MoveInput : IInputAction
{
    private BoardCreator boardCreator;
    private List<Transform> selects; //다중 선택 리스트
    private Stack<List<PrevMove>> stack = new(); //Undo 기능 Stack

    int prevIndex = 0;
    bool isSelect = false;
    private bool isperformed = false;
    private int performCount;

    public MoveInput(BoardCreator boardCreator,CustomCreate customCreate) //생성자
    {
        this.boardCreator = boardCreator;
        selects = customCreate.selects;
    }

    public void Arrow(InputAction.CallbackContext context) //이동에 선택할 노드 추가
    {
        if (context.canceled)
        {
            isperformed = false;
            return;
        }

        if (!context.performed) return;
        if (CustomCreate.nodes.Count == 0) return;

        int num = (int)context.ReadValue<float>();
        if (num == 0) return;

        isperformed = true;
        boardCreator.StartCoroutine(Arrow(num));
    }

    public IEnumerator Arrow(int num)
    {
        float time = 1f;
        while (isperformed)
        {
            time += Time.deltaTime;

            if (time > 0.2f)
            {
                int index = boardCreator.indexs[(int)IndexType.Prefab];
                int count = CustomCreate.nodes.Count;

                index = boardCreator.indexs[(int)IndexType.Prefab] = (index + num + count) % count;
                var list = CustomCreate.nodes;

                if (isSelect && !selects.Contains(list[index].transform))
                    selects.Add(list[index].transform);

                time = 0.0f;
            }

            yield return null;
        }
    }

    public void BackSpace(InputAction.CallbackContext context) //Undo
    {
        if(context.started)
        {
            if (stack.Count == 0) return;

            List<PrevMove> list = stack.Pop();
            BackSpace(list);
        }
    }

    public void Enter(InputAction.CallbackContext context) //이동에 포함될 노드 선택
    {
        if(context.started)
        {
            isSelect = !isSelect;

            if (isSelect)
            {
                int index = boardCreator.indexs[(int)IndexType.Prefab];

                selects.Add(CustomCreate.nodes[index].transform);
                prevIndex = index;
            }
            else
                selects.Clear();
        }
    }

    public void WASD(InputAction.CallbackContext context) //선택한 노드 이동
    {
        if(context.performed)
        {
            Vector3 dir = context.ReadValue<Vector3>() * 0.5f;

            performCount = (performCount + 1) % 2;

            if (isSelect && performCount == 1)
            {
                List<PrevMove> list = new List<PrevMove>();

                foreach (var select in selects)
                {
                    PrevMove prev = new PrevMove(select,select.position);
                    list.Add(prev);
                }

                stack.Push(list);

                foreach (var select in selects)
                    select.position += dir;

                boardCreator.StartCoroutine(WASD(dir));
            }
        }
    }

    public IEnumerator WASD(Vector3 dir)
    {
        float time = 1f;

        while (performCount == 1)
        {
            time += Time.deltaTime;

            if (time > 0.2f)
            {
                foreach (var g in selects)
                    g.position += dir;

                time = 0.0f;
            }

            yield return null;
        }
    }

    private void BackSpace(List<PrevMove> list)
    {
        for (int i = 0; i < list.Count; i++)
            list[i].transform.position = list[i].positon;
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

        boardCreator.indexs[(int)IndexType.Prefab] = prevIndex;
        selects.Clear();
    }
}
