

namespace Application.PruebaTecnica1.Core
{
    public interface IBaseService<TDtoSave, TDtoUpdate, TDtoDelete>
    {
        public abstract ServiceResult Save(TDtoSave dtoSave);
        public abstract ServiceResult Delete(TDtoDelete dtoDelete);
        public abstract ServiceResult Update(TDtoUpdate dtoUpdate);
        public abstract ServiceResult GetAll();
        public abstract ServiceResult GetById(int id);
    }
}
