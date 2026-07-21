using Game;
using Game.Common;
using Game.Prefabs;
using Game.Tools;
using Game.Vehicles;
using Unity.Collections;
using Unity.Entities;
using Taxi = Game.Vehicles.Taxi;

namespace OutsideConnectionVehicleRemover
{
    public partial class RemoveComponentSystem : GameSystemBase
    {
        private EntityQuery m_OutsideConnectionQuery;
        private EntityQuery m_TaxiQuery;

        protected override void OnCreate()
        {
            base.OnCreate();

            m_OutsideConnectionQuery = GetEntityQuery(
                ComponentType.ReadOnly<Game.Objects.OutsideConnection>(),
                ComponentType.ReadOnly<PrefabRef>(),
                ComponentType.Exclude<Deleted>(),
                ComponentType.Exclude<Temp>());

            m_TaxiQuery = GetEntityQuery(
                ComponentType.ReadOnly<Taxi>(),
                ComponentType.ReadOnly<Vehicle>(),
                ComponentType.Exclude<Deleted>(),
                ComponentType.Exclude<Temp>());
        }

        protected override void OnUpdate()
        {
            using NativeArray<Entity> outsideConnections =
                m_OutsideConnectionQuery.ToEntityArray(Allocator.Temp);

            foreach (Entity outsideConnection in outsideConnections)
            {
                PrefabRef prefabRef = EntityManager.GetComponentData<PrefabRef>(outsideConnection);
                if (!EntityManager.HasComponent<Game.Prefabs.TransportDepotData>(prefabRef.m_Prefab))
                {
                    continue;
                }

                Game.Prefabs.TransportDepotData prefabDepot =
                    EntityManager.GetComponentData<Game.Prefabs.TransportDepotData>(prefabRef.m_Prefab);
                bool isTaxiDepot = prefabDepot.m_TransportType == TransportType.Taxi;
                bool hasRuntimeDepot = EntityManager.HasComponent<Game.Buildings.TransportDepot>(outsideConnection);

                switch (TaxiDepotPolicy.GetAction(
                    Mod.m_Setting.EnableRemoveTaxi,
                    isTaxiDepot,
                    hasRuntimeDepot))
                {
                    case TaxiDepotAction.Remove:
                        EntityManager.RemoveComponent<Game.Buildings.TransportDepot>(outsideConnection);
                        break;
                    case TaxiDepotAction.Restore:
                        EntityManager.AddComponent<Game.Buildings.TransportDepot>(outsideConnection);
                        break;
                }
            }
        }

        public void DeleteAllTaxisFromOutside()
        {
            using NativeArray<Entity> taxiEntities = m_TaxiQuery.ToEntityArray(Allocator.Temp);

            foreach (Entity taxiEntity in taxiEntities)
            {
                if ((EntityManager.GetComponentData<Taxi>(taxiEntity).m_State & TaxiFlags.FromOutside) != 0)
                {
                    EntityManager.AddComponent<Deleted>(taxiEntity);
                }
            }
        }

        public int GetTaxisFromOutsideCount()
        {
            using NativeArray<Entity> taxiEntities = m_TaxiQuery.ToEntityArray(Allocator.Temp);

            int numberOfTaxisFromOutside = 0;
            foreach (Entity taxiEntity in taxiEntities)
            {
                if ((EntityManager.GetComponentData<Taxi>(taxiEntity).m_State & TaxiFlags.FromOutside) != 0)
                {
                    numberOfTaxisFromOutside++;
                }
            }

            return numberOfTaxisFromOutside;
        }
    }
}
