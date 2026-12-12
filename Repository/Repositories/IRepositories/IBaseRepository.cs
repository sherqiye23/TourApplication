using System.Linq.Expressions;

namespace Repository.Repositories.IRepositories
{
    public interface IBaseRepository<T>
    {
        void Create(T entity);
        void Delete(T entity);
        void Update(T entity);
        List<T> GetAll(params string[] includes);
        T GetById(int id, params string[] includes);
        List<T> Find(Expression<Func<T, bool>> predicate);
    }
}
