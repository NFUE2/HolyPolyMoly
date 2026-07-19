
using System;
using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using TMPro;

public class BoardUI : UIBase
{
    [SerializeField] private List<BoardTokenUI> tokens;
    public event Action OnRefresh;
    public GameObject myTurnUI;
    public TMP_Text turnText;
    private int turn;

    private IEnumerator Start()
    {
        turn = 0;

        yield return new WaitUntil(() => BoardManager.Instance.isInitialized);

        var list = BoardManager.Instance.playerTokenHandlers;

        for (int i = 0; i < list.Count; i++)
        {
            var data = list[i].data;
            tokens[i].SetPlayer(data);
            tokens[i].SetActive(true);
        }

        Refresh();
        UpdateTurn();
    }

    public override void Opened(object[] param) //ui활성화시 작동
    {
        base.Opened(param);
        SoundManager.Instance.PlayBGM(BGMType.BoardScene);
    }

    public void Refresh() //새로고침
    {
        OnRefresh?.Invoke();
    }

    public void ExitPlayer(int index) //유저 퇴장시 비활성화
    {
        tokens[index].SetActive(false);
    }

    public void ShowMyTurn(bool isShow) //나의 턴일 때 안내 ui활성화
    {
        myTurnUI.SetActive(isShow);
    }

    public BoardTokenUI GetPlayerUI(int index) //다른사람의 토큰 가져오기
    {
        return tokens[index];
    }

    public void UpdateTurn() //현재 턴을 나타내는 UI
    {
        turnText.text = $"<size= 75> {++turn} </size> / 40";
    }
}
