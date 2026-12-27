using System;
using System.Collections.Generic;
using Core.Services;
using UnityEngine;
using VarelaAloisio.Core;
using VarelaAloisio.Core.Attributes;

namespace Units
{
    [Service(typeof(IFactoriesRepository))]
    public class FactoriesRepository : MacacoBehaviour, IFactoriesRepository
    {
        private Dictionary<Type, IFactory> _factoriesPerType;
        protected override void Start()
        {
            base.Start();
            _factoriesPerType?.Clear();
            _factoriesPerType = new Dictionary<Type, IFactory>(transform.childCount);
            foreach (Transform child in transform)
            {
                if (!child.TryGetComponent(out FactoryInstaller installer))
                {
                    LogWarning($"{child.name} is not a factory installer.");
                    continue;
                }
                IFactory factory = installer.GetFactory();
                _factoriesPerType.Add(factory.Type, factory);
            }
        }

        public bool TryGet<T>(out IFactory<T> result)
        {
            if (_factoriesPerType is not null
                && _factoriesPerType.TryGetValue(typeof(T), out IFactory factory)
                && factory is IFactory<T> genericFactory)
            {
                result = genericFactory;
                return result is not null;
            }

            result = null;
            return false;
        }
    }
}