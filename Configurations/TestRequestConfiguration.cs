using Qlabs.Configurations.Common;
using Qlabs.Models.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Qlabs.Configurations
{
    public class TestRequestConfiguration : BaseEntityConfiguration<TestRequest>
    {
        public override void Configure(EntityTypeBuilder<TestRequest> builder)
        {
            base.Configure(builder);

            builder.ToTable("TestRequests");

            builder.HasKey(tr => tr.TestRequestId);

            builder.Property(tr => tr.BarCode)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(tr => tr.TestReportNo)
                .HasMaxLength(50);

            builder.Property(tr => tr.JobId)
                .IsRequired();

            builder.Property(tr => tr.JobNoId)
                .HasMaxLength(100);

            builder.Property(tr => tr.FabricId)
                .IsRequired();

            builder.Property(tr => tr.JobNo)
                .IsRequired()
                .HasMaxLength(250);

            builder.Property(tr => tr.Brand)
                .HasMaxLength(250);

            builder.Property(tr => tr.EndUse)
                .HasMaxLength(250);

            builder.Property(tr => tr.Counts)
                .HasMaxLength(250);

            builder.Property(tr => tr.Dia)
                .HasMaxLength(250);

            builder.Property(tr => tr.Size)
                .HasMaxLength(250);

            builder.Property(tr => tr.BuyingOffice)
                .HasMaxLength(250);

            builder.Property(tr => tr.Lot)
                .HasMaxLength(250);

            builder.Property(tr => tr.Destination)
                .HasMaxLength(250);

            builder.Property(tr => tr.Others)
                .HasMaxLength(500);

            builder.Property(tr => tr.PrintType)
                .HasMaxLength(250);

            builder.Property(tr => tr.PrintColor)
                .HasMaxLength(250);

            builder.Property(tr => tr.FusingSpecification)
                .HasMaxLength(500);

            // Customer Details
            builder.Ignore(tr => tr.UserBioId);

            builder.Property(tr => tr.ContactPersonName)
                .HasMaxLength(200);

            builder.Property(tr => tr.Address)
                .HasMaxLength(500);

            builder.Property(tr => tr.FmName)
                .HasMaxLength(200);

            builder.Property(tr => tr.Email)
                .HasMaxLength(200);

            builder.Property(tr => tr.IsSampleReturn)
                .HasDefaultValue(false);

            builder.Property(tr => tr.GarmentCareValue)
                .HasMaxLength(500);

            // Relationships
            builder.HasOne(tr => tr.Division)
                .WithMany()
                .HasForeignKey(tr => tr.DivisionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(tr => tr.SampleType)
                .WithMany()
                .HasForeignKey(tr => tr.SampleTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(tr => tr.TestStandard)
                .WithMany()
                .HasForeignKey(tr => tr.TestStandardId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(tr => tr.Level)
                .WithMany()
                .HasForeignKey(tr => tr.LevelId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(tr => tr.WashCares)
                .WithMany();

            builder.HasMany(tr => tr.Tests)
                .WithMany();

            builder.HasMany(tr => tr.CustomerReviews)
                .WithMany();

            builder.HasMany(tr => tr.ColorFastnesses)
                .WithMany();
        }
    }
}