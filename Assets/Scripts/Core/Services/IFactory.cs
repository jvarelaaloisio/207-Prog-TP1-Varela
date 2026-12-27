using System;
using UnityEngine;

namespace Core.Services
{
    public interface IFactory<out T> : IFactory
    {
        Type IFactory.Type => typeof(T);
        T Create(Transform parent, Vector3 position);
    }

    public interface IFactory
    {
        Type Type { get; }
    }
}