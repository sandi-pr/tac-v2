using Microsoft.EntityFrameworkCore;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities.Owned;
using MoltenCore.TestPortal.Data;

namespace MoltenCore.TestPortal.Data
{
    public static class DBExtensions
    {
        public static DB DB(this BaseDB db)
        {
            return db as DB;
        }
    }

    public class DB : BaseDB
    {
        public DB() : base() { 
            Database.Migrate(); 
        }

        public DB(DbContextOptions<BaseDB> options) : base(options) {
            Database.Migrate(); 
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            BaseDB.InitialAssembly = this.GetType().Assembly;
            builder.Entity<TestEntity>().HasOne(f => f.Parent).WithMany(f => f.Children);
            base.OnModelCreating(builder);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder builder)
        {
            base.OnConfiguring(builder);
        }

        public override void Dispose()
        {
            base.Dispose();
        }
    }
}