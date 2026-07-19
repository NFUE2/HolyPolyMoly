using System.Collections.Generic;
using UnityEngine;

public class Bomb : MonoBehaviour
{
    private int targetIndex;
    private Transform target;
    private MiniToken token;
    private List<int> colors = new();

    private float coolTime;

    private void Start()
    {
        colors.Clear();
        coolTime = 0.0f;
        var list = BoardManager.Instance.playerTokenHandlers;

        for (int i = 0; i < list.Count; i++)
        {
            var color = list[i].data.userInfo.Color;
            colors.Add(color);
        }
    }

    private void Update() //Å¸°Ù ¼³Á¤¿¡ µû¸¥ ÆøÅº ÀÌµ¿
    {
        if (target == null) return;

        transform.position = target.position + (Vector3.up * 3);

        if (!token.isStun && targetIndex == MinigameManager.Instance.GetMyToken().MyColor)
        {
            coolTime += Time.deltaTime;

            if (coolTime >= 0.1f)
            {
                coolTime = 0.0f;

                for (int i = 0; i < colors.Count; i++)
                {
                    int color = colors[i];

                    if (color == targetIndex || !colors.Contains(color)) continue;

                    Transform t = MinigameManager.Instance.miniTokens[color].transform;

                    float d = Vector3.Distance(target.position, t.position);
                    if (1f > d) ChangeTarget(color);
                }
            }
        }
    }

    public void ChangeTarget(int color) //ÆøÅºÀ» °¡Áö°í ÀÖ´Â °æ¿ì ÆøÅºÀ» ³Ñ±æ ¼ö ÀÖ´ÂÁö ¼­¹ö¿¡ ¿äÃ»
    {
        string id = BoardManager.Instance.playerTokenHandlers.
            Find((p) => p.data.userInfo.Color == color).data.userInfo.SessionId;

        GamePacket packet = new();

        packet.BombMoveRequest = new()
        {
            SessionId = id,
            BombUserId = MinigameManager.Instance.mySessonId,
        };

        SocketManager.Instance.OnSend(packet);
    }

    public void SetTarget(string id) //ÆøÅºÀ¸·Î Å¸°ÙÀÌ ¼³Á¤µÊ
    {
        MiniToken token = MinigameManager.Instance.GetMiniToken(id);

        if (this.token != null)
        {
            this.token.MiniData.PlayerSpeed = 15;

            if (token.IsClient) token.Stun();
        }

        token.MiniData.PlayerSpeed = 15 * 1.2f;

        this.token = token;
        targetIndex = token.MyColor;

        target = token.transform;
    }

    public void Explosion(string id) //Æø¹ß
    {
        MiniToken token = MinigameManager.Instance.GetMiniToken(id);

        colors.Remove(token.MyColor);

        if (MinigameManager.Instance.mySessonId == id)
        {
            token.DisableMyToken();
        }

        token.DisableMiniToken();
        target = null;
        this.token = null;
    }
}