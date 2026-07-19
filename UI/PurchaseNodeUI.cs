using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PurchaseNodeUI : UIBase //구매 UI
{
    [SerializeField] TextMeshProUGUI content;
    [SerializeField] Button[] buttons = new Button[2];

    private IPurchase action;

    public override void Opened(object[] param)
    {
        base.Opened(param);

        Active(true);
        action = (IPurchase)param[0]; //매개변수 의존성 주입

        content.text = action.message;
    }

    public void Accept() //구매
    {
        Active(false);
        
        action?.Purchase();
        UIManager.Hide<PurchaseNodeUI>();
    }

    public void Cancle() //취소
    {
        Active(false);
        action.Cancle();
        UIManager.Hide<PurchaseNodeUI>();
    }

    private void Active(bool isActive)
    { 
        for(int i = 0; i < buttons.Length; i++)
        {
            buttons[i].interactable = isActive;
        }
    }
}
