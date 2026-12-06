namespace Грузинский_сыры.Interfaces
{
    public interface ISaveList<T>
    {
        T Load(string path);
        void Save(T data, string path);
    }
}