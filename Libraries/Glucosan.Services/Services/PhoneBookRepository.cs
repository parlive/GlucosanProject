using Glucosan.Core.Domain;
using Glucosan.Data.Context;
using Glucosan.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Glucosan.Services.Services
{
    public class PhoneBookRepository : Repository<PhoneBook>, IPhoneBookRepository
    {
        public PhoneBookRepository(GlucosanContext context) : base(context)
        {

        }

       
        public IQueryable<PhoneBook> GetAllByUserQueryable(string UserId)
        {
            var result =
                 DbSet
                 .Where(current => current.GLUserId==UserId)
                 ;

            return result;
        }

        //public PhoneBook GetByName(string _name)
        //{
        //    throw new NotImplementedException();
        //}

        //public Task<PhoneBook> GetByNameAsync(string _name)
        //{
        //    throw new NotImplementedException();
        //}
    }
}
