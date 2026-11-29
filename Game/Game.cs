public class Game
{
    private Player player;
    private Turn turn;

    public Game(Player player, Turn turn)
    {
        this.player = player;
        this.turn = turn;
    }

    public void Play(GameRules gameRules)
    {
        gameRules.WriteGameRules();
        while (!player.CanGraduate())
        {
            turn.Execute();
        }

        player.HasWon();
    }
}