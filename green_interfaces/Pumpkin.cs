namespace green_interfaces;

public class Pumpkin : Plants, ICookable
{
    public Pumpkin(string name, int ageInYears) : base(name, ageInYears) { }

    public string GetCookingSuggestion()
    {
        return "Kürbissuppe, Kürbisbrot oder geröstete Kürbiskerne";
    }
}
