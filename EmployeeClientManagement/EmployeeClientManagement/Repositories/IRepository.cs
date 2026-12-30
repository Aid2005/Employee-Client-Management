using System;

namespace EmployeeClientManagement.Repositories;

// Generic contract for basic CRUD operations across all entities
public interface IRepository<T> where T : class
{
    void Add(T entity);
    List<T> GetAll();
    T? GetById(int id);
    void Delete(T entity);
    void Update(T entity);
}