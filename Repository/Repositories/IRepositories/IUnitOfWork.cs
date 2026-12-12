namespace Repository.Repositories.IRepositories
{
    public interface IUnitOfWork : IDisposable
    {
        IRegisterRepository RegisterRepository { get; }
        ITourRepository TourRepository { get; }
        IBookingRepository BookingRepository { get; }

        void SaveChanges();
        void Dispose();
    }
}
