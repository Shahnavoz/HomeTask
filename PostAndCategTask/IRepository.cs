interface IRepository<T> where T :IEntity
{
    T Add(T item);
    IEnumerable<T> GetAll();
    T GetById(int id);
    IEnumerable<T> Find(Func<T, bool> predicate);
    bool Delete(int id);
}