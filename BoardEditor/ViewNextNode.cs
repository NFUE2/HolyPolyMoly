using UnityEditor;
using UnityEngine;

//이어진 노드 표기 클래스
[CustomEditor(typeof(BaseNode),true)]
public class ViewNextNode : Editor
{
    BaseNode baseNode;

    private void Awake()
    {
        baseNode = (BaseNode)target;
    }

    private void OnSceneGUI()
    {
        Vector3 pos = baseNode.transform.position;
        var list = baseNode.nodes;
        Handles.color = Color.green;

        foreach (Transform transform in list)
            Handles.DrawAAPolyLine(5f, pos, transform.position);

        Handles.color = Color.blue;
        Handles.DrawAAPolyLine(5f,pos,baseNode.lineUp.position);
    }
}
