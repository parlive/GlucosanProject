using Glucosan.Core.Domain;
using Glucosan.Core.Enum;
using Glucosan.Data.Context;
using Glucosan.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Glucosan.Services.Services
{
    public class TicketRepository : Repository<Ticket>, ITicketRepository
    {
        public TicketRepository(GlucosanContext context) : base(context)
        {

        }


        public Ticket FindById(int id)
        {
            var result =
                   DbSet
                  .Include(t => t.SenderGLUsers)
                .Include(t => t.SenderGLUsers.Unit)
                .Include(t => t.ReceivedUnits)
                .FirstOrDefault(m => m.Id == id);

            return result;
        }

        //public Task<Ticket> FindByIdAsync(int id)
        //{
        //    throw new NotImplementedException();
        //}

        public IQueryable<Ticket> GetAllArchive()
        {
            var result =
                  DbSet
                  .Include(a => a.SenderGLUsers)
                             .Include(a => a.SenderGLUsers.Unit)
                             .Include(t => t.ReceivedUnits)
                             .Where(a => a.TicketStatuses == Core.Enum.TicketStatus.Closed)
                             .OrderByDescending(a => a.AddedDate)
                  ;

            return result;
        }

        public IQueryable<Ticket> GetAllList()
        {
            var result =
                  DbSet
                   .Include(a => a.SenderGLUsers)
                   .Include(a => a.SenderGLUsers.Unit)
                   .Include(t => t.ReceivedUnits)
                   .Where(a => a.TicketStatuses != Core.Enum.TicketStatus.Closed)
                   .OrderBy(a => a.TicketStatuses)
                   .ThenByDescending(a => a.AddedDate)
                  ;

            return result;
        }

        public IQueryable<Ticket> GetAnswerListbyUserId(string _userId)
        {
            var result =
                 DbSet
                  .Include(a => a.SenderGLUsers)
                          .Include(a => a.SenderGLUsers.Unit)
                          .Include(t => t.ReceivedUnits)
                          .Include(a => a.TicketMessages)
                          .Where(a => a.TicketStatuses != Core.Enum.TicketStatus.Closed)
                          .Where(a => a.TicketStatuses != Core.Enum.TicketStatus.Submited)
                          .Where(a => a.TicketMessages.Any(b => b.TicketMessageGLUserId == _userId))
                          .OrderBy(a => a.TicketStatuses)
                          .ThenByDescending(a => a.AddedDate)
                 ;

            return result;
        }

        public IQueryable<Ticket> GetArchiveListby_Unit_User(int _unitId, string _userId)
        {
            IQueryable<Ticket> entity = null;
            //If IT Unit User then Show all Other Units Tickets 
            if (_unitId == 1)
            {
                entity = DbSet
                   .Include(a => a.SenderGLUsers)
                   .Include(a => a.SenderGLUsers.Unit)
                   .Include(t => t.ReceivedUnits)
                   .Where(a => a.ReceivedUnitId == _unitId)
                   .Where(a => a.TicketStatuses == Core.Enum.TicketStatus.Closed)
                   .OrderBy(a => a.TicketStatuses)
                   .ThenByDescending(a => a.AddedDate)
                   ;
            }
            //else Show only My Unit Tickets
            else
            {
                entity = DbSet
                   .Include(a => a.SenderGLUsers)
                   .Include(a => a.SenderGLUsers.Unit)
                   .Include(t => t.ReceivedUnits)
                   .Where(a => a.SenderGLUsers.UnitID == _unitId)
                   .Where(a => a.SenderGLUsers.Id == _userId)
                   .Where(a => a.TicketStatuses == Core.Enum.TicketStatus.Closed)
                  .OrderBy(a => a.TicketStatuses)
                  .ThenByDescending(a => a.AddedDate)
                   ;
            }
            return entity;
        }


        public IQueryable<Ticket> GetListByUnit(int _unitId)
        {
            var result =
                  DbSet
                  .Include(a => a.SenderGLUsers)
                             .Include(a => a.SenderGLUsers.Unit)
                             .Include(t => t.ReceivedUnits)
                             .Where(a => a.TicketStatuses != Core.Enum.TicketStatus.Closed)
                             .Where(a => a.ReceivedUnitId == _unitId)
                             .OrderBy(a => a.TicketStatuses)
                             .ThenByDescending(a => a.AddedDate)
                  ;

            return result;
        }

        public IQueryable<Ticket> GetListByUserId(string _userId)
        {
            var result =
                 DbSet
                  .Include(a => a.SenderGLUsers)
                          .Include(a => a.SenderGLUsers.Unit)
                          .Include(t => t.ReceivedUnits)
                          .Where(a => a.TicketStatuses != Core.Enum.TicketStatus.Closed)
                          .Where(a => a.SenderGLUserId == _userId)
                          .OrderBy(a => a.TicketStatuses)
                          .ThenByDescending(a => a.AddedDate)

                 ;

            return result;
        }

        public int GetCountByStatuse(TicketStatus ticketStatus)
        {
            var result =
                 DbSet
                 .Where(a => a.TicketStatuses == ticketStatus)
                 .Count()
                 ;

            return result;
        }

        public int GetCountAll()
        {
            var result =
                DbSet
                .Count()
                ;

            return result;
        }

        public DateTime GetLastDateTime()
        {
            var result =
                DbSet
                .Max(a=>a.AddedDate)
                ;

            return (DateTime)result;
        }
    }
}
