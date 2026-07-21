using System;
using OutsideConnectionVehicleRemover;

internal static class Program
{
    private static int Main()
    {
        AssertAction("enabled taxi depot is removed", TaxiDepotAction.Remove,
            TaxiDepotPolicy.GetAction(true, true, true));
        AssertAction("enabled missing taxi depot is unchanged", TaxiDepotAction.None,
            TaxiDepotPolicy.GetAction(true, true, false));
        AssertAction("disabled missing taxi depot is restored", TaxiDepotAction.Restore,
            TaxiDepotPolicy.GetAction(false, true, false));
        AssertAction("disabled existing taxi depot is unchanged", TaxiDepotAction.None,
            TaxiDepotPolicy.GetAction(false, true, true));

        foreach (bool suppressionEnabled in new[] { false, true })
        {
            foreach (bool hasRuntimeDepot in new[] { false, true })
            {
                AssertAction("non-taxi depot is never modified", TaxiDepotAction.None,
                    TaxiDepotPolicy.GetAction(suppressionEnabled, false, hasRuntimeDepot));
            }
        }

        Console.WriteLine("TaxiDepotPolicy tests passed.");
        return 0;
    }

    private static void AssertAction(string name, TaxiDepotAction expected, TaxiDepotAction actual)
    {
        if (expected != actual)
        {
            throw new InvalidOperationException($"{name}: expected {expected}, got {actual}");
        }
    }
}
