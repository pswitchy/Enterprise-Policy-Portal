using System.Threading.Tasks;
using Chubb.PolicyPortal.Domain.Interfaces;
using Chubb.PolicyPortal.Infrastructure.Data;

namespace Chubb.PolicyPortal.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly PolicyDbContext _context;
    
    public UnitOfWork(PolicyDbContext context)
    {
        _context = context;
        Policies = new PolicyRepository(_context);
    }

    public IPolicyRepository Policies { get; private set; }

    public async Task<int> CompleteAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
