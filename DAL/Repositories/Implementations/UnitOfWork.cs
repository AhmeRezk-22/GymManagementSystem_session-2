using DAL.Data;
using DAL.Entities;
using DAL.Repositories.Interfaces;

namespace DAL.Repositories.Implementations
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly GymDbContext _context;

        public IGenericRepository<Member>      Members      { get; }
        public IGenericRepository<Trainer>     Trainers     { get; }
        public IGenericRepository<HealthRecord> HealthRecords { get; }
        public IGenericRepository<Plan>        Plans        { get; }
        public IGenericRepository<Category>    Categories   { get; }
        public IGenericRepository<Session>     Sessions     { get; }
        public IGenericRepository<Membership>  Memberships  { get; }
        public IGenericRepository<Booking>     Bookings     { get; }

        public UnitOfWork(GymDbContext context)
        {
            _context      = context;
            Members       = new GenericRepository<Member>(context);
            Trainers      = new GenericRepository<Trainer>(context);
            HealthRecords = new GenericRepository<HealthRecord>(context);
            Plans         = new GenericRepository<Plan>(context);
            Categories    = new GenericRepository<Category>(context);
            Sessions      = new GenericRepository<Session>(context);
            Memberships   = new GenericRepository<Membership>(context);
            Bookings      = new GenericRepository<Booking>(context);
        }

        public async Task<int> SaveChangesAsync()
            => await _context.SaveChangesAsync();

        public void Dispose()
            => _context.Dispose();
    }
}
