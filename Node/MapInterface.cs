using System.Collections.Generic;
using UnityEngine;

public interface IBoardNode //노드에 사용되는 인터페이스
{
    public Transform transform { get; }

    bool TryGetNode(out Transform node);

    public List<Transform> GetList();
}

public interface IAction //도착시 작동하는 인터페이스
{
    void Action();
}

public interface IPurchase //구매 인터페이스
{
    string message { get; }
    void Purchase();
    void Cancle();
}

public interface IToggle //토글 인터페이스
{
    void Toggle();
}