using ChatApp.Infrastrature.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatApp.Infrastrature.Infrastructure
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly DataContext _dbContext;
        //public IUserRepository UserRepository { get; }
        //public IInventoryRepository InventoryRepository { get; }
        //public IMenuRepository MenuRepository { get; }
        //public IOrderRepository OrderRepository { get; }
        //public IRecipeRepository RecipeRepository { get; }
        //public IRefreshTokenRepository RefreshTokenRepository { get; }

        public UnitOfWork(
            DataContext dbContext
            //IUserRepository userRepository,
            //IInventoryRepository inventoryRepository,
            //IMenuRepository menuRepository,
            //IOrderRepository orderRepository,
            //IRecipeRepository recipeRepository,
            //IRefreshTokenRepository refreshTokenRepository)
        {
        //    _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        //    UserRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
        //    InventoryRepository = inventoryRepository ?? throw new ArgumentNullException(nameof(inventoryRepository));
        //    MenuRepository = menuRepository ?? throw new ArgumentNullException(nameof(menuRepository));
        //    OrderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
        //    RecipeRepository = recipeRepository ?? throw new ArgumentNullException(nameof(recipeRepository));
        //    RefreshTokenRepository = refreshTokenRepository ?? throw new ArgumentNullException(nameof(refreshTokenRepository));
        }

        public async Task<int> Commit()
        {
            return await _dbContext.SaveChangesAsync();
        }


    }
}
