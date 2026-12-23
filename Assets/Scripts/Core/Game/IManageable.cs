using System.Threading.Tasks;

namespace Controllers
{
    public interface IManageable
    {
        /// <summary /> Initialize anything needed.
        /// <remarks>Don't start the logic in this method.</remarks>
        /// <returns>This task will be awaited.</returns>
        Task Setup();
        /// <summary /> Start the logic.
        void Execute();
        /// <summary /> Stop the logic and clean up.
        void Shutdown();
    }
}