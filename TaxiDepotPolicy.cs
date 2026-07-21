namespace OutsideConnectionVehicleRemover
{
    internal enum TaxiDepotAction
    {
        None,
        Remove,
        Restore
    }

    internal static class TaxiDepotPolicy
    {
        internal static TaxiDepotAction GetAction(
            bool suppressionEnabled,
            bool isTaxiDepot,
            bool hasRuntimeDepot)
        {
            if (!isTaxiDepot)
            {
                return TaxiDepotAction.None;
            }

            if (suppressionEnabled && hasRuntimeDepot)
            {
                return TaxiDepotAction.Remove;
            }

            if (!suppressionEnabled && !hasRuntimeDepot)
            {
                return TaxiDepotAction.Restore;
            }

            return TaxiDepotAction.None;
        }
    }
}
