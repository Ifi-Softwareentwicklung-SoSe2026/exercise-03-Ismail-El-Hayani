namespace green_interfaces;

public class ChestnutTree : Plants, IWoodProducer
{
    public ChestnutTree(string name, int ageInYears) : base(name, ageInYears) { }

    public string GetWoodUsage()
    {
        return "Möbelbau, Parkett, Fassdauben für Weinfässer";
    }
}
