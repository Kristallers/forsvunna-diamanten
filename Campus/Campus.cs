// FALL #1
// VAD: Subtypspolymorfism och beroendeinjektion.
// HUR: Campus tar emot ett objekt som implementerar ICampusAccessRule. Två olika implementationer avgör om spelaren får komma in i metoden EnterCampus nedan.
// VARFÖR: Vi kan lägga till nya tillträdesregler utan att behöva ändra klassen Campus.

public class Campus
{
    private string name;
    private List<Campus>? connectedCampuses;
    private ICampusAccessRule accessRule;
    private EventSelector selector;

    public Campus(string name, ICampusAccessRule accessRule, EventSelector selector)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name must not be empty.", nameof(name));

        this.name = name;
        this.accessRule = accessRule;
        this.selector = selector;
    }

    public void SetConnectedCampuses(List<Campus> connectedCampuses)
    {
        this.connectedCampuses = connectedCampuses;
    }

    public void PrintConnectedCampuses()
    {
        for (int i = 0; i < connectedCampuses?.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {connectedCampuses[i].name}");
        }
    }

    public string ShowName()
    {
        return name;
    }

    public List<Campus> GetConnectedCampuses()
    {
        return connectedCampuses;
    }

    public bool CanEnter(Player player)
    {
        return accessRule.CanEnter(player);
    }

    public void EnterCampus(Campus nextCampus, Player player)
    {
        if (nextCampus.CanEnter(player))
        {
            player.MoveTo(nextCampus);

            if (player.CanGraduate())
            {
                return;

            }
            selector.SelectEvent(player);
        }
        else
        {
            Console.WriteLine("Du har inte nyckeln som krävs, du förflyttar dig därför inte på spelplanen.");
        }

    }

}