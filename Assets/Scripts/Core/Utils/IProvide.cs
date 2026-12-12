namespace Core.Utils
{
    public interface IProvide<out T>
    {
        /// <summary /> The main method of the object.
        /// <returns>Can always be the same value, a sequential return of a collection, a runtime calculation, etc.</returns>
        public T Get();
    }
}