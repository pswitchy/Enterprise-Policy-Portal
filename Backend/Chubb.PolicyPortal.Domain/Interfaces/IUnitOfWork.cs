using System;
using System.Threading.Tasks;

namespace Chubb.PolicyPortal.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IPolicyRepository Policies { get; }
    // IRepository<PolicyHolder> PolicyHolders { get; } // If needed separately
    Task<int> CompleteAsync();
}
