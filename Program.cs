using System.Net.Http.Json;

using HttpClient client = new()
{
    BaseAddress = new Uri(
        "https://jsonplaceholder.typicode.com/"
    ),
    Timeout = TimeSpan.FromSeconds(15)
};

while (true)
{
    Console.WriteLine();
    Console.WriteLine("1. Show post");
    Console.WriteLine("2. List posts by user");
    Console.WriteLine("3. Show comments");
    Console.WriteLine("4. Create post");
    Console.WriteLine("5. Replace post");
    Console.WriteLine("6. Change title");
    Console.WriteLine("7. Delete post");
    Console.WriteLine("0. Exit");

    Console.Write("Choose: ");

    string? choice = Console.ReadLine();

    if (choice is null || choice == "0")
    {
        break;
    }

    switch (choice)
    {
        case "1":
            // Console.WriteLine("GET selected");
            await ShowPostAsync(client); // GET selected post (melding, ikke type request)
            break;

        case "4":
            // Console.WriteLine("POST selected");
            await CreatePostAsync(client);
            break;

        default:
            Console.WriteLine("Not implemented yet.");
            break;
    }
}

static async Task ShowPostAsync(HttpClient client)
{
    Console.WriteLine("Post Id: ");

    if (!int.TryParse(Console.ReadLine(), out int id) || id <= 0)
    {
        Console.WriteLine("Invalid Id.");
        return;
    }
    // try to retreive the post and console out the status code
    Post? post = await GetJsonAsync<Post>(client, $"posts/{id}");
    // perform some last minute checks :)

    if (post is null)
    {
        return;
    }

    // get the name of the posts-author
    User? author = await GetJsonAsync<User>(client, $"users/{post.UserId}");

    Console.WriteLine();
    Console.WriteLine(post.Title);
    Console.WriteLine($"By: {author.Name}");
    Console.WriteLine(post.Body);

}

static async Task CreatePostAsync(HttpClient client)
{
    Console.Write("User Id: ");

    if (!int.TryParse(Console.ReadLine(), out int userId) || userId <= 0)
    {
        Console.WriteLine("Invalid UserId.");
        return;
    }

    Console.Write("Title: ");
    string title = Console.ReadLine() ?? "";

    Console.Write("Content: ");
    string body = Console.ReadLine() ?? "";

    var newPost = new
    {
        userId,
        title,
        body
    };

    using HttpResponseMessage response = await client.PostAsJsonAsync("posts", newPost);

    Console.WriteLine($"Status code: {(int)response.StatusCode}");

    Console.WriteLine(await response.Content.ReadAsStringAsync());

}

static async Task<T?> GetJsonAsync<T>(HttpClient client, string path) where T : class
{
    using HttpResponseMessage response = await client.GetAsync(path);
    Console.WriteLine($"GET {path}: {(int)response.StatusCode}");
    return await response.Content.ReadFromJsonAsync<T>();
}


public class Post
{
    public int UserId { get; set; }
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Body { get; set; } = "";
}

public class User
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
}

public class Comment
{
    public int Id { get; set; }
    public int PostId { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Body { get; set; }
}