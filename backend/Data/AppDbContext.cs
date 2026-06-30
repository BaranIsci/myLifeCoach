using Microsoft.EntityFrameworkCore;
using NippardCoach.Api.Models;

namespace NippardCoach.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
    public DbSet<KnowledgeChunk> KnowledgeChunks => Set<KnowledgeChunk>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<KnowledgeChunk>().HasData(
            new KnowledgeChunk
            {
                Id = 1,
                Topic = "hipertrofi",
                Content = "Kas büyümesi için haftalık olarak kas grubu başına 10-20 set arası, " +
                          "haftada en az 2 kez aynı kas grubunu çalıştırmak ve her sette " +
                          "yetmezliğe yakın (RIR 0-3) çalışmak hipertrofi için belirleyici faktörlerdir.",
                Source = "Jeff Nippard - Science of Hypertrophy"
            },
            new KnowledgeChunk
            {
                Id = 2,
                Topic = "protein",
                Content = "Kas kütlesini korumak/artırmak için günlük protein alımı, vücut " +
                          "ağırlığının kilogram başına yaklaşık 1.6-2.2 gram arasında olmalı, " +
                          "gün içine dengeli şekilde dağıtılmalıdır.",
                Source = "Jeff Nippard - Protein Intake Guide"
            }
        );
    }
}
