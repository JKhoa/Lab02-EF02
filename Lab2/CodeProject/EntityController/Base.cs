using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Dynamic;
using System.Linq.Expressions;
using EntityModel;

namespace EntityController
{
    public abstract class Base<T> : IDisposable where T : class
    {
        protected TDAEntities _context;
        protected DbSet<T> _dbSet;

        public Base()
        {
            _context = new TDAEntities();
            _dbSet = _context.Set<T>();
        }

        public Base(TDAEntities context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        #region CRUD Operations

        /// <summary>
        /// Get all entities
        /// </summary>
        /// <returns>List of entities</returns>
        public virtual List<T> GetAll()
        {
            try
            {
                return _dbSet.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving all {typeof(T).Name} entities", ex);
            }
        }

        /// <summary>
        /// Get entity by ID
        /// </summary>
        /// <param name="id">Entity ID</param>
        /// <returns>Entity or null</returns>
        public virtual T GetById(object id)
        {
            try
            {
                return _dbSet.Find(id);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving {typeof(T).Name} with ID {id}", ex);
            }
        }

        /// <summary>
        /// Get entities with custom filter
        /// </summary>
        /// <param name="filter">Filter expression</param>
        /// <returns>Filtered list</returns>
        public virtual List<T> Get(Expression<Func<T, bool>> filter)
        {
            try
            {
                return _dbSet.Where(filter).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving filtered {typeof(T).Name} entities", ex);
            }
        }

        /// <summary>
        /// Get entities with dynamic LINQ
        /// </summary>
        /// <param name="where">Dynamic LINQ where clause</param>
        /// <returns>Filtered list</returns>
        public virtual List<T> GetByDynamicWhere(string where)
        {
            try
            {
                if (string.IsNullOrEmpty(where))
                    return GetAll();

                return _dbSet.Where(where).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving {typeof(T).Name} with dynamic where: {where}", ex);
            }
        }

        /// <summary>
        /// Insert new entity
        /// </summary>
        /// <param name="entity">Entity to insert</param>
        /// <returns>Inserted entity</returns>
        public virtual T Insert(T entity)
        {
            try
            {
                _dbSet.Add(entity);
                _context.SaveChanges();
                return entity;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error inserting {typeof(T).Name} entity", ex);
            }
        }

        /// <summary>
        /// Update existing entity
        /// </summary>
        /// <param name="entity">Entity to update</param>
        /// <returns>Updated entity</returns>
        public virtual T Update(T entity)
        {
            try
            {
                _context.Entry(entity).State = EntityState.Modified;
                _context.SaveChanges();
                return entity;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating {typeof(T).Name} entity", ex);
            }
        }

        /// <summary>
        /// Delete entity by ID
        /// </summary>
        /// <param name="id">Entity ID</param>
        /// <returns>Success status</returns>
        public virtual bool Delete(object id)
        {
            try
            {
                T entity = GetById(id);
                if (entity != null)
                {
                    _dbSet.Remove(entity);
                    _context.SaveChanges();
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting {typeof(T).Name} with ID {id}", ex);
            }
        }

        /// <summary>
        /// Delete entity
        /// </summary>
        /// <param name="entity">Entity to delete</param>
        /// <returns>Success status</returns>
        public virtual bool Delete(T entity)
        {
            try
            {
                _dbSet.Remove(entity);
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting {typeof(T).Name} entity", ex);
            }
        }

        #endregion

        #region Pagination and Sorting

        /// <summary>
        /// Get paged results
        /// </summary>
        /// <param name="pageIndex">Page index (0-based)</param>
        /// <param name="pageSize">Page size</param>
        /// <param name="orderBy">Order by expression</param>
        /// <returns>Paged results</returns>
        public virtual List<T> GetPaged(int pageIndex, int pageSize, string orderBy = "")
        {
            try
            {
                var query = _dbSet.AsQueryable();

                if (!string.IsNullOrEmpty(orderBy))
                {
                    query = query.OrderBy(orderBy);
                }

                return query.Skip(pageIndex * pageSize).Take(pageSize).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving paged {typeof(T).Name} entities", ex);
            }
        }

        /// <summary>
        /// Get total count
        /// </summary>
        /// <returns>Total count</returns>
        public virtual int GetCount()
        {
            try
            {
                return _dbSet.Count();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error counting {typeof(T).Name} entities", ex);
            }
        }

        /// <summary>
        /// Get count with filter
        /// </summary>
        /// <param name="filter">Filter expression</param>
        /// <returns>Filtered count</returns>
        public virtual int GetCount(Expression<Func<T, bool>> filter)
        {
            try
            {
                return _dbSet.Count(filter);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error counting filtered {typeof(T).Name} entities", ex);
            }
        }

        #endregion

        #region Transaction Support

        /// <summary>
        /// Execute in transaction
        /// </summary>
        /// <param name="action">Action to execute</param>
        public virtual void ExecuteInTransaction(Action action)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    action();
                    transaction.Commit();
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        #endregion

        #region IDisposable Implementation

        private bool disposed = false;

        protected virtual void Dispose(bool disposing)
        {
            if (!disposed)
            {
                if (disposing)
                {
                    _context?.Dispose();
                }
                disposed = true;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        #endregion
    }
}
