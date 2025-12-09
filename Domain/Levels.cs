
//Keeps track of hunger and poverty
class Levels
{

    public static int hunger = 50;
    public static int poverty = 50;
    public static int multiplier = 10;
    public static void IncreaseHunger(int point)
    {
        hunger += point * multiplier;
    }
    public static void DecreaseHunger(int point)
    {
        hunger -= point * multiplier;
    }
    public static void IncreasePoverty(int point)
    {
        poverty += point * multiplier;
    }
    public static void DecreasePoverty(int point)
    {
        poverty -= point * multiplier;
    }
    //Fattigdomds parameter
    //Sult parameter
}

