

using Domain.PruebaTecnica1.Repository;
using Infraestructure.PruebaTecnica1.Context;
using Microsoft.EntityFrameworkCore;

namespace Infraestructure.PruebaTecnica1.Core
{
    public class BaseRepository<TEntity> : IBaseRepository<TEntity> where TEntity : class
    {
        private readonly PruebaTecnica1Context dbContext;
        private readonly DbSet<TEntity> entities;

        public BaseRepository(PruebaTecnica1Context dbContext)
        {
            this.dbContext = dbContext;
            this.entities = dbContext.Set<TEntity>();
        }


        public virtual void Delete(TEntity entity)
        {
            this.entities.Remove(entity);
        }



        public virtual List<TEntity> GetEntities()
        {
            return this.entities.ToList();
        }


        public virtual TEntity GetEntity(int id)
        {
            return this.entities.Find(id);
        }


        public virtual void Save(TEntity entity)
        {
            this.entities.Add(entity);
        }


        public virtual void Update(TEntity entity)
        {
            this.entities.Update(entity);
        }
    }
}
