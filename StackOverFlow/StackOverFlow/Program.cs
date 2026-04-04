namespace StackOverFlow
{

    public class Post
    {
        public string Title { get; private set; }
        public string Description { get; private set; }
        public DateTime CreatedAt { get; private set; }

        private int _voteCount;

        public Post(string title, string description)
        {
            Title = title;
            Description = description;
            CreatedAt = DateTime.Now;
            _voteCount = 0;
        }

        public void UpVote() => _voteCount++;

        public void DownVote() => _voteCount--;

        public int GetVoteCount()
        {
            return _voteCount;
        }

        public void Display()
        {
            Console.WriteLine($"Title: {Title}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Created At: {CreatedAt}");
            Console.WriteLine($"Vote Count: {_voteCount}");
        }

       
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            var post = new Post("Ce fac copiii in vacanta",
                "Copiii vor merge la bunici, vor face teme si vor petrece timp de calitate cu parintii. Acest lucru se face in vacanta.");

            post.UpVote();
            post.UpVote();
            post.UpVote();
            post.DownVote();

            post.Display();

            Console.WriteLine("Numarul voturilor este: " + post.GetVoteCount());
        }
    }
}
