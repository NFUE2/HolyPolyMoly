using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseNode : MonoBehaviour, IBoardNode,IAction
{
    public List<Transform> nodes;
    private List<BoardArrow> arrows;
    public Transform lineUp;

    private void Awake()
    {
        if (nodes.Count > 1)
        {
            StartCoroutine(Init());
        }
    }

    private IEnumerator Init() //초기화
    {
        yield return new WaitUntil(() => ResourceManager.Instance.isInitialized);
        CreateArrow();
    }

    public virtual bool TryGetNode(out Transform node) //말이 이동 도중 강제로 멈춰야하는지 여부를 검사하는 함수
    {
        node = transform;

        if (IsStopCondition())
        {
            return false;
        }
        else
        {
            node = nodes[0];
        }

        return true;
    }

    private void ActiveArrow(bool active) //움직일 수 있는 방향을 활성화 하는 함수
    {
        foreach(var arrow in arrows)
        {
            arrow.gameObject.SetActive(active);
        }
    }

    private async void CreateArrow() //움직일 수 있는 방향이 2개 이상인 경우 화살표 생성
    {
        if (!ResourceManager.Instance.isInit) return;

        arrows = new();
        BoardArrow arrowPrefab = await ResourceManager.Instance.LoadAsset<BoardArrow>("arrow", eAddressableType.Prefab);

        for (int i = 0; i < nodes.Count; i++)
        {
            Vector3 pos = (nodes[i].transform.position - transform.position) / 2;
            float angle = Mathf.Atan2(pos.z, pos.x) * Mathf.Rad2Deg;
            float dX = arrowPrefab.transform.localEulerAngles.x;

            BoardArrow arrow = Instantiate(arrowPrefab, transform.position + pos, Quaternion.Euler(dX, -angle + dX, 0));
            arrows.Add(arrow);

            arrow.SetNode(nodes[i]);
            arrow.OnEvent += () => ActiveArrow(false);
        }

        ActiveArrow(false);
    }

    public virtual void Action() //현재 노드에 멈출시 작동하는 함수
    {
        if(nodes.Count > 1) ActiveArrow(true);
    }

    protected virtual bool IsStopCondition() //멈춰야하는지 여부를 검사하는 함수
    {
        return nodes.Count > 1;
    }
}
