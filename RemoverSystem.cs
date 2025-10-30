using Game;
using Game.Common;
using Game.Tools;
using Game.Vehicles;
using Unity.Collections;
using Unity.Entities;

namespace OutsideConnectionVehicleRemover
{
    public partial class RemoverSystem : GameSystemBase
    {
        protected override void OnCreate()
        {
            base.OnCreate();
        }

        protected override void OnUpdate()
        {
            if (!Mod.m_Setting.EnableRemoveTaxi) return;
            EntityQuery taxiQuery = SystemAPI.QueryBuilder()
                .WithAll<Vehicle, Taxi>()
                .WithNone<Deleted, Temp>().Build();
            NativeArray<Entity> array = taxiQuery.ToEntityArray(Allocator.Temp);
            for (int i = 0; i < array.Length; i++)
            {
                if ((EntityManager.GetComponentData<Taxi>(array[i]).m_State & TaxiFlags.FromOutside) != 0
                    && !EntityManager.HasComponent<Deleted>(array[i]))
                {
                    EntityManager.AddComponent<Deleted>(array[i]);
                }
            }

            array.Dispose();
        }
    }
}