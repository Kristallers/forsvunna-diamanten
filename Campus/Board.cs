using System.Net;

public class Board
{
    private Player player;

    public Board(Player player)
    {
        this.player = player;
    }

    public void MovePlayer(Campus nextCampus)
    {
        Campus currentPosition = player.GetPosition();
        currentPosition.EnterCampus(nextCampus, player);
    }
}