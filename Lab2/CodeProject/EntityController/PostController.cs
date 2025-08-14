using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using EntityModel;
using System.Data.Entity;

namespace EntityController
{
    public class PostController : Base<Post>
    {
        public PostController() : base()
        {
        }

        public PostController(TDAEntities context) : base(context)
        {
        }

        #region Specific Post Operations

        /// <summary>
        /// Get post with its blog
        /// </summary>
        /// <param name="postId">Post ID</param>
        /// <returns>Post with blog</returns>
        public Post GetPostWithBlog(int postId)
        {
            try
            {
                return _context.Posts
                    .Include(p => p.Blog)
                    .FirstOrDefault(p => p.PostId == postId);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving post with blog for ID {postId}", ex);
            }
        }

        /// <summary>
        /// Get all posts with their blogs
        /// </summary>
        /// <returns>List of posts with blogs</returns>
        public List<Post> GetAllPostsWithBlogs()
        {
            try
            {
                return _context.Posts
                    .Include(p => p.Blog)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving all posts with blogs", ex);
            }
        }

        /// <summary>
        /// Get posts by blog ID
        /// </summary>
        /// <param name="blogId">Blog ID</param>
        /// <returns>List of posts</returns>
        public List<Post> GetPostsByBlogId(int blogId)
        {
            try
            {
                return _dbSet.Where(p => p.BlogId == blogId).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving posts for blog ID {blogId}", ex);
            }
        }

        /// <summary>
        /// Get published posts only
        /// </summary>
        /// <returns>List of published posts</returns>
        public List<Post> GetPublishedPosts()
        {
            try
            {
                return _dbSet.Where(p => p.IsPublished).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving published posts", ex);
            }
        }

        /// <summary>
        /// Get draft posts only
        /// </summary>
        /// <returns>List of draft posts</returns>
        public List<Post> GetDraftPosts()
        {
            try
            {
                return _dbSet.Where(p => !p.IsPublished).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving draft posts", ex);
            }
        }

        /// <summary>
        /// Get posts by author
        /// </summary>
        /// <param name="author">Author name</param>
        /// <returns>List of posts by author</returns>
        public List<Post> GetPostsByAuthor(string author)
        {
            try
            {
                if (string.IsNullOrEmpty(author))
                    return new List<Post>();

                return _dbSet.Where(p => p.Author.Contains(author)).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving posts by author {author}", ex);
            }
        }

        /// <summary>
        /// Search posts by title, content, or tags
        /// </summary>
        /// <param name="searchTerm">Search term</param>
        /// <returns>List of matching posts</returns>
        public List<Post> SearchPosts(string searchTerm)
        {
            try
            {
                if (string.IsNullOrEmpty(searchTerm))
                    return GetAll();

                return _dbSet.Where(p => 
                    p.Title.Contains(searchTerm) || 
                    p.Content.Contains(searchTerm) ||
                    p.Summary.Contains(searchTerm) ||
                    p.Tags.Contains(searchTerm)).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error searching posts with term {searchTerm}", ex);
            }
        }

        /// <summary>
        /// Get recent posts
        /// </summary>
        /// <param name="count">Number of recent posts to get</param>
        /// <param name="publishedOnly">Get only published posts</param>
        /// <returns>List of recent posts</returns>
        public List<Post> GetRecentPosts(int count = 10, bool publishedOnly = true)
        {
            try
            {
                var query = _dbSet.AsQueryable();

                if (publishedOnly)
                    query = query.Where(p => p.IsPublished);

                return query
                    .OrderByDescending(p => p.CreatedDate)
                    .Take(count)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving recent posts", ex);
            }
        }

        /// <summary>
        /// Get posts by tag
        /// </summary>
        /// <param name="tag">Tag to search for</param>
        /// <returns>List of posts with the tag</returns>
        public List<Post> GetPostsByTag(string tag)
        {
            try
            {
                if (string.IsNullOrEmpty(tag))
                    return new List<Post>();

                return _dbSet.Where(p => p.Tags.Contains(tag)).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving posts by tag {tag}", ex);
            }
        }

        /// <summary>
        /// Get posts created in date range
        /// </summary>
        /// <param name="startDate">Start date</param>
        /// <param name="endDate">End date</param>
        /// <returns>List of posts in date range</returns>
        public List<Post> GetPostsByDateRange(DateTime startDate, DateTime endDate)
        {
            try
            {
                return _dbSet.Where(p => 
                    p.CreatedDate >= startDate && 
                    p.CreatedDate <= endDate).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving posts by date range", ex);
            }
        }

        /// <summary>
        /// Publish/Unpublish post
        /// </summary>
        /// <param name="postId">Post ID</param>
        /// <param name="isPublished">Published status</param>
        /// <returns>Success status</returns>
        public bool TogglePostStatus(int postId, bool isPublished)
        {
            try
            {
                var post = GetById(postId);
                if (post != null)
                {
                    post.IsPublished = isPublished;
                    post.ModifiedDate = DateTime.Now;
                    _context.SaveChanges();
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error toggling post status for ID {postId}", ex);
            }
        }

        /// <summary>
        /// Get posts with pagination and filtering
        /// </summary>
        /// <param name="blogId">Optional blog ID filter</param>
        /// <param name="publishedOnly">Get only published posts</param>
        /// <param name="pageIndex">Page index (0-based)</param>
        /// <param name="pageSize">Page size</param>
        /// <param name="orderBy">Order by expression</param>
        /// <returns>Paged and filtered posts</returns>
        public List<Post> GetFilteredPosts(int? blogId = null, bool? publishedOnly = null, 
            int pageIndex = 0, int pageSize = 10, string orderBy = "CreatedDate desc")
        {
            try
            {
                var query = _dbSet.AsQueryable();

                if (blogId.HasValue)
                    query = query.Where(p => p.BlogId == blogId.Value);

                if (publishedOnly.HasValue)
                    query = query.Where(p => p.IsPublished == publishedOnly.Value);

                if (!string.IsNullOrEmpty(orderBy))
                    query = query.OrderBy(orderBy);

                return query.Skip(pageIndex * pageSize).Take(pageSize).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving filtered posts", ex);
            }
        }

        /// <summary>
        /// Get post statistics for a blog
        /// </summary>
        /// <param name="blogId">Blog ID</param>
        /// <returns>Post statistics</returns>
        public PostStatistics GetPostStatistics(int blogId)
        {
            try
            {
                var posts = GetPostsByBlogId(blogId);

                return new PostStatistics
                {
                    BlogId = blogId,
                    TotalPosts = posts.Count,
                    PublishedPosts = posts.Count(p => p.IsPublished),
                    DraftPosts = posts.Count(p => !p.IsPublished),
                    LatestPostDate = posts.Any() ? posts.Max(p => p.CreatedDate) : (DateTime?)null,
                    OldestPostDate = posts.Any() ? posts.Min(p => p.CreatedDate) : (DateTime?)null,
                    AverageContentLength = posts.Any() ? (int)posts.Average(p => p.Content.Length) : 0
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving post statistics for blog ID {blogId}", ex);
            }
        }

        /// <summary>
        /// Get all unique tags
        /// </summary>
        /// <returns>List of unique tags</returns>
        public List<string> GetAllTags()
        {
            try
            {
                var allTags = _dbSet
                    .Where(p => !string.IsNullOrEmpty(p.Tags))
                    .Select(p => p.Tags)
                    .ToList();

                var uniqueTags = new HashSet<string>();
                foreach (var tagString in allTags)
                {
                    var tags = tagString.Split(',', ';', '|')
                        .Select(t => t.Trim())
                        .Where(t => !string.IsNullOrEmpty(t));
                    
                    foreach (var tag in tags)
                        uniqueTags.Add(tag);
                }

                return uniqueTags.OrderBy(t => t).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving all tags", ex);
            }
        }

        #endregion

        #region Override Base Methods

        public override Post Insert(Post entity)
        {
            try
            {
                entity.CreatedDate = DateTime.Now;
                entity.IsPublished = false; // Default to draft
                return base.Insert(entity);
            }
            catch (Exception ex)
            {
                throw new Exception("Error inserting post", ex);
            }
        }

        public override Post Update(Post entity)
        {
            try
            {
                entity.ModifiedDate = DateTime.Now;
                return base.Update(entity);
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating post", ex);
            }
        }

        #endregion
    }

    #region Helper Classes

    public class PostStatistics
    {
        public int BlogId { get; set; }
        public int TotalPosts { get; set; }
        public int PublishedPosts { get; set; }
        public int DraftPosts { get; set; }
        public DateTime? LatestPostDate { get; set; }
        public DateTime? OldestPostDate { get; set; }
        public int AverageContentLength { get; set; }
    }

    #endregion
}
