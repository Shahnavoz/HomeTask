// var categoryRepo = new CategoryRepository();
// var tech = categoryRepo.CreateCategory("Tech");
// Console.WriteLine($"Категория создана: id={tech.Id}, name={tech.Name}");

// var postRepo = new PostRepository();
// var post = postRepo.CreatePost("new post", "post dsc", tech.Id);
// Console.WriteLine($"Пост создан: id={post.Id}, title={post.Title}, categoryId={post.CategoryId}");


// // Получаем все посты
// var allPosts = postRepo.GetPosts();
// Console.WriteLine($"Всего постов: {allPosts.Count()}");

// // Поиск поста по имени
// var postByName = postRepo.GetPostByName("Softclub News");
// Console.WriteLine(postByName != null ? $"Найден пост: {postByName.Title}" : "Пост не найден");

// // Посты по категории
// var techPosts = postRepo.GetPostByCategoryId(tech.Id);
// Console.WriteLine($"Постов в категории 'Tech': {techPosts.Count()}");

// // Удаление поста
// var deleted = postRepo.DeletePost(post.Id);
// Console.WriteLine($"Пост удалён: {deleted}");

// Console.WriteLine($"Оставшиеся посты: {postRepo.GetPosts().Count()}");


// double radius = double.Parse(Console.ReadLine());
// var a = Shape.CalculateCircleArea(radius);
// System.Console.WriteLine($"Area of the circle: {a}");

System.Console.WriteLine("Vvedite summu: ");
int a = int.Parse(Console.ReadLine());
System.Console.WriteLine($"V ESD: {CurrencyConverter.ConvertEurToUsd(a)}");
System.Console.WriteLine($"V EUR: {CurrencyConverter.ConvertUsdToEur(a)}");