using Glucosan.Core.Domain;
using Glucosan.Services.Interfaces.Remittance;
using Glucosan.Services.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Glucosan.Services.Interfaces
{
	public interface IUnitOfWork : System.IDisposable
	{
		bool IsDisposed { get; }

		bool Save();

		System.Threading.Tasks.Task SaveAsync();

		//Repository<T> GetRepository<T>() where T : BaseEntity;

		IPhoneBookRepository IPhoneBookRepo { get; }
		ITicketRepository ITicketRepo { get; }
		ITicketMessageRepository ITicketMessageRepo { get; }
		ITicketTypeMemberRepository ITicketTypeMemberRepo { get; }
		ITicketTypeRepository ITicketTypeRepo { get; }
		IRemitMasterRepository IRemitMasterRepo { get; }
		IRemittanceRepository IRemittanceRepo { get; }
		IUnitRepository IUnitRepo { get; }
		IUnitItemRepository IUnitItemRepo { get; }
		ITicketUnitItemRepository ITicketUnitItemRepo { get; }
	}
}
