using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ_Exercise
{
    public class Post
    {
        //Unique identifier for the post
        public int Id { get; set; }
        public string Content { get; set; }
        public int Likes { get; set; }
        public override string ToString()
        {
            return $"Post ID: {Id}, Content: \"{Content}\", Likes: {Likes}";
        }      
    }
}
