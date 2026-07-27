using MongoDB.Driver;
using nApps.Futs.Authors;
using nApps.Futs.Books;
using nApps.Futs.Chargers;
using nApps.Futs.Customers;
using nApps.Futs.Sessions;
using nApps.Futs.Stations;
using System;
using Volo.Abp.Data;
using Volo.Abp.MongoDB;

namespace nApps.Futs.MongoDB;

[ConnectionStringName("Default")]
public class FutsMongoDbContext : AbpMongoDbContext
{

    /* Add mongo collections here. Example:
     * public IMongoCollection<Question> Questions => Collection<Question>();
     */

    public IMongoCollection<Author> Authors => Collection<Author>();

    public IMongoCollection<Book> Books => Collection<Book>();

    public IMongoCollection<Station> Stations => Collection<Station>();

    public IMongoCollection<Charger> Chargers => Collection<Charger>();

    public IMongoCollection<ChargingSession> ChargingSessions => Collection<ChargingSession>();

    public IMongoCollection<Customer> Customers => Collection<Customer>();

    protected override void CreateModel(IMongoModelBuilder modelBuilder)
    {
        base.CreateModel(modelBuilder);

        //builder.Entity<YourEntity>(b =>
        //{
        //    //...
        //});
        modelBuilder.Entity<Customer>(b =>
        {
            b.CollectionName = "Customers";
        });
    }
}