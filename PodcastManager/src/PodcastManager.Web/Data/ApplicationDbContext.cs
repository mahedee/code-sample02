using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PodcastManager.Web.Models;

namespace PodcastManager.Web.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
{
	public DbSet<Podcast> Podcasts => Set<Podcast>();

	public DbSet<Episode> Episodes => Set<Episode>();

	public DbSet<Subscription> Subscriptions => Set<Subscription>();

	protected override void OnModelCreating(ModelBuilder builder)
	{
		base.OnModelCreating(builder);

		builder.Entity<Podcast>().HasData(
			new Podcast { PodcastID = 1, Title = "Cloud Core Weekly", Description = "Practical cloud engineering breakdowns.", CreatorID = "user-001", CreatedDate = new DateTime(2026, 7, 2, 2, 39, 21, 460, DateTimeKind.Utc).AddTicks(4850) },
			new Podcast { PodcastID = 2, Title = "Ship It Faster", Description = "Delivery pipelines and release strategy.", CreatorID = "user-002", CreatedDate = new DateTime(2026, 7, 3, 2, 39, 21, 460, DateTimeKind.Utc).AddTicks(5325) },
			new Podcast { PodcastID = 3, Title = "API Design Room", Description = "API versioning, standards, and governance.", CreatorID = "user-003", CreatedDate = new DateTime(2026, 7, 4, 2, 39, 21, 460, DateTimeKind.Utc).AddTicks(5333) },
			new Podcast { PodcastID = 4, Title = "SRE Signals", Description = "Operations, reliability, and incident learning.", CreatorID = "user-004", CreatedDate = new DateTime(2026, 7, 5, 2, 39, 21, 460, DateTimeKind.Utc).AddTicks(5335) },
			new Podcast { PodcastID = 5, Title = "Data Delta", Description = "Data workflows from ingest to analytics.", CreatorID = "user-005", CreatedDate = new DateTime(2026, 7, 6, 2, 39, 21, 460, DateTimeKind.Utc).AddTicks(5337) });

		builder.Entity<Episode>().HasData(
			new Episode { EpisodeID = 1, PodcastID = 1, Title = "From Monolith to Cloud Native", Host = "Khaleda", Topic = "Cloud Migration", ReleaseDate = new DateTime(2026, 7, 22, 2, 39, 21, 461, DateTimeKind.Utc).AddTicks(6036), DurationMinutes = 42, PlayCount = 150, IsApproved = true, AudioFileUrl = "s3://comp306-lab3-media-khaleda/audio/ep-001.mp3", VideoFileUrl = "s3://comp306-lab3-media-khaleda/video/ep-001.mp4", CreatedByUserID = "user-001" },
			new Episode { EpisodeID = 2, PodcastID = 2, Title = "CI/CD for Small Teams", Host = "Nadia", Topic = "DevOps", ReleaseDate = new DateTime(2026, 7, 23, 2, 39, 21, 461, DateTimeKind.Utc).AddTicks(7598), DurationMinutes = 35, PlayCount = 225, IsApproved = true, AudioFileUrl = "s3://comp306-lab3-media-khaleda/audio/ep-002.mp3", VideoFileUrl = "s3://comp306-lab3-media-khaleda/video/ep-002.mp4", CreatedByUserID = "user-002" },
			new Episode { EpisodeID = 3, PodcastID = 3, Title = "Restful APIs in Practice", Host = "Imran", Topic = "API Design", ReleaseDate = new DateTime(2026, 7, 24, 2, 39, 21, 461, DateTimeKind.Utc).AddTicks(7603), DurationMinutes = 50, PlayCount = 310, IsApproved = true, AudioFileUrl = "s3://comp306-lab3-media-khaleda/audio/ep-003.mp3", VideoFileUrl = "s3://comp306-lab3-media-khaleda/video/ep-003.mp4", CreatedByUserID = "user-003" },
			new Episode { EpisodeID = 4, PodcastID = 4, Title = "Observability Foundations", Host = "Samia", Topic = "SRE", ReleaseDate = new DateTime(2026, 7, 25, 2, 39, 21, 461, DateTimeKind.Utc).AddTicks(7607), DurationMinutes = 38, PlayCount = 185, IsApproved = true, AudioFileUrl = "s3://comp306-lab3-media-khaleda/audio/ep-004.mp3", VideoFileUrl = "s3://comp306-lab3-media-khaleda/video/ep-004.mp4", CreatedByUserID = "user-004" },
			new Episode { EpisodeID = 5, PodcastID = 5, Title = "Event-Driven Data Pipelines", Host = "Rahim", Topic = "Data Engineering", ReleaseDate = new DateTime(2026, 7, 26, 2, 39, 21, 461, DateTimeKind.Utc).AddTicks(7610), DurationMinutes = 47, PlayCount = 275, IsApproved = true, AudioFileUrl = "s3://comp306-lab3-media-khaleda/audio/ep-005.mp3", VideoFileUrl = "s3://comp306-lab3-media-khaleda/video/ep-005.mp4", CreatedByUserID = "user-005" });

		builder.Entity<Subscription>().HasData(
			new Subscription { SubscriptionID = 1, UserID = "user-010", PodcastID = 1, SubscribedDate = new DateTime(2026, 7, 27, 2, 39, 21, 461, DateTimeKind.Utc).AddTicks(9120) },
			new Subscription { SubscriptionID = 2, UserID = "user-011", PodcastID = 2, SubscribedDate = new DateTime(2026, 7, 27, 2, 39, 21, 461, DateTimeKind.Utc).AddTicks(9373) },
			new Subscription { SubscriptionID = 3, UserID = "user-012", PodcastID = 3, SubscribedDate = new DateTime(2026, 7, 27, 2, 39, 21, 461, DateTimeKind.Utc).AddTicks(9376) },
			new Subscription { SubscriptionID = 4, UserID = "user-013", PodcastID = 4, SubscribedDate = new DateTime(2026, 7, 27, 2, 39, 21, 461, DateTimeKind.Utc).AddTicks(9377) },
			new Subscription { SubscriptionID = 5, UserID = "user-014", PodcastID = 5, SubscribedDate = new DateTime(2026, 7, 27, 2, 39, 21, 461, DateTimeKind.Utc).AddTicks(9379) });
	}
}
