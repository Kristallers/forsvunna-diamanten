public class Turn
{
    private Player player;
    private Board board;
    private Quiz quiz;
    private Random quizindex;
    private InputController inputController = new InputController();
    private List<Event> eventList;
    private IChoice nationChoice;
    private AnswerEvaluator answerEvaluator;
    private IChoice quizChoice;

    public Turn(Player player, Board board, Random quizindex, List<Event> events, Quiz quiz, IChoice nationChoice, IChoice quizChoice, AnswerEvaluator answerEvaluator)
    {
        if (player == null)
        {
            throw new ArgumentNullException(nameof(player));
        }

        this.quizindex = quizindex;

        this.player = player;
        this.board = board;
        this.eventList = events;
        this.quiz = quiz;
        this.nationChoice = nationChoice;
        this.quizChoice = quizChoice;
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

        int choice = inputController.CheckChoiceInput();
        if (choice == 1)
        {
            quiz.ShowQuestion(quizindex);
            AnswerEvaluator answerEvaluator = new AnswerEvaluator(inputController, player, quiz);
            answerEvaluator.EvaluateQuizAnswer();
        }
        else if (choice == 2)
        {
            answerEvaluator.EvaluateChoiceOption(nationChoice, quizChoice);
        }
    }
}