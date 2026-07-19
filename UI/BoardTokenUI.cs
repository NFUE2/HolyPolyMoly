using UnityEngine;
using TMPro;
using System.Collections;

public class BoardTokenUI : UIBase
{
    public TMP_Text nickname;
    public TMP_Text coin;

    private BoardTokenData data;

    public  TMP_Text eventUI;

    public void SetPlayer(BoardTokenData data) //UI 텍스트에 닉네임 설정
    {
        this.data = data;
        nickname.text = data.userInfo.Nickname;
        UIManager.Get<BoardUI>().OnRefresh += Refresh;
    }

    public void Refresh() //현재 재화 업데이트
    {
        coin.text = data.coin.ToString();
    }

    public void Event(int coin) //코인 변동
    {
        eventUI.text = "";

        if (coin >= 0) eventUI.text = "+";

        eventUI.text += coin.ToString();
        StartCoroutine(OnEvent());
    }

    public IEnumerator OnEvent() //코인 획득 UI 표기 수정
    {
        eventUI.gameObject.SetActive(true);
        
        yield return new WaitForSeconds(1.0f);

        eventUI.gameObject.SetActive(false);
    }

    public void ExitPlayer() //플레이어 퇴장 시 이벤트 해제
    {
        UIManager.Get<BoardUI>().OnRefresh -= Refresh;
    }
}
