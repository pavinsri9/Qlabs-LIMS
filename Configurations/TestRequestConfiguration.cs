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

            builder.HasIndex(tr => tr.BarCode);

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

            builder.HasIndex(tr => tr.JobNo);


            builder.Property(tr => tr.EndUse)
                .HasMaxLength(250);

            builder.Property(tr => tr.Counts)
                .HasMaxLength(250);

            builder.Property(tr => tr.Dia)
                .HasMaxLength(250);

            builder.Property(tr => tr.DcNo)
                .HasMaxLength(250);

            builder.Property(tr => tr.Size)
                .HasMaxLength(250);


            builder.Property(tr => tr.Lot)
                .HasMaxLength(250);

            builder.Property(tr => tr.Destination)
                .HasMaxLength(250);

            builder.Property(tr => tr.Others)
                .HasMaxLength(500);

            builder.Property(tr => tr.PrintColor)
                .HasMaxLength(250);

            builder.Property(tr => tr.SampleColor)
                .HasMaxLength(500);

            builder.Property(tr => tr.WashLaunderingTemperature)
                .HasMaxLength(100);

            builder.Property(tr => tr.FusingTemperature)
                .HasMaxLength(100);

            builder.Property(tr => tr.FusingDuration)
                .HasMaxLength(100);

            builder.Property(tr => tr.FusingPressure)
                .HasMaxLength(100);

            builder.Property(tr => tr.FusingMachineNo)
                .HasMaxLength(100);

            // Customer Details
            builder.Ignore(tr => tr.UserBioId);

            builder.Property(tr => tr.ContactPersonName)
                .HasMaxLength(200);

            builder.Property(tr => tr.FmName)
                .HasMaxLength(200);

            builder.Property(tr => tr.Email)
                .HasMaxLength(200);

            builder.Property(tr => tr.IsSampleReturn)
                .HasDefaultValue(false);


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

            builder.HasOne(tr => tr.TestStage)
                .WithMany()
                .HasForeignKey(tr => tr.TestStageId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(tr => tr.PrintTypeNav)
                .WithMany()
                .HasForeignKey(tr => tr.PrintTypeId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(tr => tr.ColorClassification)
                .WithMany()
                .HasForeignKey(tr => tr.ColorClassificationId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(tr => tr.ReferenceTestRequest)
                .WithMany()
                .HasForeignKey(tr => tr.ReferenceTestRequestId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasMany(tr => tr.WashCares)
                .WithMany();

            builder.HasMany(tr => tr.Tests)
                .WithMany();

            builder.HasMany(tr => tr.CustomerReviews)
                .WithMany();
        }
    }
}