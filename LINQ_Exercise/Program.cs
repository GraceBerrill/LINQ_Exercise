using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ_Exercise
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Count the total number of posts in the repository
            int totalPosts = LinqExercise.PostRepository.GetSamplePosts().Count();
            Console.WriteLine("");
            Console.WriteLine($"Total number of posts: {totalPosts}");

            // Find the post with the highest number of likes
            var mostLikedPost = LinqExercise.PostRepository.GetSamplePosts()
                .OrderByDescending(post => post.Likes)
                .FirstOrDefault();
            Console.WriteLine("");
            Console.WriteLine($"Most liked post: {mostLikedPost}");

            // List all posts that contain the word 'morning'
            var morningPosts = LinqExercise.PostRepository.GetSamplePosts()
                .Where(post => post.Content.IndexOf("morning", StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();
            Console.WriteLine("");
            Console.WriteLine("Posts containing 'morning':");
            foreach (var post in morningPosts)
            {
                Console.WriteLine(post);
            }

            // Calculate the average number of likes
            double averageLikes = LinqExercise.PostRepository.GetSamplePosts()
                .Average(post => post.Likes);
            Console.WriteLine("");
            Console.WriteLine($"Average number of likes: {averageLikes}");

            // Display top 3 most liked posts in descending order
            var top3LikedPosts = LinqExercise.PostRepository.GetSamplePosts()
                .OrderByDescending(post => post.Likes)
                .Take(3)
                .ToList();
            Console.WriteLine("");
            Console.WriteLine("Top 3 most liked posts:");
            foreach (var post in top3LikedPosts)
            {
                Console.WriteLine(post);
            }
        }
    }
}
