using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ERP_Model.Models;

public partial class ErpsystemDbContext : DbContext
{
    public ErpsystemDbContext()
    {
    }

    public ErpsystemDbContext(DbContextOptions<ErpsystemDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AspNetRole> AspNetRoles { get; set; }

    public virtual DbSet<AspNetRoleClaim> AspNetRoleClaims { get; set; }

    public virtual DbSet<AspNetUser> AspNetUsers { get; set; }

    public virtual DbSet<AspNetUserClaim> AspNetUserClaims { get; set; }

    public virtual DbSet<AspNetUserLogin> AspNetUserLogins { get; set; }

    public virtual DbSet<AspNetUserToken> AspNetUserTokens { get; set; }

    public virtual DbSet<TblCenterDetail> TblCenterDetails { get; set; }

    public virtual DbSet<TblCity> TblCities { get; set; }

    public virtual DbSet<TblDesignation> TblDesignations { get; set; }

    public virtual DbSet<TblEmployeeDetail> TblEmployeeDetails { get; set; }

    public virtual DbSet<TblExamLevel> TblExamLevels { get; set; }

    public virtual DbSet<TblFeeMode> TblFeeModes { get; set; }

    public virtual DbSet<TblGender> TblGenders { get; set; }

    public virtual DbSet<TblLeadSource> TblLeadSources { get; set; }

    public virtual DbSet<TblLocation> TblLocations { get; set; }

    public virtual DbSet<TblOwnerDetail> TblOwnerDetails { get; set; }

    public virtual DbSet<TblQualification> TblQualifications { get; set; }

    public virtual DbSet<TblSpecialization> TblSpecializations { get; set; }

    public virtual DbSet<TblState> TblStates { get; set; }

    public virtual DbSet<TblStudentDetail> TblStudentDetails { get; set; }

    public virtual DbSet<TblStudentDetails1> TblStudentDetails1s { get; set; }

    public virtual DbSet<TblStudentPaymentDetail> TblStudentPaymentDetails { get; set; }

    public virtual DbSet<TblStudentQualification> TblStudentQualifications { get; set; }

    public virtual DbSet<TblStudentRegistrationDetail> TblStudentRegistrationDetails { get; set; }

    public virtual DbSet<TblTechnology> TblTechnologies { get; set; }

    public virtual DbSet<TblTopicContent> TblTopicContents { get; set; }

    public virtual DbSet<TblTrainingCourse> TblTrainingCourses { get; set; }

    public virtual DbSet<TblTrainingCourseFee> TblTrainingCourseFees { get; set; }

    public virtual DbSet<TblTrainingCourseModule> TblTrainingCourseModules { get; set; }

    public virtual DbSet<TblTrainingCourseTopic> TblTrainingCourseTopics { get; set; }

    public virtual DbSet<TblTrainingModule> TblTrainingModules { get; set; }

    public virtual DbSet<TblTrainingModuleTopic> TblTrainingModuleTopics { get; set; }

    public virtual DbSet<TblTrainingTopic> TblTrainingTopics { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=SHIVAM-TIKONE\\SQLEXPRESS;Database=ERPSystemDB;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AspNetRole>(entity =>
        {
            entity.HasIndex(e => e.NormalizedName, "RoleNameIndex")
                .IsUnique()
                .HasFilter("([NormalizedName] IS NOT NULL)");

            entity.Property(e => e.Name).HasMaxLength(256);
            entity.Property(e => e.NormalizedName).HasMaxLength(256);
        });

        modelBuilder.Entity<AspNetRoleClaim>(entity =>
        {
            entity.HasIndex(e => e.RoleId, "IX_AspNetRoleClaims_RoleId");

            entity.HasOne(d => d.Role).WithMany(p => p.AspNetRoleClaims).HasForeignKey(d => d.RoleId);
        });

        modelBuilder.Entity<AspNetUser>(entity =>
        {
            entity.HasIndex(e => e.NormalizedEmail, "EmailIndex");

            entity.HasIndex(e => e.NormalizedUserName, "UserNameIndex")
                .IsUnique()
                .HasFilter("([NormalizedUserName] IS NOT NULL)");

            entity.Property(e => e.Email).HasMaxLength(256);
            entity.Property(e => e.NormalizedEmail).HasMaxLength(256);
            entity.Property(e => e.NormalizedUserName).HasMaxLength(256);
            entity.Property(e => e.UserName).HasMaxLength(256);

            entity.HasMany(d => d.Roles).WithMany(p => p.Users)
                .UsingEntity<Dictionary<string, object>>(
                    "AspNetUserRole",
                    r => r.HasOne<AspNetRole>().WithMany().HasForeignKey("RoleId"),
                    l => l.HasOne<AspNetUser>().WithMany().HasForeignKey("UserId"),
                    j =>
                    {
                        j.HasKey("UserId", "RoleId");
                        j.ToTable("AspNetUserRoles");
                        j.HasIndex(new[] { "RoleId" }, "IX_AspNetUserRoles_RoleId");
                    });
        });

        modelBuilder.Entity<AspNetUserClaim>(entity =>
        {
            entity.HasIndex(e => e.UserId, "IX_AspNetUserClaims_UserId");

            entity.HasOne(d => d.User).WithMany(p => p.AspNetUserClaims).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<AspNetUserLogin>(entity =>
        {
            entity.HasKey(e => new { e.LoginProvider, e.ProviderKey });

            entity.HasIndex(e => e.UserId, "IX_AspNetUserLogins_UserId");

            entity.HasOne(d => d.User).WithMany(p => p.AspNetUserLogins).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<AspNetUserToken>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.LoginProvider, e.Name });

            entity.HasOne(d => d.User).WithMany(p => p.AspNetUserTokens).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<TblCenterDetail>(entity =>
        {
            entity.HasKey(e => e.CenterId).HasName("PK__TblCente__398FC7F72CBA95CF");

            entity.HasIndex(e => e.GstNumber, "UQ__TblCente__425E5E05830B6F86").IsUnique();

            entity.HasIndex(e => e.CenterCode, "UQ__TblCente__55D5E3C6BD29DCBD").IsUnique();

            entity.HasIndex(e => e.CompanyName, "UQ__TblCente__9BCE05DC0378C7D4").IsUnique();

            entity.HasIndex(e => e.CenterName, "UQ__TblCente__CF9331679B55662A").IsUnique();

            entity.Property(e => e.Address)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.CenterCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.CenterName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.CenterType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CompanyName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.ContactNumber)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.EmailAddress)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Flag).HasDefaultValue(0);
            entity.Property(e => e.GstNumber)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Password)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TblCity>(entity =>
        {
            entity.HasKey(e => e.CityId).HasName("PK__TblCitie__F2D21B76F00B48B7");

            entity.HasIndex(e => e.CityName, "UQ__TblCitie__886159E5CFD74833").IsUnique();

            entity.Property(e => e.CityName)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.State).WithMany(p => p.TblCities)
                .HasForeignKey(d => d.StateId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TblCities__State__5CD6CB2B");
        });

        modelBuilder.Entity<TblDesignation>(entity =>
        {
            entity.HasKey(e => e.DesignationId).HasName("PK__TblDesig__BABD60DEF4F6BDE9");

            entity.HasIndex(e => e.DesignationName, "UQ__TblDesig__372CDC23A46CD8E1").IsUnique();

            entity.Property(e => e.DesignationName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TblEmployeeDetail>(entity =>
        {
            entity.HasKey(e => e.EmployeeId).HasName("PK__TblEmplo__7AD04F11A079280F");

            entity.ToTable("TblEmployee_Details");

            entity.HasIndex(e => e.EmployeeCode, "UQ__TblEmplo__1F6425489DD76555").IsUnique();

            entity.HasIndex(e => e.FirstName, "UQ__TblEmplo__B31331C9019D3A22").IsUnique();

            entity.Property(e => e.EmailAddress)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.EmployeeCode)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FirstName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Id).HasMaxLength(450);
            entity.Property(e => e.LastName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LocalAddress)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.MiddleName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.MobileNumber)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Password)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.PermanentAddress)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Photo)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.Center).WithMany(p => p.TblEmployeeDetails)
                .HasForeignKey(d => d.CenterId)
                .HasConstraintName("FK_tblEmployee_Details_Center");

            entity.HasOne(d => d.Designation).WithMany(p => p.TblEmployeeDetails)
                .HasForeignKey(d => d.DesignationId)
                .HasConstraintName("FK_tblEmployee_Details_Designation");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.TblEmployeeDetails)
                .HasForeignKey(d => d.Id)
                .HasConstraintName("Fk_asp_net_Users_2");

            entity.HasOne(d => d.Location).WithMany(p => p.TblEmployeeDetails)
                .HasForeignKey(d => d.LocationId)
                .HasConstraintName("FK_tblEmployee_Details_Location");
        });

        modelBuilder.Entity<TblExamLevel>(entity =>
        {
            entity.HasKey(e => e.LevelId).HasName("PK__TblExamL__09F03C26CCE57924");

            entity.HasIndex(e => e.LevelName, "UQ__TblExamL__9EF3BE7B831226C6").IsUnique();

            entity.Property(e => e.LevelName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TblFeeMode>(entity =>
        {
            entity.HasKey(e => e.FeeModeId).HasName("PK__TblFeeMo__F9A876EA46419177");

            entity.HasIndex(e => e.FeeModeName, "UQ__TblFeeMo__C88EA74AECF8C5B2").IsUnique();

            entity.Property(e => e.FeeModeName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TblGender>(entity =>
        {
            entity.HasKey(e => e.GenderId).HasName("PK__TblGende__4E24E9F7B46DFD02");

            entity.HasIndex(e => e.GenderName, "UQ__TblGende__F7C1771539CCB21C").IsUnique();

            entity.Property(e => e.GenderName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TblLeadSource>(entity =>
        {
            entity.HasKey(e => e.SourceId).HasName("PK__TblLeadS__16E019191A6C5B25");

            entity.HasIndex(e => e.SourceName, "UQ__TblLeadS__3C28DC17CC22F361").IsUnique();

            entity.Property(e => e.SourceName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TblLocation>(entity =>
        {
            entity.HasKey(e => e.LocationId).HasName("PK__TblLocat__E7FEA49717E8D6D3");

            entity.HasIndex(e => e.LocationName, "UQ__TblLocat__F946BB842DDCA95B").IsUnique();

            entity.Property(e => e.LocationName)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.City).WithMany(p => p.TblLocations)
                .HasForeignKey(d => d.CityId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TblLocati__CityI__619B8048");
        });

        modelBuilder.Entity<TblOwnerDetail>(entity =>
        {
            entity.HasKey(e => e.OwnerId).HasName("PK__TblOwner__819385B8A8752D24");

            entity.HasIndex(e => e.OwnerName, "UQ__TblOwner__E7ACDA4FB2F4B1A2").IsUnique();

            entity.Property(e => e.Address)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.EmailAddress)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Flag).HasDefaultValue(0);
            entity.Property(e => e.MobileNumber)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.OwnerName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Photo)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.Center).WithMany(p => p.TblOwnerDetails)
                .HasForeignKey(d => d.CenterId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TblOwnerD__Cente__282DF8C2");

            entity.HasOne(d => d.City).WithMany(p => p.TblOwnerDetails)
                .HasForeignKey(d => d.CityId)
                .HasConstraintName("FK__TblOwnerD__CityI__2A164134");

            entity.HasOne(d => d.Specialization).WithMany(p => p.TblOwnerDetails)
                .HasForeignKey(d => d.SpecializationId)
                .HasConstraintName("FK__TblOwnerD__Speci__29221CFB");
        });

        modelBuilder.Entity<TblQualification>(entity =>
        {
            entity.HasKey(e => e.QualificationId).HasName("PK__TblQuali__C95C12AAFE65A055");

            entity.HasIndex(e => e.QualificationName, "UQ__TblQuali__49C0FCDBEAE7653A").IsUnique();

            entity.Property(e => e.QualificationName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TblSpecialization>(entity =>
        {
            entity.HasKey(e => e.SpecializationId).HasName("PK__TblSpeci__5809D86FDC2427C9");

            entity.HasIndex(e => e.SpecializationName, "UQ__TblSpeci__08A8EB9E038906D1").IsUnique();

            entity.Property(e => e.SpecializationName)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.Qualification).WithMany(p => p.TblSpecializations)
                .HasForeignKey(d => d.QualificationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TblSpecia__Quali__5441852A");
        });

        modelBuilder.Entity<TblState>(entity =>
        {
            entity.HasKey(e => e.StateId).HasName("PK__TblState__C3BA3B3A0ABC90F0");

            entity.HasIndex(e => e.StateName, "UQ__TblState__55476315A358CBBF").IsUnique();

            entity.Property(e => e.StateName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TblStudentDetail>(entity =>
        {
            entity.HasKey(e => e.StudentId).HasName("PK__TblStude__32C52B99D1D1E9B0");

            entity.ToTable("TblStudent_Details");

            entity.HasIndex(e => e.StudentCode, "UQ__TblStude__1FC88604ED3BAFC0").IsUnique();

            entity.Property(e => e.AlternativeNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.BirthDate).HasColumnName("birth_date");
            entity.Property(e => e.EmailAddress)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.FirstName)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Id).HasMaxLength(450);
            entity.Property(e => e.LastName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LocalAddress)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.MiddleName).IsUnicode(false);
            entity.Property(e => e.MobileNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Password)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.PermanentAddress)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Photo)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Status)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("valid");
            entity.Property(e => e.StudentCode)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.Center).WithMany(p => p.TblStudentDetails)
                .HasForeignKey(d => d.CenterId)
                .HasConstraintName("FK_tblStudent_details_Center");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.TblStudentDetails)
                .HasForeignKey(d => d.Id)
                .HasConstraintName("Fk_asp_net_Users");

            entity.HasOne(d => d.Location).WithMany(p => p.TblStudentDetails)
                .HasForeignKey(d => d.LocationId)
                .HasConstraintName("FK_tblStudent_details_Location");
        });

        modelBuilder.Entity<TblStudentDetails1>(entity =>
        {
            entity.HasKey(e => e.StudentId).HasName("PK__TblStude__32C52B99920CC161");

            entity.ToTable("TblStudent_Details1");

            entity.HasIndex(e => e.StudentCode, "UQ__TblStude__1FC88604089D83C0").IsUnique();

            entity.Property(e => e.AlternativeNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.BirthDate).HasColumnName("birth_date");
            entity.Property(e => e.EmailAddress)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.FirstName)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.LastName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LocalAddress)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.MiddleName).IsUnicode(false);
            entity.Property(e => e.MobileNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Password)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.PermanentAddress)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Photo)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Status)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("valid");
            entity.Property(e => e.StudentCode)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.Center).WithMany(p => p.TblStudentDetails1s)
                .HasForeignKey(d => d.CenterId)
                .HasConstraintName("FK_tblStudent_details_Center1");

            entity.HasOne(d => d.Location).WithMany(p => p.TblStudentDetails1s)
                .HasForeignKey(d => d.LocationId)
                .HasConstraintName("FK_tblStudent_details_Location1");
        });

        modelBuilder.Entity<TblStudentPaymentDetail>(entity =>
        {
            entity.HasKey(e => e.PaymentId).HasName("PK__TblStude__9B556A38DB9754BC");

            entity.ToTable("TblStudent_Payment_Details");

            entity.Property(e => e.Description)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.PaymentFor)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.PaymentMode)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Status)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("valid");

            entity.HasOne(d => d.Employee).WithMany(p => p.TblStudentPaymentDetails)
                .HasForeignKey(d => d.EmployeeId)
                .HasConstraintName("FK_EmployeeDetails");

            entity.HasOne(d => d.Registration).WithMany(p => p.TblStudentPaymentDetails)
                .HasForeignKey(d => d.RegistrationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentRegistration");
        });

        modelBuilder.Entity<TblStudentQualification>(entity =>
        {
            entity.HasKey(e => e.StudentQualificationId).HasName("PK__TblStude__5791B9F6CCE97184");

            entity.ToTable("TblStudent_Qualifications");

            entity.Property(e => e.Medium)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("medium");
            entity.Property(e => e.Status)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("valid");
            entity.Property(e => e.University)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.Specialization).WithMany(p => p.TblStudentQualifications)
                .HasForeignKey(d => d.SpecializationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentQualifications_Specializations");

            entity.HasOne(d => d.Student).WithMany(p => p.TblStudentQualifications)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentQualifications_Student");
        });

        modelBuilder.Entity<TblStudentRegistrationDetail>(entity =>
        {
            entity.HasKey(e => e.RegistrationId).HasName("PK__TblStude__6EF58810CE61A9F3");

            entity.ToTable("TblStudent_Registration_Details");

            entity.HasIndex(e => e.RegistrationCode, "UQ__TblStude__A94D9FEDB76CB66B").IsUnique();

            entity.Property(e => e.CurrentStatus)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.DiscountReason)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.RegistrationCode)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Status)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("valid")
                .HasColumnName("status");

            entity.HasOne(d => d.CourseFee).WithMany(p => p.TblStudentRegistrationDetails)
                .HasForeignKey(d => d.CourseFeeId)
                .HasConstraintName("FK__TblStuden__Cours__7849DB76");

            entity.HasOne(d => d.Course).WithMany(p => p.TblStudentRegistrationDetails)
                .HasForeignKey(d => d.CourseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TblStuden__Cours__7755B73D");

            entity.HasOne(d => d.Employee).WithMany(p => p.TblStudentRegistrationDetails)
                .HasForeignKey(d => d.EmployeeId)
                .HasConstraintName("FK__TblStuden__Emplo__793DFFAF");

            entity.HasOne(d => d.Student).WithMany(p => p.TblStudentRegistrationDetails)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TblStuden__Stude__76619304");
        });

        modelBuilder.Entity<TblTechnology>(entity =>
        {
            entity.HasKey(e => e.TechnologyId).HasName("PK__TblTechn__70570158C8339585");

            entity.HasIndex(e => e.TechnologyName, "UQ__TblTechn__4F35BC770F769D44").IsUnique();

            entity.Property(e => e.TechnologyName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TblTopicContent>(entity =>
        {
            entity.HasKey(e => e.ContentId).HasName("PK__TblTopic__2907A81E76FA48BD");

            entity.Property(e => e.ContentName)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.Topic).WithMany(p => p.TblTopicContents)
                .HasForeignKey(d => d.TopicId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TblTopicC__Topic__09A971A2");
        });

        modelBuilder.Entity<TblTrainingCourse>(entity =>
        {
            entity.HasKey(e => e.CourseId).HasName("PK__TblTrain__C92D71A70C19CF0A");

            entity.HasIndex(e => e.CourseName, "UQ__TblTrain__9526E2776DD55A96").IsUnique();

            entity.Property(e => e.CourseCode)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CourseName)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.Technology).WithMany(p => p.TblTrainingCourses)
                .HasForeignKey(d => d.TechnologyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TblTraini__Techn__7E37BEF6");
        });

        modelBuilder.Entity<TblTrainingCourseFee>(entity =>
        {
            entity.HasKey(e => e.CourseFeeId).HasName("PK__TblTrain__0CC7613DC0094F1E");

            entity.HasOne(d => d.Course).WithMany(p => p.TblTrainingCourseFees)
                .HasForeignKey(d => d.CourseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TblTraini__Cours__17036CC0");

            entity.HasOne(d => d.FeeMode).WithMany(p => p.TblTrainingCourseFees)
                .HasForeignKey(d => d.FeeModeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TblTraini__FeeMo__17F790F9");
        });

        modelBuilder.Entity<TblTrainingCourseModule>(entity =>
        {
            entity.HasKey(e => e.CourseModuleId).HasName("PK__TblTrain__544F3443BE85238D");

            entity.HasOne(d => d.Course).WithMany(p => p.TblTrainingCourseModules)
                .HasForeignKey(d => d.CourseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TblTraini__Cours__0D7A0286");

            entity.HasOne(d => d.Module).WithMany(p => p.TblTrainingCourseModules)
                .HasForeignKey(d => d.ModuleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TblTraini__Modul__0E6E26BF");
        });

        modelBuilder.Entity<TblTrainingCourseTopic>(entity =>
        {
            entity.HasKey(e => e.CourseTopicId).HasName("PK__TblTrain__0E466DF3A2843E85");

            entity.ToTable("TblTrainingCourseTopic");

            entity.HasOne(d => d.Course).WithMany(p => p.TblTrainingCourseTopics)
                .HasForeignKey(d => d.CourseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TblTrainingCourseTopic_Course");

            entity.HasOne(d => d.Topic).WithMany(p => p.TblTrainingCourseTopics)
                .HasForeignKey(d => d.TopicId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TblTrainingCourseTopic_Topic");
        });

        modelBuilder.Entity<TblTrainingModule>(entity =>
        {
            entity.HasKey(e => e.ModuleId).HasName("PK__TblTrain__2B7477A7FC610E55");

            entity.HasIndex(e => e.ModuleName, "UQ__TblTrain__EAC9AEC369E69E55").IsUnique();

            entity.Property(e => e.ModuleName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TblTrainingModuleTopic>(entity =>
        {
            entity.HasKey(e => e.ModuleTopicId).HasName("PK__TblTrain__5611110F2A944F0E");

            entity.HasOne(d => d.Module).WithMany(p => p.TblTrainingModuleTopics)
                .HasForeignKey(d => d.ModuleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TblTraini__Modul__123EB7A3");

            entity.HasOne(d => d.Topic).WithMany(p => p.TblTrainingModuleTopics)
                .HasForeignKey(d => d.TopicId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TblTraini__Topic__1332DBDC");
        });

        modelBuilder.Entity<TblTrainingTopic>(entity =>
        {
            entity.HasKey(e => e.TopicId).HasName("PK__TblTrain__022E0F5DB4E01204");

            entity.HasIndex(e => e.TopicName, "UQ__TblTrain__6C795E8CC48239CF").IsUnique();

            entity.Property(e => e.TopicName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
