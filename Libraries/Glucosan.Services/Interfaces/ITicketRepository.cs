using Glucosan.Core.Domain;
using Glucosan.Core.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Glucosan.Services.Interfaces
{
    public interface ITicketRepository : IRepository<Ticket>
    {

        Ticket FindById(int id);

        //System.Threading.Tasks.Task<Ticket> FindByIdAsync(int id);
        IQueryable<Ticket> GetAllList();
        IQueryable<Ticket> GetAllArchive();
        IQueryable<Ticket> GetListByUnit(int _unitId);
        IQueryable<Ticket> GetListByUserId(string _userId);
        IQueryable<Ticket> GetAnswerListbyUserId(string _userId);
        IQueryable<Ticket> GetArchiveListby_Unit_User(int _unitId, string _userId);


        int GetCountByStatuse(TicketStatus ticketStatus);
        int GetCountAll();
        DateTime GetLastDateTime();

    }
}
