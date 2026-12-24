using System;
using Core.Game;
using Core.Services;
using HealthSystem.Runtime;
using UnityEngine;
using VarelaAloisio.Core;

namespace Units.FactoryInstallers
{
    public class AsteroidFactoryInstaller : FactoryInstaller
    {
        [SerializeField] private Ref<IHealthComponent> asteroidPrefab;
        public override IFactory GetFactory()
            => new Factory(asteroidPrefab.Instantiate);

        public class Factory : IFactory<DestroyableObjective>
        {
            private readonly Func<Transform, IHealthComponent> _instantiate;

            public Factory(Func<Transform, IHealthComponent> instantiate)
            {
                _instantiate = instantiate;
            }

            public DestroyableObjective Create(Transform parent, Vector3 position)
            {
                IHealthComponent instance = _instantiate(parent);
                if (instance is Component component)
                    component.transform.position = position;
                return new DestroyableObjective(instance, position);
            }
        }
    }
}