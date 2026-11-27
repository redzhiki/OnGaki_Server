using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace OnGaki_Server.ModelsDB;

public partial class OnGakiDbContext : DbContext
{
    public OnGakiDbContext()
    {
    }

    public OnGakiDbContext(DbContextOptions<OnGakiDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Album> Albums { get; set; }

    public virtual DbSet<AlbumArtist> AlbumArtists { get; set; }

    public virtual DbSet<AlbumCountryExclusion> AlbumCountryExclusions { get; set; }

    public virtual DbSet<AlbumTrackSlot> AlbumTrackSlots { get; set; }

    public virtual DbSet<Artist> Artists { get; set; }

    public virtual DbSet<ArtistGalleryImage> ArtistGalleryImages { get; set; }

    public virtual DbSet<ArtistMember> ArtistMembers { get; set; }

    public virtual DbSet<ArtistSocialLink> ArtistSocialLinks { get; set; }

    public virtual DbSet<Contributor> Contributors { get; set; }

    public virtual DbSet<Country> Countries { get; set; }

    public virtual DbSet<ListenSessionState> ListenSessionStates { get; set; }

    public virtual DbSet<Playlist> Playlists { get; set; }

    public virtual DbSet<PlaylistCollaborator> PlaylistCollaborators { get; set; }

    public virtual DbSet<PlaylistTrack> PlaylistTracks { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Tag> Tags { get; set; }

    public virtual DbSet<Track> Tracks { get; set; }

    public virtual DbSet<TrackArtist> TrackArtists { get; set; }

    public virtual DbSet<TrackAudioFeature> TrackAudioFeatures { get; set; }

    public virtual DbSet<TrackContributor> TrackContributors { get; set; }

    public virtual DbSet<TrackCountryExclusion> TrackCountryExclusions { get; set; }

    public virtual DbSet<TrackMetadatum> TrackMetadata { get; set; }

    public virtual DbSet<TrackSource> TrackSources { get; set; }

    public virtual DbSet<TrackTag> TrackTags { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserAlbumLike> UserAlbumLikes { get; set; }

    public virtual DbSet<UserArtistFollow> UserArtistFollows { get; set; }

    public virtual DbSet<UserLibraryItemSetting> UserLibraryItemSettings { get; set; }

    public virtual DbSet<UserTrackLike> UserTrackLikes { get; set; }

    public virtual DbSet<UserTrackListen> UserTrackListens { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=100.85.108.64;Port=5432;Database=OnGakiDB;Username=postgres;Password=1245;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasPostgresEnum("playlist_collaborator_role", new[] { "editor", "viewer" })
            .HasPostgresEnum("playlist_creation_type", new[] { "manual", "generated" })
            .HasPostgresEnum("playlist_owner_type", new[] { "user", "ongaki" })
            .HasPostgresEnum("playlist_visibility", new[] { "public", "unlisted", "private" })
            .HasPostgresExtension("citext")
            .HasPostgresExtension("pgcrypto");

        modelBuilder.Entity<Album>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("albums_pkey");

            entity.ToTable("albums");

            entity.HasIndex(e => e.Slug, "albums_slug_key").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.AlbumType)
                .HasMaxLength(30)
                .HasDefaultValueSql("'album'::character varying")
                .HasColumnName("album_type");
            entity.Property(e => e.CoverPath).HasColumnName("cover_path");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId).HasColumnName("created_by_user_id");
            entity.Property(e => e.Decription).HasColumnName("decription");
            entity.Property(e => e.PublishedAt).HasColumnName("published_at");
            entity.Property(e => e.RealeseAt).HasColumnName("realese_at");
            entity.Property(e => e.Slug)
                .HasMaxLength(520)
                .HasColumnName("slug");
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasDefaultValueSql("'draft'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.Title)
                .HasMaxLength(500)
                .HasColumnName("title");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");
            entity.Property(e => e.VisibleFrom).HasColumnName("visible_from");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.Albums)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("albums_created_by_user_id_fkey");
        });

        modelBuilder.Entity<AlbumArtist>(entity =>
        {
            entity.HasKey(e => new { e.AlbumId, e.ArtistId, e.ArtistRole }).HasName("album_artists_pkey");

            entity.ToTable("album_artists");

            entity.Property(e => e.AlbumId).HasColumnName("album_id");
            entity.Property(e => e.ArtistId).HasColumnName("artist_id");
            entity.Property(e => e.ArtistRole)
                .HasMaxLength(30)
                .HasDefaultValueSql("'primary'::character varying")
                .HasColumnName("artist_role");
            entity.Property(e => e.Position)
                .HasDefaultValue(0)
                .HasColumnName("position");

            entity.HasOne(d => d.Album).WithMany(p => p.AlbumArtists)
                .HasForeignKey(d => d.AlbumId)
                .HasConstraintName("album_artists_album_id_fkey");

            entity.HasOne(d => d.Artist).WithMany(p => p.AlbumArtists)
                .HasForeignKey(d => d.ArtistId)
                .HasConstraintName("album_artists_artist_id_fkey");
        });

        modelBuilder.Entity<AlbumCountryExclusion>(entity =>
        {
            entity.HasKey(e => new { e.AlbumId, e.CountryCode }).HasName("album_country_exclusions_pkey");

            entity.ToTable("album_country_exclusions");

            entity.Property(e => e.AlbumId).HasColumnName("album_id");
            entity.Property(e => e.CountryCode)
                .HasMaxLength(2)
                .IsFixedLength()
                .HasColumnName("country_code");
            entity.Property(e => e.AddedByUserId).HasColumnName("added_by_user_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Reason).HasColumnName("reason");

            entity.HasOne(d => d.AddedByUser).WithMany(p => p.AlbumCountryExclusions)
                .HasForeignKey(d => d.AddedByUserId)
                .HasConstraintName("album_country_exclusions_added_by_user_id_fkey");

            entity.HasOne(d => d.Album).WithMany(p => p.AlbumCountryExclusions)
                .HasForeignKey(d => d.AlbumId)
                .HasConstraintName("album_country_exclusions_album_id_fkey");

            entity.HasOne(d => d.CountryCodeNavigation).WithMany(p => p.AlbumCountryExclusions)
                .HasForeignKey(d => d.CountryCode)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("album_country_exclusions_country_code_fkey");
        });

        modelBuilder.Entity<AlbumTrackSlot>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("album_track_slots_pkey");

            entity.ToTable("album_track_slots");

            entity.HasIndex(e => new { e.AlbumId, e.DiscNumber, e.TrackNumber }, "album_track_slots_album_id_disc_number_track_number_key").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.AlbumId).HasColumnName("album_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.DiscNumber)
                .HasDefaultValue(1)
                .HasColumnName("disc_number");
            entity.Property(e => e.IsVisibleBeforeRelease)
                .HasDefaultValue(false)
                .HasColumnName("is_visible_before_release");
            entity.Property(e => e.PlaceholderTitle)
                .HasMaxLength(200)
                .HasColumnName("placeholder_title");
            entity.Property(e => e.ShowTitleBeforeRealese)
                .HasDefaultValue(false)
                .HasColumnName("show_title_before_realese");
            entity.Property(e => e.TrackId).HasColumnName("track_id");
            entity.Property(e => e.TrackNumber).HasColumnName("track_number");
            entity.Property(e => e.VisibleFrom).HasColumnName("visible_from");

            entity.HasOne(d => d.Album).WithMany(p => p.AlbumTrackSlots)
                .HasForeignKey(d => d.AlbumId)
                .HasConstraintName("album_track_slots_album_id_fkey");

            entity.HasOne(d => d.Track).WithMany(p => p.AlbumTrackSlots)
                .HasForeignKey(d => d.TrackId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("album_track_slots_track_id_fkey");
        });

        modelBuilder.Entity<Artist>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("artists_pkey");

            entity.ToTable("artists");

            entity.HasIndex(e => e.Slug, "artists_slug_key").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.AvatarPath).HasColumnName("avatar_path");
            entity.Property(e => e.CardTheme)
                .HasColumnType("jsonb")
                .HasColumnName("card_theme");
            entity.Property(e => e.CountryCode)
                .HasMaxLength(2)
                .IsFixedLength()
                .HasColumnName("country_code");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.HeaderPath).HasColumnName("header_path");
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .HasColumnName("name");
            entity.Property(e => e.Slug)
                .HasMaxLength(220)
                .HasColumnName("slug");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");
            entity.Property(e => e.VerificationStatus)
                .HasMaxLength(30)
                .HasDefaultValueSql("'unverified'::character varying")
                .HasColumnName("verification_status");

            entity.HasOne(d => d.CountryCodeNavigation).WithMany(p => p.Artists)
                .HasForeignKey(d => d.CountryCode)
                .HasConstraintName("artists_country_code_fkey");
        });

        modelBuilder.Entity<ArtistGalleryImage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("artist_gallery_images_pkey");

            entity.ToTable("artist_gallery_images");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.ArtistId).HasColumnName("artist_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.ImagePath).HasColumnName("image_path");
            entity.Property(e => e.Position)
                .HasDefaultValue(0)
                .HasColumnName("position");
            entity.Property(e => e.Title)
                .HasMaxLength(150)
                .HasColumnName("title");

            entity.HasOne(d => d.Artist).WithMany(p => p.ArtistGalleryImages)
                .HasForeignKey(d => d.ArtistId)
                .HasConstraintName("artist_gallery_images_artist_id_fkey");
        });

        modelBuilder.Entity<ArtistMember>(entity =>
        {
            entity.HasKey(e => new { e.ArtistId, e.UserId }).HasName("artist_members_pkey");

            entity.ToTable("artist_members");

            entity.Property(e => e.ArtistId).HasColumnName("artist_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.CanEditProfile)
                .HasDefaultValue(true)
                .HasColumnName("can_edit_profile");
            entity.Property(e => e.CanEditReleases)
                .HasDefaultValue(true)
                .HasColumnName("can_edit_releases");
            entity.Property(e => e.CanPublish)
                .HasDefaultValue(false)
                .HasColumnName("can_publish");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.MemberRole)
                .HasMaxLength(30)
                .HasDefaultValueSql("'owner'::character varying")
                .HasColumnName("member_role");

            entity.HasOne(d => d.Artist).WithMany(p => p.ArtistMembers)
                .HasForeignKey(d => d.ArtistId)
                .HasConstraintName("artist_members_artist_id_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.ArtistMembers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("artist_members_user_id_fkey");
        });

        modelBuilder.Entity<ArtistSocialLink>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("artist_social_links_pkey");

            entity.ToTable("artist_social_links");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.ArtistId).HasColumnName("artist_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Platform)
                .HasMaxLength(50)
                .HasColumnName("platform");
            entity.Property(e => e.Position)
                .HasDefaultValue(0)
                .HasColumnName("position");
            entity.Property(e => e.Url).HasColumnName("url");

            entity.HasOne(d => d.Artist).WithMany(p => p.ArtistSocialLinks)
                .HasForeignKey(d => d.ArtistId)
                .HasConstraintName("artist_social_links_artist_id_fkey");
        });

        modelBuilder.Entity<Contributor>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("contributors_pkey");

            entity.ToTable("contributors");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.LinkedArtistId).HasColumnName("linked_artist_id");
            entity.Property(e => e.LinkedUserId).HasColumnName("linked_user_id");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasColumnName("name");

            entity.HasOne(d => d.LinkedArtist).WithMany(p => p.Contributors)
                .HasForeignKey(d => d.LinkedArtistId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("contributors_linked_artist_id_fkey");

            entity.HasOne(d => d.LinkedUser).WithMany(p => p.Contributors)
                .HasForeignKey(d => d.LinkedUserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("contributors_linked_user_id_fkey");
        });

        modelBuilder.Entity<Country>(entity =>
        {
            entity.HasKey(e => e.Code).HasName("countries_pkey");

            entity.ToTable("countries");

            entity.Property(e => e.Code)
                .HasMaxLength(2)
                .IsFixedLength()
                .HasColumnName("code");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<ListenSessionState>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("listen_session_state_pkey");

            entity.ToTable("listen_session_state");

            entity.HasIndex(e => e.LastEventAt, "listen_session_state_last_event_idx");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.RangesJson).HasColumnType("jsonb");
        });

        modelBuilder.Entity<Playlist>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("playlists_pkey");

            entity.ToTable("playlists");

            entity.HasIndex(e => e.OwnerUserId, "playlists_owner_user_idx").HasFilter("(owner_user_id IS NOT NULL)");

            entity.HasIndex(e => new { e.CreatedAt, e.Id }, "playlists_public_created_idx")
                .IsDescending(true, false)
                .HasFilter("(visibility = 'public'::playlist_visibility)");

            entity.HasIndex(e => e.Slug, "playlists_slug_unique").IsUnique();

            entity.HasIndex(e => e.TargetUserId, "playlists_target_user_idx").HasFilter("(target_user_id IS NOT NULL)");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.CoverPath).HasColumnName("cover_path");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId).HasColumnName("created_by_user_id");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.OwnerUserId).HasColumnName("owner_user_id");
            entity.Property(e => e.Slug)
                .HasMaxLength(200)
                .HasColumnName("slug");
            entity.Property(e => e.TargetUserId).HasColumnName("target_user_id");
            entity.Property(e => e.Title)
                .HasMaxLength(200)
                .HasColumnName("title");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");
            entity.Property(e => e.Version)
                .HasDefaultValue(1L)
                .HasColumnName("version");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.PlaylistCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("playlists_created_by_user_id_fkey");

            entity.HasOne(d => d.OwnerUser).WithMany(p => p.PlaylistOwnerUsers)
                .HasForeignKey(d => d.OwnerUserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("playlists_owner_user_id_fkey");

            entity.HasOne(d => d.TargetUser).WithMany(p => p.PlaylistTargetUsers)
                .HasForeignKey(d => d.TargetUserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("playlists_target_user_id_fkey");
        });

        modelBuilder.Entity<PlaylistCollaborator>(entity =>
        {
            entity.HasKey(e => new { e.PlaylistId, e.UserId }).HasName("playlist_collaborators_pkey");

            entity.ToTable("playlist_collaborators");

            entity.HasIndex(e => e.UserId, "playlist_collaborators_user_idx");

            entity.Property(e => e.PlaylistId).HasColumnName("playlist_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.AddedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("added_at");
            entity.Property(e => e.AddedByUserId).HasColumnName("added_by_user_id");

            entity.HasOne(d => d.AddedByUser).WithMany(p => p.PlaylistCollaboratorAddedByUsers)
                .HasForeignKey(d => d.AddedByUserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("playlist_collaborators_added_by_user_id_fkey");

            entity.HasOne(d => d.Playlist).WithMany(p => p.PlaylistCollaborators)
                .HasForeignKey(d => d.PlaylistId)
                .HasConstraintName("playlist_collaborators_playlist_id_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.PlaylistCollaboratorUsers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("playlist_collaborators_user_id_fkey");
        });

        modelBuilder.Entity<PlaylistTrack>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("playlist_tracks_pkey");

            entity.ToTable("playlist_tracks");

            entity.HasIndex(e => new { e.PlaylistId, e.Position }, "playlist_tracks_position_unique").IsUnique();

            entity.HasIndex(e => e.TrackId, "playlist_tracks_track_idx");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.AddedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("added_at");
            entity.Property(e => e.AddedByUserId).HasColumnName("added_by_user_id");
            entity.Property(e => e.PlaylistId).HasColumnName("playlist_id");
            entity.Property(e => e.Position).HasColumnName("position");
            entity.Property(e => e.TrackId).HasColumnName("track_id");

            entity.HasOne(d => d.AddedByUser).WithMany(p => p.PlaylistTracks)
                .HasForeignKey(d => d.AddedByUserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("playlist_tracks_added_by_user_id_fkey");

            entity.HasOne(d => d.Playlist).WithMany(p => p.PlaylistTracks)
                .HasForeignKey(d => d.PlaylistId)
                .HasConstraintName("playlist_tracks_playlist_id_fkey");

            entity.HasOne(d => d.Track).WithMany(p => p.PlaylistTracks)
                .HasForeignKey(d => d.TrackId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("playlist_tracks_track_id_fkey");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("roles_pkey");

            entity.ToTable("roles");

            entity.HasIndex(e => e.Name, "roles_name_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Tag>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tags_pkey");

            entity.ToTable("tags");

            entity.HasIndex(e => e.Name, "tags_name_key").IsUnique();

            entity.HasIndex(e => e.Slug, "tags_slug_key").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Name)
                .HasMaxLength(80)
                .HasColumnName("name");
            entity.Property(e => e.Slug)
                .HasMaxLength(100)
                .HasColumnName("slug");
            entity.Property(e => e.TagType)
                .HasMaxLength(30)
                .HasDefaultValueSql("'custom'::character varying")
                .HasColumnName("tag_type");
        });

        modelBuilder.Entity<Track>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tracks_pkey");

            entity.ToTable("tracks");

            entity.HasIndex(e => e.Slug, "tracks_slug_key").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.AudioPath).HasColumnName("audio_path");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId).HasColumnName("created_by_user_id");
            entity.Property(e => e.DurationMs).HasColumnName("duration_ms");
            entity.Property(e => e.IsExlicit)
                .HasDefaultValue(false)
                .HasColumnName("is_exlicit");
            entity.Property(e => e.PublishedAt).HasColumnName("published_at");
            entity.Property(e => e.RealeseAt).HasColumnName("realese_at");
            entity.Property(e => e.Slug)
                .HasMaxLength(270)
                .HasColumnName("slug");
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasDefaultValueSql("'draft'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.Title)
                .HasMaxLength(250)
                .HasColumnName("title");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.Tracks)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("tracks_created_by_user_id_fkey");
        });

        modelBuilder.Entity<TrackArtist>(entity =>
        {
            entity.HasKey(e => new { e.TrackId, e.ArtistId, e.ArtistRole }).HasName("track_artists_pkey");

            entity.ToTable("track_artists");

            entity.Property(e => e.TrackId).HasColumnName("track_id");
            entity.Property(e => e.ArtistId).HasColumnName("artist_id");
            entity.Property(e => e.ArtistRole)
                .HasMaxLength(30)
                .HasDefaultValueSql("'primary'::character varying")
                .HasColumnName("artist_role");
            entity.Property(e => e.Position)
                .HasDefaultValue(0)
                .HasColumnName("position");

            entity.HasOne(d => d.Artist).WithMany(p => p.TrackArtists)
                .HasForeignKey(d => d.ArtistId)
                .HasConstraintName("track_artists_artist_id_fkey");

            entity.HasOne(d => d.Track).WithMany(p => p.TrackArtists)
                .HasForeignKey(d => d.TrackId)
                .HasConstraintName("track_artists_track_id_fkey");
        });

        modelBuilder.Entity<TrackAudioFeature>(entity =>
        {
            entity.HasKey(e => e.TrackId).HasName("track_audio_features_pkey");

            entity.ToTable("track_audio_features");

            entity.Property(e => e.TrackId)
                .ValueGeneratedNever()
                .HasColumnName("track_id");
            entity.Property(e => e.Acousticness)
                .HasPrecision(5, 4)
                .HasColumnName("acousticness");
            entity.Property(e => e.Bpm)
                .HasPrecision(6, 2)
                .HasColumnName("bpm");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Daceability)
                .HasPrecision(5, 4)
                .HasColumnName("daceability");
            entity.Property(e => e.Energy)
                .HasPrecision(5, 4)
                .HasColumnName("energy");
            entity.Property(e => e.Liveness)
                .HasPrecision(5, 4)
                .HasColumnName("liveness");
            entity.Property(e => e.LoundnessDb)
                .HasPrecision(6, 2)
                .HasColumnName("loundness_db");
            entity.Property(e => e.MusicalKey)
                .HasMaxLength(10)
                .HasColumnName("musical_key");
            entity.Property(e => e.MusicalMode)
                .HasMaxLength(10)
                .HasColumnName("musical_mode");
            entity.Property(e => e.Speechiness)
                .HasPrecision(5, 4)
                .HasColumnName("speechiness");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");
            entity.Property(e => e.Valence)
                .HasPrecision(5, 4)
                .HasColumnName("valence");

            entity.HasOne(d => d.Track).WithOne(p => p.TrackAudioFeature)
                .HasForeignKey<TrackAudioFeature>(d => d.TrackId)
                .HasConstraintName("track_audio_features_track_id_fkey");
        });

        modelBuilder.Entity<TrackContributor>(entity =>
        {
            entity.HasKey(e => new { e.TrackId, e.ContributorId, e.ContributionRole }).HasName("track_contributors_pkey");

            entity.ToTable("track_contributors");

            entity.Property(e => e.TrackId).HasColumnName("track_id");
            entity.Property(e => e.ContributorId).HasColumnName("contributor_id");
            entity.Property(e => e.ContributionRole)
                .HasMaxLength(50)
                .HasColumnName("contribution_role");
            entity.Property(e => e.Position)
                .HasDefaultValue(0)
                .HasColumnName("position");

            entity.HasOne(d => d.Contributor).WithMany(p => p.TrackContributors)
                .HasForeignKey(d => d.ContributorId)
                .HasConstraintName("track_contributors_contributor_id_fkey");

            entity.HasOne(d => d.Track).WithMany(p => p.TrackContributors)
                .HasForeignKey(d => d.TrackId)
                .HasConstraintName("track_contributors_track_id_fkey");
        });

        modelBuilder.Entity<TrackCountryExclusion>(entity =>
        {
            entity.HasKey(e => new { e.TrackId, e.CountryCode }).HasName("track_country_exclusions_pkey");

            entity.ToTable("track_country_exclusions");

            entity.Property(e => e.TrackId).HasColumnName("track_id");
            entity.Property(e => e.CountryCode)
                .HasMaxLength(2)
                .IsFixedLength()
                .HasColumnName("country_code");
            entity.Property(e => e.AddedByUserId).HasColumnName("added_by_user_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Reason).HasColumnName("reason");

            entity.HasOne(d => d.AddedByUser).WithMany(p => p.TrackCountryExclusions)
                .HasForeignKey(d => d.AddedByUserId)
                .HasConstraintName("track_country_exclusions_added_by_user_id_fkey");

            entity.HasOne(d => d.CountryCodeNavigation).WithMany(p => p.TrackCountryExclusions)
                .HasForeignKey(d => d.CountryCode)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("track_country_exclusions_country_code_fkey");

            entity.HasOne(d => d.Track).WithMany(p => p.TrackCountryExclusions)
                .HasForeignKey(d => d.TrackId)
                .HasConstraintName("track_country_exclusions_track_id_fkey");
        });

        modelBuilder.Entity<TrackMetadatum>(entity =>
        {
            entity.HasKey(e => e.TrackId).HasName("track_metadata_pkey");

            entity.ToTable("track_metadata");

            entity.HasIndex(e => e.Isrc, "track_metadata_isrc_key").IsUnique();

            entity.HasIndex(e => e.OngakiTrackCode, "track_metadata_ongaki_track_code_key").IsUnique();

            entity.Property(e => e.TrackId)
                .ValueGeneratedNever()
                .HasColumnName("track_id");
            entity.Property(e => e.CopyrightText).HasColumnName("copyright_text");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Decription).HasColumnName("decription");
            entity.Property(e => e.Isrc)
                .HasMaxLength(20)
                .HasColumnName("isrc");
            entity.Property(e => e.LabelName)
                .HasMaxLength(150)
                .HasColumnName("label_name");
            entity.Property(e => e.LanguageCode)
                .HasMaxLength(10)
                .HasColumnName("language_code");
            entity.Property(e => e.Lyrics)
                .HasColumnType("jsonb")
                .HasColumnName("lyrics");
            entity.Property(e => e.OngakiTrackCode)
                .HasMaxLength(40)
                .HasColumnName("ongaki_track_code");
            entity.Property(e => e.OriginalRealeseDate).HasColumnName("original_realese_date");
            entity.Property(e => e.PhonogramCopyright).HasColumnName("phonogram_copyright");
            entity.Property(e => e.PublisherName)
                .HasMaxLength(150)
                .HasColumnName("publisher_name");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Track).WithOne(p => p.TrackMetadatum)
                .HasForeignKey<TrackMetadatum>(d => d.TrackId)
                .HasConstraintName("track_metadata_track_id_fkey");
        });

        modelBuilder.Entity<TrackSource>(entity =>
        {
            entity.HasKey(e => e.TrackId).HasName("track_sources_pkey");

            entity.ToTable("track_sources");

            entity.Property(e => e.TrackId)
                .ValueGeneratedNever()
                .HasColumnName("track_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.DistributorName)
                .HasMaxLength(150)
                .HasColumnName("distributor_name");
            entity.Property(e => e.ExternalSourceId).HasColumnName("external_source_id");
            entity.Property(e => e.SourceName)
                .HasMaxLength(150)
                .HasColumnName("source_name");
            entity.Property(e => e.SourceType)
                .HasMaxLength(50)
                .HasColumnName("source_type");
            entity.Property(e => e.UploadedByUserId).HasColumnName("uploaded_by_user_id");

            entity.HasOne(d => d.Track).WithOne(p => p.TrackSource)
                .HasForeignKey<TrackSource>(d => d.TrackId)
                .HasConstraintName("track_sources_track_id_fkey");

            entity.HasOne(d => d.UploadedByUser).WithMany(p => p.TrackSources)
                .HasForeignKey(d => d.UploadedByUserId)
                .HasConstraintName("track_sources_uploaded_by_user_id_fkey");
        });

        modelBuilder.Entity<TrackTag>(entity =>
        {
            entity.HasKey(e => new { e.TrackId, e.TagId }).HasName("track_tags_pkey");

            entity.ToTable("track_tags");

            entity.Property(e => e.TrackId).HasColumnName("track_id");
            entity.Property(e => e.TagId).HasColumnName("tag_id");
            entity.Property(e => e.AddedByUserId).HasColumnName("added_by_user_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");

            entity.HasOne(d => d.AddedByUser).WithMany(p => p.TrackTags)
                .HasForeignKey(d => d.AddedByUserId)
                .HasConstraintName("track_tags_added_by_user_id_fkey");

            entity.HasOne(d => d.Tag).WithMany(p => p.TrackTags)
                .HasForeignKey(d => d.TagId)
                .HasConstraintName("track_tags_tag_id_fkey");

            entity.HasOne(d => d.Track).WithMany(p => p.TrackTags)
                .HasForeignKey(d => d.TrackId)
                .HasConstraintName("track_tags_track_id_fkey");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("users_pkey");

            entity.ToTable("users");

            entity.HasIndex(e => e.Email, "users_email_key").IsUnique();

            entity.HasIndex(e => e.Phone, "users_phone_key").IsUnique();

            entity.HasIndex(e => e.Username, "users_username_key").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.AvatarPath).HasColumnName("avatar_path");
            entity.Property(e => e.CountryCode)
                .HasMaxLength(2)
                .IsFixedLength()
                .HasColumnName("country_code");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Datebirth)
                .HasDefaultValueSql("'2026-01-01'::date")
                .HasColumnName("datebirth");
            entity.Property(e => e.Email)
                .HasColumnType("citext")
                .HasColumnName("email");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.PasswordHash).HasColumnName("password_hash");
            entity.Property(e => e.Phone)
                .HasColumnType("citext")
                .HasColumnName("phone");
            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");
            entity.Property(e => e.Username)
                .HasMaxLength(100)
                .HasColumnName("username");

            entity.HasOne(d => d.CountryCodeNavigation).WithMany(p => p.Users)
                .HasForeignKey(d => d.CountryCode)
                .HasConstraintName("users_country_code_fkey");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("users_role_id_fkey");
        });

        modelBuilder.Entity<UserAlbumLike>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.AlbumId }).HasName("user_album_likes_pkey");

            entity.ToTable("user_album_likes");

            entity.HasIndex(e => e.AlbumId, "user_album_likes_album_idx");

            entity.HasIndex(e => new { e.UserId, e.CreatedAt }, "user_album_likes_user_date_idx").IsDescending(false, true);

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.AlbumId).HasColumnName("album_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");

            entity.HasOne(d => d.Album).WithMany(p => p.UserAlbumLikes)
                .HasForeignKey(d => d.AlbumId)
                .HasConstraintName("user_album_likes_album_id_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.UserAlbumLikes)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("user_album_likes_user_id_fkey");
        });

        modelBuilder.Entity<UserArtistFollow>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.ArtistId }).HasName("user_artist_follows_pkey");

            entity.ToTable("user_artist_follows");

            entity.HasIndex(e => e.ArtistId, "user_artist_follows_artist_idx");

            entity.HasIndex(e => new { e.UserId, e.CreatedAt }, "user_artist_follows_user_date_idx").IsDescending(false, true);

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.ArtistId).HasColumnName("artist_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");

            entity.HasOne(d => d.Artist).WithMany(p => p.UserArtistFollows)
                .HasForeignKey(d => d.ArtistId)
                .HasConstraintName("user_artist_follows_artist_id_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.UserArtistFollows)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("user_artist_follows_user_id_fkey");
        });

        modelBuilder.Entity<UserLibraryItemSetting>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.ItemType, e.ItemId }).HasName("pk_user_library_item_settings");

            entity.ToTable("user_library_item_settings");

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.ItemType)
                .HasMaxLength(20)
                .HasColumnName("item_type");
            entity.Property(e => e.ItemId).HasColumnName("item_id");
            entity.Property(e => e.IsPinned)
                .HasDefaultValue(false)
                .HasColumnName("is_pinned");
            entity.Property(e => e.LastOpenedAt).HasColumnName("last_opened_at");
            entity.Property(e => e.Position).HasColumnName("position");

            entity.HasOne(d => d.User).WithMany(p => p.UserLibraryItemSettings)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_user_library_item_settings_user");
        });

        modelBuilder.Entity<UserTrackLike>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.TrackId }).HasName("user_track_likes_pkey");

            entity.ToTable("user_track_likes");

            entity.HasIndex(e => e.TrackId, "user_track_likes_track_idx");

            entity.HasIndex(e => new { e.UserId, e.CreatedAt }, "user_track_likes_user_date_idx").IsDescending(false, true);

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.TrackId).HasColumnName("track_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");

            entity.HasOne(d => d.Track).WithMany(p => p.UserTrackLikes)
                .HasForeignKey(d => d.TrackId)
                .HasConstraintName("user_track_likes_track_id_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.UserTrackLikes)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("user_track_likes_user_id_fkey");
        });

        modelBuilder.Entity<UserTrackListen>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("user_track_listens_pkey");

            entity.ToTable("user_track_listens");

            entity.HasIndex(e => new { e.TrackId, e.StartedAt }, "user_track_listens_track_history_idx").IsDescending(false, true);

            entity.HasIndex(e => new { e.UserId, e.StartedAt }, "user_track_listens_user_history_idx").IsDescending(false, true);

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.Completed)
                .HasDefaultValue(false)
                .HasColumnName("completed");
            entity.Property(e => e.EndedAt).HasColumnName("ended_at");
            entity.Property(e => e.ListenedMs)
                .HasDefaultValue(0L)
                .HasColumnName("listened_ms");
            entity.Property(e => e.RoyaltyCheckedAt).HasColumnName("royalty_checked_at");
            entity.Property(e => e.RoyaltyEligible)
                .HasDefaultValue(false)
                .HasColumnName("royalty_eligible");
            entity.Property(e => e.RoyaltyRejectionReason).HasColumnName("royalty_rejection_reason");
            entity.Property(e => e.StartedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("started_at");
            entity.Property(e => e.TrackDurationMs).HasColumnName("track_duration_ms");
            entity.Property(e => e.TrackId).HasColumnName("track_id");
            entity.Property(e => e.UniqueListenedMs)
                .HasDefaultValue(0)
                .HasColumnName("unique_listened_ms");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Track).WithMany(p => p.UserTrackListens)
                .HasForeignKey(d => d.TrackId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("user_track_listens_track_id_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.UserTrackListens)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("user_track_listens_user_id_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
