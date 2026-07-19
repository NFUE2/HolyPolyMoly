public class TrophyNode : BaseNode,IToggle,IPurchase
{
    private bool isTrophy;
    private int price;
    public string message => $"{price}의 열쇠를 지불하여 트로피를 구매 할 수 있습니다.";
    private void Start()
    {
        BoardManager.Instance.trophyNode.Add(this);
    }

    public void Toggle() //현재 칸이 트로피를 획득 후 트로피를 못 얻도록 설정
    {
        isTrophy = !isTrophy;
    }

    public async override void Action() //현재칸에 도착했을 때 설정
    {
        var player = BoardManager.Instance.Curplayer;

        if(isTrophy)
        {
            await UIManager.Show<PurchaseNodeUI>(this);
        }
        else if(player.IsTurnEnd())
        {
            BoardManager.Instance.TurnEnd();
        }
    }

    protected override bool IsStopCondition() //트로피 활성화 시 멈추도록 설정함
    {
        return isTrophy;
    }

    public void Purchase() //구매
    {
        GamePacket packet = new();

        packet.PurchaseTrophyRequest = new()
        {
            SessionId = GameManager.Instance.myInfo.SessionId,
            Tile = BoardManager.Instance.trophyNode.IndexOf(this)
        };

        SocketManager.Instance.OnSend(packet);

        Toggle();
        Cancle();
    }

    public void Cancle() //취소
    {
        BoardTokenHandler player = BoardManager.Instance.Curplayer;
        player.SetNode(nodes[0],true);
        player.GetDice(0);

        BoardManager.Instance.TurnEnd();
    }
}
