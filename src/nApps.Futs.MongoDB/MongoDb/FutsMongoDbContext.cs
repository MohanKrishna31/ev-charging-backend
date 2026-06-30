using Volo.Abp.Data;
using Volo.Abp.MongoDB;
using MongoDB.Driver;
using nApps.Futs.Authors;
using nApps.Futs.Books;

namespace nApps.Futs.MongoDB;

[ConnectionStringName("Default")]
public class FutsMongoDbContext : AbpMongoDbContext
{

    /* Add mongo collections here. Example:
     * public IMongoCollection<Question> Questions => Collection<Question>();
     */
    
    public IMongoCollection<Author> Authors => Collection<Author>();

    public IMongoCollection<Book> Books => Collection<Book>();

    protected override void CreateModel(IMongoModelBuilder modelBuilder)
    {
        base.CreateModel(modelBuilder);

        //builder.Entity<YourEntity>(b =>
        //{
        //    //...
        //});
    }
}
