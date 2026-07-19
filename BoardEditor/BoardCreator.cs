using UnityEngine;
using System;
using UnityEngine.InputSystem;
using System.Collections.Generic;

//리스트의 인덱스에 대한 활용내용 구분
public enum IndexType
{
    Tool, //현재 툴 번호
    Grid, //현재 에디터에서 선택된 프리펩 그리드 번호
    Prefab, //현재 선택 된 노드 번호
    NextNode, //연결에서 사용되는 노드 번호
}

//입력 타입 구분
public enum InputType
{
    WASD,
    Arrow,
    Enter,
    BackSpace,
    Tab,
}

public class BoardCreator : MonoBehaviour
{
    private MeshFilter filter; //미리 보기에 사용되는 컴포넌트

    public List<int> indexs; //각 인덱스 값 리스트

    public readonly Action<InputAction.CallbackContext>[] actions = new Action<InputAction.CallbackContext>[Enum.GetNames(typeof(InputType)).Length]; //입력 배열
    public Vector3 dir = Vector3.zero; //오브젝트 위치 이동, 커서 역할

    private void Awake()
    {
        Initalize();
        filter = GetComponent<MeshFilter>();
    }

    private void Initalize() //초기화, 인데스 리스트 설정
    {
        int length = Enum.GetNames(typeof(IndexType)).Length;

        indexs = new List<int>(length); //리스트 초기화,리사이징 예방

        for (int i = 0; i < length; i++)
        {
            indexs.Add(0);
        }
    }
    
    private void Update() //벡터값의 변동에 따라 커서 이동
    {
        transform.position += dir;
    }

    public void SetMesh(Mesh mesh) //생성될 오브젝트 미리보기 설정
    {
        filter.mesh = mesh;
    }

    #region Inputs
    public void Tab(InputAction.CallbackContext context) //Tab 입력처리
    {
        actions[(int)InputType.Tab]?.Invoke(context);
    }

    public void WASD(InputAction.CallbackContext context) //WASD 입력처리
    {
        actions[(int)InputType.WASD]?.Invoke(context);
    }

    public void Enter(InputAction.CallbackContext context) //Enter 입력처리
    {
        actions[(int)InputType.Enter]?.Invoke(context);
    }

    public void Arrow(InputAction.CallbackContext context) //Arrow 입력처리
    {
        actions[(int)InputType.Arrow]?.Invoke(context);
    }

    public void BackSpace(InputAction.CallbackContext context) //BackSpace 입력처리
    {
        actions[(int)InputType.BackSpace]?.Invoke(context);
    }
    #endregion
}
