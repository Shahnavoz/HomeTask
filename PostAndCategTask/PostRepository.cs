class PostRepository
{
    GenericRepository<Post> _repo = new GenericRepository<Post>();

    public Post CreatePost(string title, string description, int categoryId)
    {
        Post post = new Post();
        post.Title = title;
        post.Description = description;
        post.CategoryId = categoryId;
        post.CreatedAt = DateTime.Now;
        return _repo.Add(post);
    }
    public IEnumerable<Post> GetPosts() => _repo.GetAll();
    public Post GetPostById(int id) => _repo.GetById(id);
    public Post GetPostByName(string title) => _repo.Find(p => p.Title.Equals(title, StringComparison.OrdinalIgnoreCase)).FirstOrDefault();
    public IEnumerable<Post> GetPostByDate(DateTime date) => _repo.Find(p => p.CreatedAt.Date == date);

    public IEnumerable<Post> GetPostByCategoryId(int categoryId) => _repo.Find(p => p.CategoryId == categoryId);
    public bool DeletePost(int id) => _repo.Delete(id);

}