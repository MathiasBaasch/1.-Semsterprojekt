//Keeps track of hunger and poverty
class Levels
{

    public static int hunger = 50;
    public static int poverty = 50;
    public int multiplier = 10;


    public int IncreaseHunger(int point)
    {
        hunger += point * multiplier;
    }
    public int DecreaseHunger(int point)
    {
        hunger -= point * multiplier;
    }
    public int IncreasePoverty(int point)
    {
        poverty += point * multiplier;
    }
    public int DecreasePoverty(int point)
    {
        poverty -= point * multiplier;
    }
    //Fattigdomds parameter
    //Sult parameter
}