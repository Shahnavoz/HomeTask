class CategoryRepository
{
    GenericRepository<Category> _repo = new();

    public Category CreateCategory(string name)
    {
        var category = new Category
        {
            Name = name,
            CreatedAt = DateTime.Now
        };

        return _repo.Add(category);
    }

    public IEnumerable<Category> GetCategories() => _repo.GetAll();

    public Category GetCategoryById(int id) => _repo.GetById(id);

    public Category GetCategoryByName(string name) => _repo.Find(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase)).FirstOrDefault();

    public IEnumerable<Category> GetCategoryByDate(DateTime date) => _repo.Find(c => c.CreatedAt.Date == date);
    public bool DeleteCategory(int id) => _repo.Delete(id);
}