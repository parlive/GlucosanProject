using Glucosan.Core.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Glucosan.Services.Interfaces
{
   
    public interface IPhoneBookRepository : IRepository<PhoneBook>
    {

        System.Linq.IQueryable<PhoneBook> GetAllByUserQueryable(string UserId);

    }
}
