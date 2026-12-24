using System;
using Core.Game;
using UnityEngine;

namespace Core.Services
{
    public interface IFactoriesRepository
    {
        bool TryGet<T>(out IFactory<T> result);
    }

    public interface IFactory
    {
        Type Type { get; }
    }

    public interface IFactory<out T> : IFactory
    {
        Type IFactory.Type => typeof(T);
        T Create(Transform parent, Vector3 position);
    }
}