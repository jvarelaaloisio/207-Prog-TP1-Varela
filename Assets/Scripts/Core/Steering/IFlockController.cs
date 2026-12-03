using Unity.Collections;
using Unity.Mathematics;

namespace Core.Steering
{
    public interface IFlockController
    {
        NativeList<Boid> Flock { get; }
        float3 LeaderPosition { get; set; }
    }
}
