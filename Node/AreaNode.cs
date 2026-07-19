using System.Text;
using UnityEngine;

public class AreaNode : BaseNode, IPurchase
{
    private StringBuilder owner = new StringBuilder("");
    private Material baseMat;
    private int saleAmount = 10;
    private int index;
    public int ownerColor { get; private set; }

    [SerializeField] MeshRenderer plane;

    string IPurchase.message => GetMessage();

    private void Start()
    {
        baseMat = plane.sharedMaterial;
        index = BoardManager.Instance.areaNodes.IndexOf(this);
    }

    public async override void Action() //도착시 작동
    {
        int count = BoardManager.Instance.Curplayer.queue.Count; //큐의 카운트
        int dice = BoardManager.Instance.Curplayer.dice; //주사위 수

        if (count > 1 || dice > 0)
        {
            base.Action();
            return;
        }

        var player = BoardManager.Instance.Curplayer;

        string ownerId = owner.ToString(); //현재 노드의 주인 ID
        string sessionId = GameManager.Instance.myInfo.SessionId; //나의 ID

        if (ownerId != sessionId) //주인인지 비교
        {
            if (string.IsNullOrEmpty(ownerId) == false)
            {
                Penalty(player.data);
            }
            else if (player.data.coin >= saleAmount)
            {
                await UIManager.Show<PurchaseNodeUI>(this);
            }
            else
            {
                BoardManager.Instance.TurnEnd();
            }
        }
        else
        {
            Cancle();
        }
    }

    private async void Penalty(BoardTokenData p)
    {
        await UIManager.Show<PenaltyUI>(saleAmount,this,p);

        GamePacket packet = new();

        packet.TilePenaltyRequest = new()
        {
            SessionId = GameManager.Instance.myInfo.SessionId,
            Tile = index
        };

        SocketManager.Instance.OnSend(packet);
    }

    public void Purchase() //구매
    {
        string id = GameManager.Instance.myInfo.SessionId;

        GamePacket packet = new();

        packet.PurchaseTileRequest = new()
        {
            SessionId = id,
            Tile = index
        };

        SocketManager.Instance.OnSend(packet);

        Cancle();
    }

    public void Cancle() //취소
    {
        BoardTokenHandler p = BoardManager.Instance.Curplayer;
        p.SetNode(nodes[0],true);
        p.GetDice(0);

        BoardManager.Instance.TurnEnd();
    }

    public void SetArea(string id,int sale) //구매에 따른 값 ID 및 판매액 설정
    {
        owner.Clear();
        owner.Append(id);
        int i = ownerColor = GameManager.Instance.SessionDic[id].Color;
        plane.material = BoardManager.Instance.materials[i];
        saleAmount = sale;
    }

    private string GetMessage() //UI 안내 메시지
    {
        if(string.IsNullOrEmpty(owner.ToString()))
        {
            return $"{saleAmount}의 코인을 지불하여 해당 칸을 구매 할 수 있습니다.";
        }
        else
        {
            return $"{(int)(saleAmount * 1.5f)}의 코인을 지불하여 해당 칸을 인수 할 수 있습니다.";
        }
    }

    public void ClearArea() //노드 초기화
    {
        owner.Clear();
        plane.material = baseMat;
        saleAmount = 10;
    }
}
