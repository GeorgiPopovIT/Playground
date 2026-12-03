using Microsoft.EntityFrameworkCore;

namespace GraphQLTutorial.GraphQL.Data;

public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options)
{
    public DbSet<Attendee> Attendees { get; init; }

    public DbSet<Session> Sessions { get; init; }

    public DbSet<Speaker> Speakers { get; init; }

    public DbSet<Track> Tracks { get; init; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .Entity<Attendee>()
            .HasIndex(a => a.Username)
            .IsUnique();

        // Many-to-many: Session <-> Attendee
        modelBuilder
            .Entity<SessionAttendee>()
            .HasKey(sa => new { sa.SessionId, sa.AttendeeId });

        // Many-to-many: Speaker <-> Session
        modelBuilder
            .Entity<Session>()
            .HasMany(s => s.Speakers)
            .WithMany(s => s.Sessions);
    }
}
