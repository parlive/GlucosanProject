using Glucosan.Core.Domain;
using Glucosan.Data.Context;
using Glucosan.Services.Interfaces;
using Glucosan.Services.Interfaces.Remittance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Glucosan.Services.Services
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly GlucosanContext _context;

        public bool IsDisposed => false;

        public IPhoneBookRepository IPhoneBookRepo { get; }
        public ITicketRepository ITicketRepo { get; }
        public ITicketMessageRepository ITicketMessageRepo { get; }
        public ITicketTypeMemberRepository ITicketTypeMemberRepo { get; }
        public ITicketTypeRepository ITicketTypeRepo { get; }
        public IRemitMasterRepository IRemitMasterRepo { get; }
        public IRemittanceRepository IRemittanceRepo { get; }
        public IUnitRepository IUnitRepo { get; }
        public IUnitItemRepository IUnitItemRepo { get; }
        public ITicketUnitItemRepository ITicketUnitItemRepo { get; }

        public UnitOfWork(GlucosanContext Context,
            IPhoneBookRepository phoneBookRepository,
            ITicketRepository ticketRepo,
            ITicketMessageRepository ticketMessageRepo,
            ITicketTypeMemberRepository ticketTypeMemberRepo,
            ITicketTypeRepository ticketTypeRepo,
            IRemitMasterRepository remitMasterRepo,
            IRemittanceRepository remittanceRepo,
            IUnitRepository unitRepo,
            IUnitItemRepository unitItemRepo,
            ITicketUnitItemRepository ticketUnitItemRepo
            )
        {
            _context =Context;

            IPhoneBookRepo = phoneBookRepository;
            ITicketRepo = ticketRepo;
            ITicketMessageRepo = ticketMessageRepo;
            ITicketTypeMemberRepo = ticketTypeMemberRepo;
            ITicketTypeRepo = ticketTypeRepo;
            IRemitMasterRepo = remitMasterRepo;
            IRemittanceRepo = remittanceRepo;
            IUnitRepo = unitRepo;
            IUnitItemRepo = unitItemRepo;
            ITicketUnitItemRepo = ticketUnitItemRepo;

        }
       
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        protected virtual void Dispose(bool disposing)
        {            
            if (disposing)
            {
                _context.Dispose();
            }
        }

        public bool Save()
        {
            bool result = false;
            int resultCount = 0;
            try
            {
                resultCount = _context.SaveChanges();
                if (resultCount > 0)
                    result = true;
                else
                    result = false;

            }
            catch
            {
                result = false;
            }
            return result;
        }

        public virtual async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }

        //public Repository<T> GetRepository<T>() where T : BaseEntity
        //{
        //    throw new NotImplementedException();
        //}
    }
}
