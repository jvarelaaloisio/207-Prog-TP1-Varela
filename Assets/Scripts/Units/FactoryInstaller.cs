using Core.Services;
using VarelaAloisio.Core;

namespace Units
{
    public abstract class FactoryInstaller : MacacoBehaviour
    {
        public abstract IFactory GetFactory();
    }
}