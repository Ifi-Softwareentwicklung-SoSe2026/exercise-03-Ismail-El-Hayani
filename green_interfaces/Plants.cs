namespace green_interfaces;

public abstract class Plants(string name, int ageInYears)
{
    public string Name { get; set; } = name;
    public int AgeInYears { get; set; } = ageInYears;

    public virtual string GetDescription()
    {
        return $"{GetType().Name}: {Name}, {AgeInYears} Jahre alt";
    }
}
