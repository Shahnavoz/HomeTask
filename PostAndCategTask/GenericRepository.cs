class GenericRepository<T> : IRepository<T> where T : IEntity, new()
{
    List<T> _items = new();
    private int _nextId = 1;

    public int Id { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

    public T Add(T item)
    {
        if (item == null) throw new ArgumentException(nameof(item));
        item.Id = _nextId++;
        _items.Add(item);
        return item;
    }

    public bool Delete(int id)
    {
        var item = GetById(id);
        if (item == null) return false;
        return _items.Remove(item);
    }

    public IEnumerable<T> Find(Func<T, bool> predicate) => _items.Where(predicate).ToList();

    public IEnumerable<T> GetAll() => _items.ToList();

    public T GetById(int id) => _items.FirstOrDefault(el => el.Id == id);
}