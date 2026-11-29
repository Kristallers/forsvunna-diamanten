public class Turn
{
    private Player player;
    private Board board;
    private IChoice quizChoice;
    private IChoice nationChoice;
    private InputController controller;
    private AnswerEvaluator answerEvaluator;

    public Turn(Player player, Board board, IChoice quizChoice, IChoice nationChoice, InputController controller, AnswerEvaluator answerEvaluator)
    {
        if (player == null)
        {
            throw new ArgumentNullException(nameof(player));
        }

        this.player = player;
        this.board = board;
        this.quizChoice = quizChoice;
        this.nationChoice = nationChoice;
        this.controller = controller;
        this.answerEvaluator = answerEvaluator;
    }

    public void Execute()
    {
        Console.WriteLine($"NY TUR!");
        Console.WriteLine($"Dags att ta ett steg!");
        Console.Write("Tryck på enter för att fortsätta...");
        Console.ReadLine();
        Console.Clear();
        player.PrintPlayerInfo();
        Campus destination = player.ChooseDestination();
        board.MovePlayer(destination);

        if (player.CanGraduate())
        {
            return;
        }

        answerEvaluator.EvaluateChoiceOption(nationChoice, quizChoice);
    }
}