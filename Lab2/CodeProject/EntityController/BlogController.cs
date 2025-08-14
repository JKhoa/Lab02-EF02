using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using EntityModel;
using System.Data.Entity;

namespace EntityController
{
    public class BlogController : Base<Blog>
    {
        public BlogController() : base()
        {
        }

        public BlogController(TDAEntities context) : base(context)
        {
        }

        #region Specific Blog Operations

        /// <summary>
        /// Get blog with its posts
        /// </summary>
        /// <param name="blogId">Blog ID</param>
        /// <returns>Blog with posts</returns>
        public Blog GetBlogWithPosts(int blogId)
        {
            try
            {
                return _context.Blogs
                    .Include(b => b.Posts)
                    .FirstOrDefault(b => b.BlogId == blogId);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving blog with posts for ID {blogId}", ex);
            }
        }

        /// <summary>
        /// Get all blogs with their posts
        /// </summary>
        /// <returns>List of blogs with posts</returns>
        public List<Blog> GetAllBlogsWithPosts()
        {
            try
            {
                return _context.Blogs
                    .Include(b => b.Posts)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving all blogs with posts", ex);
            }
        }

        /// <summary>
        /// Get active blogs only
        /// </summary>
        /// <returns>List of active blogs</returns>
        public List<Blog> GetActiveBlogs()
        {
            try
            {
                return _dbSet.Where(b => b.IsActive).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving active blogs", ex);
            }
        }

        /// <summary>
        /// Get blogs by author
        /// </summary>
        /// <param name="author">Author name</param>
        /// <returns>List of blogs by author</returns>
        public List<Blog> GetBlogsByAuthor(string author)
        {
            try
            {
                if (string.IsNullOrEmpty(author))
                    return new List<Blog>();

                return _dbSet.Where(b => b.Author.Contains(author)).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving blogs by author {author}", ex);
            }
        }

        /// <summary>
        /// Search blogs by title or description
        /// </summary>
        /// <param name="searchTerm">Search term</param>
        /// <returns>List of matching blogs</returns>
        public List<Blog> SearchBlogs(string searchTerm)
        {
            try
            {
                if (string.IsNullOrEmpty(searchTerm))
                    return GetAll();

                return _dbSet.Where(b => 
                    b.Title.Contains(searchTerm) || 
                    b.Description.Contains(searchTerm)).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error searching blogs with term {searchTerm}", ex);
            }
        }

        /// <summary>
        /// Get recent blogs
        /// </summary>
        /// <param name="count">Number of recent blogs to get</param>
        /// <returns>List of recent blogs</returns>
        public List<Blog> GetRecentBlogs(int count = 10)
        {
            try
            {
                return _dbSet
                    .Where(b => b.IsActive)
                    .OrderByDescending(b => b.CreatedDate)
                    .Take(count)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving recent blogs", ex);
            }
        }

        /// <summary>
        /// Get blogs created in date range
        /// </summary>
        /// <param name="startDate">Start date</param>
        /// <param name="endDate">End date</param>
        /// <returns>List of blogs in date range</returns>
        public List<Blog> GetBlogsByDateRange(DateTime startDate, DateTime endDate)
        {
            try
            {
                return _dbSet.Where(b => 
                    b.CreatedDate >= startDate && 
                    b.CreatedDate <= endDate).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving blogs by date range", ex);
            }
        }

        /// <summary>
        /// Activate/Deactivate blog
        /// </summary>
        /// <param name="blogId">Blog ID</param>
        /// <param name="isActive">Active status</param>
        /// <returns>Success status</returns>
        public bool ToggleBlogStatus(int blogId, bool isActive)
        {
            try
            {
                var blog = GetById(blogId);
                if (blog != null)
                {
                    blog.IsActive = isActive;
                    blog.ModifiedDate = DateTime.Now;
                    _context.SaveChanges();
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error toggling blog status for ID {blogId}", ex);
            }
        }

        /// <summary>
        /// Get blog statistics
        /// </summary>
        /// <param name="blogId">Blog ID</param>
        /// <returns>Blog statistics</returns>
        public BlogStatistics GetBlogStatistics(int blogId)
        {
            try
            {
                var blog = GetBlogWithPosts(blogId);
                if (blog == null)
                    return null;

                return new BlogStatistics
                {
                    BlogId = blogId,
                    TotalPosts = blog.Posts.Count,
                    PublishedPosts = blog.Posts.Count(p => p.IsPublished),
                    DraftPosts = blog.Posts.Count(p => !p.IsPublished),
                    LatestPostDate = blog.Posts.Any() ? blog.Posts.Max(p => p.CreatedDate) : (DateTime?)null,
                    BlogCreatedDate = blog.CreatedDate
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving blog statistics for ID {blogId}", ex);
            }
        }

        #endregion

        #region Override Base Methods

        public override Blog Insert(Blog entity)
        {
            try
            {
                entity.CreatedDate = DateTime.Now;
                entity.IsActive = true;
                return base.Insert(entity);
            }
            catch (Exception ex)
            {
                throw new Exception("Error inserting blog", ex);
            }
        }

        public override Blog Update(Blog entity)
        {
            try
            {
                entity.ModifiedDate = DateTime.Now;
                return base.Update(entity);
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating blog", ex);
            }
        }

        #endregion
    }

    #region Helper Classes

    public class BlogStatistics
    {
        public int BlogId { get; set; }
        public int TotalPosts { get; set; }
        public int PublishedPosts { get; set; }
        public int DraftPosts { get; set; }
        public DateTime? LatestPostDate { get; set; }
        public DateTime BlogCreatedDate { get; set; }
    }

    #endregion
}
