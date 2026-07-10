namespace BibliotecaAPI.UnitOfWork
{
    public interface IUnitOfWork
    {
        Task Commit();
    }
}
