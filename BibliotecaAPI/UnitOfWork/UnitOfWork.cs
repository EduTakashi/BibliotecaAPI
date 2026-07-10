using Microsoft.EntityFrameworkCore;

namespace BibliotecaAPI.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        public BibliotecaContext context;

        public UnitOfWork(BibliotecaContext context)
        {
            this.context = context;
        }
        public async Task Commit()
        {
            await context!.SaveChangesAsync();
        }
    }
}
