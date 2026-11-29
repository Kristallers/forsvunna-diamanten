public class Game
{
    private Player player;
    private Board board;
    private Random quizindex = new Random();
    private List<Event> events;
    private Turn turn;

    public Game(Player player, Board board, List<Event> events, Turn turn)
    {
        this.events = events;
        this.board = board;
        this.player = player;
        this.turn = turn;
    }

    public void Play(GameRules gameRules)
    {
        gameRules.WriteGameRules();
        while (!player.HasWon())
        {
            turn.Execute();
        }
    }
}