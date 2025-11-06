using Game.Buildings;
using Unity.Entities;

namespace OutsideConnectionVehicleRemover.Domain
{
    public class TransportDepotData
    {
        public Entity m_TargetRequest;

        public TransportDepotFlags m_Flags;

        public byte m_AvailableVehicles;

        public float m_MaintenanceRequirement;
    }
}