using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatApp.Infrastrature.Infrastructure
{
    public interface IUnitOfWork
    {
        //public IUserRepository UserRepository { get; }
        //public IInventoryRepository InventoryRepository { get; }
        //public IMenuRepository MenuRepository { get; }
        //public IOrderRepository OrderRepository { get; }
        //public IRecipeRepository RecipeRepository { get; }
        //public IRefreshTokenRepository RefreshTokenRepository { get; }
        public Task<int> Commit();
    }
}
