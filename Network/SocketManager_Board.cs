using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public partial class SocketManager : TCPSocketManagerBase<SocketManager>
{
    #region 보드

    public void BoardGoldSyncNotification(GamePacket packet)
    {
        var response = packet.BoardGoldSyncNotification;

        for (int i = 0; i < response.PlayersInfo.Count; i++)
        {
            var playerInfo = response.PlayersInfo[i];
            var data = BoardManager.Instance.GetToken(playerInfo.SessionId).data;
            data.coin = playerInfo.Gold;
        }

        UIManager.Get<BoardUI>().Refresh();
    }

    #region 주사위
    public void RollDiceResponse(GamePacket packet)
    {
        var response = packet.RollDiceResponse;

        if (response.Success)
        {
            var player = BoardManager.Instance.Curplayer;
            int dice = response.DiceResult;

            player.GetDice(dice);
            StartCoroutine(BoardManager.Instance.dice.SetDice(dice - 1));

            Debug.Log($"RollDiceResponse{dice}");
        }
        else
        {
            Debug.LogError($"FailCode : {response.FailCode.ToString()}");
        }
    }

    public void RollDiceNotification(GamePacket packet)
    {
        var response = packet.RollDiceNotification;

        int dice = response.DiceResult;

        StartCoroutine(BoardManager.Instance.dice.SetDice(dice - 1));
        Debug.Log($"RollDiceNotification {dice}");
    }

    #endregion

    #region 보드 플레이어 이동
    public void MovePlayerBoardResponse(GamePacket packet)
    {
        var response = packet.MovePlayerBoardResponse;

        if (response.Success)
        {
            Debug.Log("MovePlayerBoardResponse");
        }
        else
        {
            Debug.LogError($"FailCode : {response.FailCode.ToString()}");
        }
    }

    public void MovePlayerBoardNotification(GamePacket packet)
    {
        var response = packet.MovePlayerBoardNotification;

        Vector3 pos = ToVector3(response.TargetPoint);
        float rotY = response.Rotation;

        var token = BoardManager.Instance.GetToken(response.SessionId);
        token?.ReceivePosition(pos, rotY);

        Debug.Log("MovePlayerBoardNotification");
    }

    #endregion

    #region 타일 구매
    public void PurchaseTileResponse(GamePacket packet)
    {
        var response = packet.PurchaseTileResponse;

        if (response.Success)
        {
            if (!response.IsPurchased) return;

            var playerinfo = response.PlayersInfo;
            int t = response.Tile;

            for (int i = 0; i < playerinfo.Count; i++)
            {
                string id = playerinfo[i].SessionId;
                int c = GameManager.Instance.SessionDic[id].Color;

                var data = BoardManager.Instance.GetToken(id).data;

                if(data.coin > playerinfo[i].Gold)
                {
                    UIManager.Get<BoardUI>().GetPlayerUI(c).Event(-response.PurchaseGold);
                    BoardManager.Instance.areaNodes[t].SetArea(id, response.PurchaseGold);
                }
                else if(data.coin < playerinfo[i].Gold)
                    UIManager.Get<BoardUI>().GetPlayerUI(c).Event(response.PurchaseGold);

                data.coin = playerinfo[i].Gold;
            }

            UIManager.Get<BoardUI>().Refresh();
        }
        else
        {
            Debug.LogError($"FailCode : {response.FailCode.ToString()}");
        }
    }

    public void PurchaseTileNotification(GamePacket packet)
    {
        var response = packet.PurchaseTileNotification;

        var playerinfo = response.PlayersInfo;
        int t = response.Tile;

        for(int i = 0; i < playerinfo.Count; i++)
        {
            string id = playerinfo[i].SessionId;
            int c = GameManager.Instance.SessionDic[id].Color;

            var data = BoardManager.Instance.GetToken(id).data;

            if (data.coin > playerinfo[i].Gold)
            {
                UIManager.Get<BoardUI>().GetPlayerUI(c).Event(-response.PurchaseGold);
                BoardManager.Instance.areaNodes[t].SetArea(id, response.PurchaseGold);
            }
            else if (data.coin < playerinfo[i].Gold)
                UIManager.Get<BoardUI>().GetPlayerUI(c).Event(response.PurchaseGold);

            data.coin = playerinfo[i].Gold;
        }
        UIManager.Get<BoardUI>().Refresh();
    }
    #endregion

    #region 타일 패널티

    public void TilePenaltyResponse(GamePacket packet)
    {
        var response = packet.TilePenaltyResponse;

        if (response.Success)
        {
            var playerinfos = response.PlayersInfo.ToList();

            int penalty = int.MaxValue;

            for (int i = 0; i < playerinfos.Count; i++)
            {
                string id = playerinfos[i].SessionId;

                var data = BoardManager.Instance.playerTokenHandlers[i].data;

                int dif = playerinfos[i].Gold - data.coin;

                if (id == GameManager.Instance.myInfo.SessionId)
                    penalty = Mathf.Abs(dif);

                data.coin = playerinfos[i].Gold;

                int j = GameManager.Instance.SessionDic[id].Color;

                if(dif != 0)
                    UIManager.Get<BoardUI>().GetPlayerUI(j).Event(dif);
                //data.trophyAmount = playerinfos[i].Trophy;
            }

            UIManager.Get<PenaltyUI>().SetTax(Mathf.Abs(penalty));
            UIManager.Get<BoardUI>().Refresh();
        }
        else
        {
            Debug.LogError($"FailCode : {response.FailCode.ToString()}");
        }
    }

    public void TilePenaltyNotification(GamePacket packet)
    {
        var response = packet.TilePenaltyNotification;

        var playerinfos = response.PlayersInfo.ToList();

        for (int i = 0; i < playerinfos.Count; i++)
        {
            string id = playerinfos[i].SessionId;

            var data = BoardManager.Instance.GetToken(id).data;

            int penalty = playerinfos[i].Gold - data.coin;
            data.coin = playerinfos[i].Gold;

            int j = GameManager.Instance.SessionDic[id].Color;

            if (penalty != 0)
                UIManager.Get<BoardUI>().GetPlayerUI(j).Event(penalty);
            //data.trophyAmount = playerinfos[i].Trophy;
        }

        UIManager.Get<BoardUI>().Refresh();
    }

    #endregion

    #region 턴 종료

    public void TurnEndNotification(GamePacket packet)
    {
        BoardManager.Instance.NextTurn();
        Debug.Log("TurnEndNotification");
    }

    #endregion

    #endregion

    #region 게임종료

    public async void GameEndNotification(GamePacket packet)
    {
        var response = packet.GameEndNotification;
        UIManager.Hide<BoardUI>();

        for (int i = 0; i < response.Rank.Count; i++)
        {
            var rank = response.Rank[i];
            var data = BoardManager.Instance.GetToken(rank.SessionId).data;
            data.coin = rank.Gold;
        }

        await UIManager.Show<BoardResultUI>();
    }

    private Coroutine defenseCoroutine;
    public void BackToTheRoomResponse(GamePacket packet)
    {
        var response = packet.BackToTheRoomResponse;

        if (response.Success)
        {
            defenseCoroutine ??= StartCoroutine(ReturnStartScene(response));
        }
        else
        {
            Debug.LogError($"FailCode : {response.FailCode.ToString()}");
        }
    }

    private IEnumerator ReturnStartScene(S2C_BackToTheRoomResponse response)
    {
        SceneManager.LoadScene(0);

        yield return new WaitUntil(() => SceneManager.GetActiveScene().buildIndex == 0);

        yield return UIManager.Show<UIRoom>(response.Room);

        defenseCoroutine = null;
    }

    #endregion

}
