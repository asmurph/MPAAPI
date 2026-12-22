using Microsoft.EntityFrameworkCore;
using MPAAPI.Models;

namespace MPAAPI.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<CaseRecord> Cases => Set<CaseRecord>();
    public DbSet<CaseVersion> CasesVersions => Set<CaseVersion>();
    public DbSet<Attachment> Attachments => Set<Attachment>();
    public DbSet<CaseFileVersion> CaseFileVersions => Set<CaseFileVersion>();
    public DbSet<CaseSubmissionHistory> CaseSubmissionHistory => Set<CaseSubmissionHistory>();
    public DbSet<CaseWorkPortion> CaseWorkPortions => Set<CaseWorkPortion>();
    public DbSet<CMDResearchAnalystStaff> CMDResearchAnalystStaff => Set<CMDResearchAnalystStaff>();
    public DbSet<CMDsStaff> CMDsStaff=> Set<CMDsStaff>();
    public DbSet<MedicalPolicySpecialist> MedicalPolicySpecialists => Set<MedicalPolicySpecialist>();
    public DbSet<MedicalResearchConsultant> MedicalResearchConsultants => Set<MedicalResearchConsultant>();
    public DbSet<NursesStaff> NursesStaff => Set<NursesStaff>();
    public DbSet<PricingStaff> PricingStaff => Set<PricingStaff>();
    public DbSet<BusinessAnalyst> BusinessAnalysts => Set<BusinessAnalyst>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CMDResearchAnalystStaff>().ToTable("CMDResearchAnalystStaff", "dbo");
        modelBuilder.Entity<CMDsStaff>().ToTable("CMDsStaff", "dbo");
        modelBuilder.Entity<MedicalPolicySpecialist>().ToTable("MedicalPolicySpecialist", "dbo");
        modelBuilder.Entity<MedicalResearchConsultant>().ToTable("MedicalResearchConsultant", "dbo");
        modelBuilder.Entity<NursesStaff>().ToTable("NursesStaff", "dbo");
        modelBuilder.Entity<PricingStaff>().ToTable("PricingStaff", "dbo");
        modelBuilder.Entity<BusinessAnalyst>().ToTable("BusinessAnalyst", "dbo");

        modelBuilder.Entity<CaseRecord>(entity =>
        {
            entity.ToTable("Cases", "dbo");
            entity.HasKey(x => x.CaseId);
            entity.HasIndex(x => x.CaseNumber).IsUnique();
            entity.Property(x => x.CaseNumber).ValueGeneratedOnAdd();
            entity.Property(x => x.RowVersion).IsRowVersion();
            entity.Property(x => x.WorkRVU).HasPrecision(18, 3);
            entity.Property(x => x.PERVU).HasPrecision(18, 3);
            entity.Property(x => x.MPRVU).HasPrecision(18, 3);
        });

        modelBuilder.Entity<CaseWorkPortion>(entity =>

{

    entity.ToTable("CaseWorkPortions", "dbo");
    entity.HasKey(x => new
    {
        x.CaseId,
        x.PortionNumber
    });
    entity.HasOne<CaseRecord>()
        .WithMany(x => x.WorkPortions)
        .HasForeignKey(x => x.CaseId);
    entity.Property(x => x.WorkPortionName)
        .HasMaxLength(200);
    entity.Property(x => x.Applicability)
        .HasMaxLength(50);
    entity.Property(x => x.AssignedTeam)
        .HasMaxLength(200);
    entity.Property(x => x.AssignedStaff)
        .HasMaxLength(200);
    entity.Property(x => x.Dependency)
        .HasMaxLength(200);
});

        modelBuilder.Entity<CaseVersion>(entity =>
        {
            entity.ToTable("CasesVersions", "dbo");
            entity.HasKey(x => x.CaseVersionId);
            entity.HasIndex(x => new { x.CaseId, x.VersionNumber }).IsUnique();
            entity.HasOne(x => x.Case)
                .WithMany(x => x.Versions)
                .HasForeignKey(x => x.CaseId);
        });

        modelBuilder.Entity<Attachment>(entity =>
        {
            entity.ToTable("Attachments", "dbo");
            entity.HasKey(x => x.AttachmentId);
            entity.HasOne(x => x.Case)
                .WithMany(x => x.Attachments)
                .HasForeignKey(x => x.CaseId);
        });

        modelBuilder.Entity<CaseFileVersion>(entity =>
        {
            entity.ToTable("CaseFileVersions", "dbo");
            entity.HasKey(x => x.CaseFileVersionId);
            entity.HasIndex(x => new { x.AttachmentId, x.FileVersionNumber }).IsUnique();
            entity.HasOne(x => x.Attachment)
                .WithMany(x => x.FileVersions)
                .HasForeignKey(x => x.AttachmentId);
        });

        modelBuilder.Entity<CaseSubmissionHistory>(entity =>
        {
            entity.ToTable("CaseSubmissionHistory", "dbo");
            entity.HasKey(x => x.SubmissionEventId);

            entity.HasOne(x => x.Case)
                .WithMany(x => x.SubmissionEvents)
                .HasForeignKey(x => x.CaseId);

            entity.HasOne(x => x.CaseVersion)
                .WithMany()
                .HasForeignKey(x => new { x.CaseId, x.CaseVersionNumber })
                .HasPrincipalKey(x => new { x.CaseId, x.VersionNumber });
        });
    }
}