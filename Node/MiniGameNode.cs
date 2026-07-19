public class MiniGameNode : BaseNode
{
    public override void Action() //µµÂø½Ã ¼³Á¤
    {
        int count = BoardManager.Instance.Curplayer.queue.Count;
        int dice = BoardManager.Instance.Curplayer.dice;

        if (count > 1 || dice > 0)
        {
            base.Action();
            return;
        }

        BoardManager.Instance.StartMinigame();
    }
}
