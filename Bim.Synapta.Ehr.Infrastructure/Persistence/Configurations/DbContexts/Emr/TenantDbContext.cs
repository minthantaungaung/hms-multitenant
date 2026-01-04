using Audit.EntityFramework;
using Bim.Synapta.Ehr.Domain.Entities;
using Bim.Synapta.Ehr.Domain.Entities.AppointmentInformations;
using Bim.Synapta.Ehr.Domain.Entities.ClinicalNotesInformation;
using Bim.Synapta.Ehr.Domain.Entities.DrugItems;
using Bim.Synapta.Ehr.Domain.Entities.Medications;
using Bim.Synapta.Ehr.Domain.Entities.OrgEntities;
using Bim.Synapta.Ehr.Domain.Entities.PatientAllergies;
using Bim.Synapta.Ehr.Domain.Entities.Patients_Visit_Infos;
using Bim.Synapta.Ehr.Domain.Entities.PrescriptionInformations;
using Bim.Synapta.Ehr.Domain.Entities.TemplateDataInformations;
using Bim.Synapta.Ehr.Domain.Entities.Templates;
using Bim.Synapta.Ehr.Domain.Entities.UnitMeasurement;
using Bim.Synapta.Ehr.Domain.Entities.Users;
using Bim.Synapta.Ehr.Domain.Entities.Vitals;
using Bim.Synapta.Ehr.Infrastructure.Persistence.Configurations.Audit;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Bim.Synapta.Ehr.Infrastructure.Persistence.Configurations.DbContexts.Emr
{
    public class TenantDbContext : AuditDbContext
    {
        public TenantDbContext(DbContextOptions<TenantDbContext> options) : base(options) { }

        public DbSet<AuditLog> AuditLogs { get; set; }

        #region Users
        public DbSet<UserMaster> Users { get; set; }
        public DbSet<UserTitleMaster> UserTitleMasters { get; set; }
        public DbSet<TitleMaster> TitleMasters { get; set; }
        // public DbSet<RoleMaster> RoleMasters { get; set; }
        // public DbSet<UserRoleMaster> UserRoleMasters { get; set; }
        // public DbSet<PermissionMaster> PermissionMasters { get; set; }
        // public DbSet<RolePermissionMaster> RolePermissionMasters { get; set; }
        #endregion

        #region Organization
        public DbSet<OrganizationMaster> OrganizationMasters { get; set; }
        public DbSet<FacilityMaster> FacilityMasters { get; set; }
        public DbSet<DepartmentMaster> DepartmentMasters { get; set; }
        public DbSet<WardMaster> WardMasters { get; set; }
        public DbSet<OPDRoomMaster> OPDRoomMasters { get; set; }
        public DbSet<StoreMaster> StoreMasters { get; set; }
        public DbSet<SpecialtyMaster> SpecialtyMasters { get; set; }
        public DbSet<OrgSpecialtyMaster> OrgSpecialtyMasters { get; set; }
        #endregion

        #region Location
        public DbSet<CountryMaster> CountryMasters { get; set; }
        public DbSet<StateMaster> StateMasters { get; set; }
        public DbSet<DistrictMaster> DistrictMasters { get; set; }
        public DbSet<TownshipMaster> TownshipMasters { get; set; }
        public DbSet<CityMaster> CityMasters { get; set; }
        #endregion

        #region Unit Measurement
        public DbSet<UnitMaster> UnitMasters { get; set; }
        public DbSet<UnitCategoryMaster> UnitCategoryMasters { get; set; }
        public DbSet<UnitConversionMaster> UnitConversionMasters { get; set; }
        #endregion

        #region Drugs
        public DbSet<DrugItemMaster> DrugItemMasters { get; set; }
        public DbSet<DrugCompositionMaster> DrugCompositionMasters { get; set; }
        public DbSet<DrugItemBatchMaster> DrugItemBatchMasters { get; set; }
        public DbSet<DrugGenericMaster> DrugGenericMasters { get; set; }
        public DbSet<DrugItemDescriptionMaster> DrugItemDescriptionMasters { get; set; }
        public DbSet<CimsMaster> CimsMasters { get; set; }
        #endregion

        #region Medications
        public DbSet<MedicationFrequencyMaster> MedicationFrequencyMasters { get; set; }
        public DbSet<MedicationRouteMaster> MedicationRouteMasters { get; set; }
        public DbSet<MedicationVariableDoseMaster> MedicationVariableDoseMasters { get; set; }
        #endregion

        #region Templates
        public DbSet<TemplateMaster> TemplateMasters { get; set; }
        public DbSet<TemplateSectionMaster> TemplateSectionMasters { get; set; }
        public DbSet<TemplateFieldMaster> TemplateFieldMasters { get; set; }
        public DbSet<TemplateValueMaster> TemplateValueMasters { get; set; }
        public DbSet<TemplateDataInformation> TemplateDataInformation { get; set; }
        public DbSet<TemplateSessionInformation> TemplateSessionInformation { get; set; }
        #endregion

        #region Patient & Visit Info
        public DbSet<PatientInformation> Patients { get; set; }
        public DbSet<VisitInformation> VisitInformations { get; set; }
        public DbSet<AddressInformation> AddressInformation { get; set; }
        public DbSet<ContactInformation> ContactInformation { get; set; }
        public DbSet<CardInformation> CardInformation { get; set; }
        public DbSet<MaritalStatusInformation> MaritalStatusInformation { get; set; }
        public DbSet<OccupationInformation> OccupationInformation { get; set; }
        public DbSet<RelationshipInformation> RelationshipInformation { get; set; }
        public DbSet<TitleInformation> TitleInformation { get; set; }
        #endregion

        #region Appointments
        public DbSet<AppointmentInformation> AppointmentInformation { get; set; }
        public DbSet<AppointmentStatusInformation> AppointmentStatusInformation { get; set; }
        public DbSet<ProviderInformation> ProviderInformation { get; set; }
        #endregion

        #region Prescriptions
        public DbSet<PrescriptionInformation> PrescriptionInformation { get; set; }
        public DbSet<PrescriptionDataInformation> PrescriptionDataInformation { get; set; }
        public DbSet<PrescriptionDoseInformation> PrescriptionDoseInformation { get; set; }
        public DbSet<PrescriptionExtensionInformation> PrescriptionExtensionInformation { get; set; }
        #endregion

        #region Clinical Notes
        public DbSet<ClinicalNoteInformation> ClinicalNoteInformation { get; set; }
        public DbSet<AttachmentDataInformation> AttachmentDataInformation { get; set; }
        public DbSet<ComplaintInformation> ComplaintInformation { get; set; }
        public DbSet<DiagnosisInformation> DiagnosisInformation { get; set; }
        public DbSet<ICDDiagnosisInformation> ICDDaignosisInformation { get; set; }
        public DbSet<DischargeSummaryInformation> DischargeSummaryInformation { get; set; }
        public DbSet<HandOverInformation> HandOverInformation { get; set; }
        public DbSet<NonDrugOrderInformation> NonDrugOrderInformation { get; set; }
        public DbSet<PatientAllergyInformation> PatientAllergyInformation { get; set; }
        public DbSet<VitalBasedScoreInformation> VitalBasedScoreInformation { get; set; }
        public DbSet<VitalSignDataInformation> VitalSignDataInformation { get; set; }
        #endregion

        #region PatientAllergies
        public DbSet<PatientAllergyMaster> PatientAllergyMasters { get; set; }
        public DbSet<PatientAllergyTypeMaster> PatientAllergyTypeMasters { get; set; }
        #endregion

        #region Vitals
        public DbSet<VitalSignMaster> VitalSignMasters { get; set; }
        public DbSet<VitalSignValueMaster> VitalSignValueMasters { get; set; }
        #endregion
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var provider = Database.ProviderName;

            
            ConfigureLocations(modelBuilder);

            ConfigureOrganizations(modelBuilder);

            ConfigureTemplates(modelBuilder);

            ConfigureUnits(modelBuilder);

            ConfigureVitals(modelBuilder);

            ConfigureDrugs(modelBuilder);

            ConfigureMedications(modelBuilder);

            ConfigureUsers(modelBuilder);

            ConfigurePatientVisit(modelBuilder);

            ConfigureAppointments(modelBuilder);

            ConfigurePrescriptions(modelBuilder);

            ConfigureClinicalNotes(modelBuilder);

            ConfigureDischargeSummaryInformation(modelBuilder);

            ConfigureHandOverInformation(modelBuilder);

            ConfigureNonDrugOrderInformation(modelBuilder);

            ConfigureVitalSignDataInformation(modelBuilder);

            ConfigureVitalBasedScoreInformation(modelBuilder);

            ConfigureReferralHistoryInformation(modelBuilder);

            ConfigureMedicationVariableDoseMaster(modelBuilder);

            ConfigurePrescriptionDoseInformation(modelBuilder);

            ConfigurePrescriptionExtensionInformation(modelBuilder);

            ConfigurePrescriptionInformation(modelBuilder);

            ConfigureTemplateSectionMaster(modelBuilder);

            ConfigureTemplateDataInformation(modelBuilder);

            ConfigureDiagnosisInformation(modelBuilder);
        }

        #region Configuration Methods

        private void ConfigureLocations(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CountryMaster>()
                .HasMany(c => c.StateMasters)
                .WithOne(s => s.CountryMaster)
                .HasForeignKey(s => s.CountryMasterId);

            modelBuilder.Entity<StateMaster>()
                .HasMany(s => s.CityMasters)
                .WithOne(c => c.StateMaster)
                .HasForeignKey(c => c.StateMasterId);

            modelBuilder.Entity<DistrictMaster>()
                .HasMany(d => d.CityMasters)
                .WithOne(c => c.DistrictMaster)
                .HasForeignKey(c => c.DistrictMasterId);

            modelBuilder.Entity<TownshipMaster>()
                .HasMany(t => t.CityMasters)
                .WithOne(c => c.TownshipMaster)
                .HasForeignKey(c => c.TownshipMasterId);
        }

        private void ConfigureOrganizations(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<OrganizationMaster>()
                .HasMany(o => o.FacilityMasters)
                .WithOne(f => f.OrganizationMaster)
                .HasForeignKey(f => f.OrganizationMasterId);

            modelBuilder.Entity<FacilityMaster>()
                .HasMany(f => f.WardMasters)
                .WithOne(w => w.FacilityMaster)
                .HasForeignKey(w => w.FacilityMasterId);
        }

        private void ConfigureTemplates(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TemplateMaster>()
                .HasMany(t => t.TemplateSectionMasters)
                .WithOne(s => s.TemplateMaster)
                .HasForeignKey(s => s.TemplateMasterId);

            modelBuilder.Entity<TemplateSectionMaster>()
                .HasMany(s => s.TemplateFieldMasters)
                .WithOne(f => f.TemplateSectionMaster)
                .HasForeignKey(f => f.TemplateSectionMasterId);

            modelBuilder.Entity<TemplateFieldMaster>()
                .HasMany(f => f.TemplateValueMasters)
                .WithOne(v => v.TemplateFieldMaster)
                .HasForeignKey(v => v.TemplateFieldMasterId);
        }

        private void ConfigureUnits(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UnitMaster>()
                .HasMany(u => u.UnitAConversionsMaster)
                .WithOne(c => c.UnitA)
                .HasForeignKey(c => c.UnitMaster_A_Id);

            modelBuilder.Entity<UnitMaster>()
                .HasMany(u => u.UnitBConversionsMaster)
                .WithOne(c => c.UnitB)
                .HasForeignKey(c => c.UnitMaster_B_Id);
        }

        private void ConfigureVitals(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<VitalSignMaster>()
                .HasMany(v => v.VitalSignValueMasters)
                .WithOne(vv => vv.VitalSignMaster)
                .HasForeignKey(vv => vv.VitalSignMasterId);
        }

        private void ConfigureDrugs(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DrugItemMaster>()
                .HasMany(d => d.DrugItemBatchMasters)
                .WithOne(b => b.DrugItemMaster)
                .HasForeignKey(b => b.DrugItemMasterId);

            modelBuilder.Entity<DrugItemMaster>()
                .HasMany(d => d.DrugCompositionMasters)
                .WithOne(c => c.DrugItemMaster)
                .HasForeignKey(c => c.DrugItemMasterId);
        }

        private void ConfigureMedications(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MedicationFrequencyMaster>()
                .HasIndex(m => m.Symbol)
                .IsUnique();
        }

        private void ConfigureUsers(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserMaster>()
                .HasIndex(u => u.UserName)
                .IsUnique();

            modelBuilder.Entity<UserMaster>()
                .HasIndex(u => u.Email)
                .IsUnique();
        }

        private void ConfigurePatientVisit(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AddressInformation>()
                .HasOne(a => a.Patient)
                .WithMany(p => p.AddressInformation)
                .HasForeignKey(a => a.PatientId)
                .IsRequired(false);
        }

        private void ConfigureAppointments(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AppointmentInformation>(entity =>
            {
                // PatientInformation (many-to-one)
                entity.HasOne(e => e.PatientInformation)
                    .WithMany(p => p.AppointmentInformation)
                    .HasForeignKey(e => e.PatientInformationId);

                // TitleMaster (many-to-one)
                entity.HasOne(e => e.TitleMaster)
                    .WithMany(t => t.AppointmentInformation)
                    .HasForeignKey(e => e.TitleMasterId);

                // Provider (many-to-one)
                entity.HasOne(e => e.Provider)
                    .WithMany(u => u.ProviderAppointmentInformation)
                    .HasForeignKey(e => e.ProviderId);

                // ReferFrom (many-to-one)
                entity.HasOne(e => e.ReferFrom)
                    .WithMany(u => u.ReferFromAppointmentInformation)
                    .HasForeignKey(e => e.ReferFromId);

                // AppointmentStatusInformation (one-to-many)
                entity.HasMany(e => e.AppointmentStatusInformation)
                    .WithOne(s => s.AppointmentInformation)
                    .HasForeignKey(s => s.AppointmentInformationId);
            });
        }

        private void ConfigurePrescriptions(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PrescriptionInformation>()
                .HasMany(p => p.PrescriptionDataInformation)
                .WithOne(d => d.PrescriptionInformation)
                .HasForeignKey(d => d.PrescriptionInformationId);
        }

        private void ConfigureClinicalNotes(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ClinicalNoteInformation>()
                .Property(c => c.Codes)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
                    v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions)null));
        }
        
        private void ConfigureDischargeSummaryInformation(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DischargeSummaryInformation>(entity =>
            {
                // VisitInformation (many-to-one)
                entity.HasOne(e => e.VisitInformation)
                    .WithMany()
                    .HasForeignKey(e => e.VisitInformationId);
                //.OnDelete(DeleteBehavior.Restrict);

                // JuniorDoctor (many-to-one)
                entity.HasOne(e => e.JuniorDoctor)
                    .WithMany()
                    .HasForeignKey(e => e.JuniorDoctorId);
                //.OnDelete(DeleteBehavior.Restrict);

                // SignatoryDoctor (many-to-one)
                entity.HasOne(e => e.SignatoryDoctor)
                    .WithMany()
                    .HasForeignKey(e => e.SignatoryDoctorId);
                //.OnDelete(DeleteBehavior.Restrict);

                // StatusMaster (one-to-many)
                entity.HasMany(e => e.StatusMaster)
                    .WithOne(s => s.DischargeSummaryInformation)
                    .HasForeignKey(s => s.DischargeSummaryInformationId);
                //.OnDelete(DeleteBehavior.Cascade);
            });
        }
        
        private void ConfigureHandOverInformation(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<HandOverInformation>(entity =>
            {
                // VisitInformation (many-to-one)
                entity.HasOne(e => e.VisitInformation)
                    .WithMany()
                    .HasForeignKey(e => e.VisitInformationId);
                //.OnDelete(DeleteBehavior.Restrict);

                // GivenBy (many-to-one)
                entity.HasOne(e => e.GivenBy)
                    .WithMany(u => u.GivenByHandOverInformation)
                    .HasForeignKey(e => e.GivenById);
                //.OnDelete(DeleteBehavior.Restrict);

                // ReceivedBy (many-to-one)
                entity.HasOne(e => e.ReceivedBy)
                    .WithMany(u => u.ReceivedByHandOverInformation)
                    .HasForeignKey(e => e.ReceivedById);
                //.OnDelete(DeleteBehavior.Restrict);
            });
        }
        
        private void ConfigureNonDrugOrderInformation(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<NonDrugOrderInformation>(entity =>
            {
                // VisitInformation (many-to-one)
                entity.HasOne(e => e.VisitInformation)
                    .WithMany()
                    .HasForeignKey(e => e.VisitInformationId);
                //.OnDelete(DeleteBehavior.Restrict);

                // OrderedBy (many-to-one)
                entity.HasOne(e => e.OrderedBy)
                    .WithMany(u => u.OrderedByByNonDrugOrderInformation)
                    .HasForeignKey(e => e.OrderedById);
                //.OnDelete(DeleteBehavior.Restrict);

                // RespondedBy (many-to-one)
                entity.HasOne(e => e.RespondedBy)
                    .WithMany(u => u.RespondedByNonDrugOrderInformation)
                    .HasForeignKey(e => e.RespondedById);
                //.OnDelete(DeleteBehavior.Restrict);
            });
        }
        
        private void ConfigureVitalSignDataInformation(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<VitalSignDataInformation>(entity =>
            {
                // VisitInformation (many-to-one)
                entity.HasOne(e => e.VisitInformation)
                    .WithMany()
                    .HasForeignKey(e => e.VisitInformationId);

                // VitalSignValueMaster (many-to-one)
                entity.HasOne(e => e.ValueItem)
                    .WithMany()
                    .HasForeignKey(e => e.VitalSignValueMasterId);

                // VitalSignMaster (many-to-one)
                entity.HasOne(e => e.VitalSign)
                    .WithMany()
                    .HasForeignKey(e => e.VitalSignMasterId);

                // UnitMaster (many-to-one)
                entity.HasOne(e => e.VitalSignUnit)
                    .WithMany()
                    .HasForeignKey(e => e.UnitMasterId);
            });
        }
        
        private void ConfigureVitalBasedScoreInformation(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<VitalBasedScoreInformation>(entity =>
            {
                // VisitInformation (many-to-one)
                entity.HasOne(e => e.VisitInformation)
                    .WithMany()
                    .HasForeignKey(e => e.VisitInformationId);
            });
        }
        
        private void ConfigureReferralHistoryInformation(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ReferralHistoryInformation>(entity =>
            {
                // VisitInformation (many-to-one)
                entity.HasOne(e => e.VisitInformation)
                    .WithMany()
                    .HasForeignKey(e => e.VisitInformationId);

                // ReferFrom (many-to-one)
                entity.HasOne(e => e.ReferFrom)
                    .WithMany(u => u.ReferFromHistoryInformation)
                    .HasForeignKey(e => e.ReferFromId);

                // ReferTo (many-to-one)
                entity.HasOne(e => e.ReferTo)
                    .WithMany(u => u.ReferToHistoryInformation)
                    .HasForeignKey(e => e.ReferToId);

                // ReferralStatuses (one-to-many)
                entity.HasMany(e => e.ReferralStatuses)
                    .WithOne(s => s.ReferralHistoryInformation)
                    .HasForeignKey(s => s.ReferralHistoryInformationId);
            });
        }
        
        private void ConfigureMedicationVariableDoseMaster(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MedicationVariableDoseMaster>(entity =>
            {
                // DoseUnitMaster (many-to-one)
                entity.HasOne(e => e.DoseUnitMaster)
                    .WithMany() // no navigation property in UnitMaster
                    .HasForeignKey(e => e.DoseUnitMasterId)
                    .OnDelete(DeleteBehavior.Restrict);

                // FlowRateUnitMaster (many-to-one)
                entity.HasOne(e => e.FlowRateUnitMaster)
                    .WithMany() // no navigation property in UnitMaster
                    .HasForeignKey(e => e.FlowRateUnitMasterId)
                    .OnDelete(DeleteBehavior.Restrict);

                // PrescriptionDataInformation (one-to-many)
                entity.HasMany(e => e.PrescriptionDataInformation)
                    .WithOne(p => p.MedicationVariableDoseMaster)
                    .HasForeignKey(p => p.MedicationVariableDoseMasterId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

        }
        
        private void ConfigurePrescriptionDoseInformation(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PrescriptionDoseInformation>(entity =>
            {
                // PrescriptionDataInformation (many-to-one)
                entity.HasOne(e => e.PrescriptionDataInformation)
                    .WithMany(p => p.PrescriptionDoseInformation)
                    .HasForeignKey(e => e.PrescriptionDataInformationId);

                // DoseUnit (many-to-one)
                entity.HasOne(e => e.DoseUnit)
                    .WithMany(u => u.DosePrescriptionDoseInformation)
                    .HasForeignKey(e => e.DoseUnitMasterId);

                // FlowRateUnit (many-to-one)
                entity.HasOne(e => e.FlowRateUnit)
                    .WithMany(u => u.FlowRatePrescriptionDoseInformation)
                    .HasForeignKey(e => e.FlowRateUnitMasterId);

                // WithinDurationUnit (many-to-one)
                entity.HasOne(e => e.WithinDurationUnit)
                    .WithMany(u => u.WithinDurationPrescriptionDoseInformation)
                    .HasForeignKey(e => e.WithinDurationUnitMasterId);
            });
        }
        
        private void ConfigurePrescriptionExtensionInformation(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PrescriptionExtensionInformation>(entity =>
            {
                // Prescription (many-to-one)
                entity.HasOne(e => e.PrescriptionInformation)
                    .WithMany(p => p.PrescriptionExtensions)
                    .HasForeignKey(e => e.PrescriptionInformationId);

                // AddDurationUnit (many-to-one)
                entity.HasOne(e => e.AddDurationUnit)
                    .WithMany(u => u.PrescriptionExtensionInformations)
                    .HasForeignKey(e => e.AddDurationUnitMasterId);
            });
        }
        
        private void ConfigurePrescriptionInformation(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PrescriptionInformation>(entity =>
            {
                // VisitInformation (many-to-one)
                entity.HasOne(e => e.VisitInformation)
                    .WithMany(v => v.PrescriptionInformation)
                    .HasForeignKey(e => e.VisitInformationId);

                // DrugItemMaster (many-to-one)
                entity.HasOne(e => e.DrugItemMaster)
                    .WithMany(d => d.PrescriptionInformation)
                    .HasForeignKey(e => e.DrugItemMasterId);

                // PrescriptionDataInformation (one-to-many)
                entity.HasMany(e => e.PrescriptionDataInformation)
                    .WithOne(p => p.PrescriptionInformation)
                    .HasForeignKey(p => p.PrescriptionInformationId);

                // PriorItems
                entity.HasMany(pi => pi.PriorItems)
                    .WithMany()
                    .UsingEntity<Dictionary<string, object>>(
                        "PrescriptionPriorItems",
                        j => j.HasOne<PrescriptionInformation>()
                              .WithMany()
                              .HasForeignKey("PriorItemId"),
                        j => j.HasOne<PrescriptionInformation>()
                              .WithMany()
                              .HasForeignKey("PrescriptionId")
                    );

                // SubsequentItems
                entity.HasMany(pi => pi.SubsequentItems)
                    .WithMany()
                    .UsingEntity<Dictionary<string, object>>(
                        "PrescriptionSubsequentItems",
                        j => j.HasOne<PrescriptionInformation>()
                              .WithMany()
                              .HasForeignKey("SubsequentItemId"),
                        j => j.HasOne<PrescriptionInformation>()
                              .WithMany()
                              .HasForeignKey("PrescriptionId")
                    );

                // LinkedItems
                entity.HasMany(pi => pi.LinkedItems)
                    .WithMany()
                    .UsingEntity<Dictionary<string, object>>(
                        "PrescriptionLinkedItems",
                        j => j.HasOne<PrescriptionInformation>()
                              .WithMany()
                              .HasForeignKey("LinkedItemId"),
                        j => j.HasOne<PrescriptionInformation>()
                              .WithMany()
                              .HasForeignKey("PrescriptionId")
                    );
            });
        }
        
        private void ConfigureTemplateSectionMaster(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TemplateSectionMaster>()
                .HasOne(c => c.Parent)
                .WithMany(c => c.Childerens)
                .HasForeignKey(c => c.ParentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TemplateSectionMaster>()
               .HasMany(cm => cm.TemplateFieldMasters)
               .WithOne(c => c.TemplateSectionMaster)
               .HasForeignKey(st => st.TemplateSectionMasterId);
        }
        
        private void ConfigureTemplateDataInformation(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TemplateDataInformation>(entity =>
            {
                // PatientInformation (many-to-one)
                entity.HasOne(e => e.PatientInformation)
                    .WithMany(p => p.TemplateDataInformation)
                    .HasForeignKey(e => e.PatientInformationId);

                // VisitInformation (many-to-one)
                entity.HasOne(e => e.VisitInformation)
                    .WithMany(v => v.TemplateDataInformation)
                    .HasForeignKey(e => e.VisitInformationId);

                // TemplateMaster (many-to-one)
                entity.HasOne(e => e.TemplateMaster)
                    .WithMany(t => t.TemplateDataInformation)
                    .HasForeignKey(e => e.TemplateMasterId);

                // TemplateSessionInformation (many-to-one)
                entity.HasOne(e => e.TemplateSessionInformation)
                    .WithMany(ts => ts.TemplateDataInformation)
                    .HasForeignKey(e => e.TemplateSessionInformationId);

                // TemplateSectionMaster (many-to-one)
                entity.HasOne(e => e.TemplateSectionMaster)
                    .WithMany(ts => ts.TemplateDataInformation)
                    .HasForeignKey(e => e.TemplateSectionMasterId);

                // TemplateFieldMaster (many-to-one)
                entity.HasOne(e => e.TemplateFieldMaster)
                    .WithMany(tf => tf.TemplateDataInformation)
                    .HasForeignKey(e => e.TemplateFieldMasterId);

                // TemplateValueMaster (many-to-one)
                entity.HasOne(e => e.TemplateValueMaster)
                    .WithMany(tv => tv.TemplateDataInformation)
                    .HasForeignKey(e => e.TemplateValueMasterId);
            });
        }
        
        private void ConfigureDiagnosisInformation(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DiagnosisInformation>(entity =>
            {
                // VisitInformation (nullable FK)
                entity.HasOne(e => e.VisitInformation)
                    .WithMany()
                    .HasForeignKey(e => e.VisitInformationId);
                //.OnDelete(DeleteBehavior.Restrict);

                // ICDDiagnosisInformation (one-to-many)
                entity.HasMany(e => e.ICDDiagnosisInformation)
                    .WithOne(d => d.DiagnosisInformation)
                    .HasForeignKey(d => d.DiagnosisInformationId);
                //.OnDelete(DeleteBehavior.Cascade);
            });
        }
        
        private void Configure(ModelBuilder modelBuilder)
        {
           
        }

        #endregion
    }
}
