using GymManagement.DAL.Models;
using GymManagement.DAL.Repositories.Clasess;
using GymManagement.DAL.Repositories.Interfaces;
using GymManagement.DbContexts;

namespace GymManagement.BLL
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly GymDbContext _context;
        private readonly ISessionRepository _sessionRepository;
        private readonly Dictionary<string, object> _Repositories = [];

        public UnitOfWork(GymDbContext context, ISessionRepository sessionRepository)
        {
            this._context = context;
            _sessionRepository = sessionRepository;
        }

        public ISessionRepository SessionRepository => _sessionRepository;

        public IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity
        {
            var repoName = typeof(TEntity).Name;
            if (_Repositories.TryGetValue(repoName, out var repository))
                return repository as IGenericRepository<TEntity>;

            var repo = new GenericRepository<TEntity>(_context);
            _Repositories.Add(repoName, repo);

            return repo;

        }

        public async Task<int> SaveChangesAsync(CancellationToken ct)
        => await _context.SaveChangesAsync(ct);
    }
}
