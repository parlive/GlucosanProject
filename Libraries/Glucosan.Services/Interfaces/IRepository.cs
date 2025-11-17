using Glucosan.Core.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Glucosan.Services.Interfaces
{
	public interface IRepository<T> where T : BaseEntity
	{
		void Insert(T entity);
		void InsertRange(IList<T> entity);

		Task InsertAsync(T entity);

		void Update(T entity);

		Task UpdateAsync(T entity);

		void Delete(T entity);

		Task DeleteAsync(T entity);

		T GetById(int id);

		Task<T> GetByIdAsync(int id);

		bool DeleteById(int id);

		Task<bool> DeleteByIdAsync(int id);

		/// <summary>
		/// حضور این تابع اصلا حرفه‌ای نیست
		/// </summary>
		/// <returns></returns>
		IQueryable<T> GetAllQueryable();

		IList<T> GetAll();

		Task<IList<T>> GetAllAsync();
	}
}
