using System;
using System.Threading;
using System.Threading.Tasks;
using Core.Steering;
using Core.Utils;
using UnityEngine;
using VarelaAloisio.Core;
using VarelaAloisio.Core.Attributes;
using VarelaAloisio.Core.Utils;

namespace Controllers
{
    public class FlockController : MacacoBehaviour, IManageable
    {
        [SerializeField] private Vector3[] positions;
        [AutoMap(How.Service, When.OnEnable)]
        private IFlockService _flockService;

        private CancellationTokenSource _spawnCancelSource;
        private class PositionProvider : IProvide<Vector3>
        {
            private readonly Vector3[] _positions;
            private int _index = 0;

            public PositionProvider(Vector3[] positions)
                => _positions = positions;

            public Vector3 Get()
                => _positions[_index++ % _positions.Length];
        }
        public Task Setup()
        {
            TokenUtils.Recreate(ref _spawnCancelSource);
            return Task.CompletedTask;
        }

        public void Execute()
            => _flockService.Spawn(new PositionProvider(positions), _spawnCancelSource.Token);

        public void Shutdown()
            => TokenUtils.CancelAndDispose(ref _spawnCancelSource);

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            foreach (var position in positions)
            {
                Gizmos.DrawSphere(position, 0.1f);
            }
        }
    }
}
