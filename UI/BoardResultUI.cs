using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class BoardResultUI : UIBase //게임 결과를 나타내는 팝업 UI
{
    [SerializeField] BoardResultRankUI prefab;
    [SerializeField] Transform layout;
    [SerializeField] TMP_Text timeText;
    private List<BoardResultRankUI> result = new();
    private bool isEnd;
    private float timer;

    public override void Opened(object[] param) //UI등장 시 랭킹 산정
    {
        timer = 15f;

        int length = MinigameManager.Instance.miniTokens.Length;

        for(int i = 0; i < length; i++)
        {
            MinigameManager.Instance.miniTokens[i].DisableMiniToken();
        }

        for (int i = 0; i < BoardManager.Instance.playerTokenHandlers.Count; i++)
        {
            BoardManager.Instance.playerTokenHandlers[i].gameObject.SetActive(false);
        }

        var list = BoardManager.Instance.playerTokenHandlers;

        list.Sort((a,b) => b.data.coin.CompareTo(a.data.coin));

        for (int i = 0; i < list.Count; i++)
        {
            var g = Instantiate(prefab,layout);

            g.rank.text = (i + 1).ToString();
            g.id.text = list[i].data.userInfo.Nickname;
            g.coin.text = list[i].data.coin.ToString();

            g.gameObject.SetActive(false);
            result.Add(g);
        }

        StartCoroutine(GameEnd());
    }

    private IEnumerator GameEnd() //랭킹 순차적 등장
    {
        for(int i = 0; i < result.Count; i++)
        {
            result[i].gameObject.SetActive(true);
            yield return new WaitForSeconds(0.2f);
        }
        isEnd = true;
    }

    private void Update() //랭킹 모두 등장 후 카운트 다운
    {
        if(isEnd)
        {
            timer -= Time.deltaTime;

            timeText.text = timer.ToString("F0") + "초 후에 방으로 돌아갑니다.";
            if(timer < 0.0f) OnClick();
        }
    }

    public void OnClick() //방나가기 버튼 클릭시 작동
    {
        GameManager.isGameStart = false;
        GamePacket packet = new();
        packet.BackToTheRoomRequest = new()
        {
            SessionId = GameManager.Instance.myInfo.SessionId,
        };

        SocketManager.Instance.OnSend(packet);
    }
}