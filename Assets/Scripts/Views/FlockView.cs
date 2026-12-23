using Core.Steering;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using VarelaAloisio.Core;
using VarelaAloisio.Core.Attributes;

namespace Views
{
    public class FlockView : MacacoBehaviour
    {
        [SerializeField] private Mesh mesh;
        [SerializeField] private Material material;
        [SerializeField] private float unitSize = 0.05f;

        [AutoMap(How.Service, When.Start)]
        private IFlockService _service;

        private void LateUpdate()
        {
            if (_service is not null)
                DrawFlock(_service.Flock);
        }

        private void DrawFlock(NativeList<Boid> flock)
        {
            if (mesh && material)
            {
                var matrices = new Matrix4x4[flock.Length];
                Vector3 scale = Vector3.one * unitSize;
                for (int i = 0; i < flock.Length; i++)
                {
                    Boid boid = flock[i];
                    matrices[i] = Matrix4x4.TRS(boid.Position,
                                                Quaternion.LookRotation(math.normalize(boid.Velocity), Vector3.back),
                                                scale);
                }

                Graphics.RenderMeshInstanced(new RenderParams(material), mesh, 0,
                                             matrices);
            }
        }
    }
}
