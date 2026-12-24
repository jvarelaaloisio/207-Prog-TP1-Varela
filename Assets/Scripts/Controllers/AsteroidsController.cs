using System;
using System.Collections.Generic;
using Core.Game;
using Core.Services;
using HealthSystem.Runtime;
using Unity.Mathematics.Geometry;
using UnityEngine;
using UnityEngine.InputSystem;
using VarelaAloisio.Core;
using Random = UnityEngine.Random;

namespace Controllers
{
    public class AsteroidsController : MacacoBehaviour
    {
        [SerializeField] private InputActionReference clickInput;
        [SerializeField] private MinMaxAABB safeZone;
        private readonly List<DestroyableObjective> _objectives = new ();
        private IFactory<DestroyableObjective> _objectivesFactory;

        protected override void OnEnable()
        {
            base.OnEnable();
            if (clickInput)
            {
                clickInput.action.Enable();
                clickInput.action.performed += HandleClick;
            }

            if (!Service.TryGet(out IFactoriesRepository factoriesRepository)
                || !factoriesRepository.TryGet(out _objectivesFactory))
                Debug.LogError($"{nameof(IFactoriesRepository)} not found" +
                               $" or factory for {nameof(DestroyableObjective)} non existent");
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            if (clickInput)
            {
                clickInput.action.Disable();
                clickInput.action.performed -= HandleClick;
            }
        }

        private void HandleClick(InputAction.CallbackContext _)
        {
            var position = new Vector3 {
                                           x = Random.Range(safeZone.Min.x, safeZone.Max.x),
                                           y = Random.Range(safeZone.Min.y, safeZone.Max.y),
                                           z = Random.Range(safeZone.Min.z, safeZone.Max.z),
                                       };
            DestroyableObjective objective = _objectivesFactory.Create(transform, position);
            _objectives.Add(objective);
            objective.Health.OnDeath += HandleAsteroidDeath;
            if (Service.TryGet(out IObjectivesRepository objectivesRepository))
                objectivesRepository.Add(objective);
            else
                LogError($"{nameof(IObjectivesRepository)} not found");
        }

        private void HandleAsteroidDeath(IHealthComponent healthComponent)
        {
            DestroyableObjective objective = _objectives.Find(objective => objective.Health == healthComponent);
            _objectives.Remove(objective);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(safeZone.Center, safeZone.Extents);
        }
    }
}
