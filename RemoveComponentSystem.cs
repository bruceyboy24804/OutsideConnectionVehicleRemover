using Colossal.Entities;
using Game;
using Unity.Collections;
using Unity.Entities;
using Game.Buildings;
using Game.Common;
using Game.Prefabs;
using Game.Tools;
using Game.Vehicles;
using TransportDepotData = OutsideConnectionVehicleRemover.Domain.TransportDepotData;

namespace OutsideConnectionVehicleRemover
{
    public partial class RemoveComponentSystem : GameSystemBase
    {
        // Store data in the TransportDepotData class directly
        private TransportDepotData storedDepotData = new TransportDepotData();
        private Entity storedEntity = Entity.Null;

        protected override void OnCreate()
        {
            base.OnCreate();
        }

        protected override void OnUpdate()
        {
            EntityQuery oCQuery = SystemAPI.QueryBuilder().WithAll<Game.Objects.OutsideConnection>().Build();
            EntityQuery taxiQuery = SystemAPI.QueryBuilder().WithAll<Game.Vehicles.Taxi, Game.Vehicles.Vehicle>().WithNone<Deleted, Temp>().Build();
            NativeArray<Entity> oCEntities = oCQuery.ToEntityArray(Allocator.Temp);
            NativeArray<Entity> taxiEntities = taxiQuery.ToEntityArray(Allocator.Temp);
            foreach (Entity oCEntity in oCEntities)
            {
                if(Mod.m_Setting.EnableRemoveTaxi)
                {
                    var depotData = EntityManager.GetComponentData<Game.Buildings.TransportDepot>(oCEntity);
                    storedDepotData.m_TargetRequest = depotData.m_TargetRequest;
                    storedDepotData.m_Flags = depotData.m_Flags;
                    storedDepotData.m_AvailableVehicles = depotData.m_AvailableVehicles;
                    storedDepotData.m_MaintenanceRequirement = depotData.m_MaintenanceRequirement;
                    storedEntity = oCEntity;
                    EntityManager.RemoveComponent<Game.Buildings.TransportDepot>(oCEntity);
                    depotData.m_AvailableVehicles = 0;
                }
                else
                {
                    if(EntityManager.HasComponent<Game.Objects.OutsideConnection>(oCEntity))
                    {
                        if(!EntityManager.HasComponent<Game.Buildings.TransportDepot>(oCEntity))
                        {
                            EntityManager.AddComponent<Game.Buildings.TransportDepot>(oCEntity);

                            if(storedEntity == oCEntity)
                            {
                                var restoredDepot = new Game.Buildings.TransportDepot
                                {
                                    m_TargetRequest = storedDepotData.m_TargetRequest,
                                    m_Flags = storedDepotData.m_Flags,
                                    m_AvailableVehicles = storedDepotData.m_AvailableVehicles,
                                    m_MaintenanceRequirement = storedDepotData.m_MaintenanceRequirement
                                };
                                EntityManager.SetComponentData(oCEntity, restoredDepot);
                                var depotData = EntityManager.GetComponentData<Game.Buildings.TransportDepot>(oCEntity);
                                depotData.m_AvailableVehicles = restoredDepot.m_AvailableVehicles;
                                
                                storedEntity = Entity.Null;
                            }
                        }
                    }
                }
            }
        }
        public void DeleteAllTaxisFromOutside()
        {
            EntityQuery taxiQuery = SystemAPI.QueryBuilder().WithAll<Game.Vehicles.Taxi, Game.Vehicles.Vehicle>().WithNone<Deleted, Temp>().Build();
            NativeArray<Entity> taxiEntities = taxiQuery.ToEntityArray(Allocator.Temp);
            
            foreach (Entity taxiEntity in taxiEntities)
            {
                if((EntityManager.GetComponentData<Game.Vehicles.Taxi>(taxiEntity).m_State & TaxiFlags.FromOutside) != 0)
                {
                    EntityManager.AddComponent<Deleted>(taxiEntity);
                }
            }
            
            taxiEntities.Dispose();
        }
        public int GetTaxisFromOutsideCount()
        {
            EntityQuery taxiQuery = SystemAPI.QueryBuilder().WithAll<Game.Vehicles.Taxi, Game.Vehicles.Vehicle>().WithNone<Deleted, Temp>().Build();
            NativeArray<Entity> taxiEntities = taxiQuery.ToEntityArray(Allocator.Temp);

            int numberOfTaxisFromOutside = 0;
            foreach (Entity taxiEntity in taxiEntities)
            {
                if((EntityManager.GetComponentData<Game.Vehicles.Taxi>(taxiEntity).m_State & TaxiFlags.FromOutside) != 0)
                {
                    numberOfTaxisFromOutside++;
                }
            }

            taxiEntities.Dispose();
            return numberOfTaxisFromOutside;
        }
        
    }
}
