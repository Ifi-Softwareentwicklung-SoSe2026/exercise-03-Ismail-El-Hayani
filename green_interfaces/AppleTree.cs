namespace green_interfaces;

public class AppleTree : Plants, ICookable, IWoodProducer
{
    public AppleTree(string name, int ageInYears) : base(name, ageInYears) { }

    public string GetCookingSuggestion()
    {
        return "Apfelkuchen, Apfelmus oder karamellisierte Äpfel";
    }

    public string GetWoodUsage()
    {
        return "Schnitzholz, Räucherholz für Fisch und Fleisch";
    }
}
