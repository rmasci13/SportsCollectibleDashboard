using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using ProjectMasciRobert.Pages.Collectibles;
using ProjectMasciRobert.Pages.Customer;
using ProjectMasciRobert.Pages.DataVisualization.MyViews;
using ProjectMasciRobert.Pages.Shop;
using ProjectMasciRobert.Pages.Transaction;
using ProjectMasciRobert.Pages.Unused;
using Microsoft.Extensions.Configuration;
using ProjectMasciRobert.Pages.DataVisualization.MyProcedures.NumShopSales;
using ProjectMasciRobert.Pages.DataVisualization.MyProcedures.CustomerTotalPurchases;
using ProjectMasciRobert.Pages.DataVisualization.MyProcedures.AveragePriceBySport;

namespace ProjectMasciRobert;

public partial class Rmasci2Context : DbContext
{

    public Rmasci2Context(DbContextOptions<Rmasci2Context> options)
        : base(options)
    {
    }

    public virtual DbSet<Autoclient> Autoclients { get; set; }

    public virtual DbSet<Lease> Leases { get; set; }

    public virtual DbSet<Mechanic> Mechanics { get; set; }

    public virtual DbSet<TblCar> TblCars { get; set; }

    public virtual DbSet<TblCollectible> TblCollectibles { get; set; }

    public virtual DbSet<TblCustomer> TblCustomers { get; set; }

    public virtual DbSet<TblDriver> TblDrivers { get; set; }

    public virtual DbSet<TblFaculty> TblFaculties { get; set; }

    public virtual DbSet<TblIncident> TblIncidents { get; set; }

    public virtual DbSet<TblPolice> TblPolices { get; set; }

    public virtual DbSet<TblPublicSafety> TblPublicSafeties { get; set; }

    public virtual DbSet<TblShop> TblShops { get; set; }

    public virtual DbSet<TblStudent> TblStudents { get; set; }

    public virtual DbSet<TblTransaction> TblTransactions { get; set; }

    public virtual DbSet<TblViolation> TblViolations { get; set; }

    public virtual DbSet<Vacation> Vacations { get; set; }

    public virtual DbSet<VwDriverNameAndCity> VwDriverNameAndCities { get; set; }

    public virtual DbSet<VwRecentPurchase> VwRecentPurchases { get; set; }

    public virtual DbSet<SpNumShopSale> SpNumShopSales { get; set; }

    public virtual DbSet<SpCustomerTotalPurchases> SpCustomerTotalPurchases { get; set; }

    public virtual DbSet<SpAveragePriceBySport> SpAveragePriceBySports { get; set; }

    public IConfiguration myconfig { get; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(myconfig.GetConnectionString("RobertConnection"));
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Autoclient>(entity =>
        {
            entity.HasKey(e => e.CustNo).HasName("PK__Autoclie__97251965FC597707");

            entity.ToTable("Autoclient");

            entity.Property(e => e.CustNo)
                .ValueGeneratedNever()
                .HasColumnName("custNo");
            entity.Property(e => e.Balance).HasColumnName("balance");
            entity.Property(e => e.CustName)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("custName");
            entity.Property(e => e.MechanicNo).HasColumnName("mechanicNo");

            entity.HasOne(d => d.MechanicNoNavigation).WithMany(p => p.Autoclients)
                .HasForeignKey(d => d.MechanicNo)
                .HasConstraintName("FK__Autoclien__mecha__5441852A");
        });

        modelBuilder.Entity<Lease>(entity =>
        {
            entity.HasKey(e => e.LeaseId).HasName("PK__Lease__C6D5C5A3DB930C10");

            entity.ToTable("Lease");

            entity.Property(e => e.LeaseId).HasColumnName("leaseID");
            entity.Property(e => e.Address)
                .HasMaxLength(35)
                .IsUnicode(false)
                .HasColumnName("address");
            entity.Property(e => e.City)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("city");
            entity.Property(e => e.EndDate).HasColumnName("endDate");
            entity.Property(e => e.LeaseAmount).HasColumnName("leaseAmount");
            entity.Property(e => e.StartDate).HasColumnName("startDate");
            entity.Property(e => e.StateAbbrev)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("state_abbrev");
            entity.Property(e => e.Tenant)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("tenant");
            entity.Property(e => e.Zip)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("zip");
        });

        modelBuilder.Entity<Mechanic>(entity =>
        {
            entity.HasKey(e => e.MechanicNo).HasName("PK__Mechanic__2FBD9BEDAC7E5CBF");

            entity.ToTable("Mechanic");

            entity.Property(e => e.MechanicNo)
                .ValueGeneratedNever()
                .HasColumnName("mechanicNo");
            entity.Property(e => e.MechanicName)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("mechanicName");
            entity.Property(e => e.ServiceDate).HasColumnName("serviceDate");
        });

        modelBuilder.Entity<TblCar>(entity =>
        {
            entity.HasKey(e => e.CarId).HasName("PK__tblCar__1436F174D28ADF0F");

            entity.ToTable("tblCar");

            entity.Property(e => e.CarId).HasColumnName("carId");
            entity.Property(e => e.CarYear)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("carYear");
            entity.Property(e => e.Color)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("color");
            entity.Property(e => e.Cost).HasColumnName("cost");
            entity.Property(e => e.LicensePlate)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("licensePlate");
            entity.Property(e => e.Make)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("make");
            entity.Property(e => e.Model)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("model");
        });

        modelBuilder.Entity<TblCollectible>(entity =>
        {
            entity.HasKey(e => e.CollectibleId).HasName("PK__tblColle__5661B2DD4E143EFF");

            entity.ToTable("tblCollectibles");

            entity.Property(e => e.CollectibleId).HasColumnName("collectibleId");
            entity.Property(e => e.CollectiblePlayer)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasColumnName("collectiblePlayer");
            entity.Property(e => e.CollectiblePrice).HasColumnName("collectiblePrice");
            entity.Property(e => e.CollectibleSport)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("collectibleSport");
            entity.Property(e => e.CollectibleType)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("collectibleType");
        });

        modelBuilder.Entity<TblCustomer>(entity =>
        {
            entity.HasKey(e => e.CustomerId).HasName("PK__tblCusto__B611CB7D51E4AA7A");

            entity.ToTable("tblCustomers");

            entity.Property(e => e.CustomerId).HasColumnName("customerId");
            entity.Property(e => e.CustomerAddress)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("customerAddress");
            entity.Property(e => e.CustomerCity)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("customerCity");
            entity.Property(e => e.CustomerName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("customerName");
            entity.Property(e => e.CustomerState)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("customerState");
        });

        modelBuilder.Entity<TblDriver>(entity =>
        {
            entity.HasKey(e => e.DriverId).HasName("PK__tblDrive__F1532DF2FE0D45A5");

            entity.ToTable("tblDriver");

            entity.Property(e => e.DriverId)
                .ValueGeneratedNever()
                .HasColumnName("driverId");
            entity.Property(e => e.DriverAddress)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasColumnName("driverAddress");
            entity.Property(e => e.DriverCity)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("driverCity");
            entity.Property(e => e.DriverName)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("driverName");
            entity.Property(e => e.DriverState)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("driverState");
            entity.Property(e => e.DriverZip)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("driverZip");
        });

        modelBuilder.Entity<TblFaculty>(entity =>
        {
            entity.HasKey(e => e.FacultyId).HasName("PK__tblFacul__DBBF6FD10DA65BB3");

            entity.ToTable("tblFaculty");

            entity.Property(e => e.FacultyId).HasColumnName("facultyID");
            entity.Property(e => e.CarId).HasColumnName("carId");
            entity.Property(e => e.FacGender)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("facGender");
            entity.Property(e => e.FacName)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("facName");
            entity.Property(e => e.HireDate).HasColumnName("hireDate");

            entity.HasOne(d => d.Car).WithMany(p => p.TblFaculties)
                .HasForeignKey(d => d.CarId)
                .HasConstraintName("FK__tblFacult__carId__2B3F6F97");
        });

        modelBuilder.Entity<TblIncident>(entity =>
        {
            entity.HasKey(e => e.IncidentId).HasName("PK__tblIncid__06A5D741F7621396");

            entity.ToTable("tblIncident");

            entity.Property(e => e.IncidentId).HasColumnName("incidentId");
            entity.Property(e => e.DriverId).HasColumnName("driverId");
            entity.Property(e => e.IncidentDate).HasColumnName("incidentDate");
            entity.Property(e => e.PoliceId).HasColumnName("policeId");
            entity.Property(e => e.ViolationId).HasColumnName("violationId");

            entity.HasOne(d => d.Driver).WithMany(p => p.TblIncidents)
                .HasForeignKey(d => d.DriverId)
                .HasConstraintName("FK__tblIncide__drive__5EBF139D");

            entity.HasOne(d => d.Police).WithMany(p => p.TblIncidents)
                .HasForeignKey(d => d.PoliceId)
                .HasConstraintName("FK__tblIncide__polic__5DCAEF64");

            entity.HasOne(d => d.Violation).WithMany(p => p.TblIncidents)
                .HasForeignKey(d => d.ViolationId)
                .HasConstraintName("FK__tblIncide__viola__5CD6CB2B");
        });

        modelBuilder.Entity<TblPolice>(entity =>
        {
            entity.HasKey(e => e.PoliceId).HasName("PK__tblPolic__F20639A2B1C6C60D");

            entity.ToTable("tblPolice");

            entity.Property(e => e.PoliceId)
                .ValueGeneratedNever()
                .HasColumnName("policeId");
            entity.Property(e => e.PoliceName)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("policeName");
        });

        modelBuilder.Entity<TblPublicSafety>(entity =>
        {
            entity.HasKey(e => e.PSafetyId).HasName("PK__tblPubli__7C6B1672DD72946B");

            entity.ToTable("tblPublicSafety");

            entity.Property(e => e.PSafetyId).HasColumnName("pSafetyID");
            entity.Property(e => e.Badge)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("badge");
            entity.Property(e => e.PGender)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("pGender");
            entity.Property(e => e.PName)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("pName");
        });

        modelBuilder.Entity<TblShop>(entity =>
        {
            entity.HasKey(e => e.ShopId).HasName("PK__tblShops__E5C424DC90EEE3A3");

            entity.ToTable("tblShops");

            entity.Property(e => e.ShopId).HasColumnName("shopId");
            entity.Property(e => e.ShopAddress)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("shopAddress");
            entity.Property(e => e.ShopCity)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("shopCity");
            entity.Property(e => e.ShopName)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasColumnName("shopName");
            entity.Property(e => e.ShopState)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("shopState");
        });

        modelBuilder.Entity<TblStudent>(entity =>
        {
            entity.HasKey(e => e.StudentId).HasName("PK__tblStude__4D11D65CAA6BA566");

            entity.ToTable("tblStudent");

            entity.Property(e => e.StudentId).HasColumnName("studentID");
            entity.Property(e => e.CarId).HasColumnName("carID");
            entity.Property(e => e.Dob).HasColumnName("DOB");
            entity.Property(e => e.FirstName)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("firstName");
            entity.Property(e => e.Gender)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("gender");
            entity.Property(e => e.LastName)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("lastName");
            entity.Property(e => e.Major)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("major");

            entity.HasOne(d => d.Car).WithMany(p => p.TblStudents)
                .HasForeignKey(d => d.CarId)
                .HasConstraintName("FK__tblStuden__carID__2E1BDC42");
        });

        modelBuilder.Entity<TblTransaction>(entity =>
        {
            entity.HasKey(e => e.TransactionId).HasName("PK__tblTrans__9B57CF72E2EEEB68");

            entity.ToTable("tblTransactions");

            entity.Property(e => e.TransactionId).HasColumnName("transactionId");
            entity.Property(e => e.CollectibleId).HasColumnName("collectibleId");
            entity.Property(e => e.CustomerId).HasColumnName("customerId");
            entity.Property(e => e.ShopId).HasColumnName("shopId");
            entity.Property(e => e.TransactionDate).HasColumnName("transactionDate");

            entity.HasOne(d => d.Collectible).WithMany(p => p.TblTransactions)
                .HasForeignKey(d => d.CollectibleId)
                .HasConstraintName("FK__tblTransa__colle__693CA210");

            entity.HasOne(d => d.Customer).WithMany(p => p.TblTransactions)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK__tblTransa__custo__6B24EA82");

            entity.HasOne(d => d.Shop).WithMany(p => p.TblTransactions)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK__tblTransa__shopI__6A30C649");
        });

        modelBuilder.Entity<TblViolation>(entity =>
        {
            entity.HasKey(e => e.ViolationId).HasName("PK__tblViola__68930B9043B31D32");

            entity.ToTable("tblViolation");

            entity.Property(e => e.ViolationId)
                .ValueGeneratedNever()
                .HasColumnName("violationId");
            entity.Property(e => e.ViolationFine).HasColumnName("violationFine");
            entity.Property(e => e.ViolationName)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("violationName");
        });

        modelBuilder.Entity<Vacation>(entity =>
        {
            entity.HasKey(e => e.VacationId).HasName("PK__Vacation__B19DCAB0D7667AA4");

            entity.ToTable("Vacation");

            entity.Property(e => e.VacationId).HasColumnName("vacationID");
            entity.Property(e => e.AutumnHigh).HasColumnName("autumnHigh");
            entity.Property(e => e.AutumnLow).HasColumnName("autumnLow");
            entity.Property(e => e.City)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("city");
            entity.Property(e => e.Country)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("country");
            entity.Property(e => e.Duration).HasColumnName("duration");
            entity.Property(e => e.Price).HasColumnName("price");
        });

        modelBuilder.Entity<VwDriverNameAndCity>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vwDriverNameAndCity");

            entity.Property(e => e.DriverCity)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("driverCity");
            entity.Property(e => e.DriverName)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("driverName");
        });

        modelBuilder.Entity<VwRecentPurchase>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vwRecentPurchases");

            entity.Property(e => e.CollectiblePlayer)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasColumnName("collectiblePlayer");
            entity.Property(e => e.CollectiblePrice).HasColumnName("collectiblePrice");
            entity.Property(e => e.CollectibleType)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("collectibleType");
            entity.Property(e => e.CustomerName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("customerName");
            entity.Property(e => e.TransactionDate).HasColumnName("transactionDate");
            entity.Property(e => e.ShopName)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasColumnName("shopName");
        });

        modelBuilder.Entity<SpNumShopSale>(entity =>
        {
            entity.HasNoKey();

            entity.ToView("spNumShopSale");

            entity.Property(e => e.NumSales).HasColumnName("NumSales");
            entity.Property(e => e.ShopName)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasColumnName("ShopName");
        });

        modelBuilder.Entity<SpCustomerTotalPurchases>(entity =>
        {
            entity.HasNoKey();
            entity.ToView("spCustomerTotalPurchases");
            entity.Property(e => e.CustomerName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CustomerName");
            entity.Property(e => e.NumPurchases).HasColumnName("NumPurchases");
            entity.Property(e => e.TotalPurchases).HasColumnName("SumOfPurchases");
        });

        modelBuilder.Entity<SpAveragePriceBySport>(entity =>
        {
            entity.HasNoKey();
            entity.ToView("spAveragePriceBySport");
            entity.Property(e => e.CollectibleType)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CollectibleType");
            entity.Property(e => e.AvgPrice).HasColumnName("AvgPrice");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
