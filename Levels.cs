
//Keeps track of hunger and poverty
class Levels
{

    public static int hunger = 50;
    public static int poverty = 50;
    public int multiplier = 10;


    public void IncreaseHunger(int point)
    {
        hunger += point * multiplier;
      
    }
    public void DecreaseHunger(int point)
    {
        hunger -= point * multiplier;
        
    }
    public void IncreasePoverty(int point)
    {
        poverty += point * multiplier;
    }
    public void DecreasePoverty(int point)
    {
        poverty -= point * multiplier;
    }
    //Fattigdomds parameter
    //Sult parameter
}