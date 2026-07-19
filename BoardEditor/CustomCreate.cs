using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.InputSystem;

//인스펙터에서 나타내는 에디터 화면
[CustomEditor(typeof(BoardCreator))]
public class CustomCreate : Editor
{
    private List<int> indexs;
    private string[] tools = { "Create", "Connect","Move" }; //툴 탭 목록
    private const string path = "Assets/AddressableDatas/Prefab/addressableMap.json"; //노드 오브젝트 프리펩 경로를 담은 json
    public List<GameObject> prefabs = new();
    public static List<BaseNode> nodes = new();
    public List<Transform> selects = new();

    private BoardCreator boardCreator;

    List<IInputAction> inputs = new List<IInputAction>();

    private void Awake()
    {
        boardCreator = (BoardCreator)target; //타겟 설정

        boardCreator.actions[(int)InputType.Tab] = Tab; //탭 기능 설정

        inputs.Add(new CreateInput(boardCreator, this)); //생성 기능 추가
        inputs.Add(new ConnectInput(boardCreator)); //연결 기능 추가
        inputs.Add(new MoveInput(boardCreator, this)); //이동 기능 추가

        GameObject root = GameObject.Find("Board"); //배치된 노드 루트 가져오기

        if(root != null)
        {
            nodes = root.GetComponentsInChildren<BaseNode>().ToList(); //현재 배치된 노드 가져오기
        }
    }
    
    public override void OnInspectorGUI() //인스펙터 창 에디터 표기
    {
        base.OnInspectorGUI();

        if (!Application.isPlaying) return;

        int index = indexs[(int)IndexType.Tool];
        indexs[(int)IndexType.Tool] = GUILayout.Toolbar(index, tools);

        switch (index)
        {
            case 0:
                DrawGrid();
                break;
        }
    }

    private void OnSceneGUI() //씬 내의 GUI 표기
    {
        if (!Application.isPlaying) return;

        int index = indexs[(int)IndexType.Tool];

        switch (index)
        {
            case 1:
                DrawLine();
                break;
            case 2:
                DrawSelect();
                break;
        }
    }

    private void OnEnable()
    {
        if (!Application.isPlaying) return;

        LoadPrefab();
        indexs = boardCreator.indexs;

        int index = indexs[(int)IndexType.Tool];
        inputs[index].InputEnter();
    }

    private void OnDisable()
    {
        if (!Application.isPlaying) return;

        int index = indexs[(int)IndexType.Tool];
        inputs[index].InputExit();
    }

    private void Tab(InputAction.CallbackContext context) //키보드 Tab 작동시 작동하는 함수
    {
        if (context.started)
        {
            int index = indexs[(int)IndexType.Tool];
            inputs[index].InputExit();

            index = (indexs[(int)IndexType.Tool] + 1) % inputs.Count;
            indexs[(int)IndexType.Tool] = index;
            inputs[index].InputEnter();
        }
    }

    private async void LoadPrefab() //에디터에 사용될 Prefab 불러오는 함수
    {
        var text = await Addressables.LoadAssetAsync<TextAsset>(path).Task;

        AddressableMapList mapList = JsonUtility.FromJson<AddressableMapList>(text.text);

        foreach (var l in mapList.list)
        {
            string p = l.path;

            if (!l.path.Contains("Nodes")) continue;

            var g = await Addressables.LoadAssetAsync<GameObject>(l.path).Task;

            prefabs.Add(g);
        }
    }

    void DrawGrid() //인스펙터에 프리펩 그리드에 표기
    {
        GUILayout.Label("Node Grid");

        Texture[] textures = new Texture[prefabs.Count];

        for (int i = 0; i < prefabs.Count; i++)
            textures[i] = AssetPreview.GetAssetPreview(prefabs[i]);

        int index = indexs[(int)IndexType.Grid];
        indexs[(int)IndexType.Grid] = GUILayout.SelectionGrid(index, textures, 4, GUILayout.MaxWidth(300), GUILayout.MinHeight(100));
    }

    private void DrawLine() //다음 노드에 연결된 GUI  표기
    {
        if (nodes.Count == 0) return;

        int i = boardCreator.indexs[(int)IndexType.Prefab];
        int j = boardCreator.indexs[(int)IndexType.NextNode];

        List<Transform> list = nodes[i].nodes;
        Transform t = nodes[j].transform;

        Vector3 pos = nodes[i].transform.position;

        Handles.color = Color.green;
        Handles.DrawSolidDisc(pos, Vector3.up, 1f);

        foreach (Transform transform in list)
            Handles.DrawAAPolyLine(5f, pos, transform.position);

        if (i == j || list.Contains(t)) return;

        Handles.color = Color.red;
        Handles.DrawAAPolyLine(5f,pos,t.position);
    }

    void DrawSelect() //이동에 선택된 노드 GUI 표기
    {
        List<GameObject> list=  new List<GameObject>();

        foreach(var select in selects)
        {
            list.Add(select.gameObject);
        }

        Handles.DrawOutline(list,Color.green);

        Handles.color = Color.red;
        int index = indexs[(int)IndexType.Prefab];
        Transform cur = nodes[index].transform;
        Handles.DrawSolidDisc(cur.position, Vector3.up, .5f);
    }
}
