using DO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DalApi
{
    /// <summary>
    /// A generic interface for performing CRUD (Create, Read, Update, Delete) operations.
    /// </summary>
    /// <typeparam name="T">The type of entity the interface operates on, constrained to be a reference type (class).</typeparam>
    public interface ICrud<T> where T : class
    {
        /// <summary>
        /// Adds a new entity object to the data store.
        /// </summary>
        /// <param name="item">The entity object to create.</param>
        void Create(T item);
        
        /// <summary>
        /// Retrieves an entity object by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the entity to retrieve.</param>
        /// <returns>The entity object if found; otherwise, null.</returns>
        T? Read(int id);

        /// <summary>
        /// Retrieves the first entity object that matches the specified condition.
        /// </summary>
        /// <param name="filter">A function to filter the entity objects.</param>
        /// <returns>The matching entity object if found; otherwise, null.</returns>
        T? Read(Func<T, bool> filter);

        /// <summary>
        /// Retrieves all entity objects. If a filter is provided, returns only the matching objects.
        /// </summary>
        /// <param name="filter">An optional function to filter the entity objects.</param>
        /// <returns>An enumerable collection of entity objects.</returns>
        IEnumerable<T> ReadAll(Func<T, bool>? filter = null);

        /// <summary>
        /// Updates an existing entity object in the data store.
        /// </summary>
        /// <param name="item">The updated entity object.</param>
        void Update(T item);

        /// <summary>
        /// Deletes an entity object by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the entity to delete.</param>
        void Delete(int id);

        /// <summary>
        /// Deletes all entity objects from the data store.
        /// </summary>
        void DeleteAll();
    }
}
