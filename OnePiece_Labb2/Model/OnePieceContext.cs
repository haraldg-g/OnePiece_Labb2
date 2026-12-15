using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Windows.Controls.Primitives;

namespace OnePiece_Labb2.Model
{
    public partial class OnePieceContext : DbContext
    {
        public OnePieceContext()
        {
        }
        public OnePieceContext(DbContextOptions<OnePieceContext> options)
        : base(options)
        {
        }

        public virtual DbSet<Card> Cards { get; set; }

        public virtual DbSet<Expansion> Expansions { get; set; }

        public virtual DbSet<Color> Colors { get; set; }

        public virtual DbSet<CardColor> CardColors { get; set; }

        public virtual DbSet<Language> Languages { get; set; }

        public virtual DbSet<Collection> Collections { get; set; }

        public virtual DbSet<CollectionCard> CollectionCards { get; set; }
        public virtual DbSet<Deck> Decks { get; set; }
        public virtual DbSet<DeckCard> DeckCards { get; set; }
        public virtual DbSet<CardVersion> CardVersions { get; set; }
        public virtual DbSet<Design> Designs { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var connectionStringBuilder = new SqlConnectionStringBuilder()
            {
                DataSource = "localhost",
                InitialCatalog = "OnePieceLabb2DB",
                IntegratedSecurity = true,
                TrustServerCertificate = true
            };

            var connectionString = connectionStringBuilder.ConnectionString;

            optionsBuilder.UseSqlServer(connectionString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Card>(entity =>
            {
                entity.ToTable("Cards", "op",
                    t => t.HasCheckConstraint("CK_Cards_CostPositive", "[Cost] >= 0"));

                entity.Property(e => e.CardNumber).HasMaxLength(15);

                entity.HasMany(d => d.Designs).WithOne(p => p.Card)
                    .HasForeignKey(p => p.CardID);
                entity.HasOne(d => d.Expansion).WithMany(p => p.Cards)
                    .HasForeignKey(d => d.ExpansionID);
                entity.HasIndex(e => e.ExternalID).IsUnique();
                entity.HasIndex(e => e.CardNumber).IsUnique();

            });

            modelBuilder.Entity<Expansion>(entity =>
            {
                entity.ToTable("Expansions", "op");

                entity.Property(e => e.ExpansionCode).HasMaxLength(10);
                entity.HasIndex(e => e.ExpansionCode).IsUnique();

            });

            modelBuilder.Entity<Color>(entity =>
            {
                entity.ToTable("Colors", "op");

                entity.Property(e => e.ColorName).HasMaxLength(50);
                entity.HasIndex(e => e.ColorName).IsUnique();
            });

            modelBuilder.Entity<CardColor>(entity =>
            {
                entity.ToTable("CardColors", "op");

                entity.HasKey(e => new { e.CardID, e.ColorID });
                entity.HasOne(d => d.Card).WithMany(p => p.CardColors)
                    .HasForeignKey(d => d.CardID);
                entity.HasOne(d => d.Color).WithMany(p => p.CardColors)
                    .HasForeignKey(d => d.ColorID);
            });

            modelBuilder.Entity<Language>(entity =>
            {
                entity.ToTable("Languages", "op");

                entity.Property(e => e.LanguageName).HasMaxLength(50);
                entity.HasIndex(e => e.LanguageName).IsUnique();
            });

            modelBuilder.Entity<Collection>(entity =>
            {
                entity.ToTable("Collection", "op");

                entity.Property(e => e.CollectionName).HasMaxLength(100);
            });

            modelBuilder.Entity<CollectionCard>(entity =>
            {
                entity.ToTable("CollectionCards", "op",
                    t => t.HasCheckConstraint("CK_CollectionCards_QuantityPositive", "[Quantity] > 0"));

                entity.HasKey(e => new { e.CollectionID, e.CardVersionID });
                entity.HasOne(d => d.Collection).WithMany(p => p.CollectionCards)
                    .HasForeignKey(d => d.CollectionID);
                entity.HasOne(d => d.CardVersion).WithMany(p => p.CollectionCards)
                    .HasForeignKey(d => d.CardVersionID);

            });

            modelBuilder.Entity<Deck>(entity =>
            {
                entity.ToTable("Decks", "op",
                        t => t.HasCheckConstraint("CK_Decks_DeckName_NotEmpty", "LEN(TRIM([DeckName])) > 0"));

                entity.Property(e => e.DeckName).HasMaxLength(100);
                entity.HasOne(d => d.LeaderCardVersion).WithMany(p => p.LeaderDecks)
                    .HasForeignKey(d => d.LeaderCardVersionID);
                entity.Property(d => d.Description).HasMaxLength(250);
            });

            modelBuilder.Entity<DeckCard>(entity =>
            {
                entity.ToTable("DeckCards", "op",
                    t => t.HasCheckConstraint("CK_DeckCards_QuantityPositive", "[Quantity] > 0"));

                entity.HasKey(e => new { e.DeckID, e.CardVersionID });
                entity.HasOne(d => d.Deck).WithMany(p => p.DeckCards)
                    .HasForeignKey(d => d.DeckID);
                entity.HasOne(d => d.CardVersion).WithMany(p => p.DeckCards)
                    .HasForeignKey(d => d.CardVersionID);

            });

            modelBuilder.Entity<CardVersion>(entity =>
            {
                entity.ToTable("CardVersions", "op");

                entity.Property(e => e.Name).HasMaxLength(100);

                entity.HasOne(d => d.Design).WithMany(p => p.CardVersions)
                .HasForeignKey(d => d.DesignID);
                entity.HasOne(d => d.Language).WithMany(p => p.CardVersions)
                .HasForeignKey(d => d.LanguageID);
                entity.HasOne(d => d.Card).WithMany(p => p.CardVersions)
                .HasForeignKey(d => d.CardID);
                entity.HasIndex(e => e.ExternalID).IsUnique();
            });

            modelBuilder.Entity<Design>(entity =>
            {
                entity.ToTable("Designs", "op");
                entity.HasIndex(e => e.ExternalID).IsUnique();
            });

            OnModelCreatingPartial(modelBuilder);

        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
