using System.Threading;
using System.Threading.Tasks;
using Core.Utils;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace Core.Steering
{
    public interface IFlockService
    {
        NativeList<Boid> Flock { get; }
        float3 LeaderPosition { get; set; }

        Task Spawn<T>(T position, CancellationToken token, float spawnPeriod = float.NaN)
            where T : IProvide<Vector3>;
    }
}
