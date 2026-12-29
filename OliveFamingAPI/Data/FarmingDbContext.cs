using Microsoft.EntityFrameworkCore;
using OliveFarmingAPI.Models;

namespace OliveFarmingAPI.Data;

public class FarmingDbContext : DbContext
{
    // Constructor
    public FarmingDbContext(DbContextOptions<FarmingDbContext> options) : base(options)
    {
    }

    // Tables at database
    public DbSet<Season> Seasons { get; set; }
    public DbSet<RainLog> RainLogs { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Plot> Plots { get; set; }
    public DbSet<PhytosanitaryTreatment> PhytosanitaryTreatments { get; set; }
    public DbSet<OliveTicket> OliveTicket { get; set; }
    public DbSet<FinancialRecord> FinancialRecords { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed the season
        modelBuilder.Entity<Season>().HasData(
            new Season { Id = 100, Name = "20/21" }
        );

        // Seed rainlogs
        modelBuilder.Entity<RainLog>().HasData(
            new RainLog { Id = -1001, SeasonId = 100, Date = new DateTime(2020, 10, 23), Liters = 18 },
            new RainLog { Id = -1002, SeasonId = 100, Date = new DateTime(2020, 11, 4), Liters = 18 },
            new RainLog { Id = -1003, SeasonId = 100, Date = new DateTime(2020, 11, 5), Liters = 3.5 },
            new RainLog { Id = -1004, SeasonId = 100, Date = new DateTime(2020, 11, 8), Liters = 12 },
            new RainLog { Id = -1005, SeasonId = 100, Date = new DateTime(2020, 11, 26), Liters = 32 },
            new RainLog { Id = -1006, SeasonId = 100, Date = new DateTime(2020, 11, 29), Liters = 31 },
            new RainLog { Id = -1007, SeasonId = 100, Date = new DateTime(2020, 12, 5), Liters = 10 },
            new RainLog { Id = -1008, SeasonId = 100, Date = new DateTime(2020, 12, 12), Liters = 11 },
            new RainLog { Id = -1009, SeasonId = 100, Date = new DateTime(2020, 12, 19), Liters = 8 },
            new RainLog { Id = -1010, SeasonId = 100, Date = new DateTime(2020, 12, 20), Liters = 9.5 },
            new RainLog { Id = -1011, SeasonId = 100, Date = new DateTime(2021, 1, 1), Liters = 6.5 },
            new RainLog { Id = -1012, SeasonId = 100, Date = new DateTime(2021, 1, 3), Liters = 5 },
            new RainLog { Id = -1013, SeasonId = 100, Date = new DateTime(2021, 1, 7), Liters = 19 },
            new RainLog { Id = -1014, SeasonId = 100, Date = new DateTime(2021, 1, 8), Liters = 15 },
            new RainLog { Id = -1015, SeasonId = 100, Date = new DateTime(2021, 1, 20), Liters = 5 },
            new RainLog { Id = -1016, SeasonId = 100, Date = new DateTime(2021, 1, 23), Liters = 6 },
            new RainLog { Id = -1017, SeasonId = 100, Date = new DateTime(2021, 2, 6), Liters = 4 },
            new RainLog { Id = -1018, SeasonId = 100, Date = new DateTime(2021, 2, 14), Liters = 43 },
            new RainLog { Id = -1019, SeasonId = 100, Date = new DateTime(2021, 2, 28), Liters = 10 },
            new RainLog { Id = -1020, SeasonId = 100, Date = new DateTime(2021, 3, 9), Liters = 9 },
            new RainLog { Id = -1021, SeasonId = 100, Date = new DateTime(2021, 4, 11), Liters = 14 },
            new RainLog { Id = -1022, SeasonId = 100, Date = new DateTime(2021, 4, 17), Liters = 20 },
            new RainLog { Id = -1023, SeasonId = 100, Date = new DateTime(2021, 4, 25), Liters = 22 },
            new RainLog { Id = -1024, SeasonId = 100, Date = new DateTime(2021, 4, 29), Liters = 30 },
            new RainLog { Id = -1025, SeasonId = 100, Date = new DateTime(2021, 6, 6), Liters = 25 },
            new RainLog { Id = -1026, SeasonId = 100, Date = new DateTime(2021, 6, 17), Liters = 6 }
        );


        // Seed season 21/22
        modelBuilder.Entity<Season>().HasData(
            new Season { Id = 101, Name = "21/22" }
        );

        // Seed rain logs
        modelBuilder.Entity<RainLog>().HasData(
            new RainLog { Id = -2001, SeasonId = 101, Date = new DateTime(2021, 9, 18), Liters = 15 },
            new RainLog { Id = -2002, SeasonId = 101, Date = new DateTime(2021, 9, 26), Liters = 3 },
            new RainLog { Id = -2003, SeasonId = 101, Date = new DateTime(2021, 10, 2), Liters = 50 },
            new RainLog { Id = -2004, SeasonId = 101, Date = new DateTime(2021, 11, 23), Liters = 9 },
            new RainLog { Id = -2005, SeasonId = 101, Date = new DateTime(2021, 12, 8), Liters = 3 },
            new RainLog { Id = -2006, SeasonId = 101, Date = new DateTime(2021, 12, 25), Liters = 48 },
            new RainLog { Id = -2007, SeasonId = 101, Date = new DateTime(2021, 12, 26), Liters = 4 },
            new RainLog { Id = -2008, SeasonId = 101, Date = new DateTime(2022, 1, 6), Liters = 11 },
            new RainLog { Id = -2009, SeasonId = 101, Date = new DateTime(2022, 3, 12), Liters = 25 },
            new RainLog { Id = -2010, SeasonId = 101, Date = new DateTime(2022, 3, 13), Liters = 8 },
            new RainLog { Id = -2011, SeasonId = 101, Date = new DateTime(2022, 3, 19), Liters = 39 },
            new RainLog { Id = -2012, SeasonId = 101, Date = new DateTime(2022, 3, 23), Liters = 17 },
            new RainLog { Id = -2013, SeasonId = 101, Date = new DateTime(2022, 3, 26), Liters = 6 },
            new RainLog { Id = -2014, SeasonId = 101, Date = new DateTime(2022, 3, 30), Liters = 23 },
            new RainLog { Id = -2015, SeasonId = 101, Date = new DateTime(2022, 4, 2), Liters = 4 },
            new RainLog { Id = -2016, SeasonId = 101, Date = new DateTime(2022, 4, 9), Liters = 22 },
            new RainLog { Id = -2017, SeasonId = 101, Date = new DateTime(2022, 4, 16), Liters = 15 },
            new RainLog { Id = -2018, SeasonId = 101, Date = new DateTime(2022, 4, 23), Liters = 25 },
            new RainLog { Id = -2019, SeasonId = 101, Date = new DateTime(2022, 4, 27), Liters = 4 },
            new RainLog { Id = -2020, SeasonId = 101, Date = new DateTime(2022, 5, 4), Liters = 13 }
        );


        // Seed season 22/23
        modelBuilder.Entity<Season>().HasData(
            new Season { Id = 102, Name = "22/23" }
        );

        // Seed rain logs
        modelBuilder.Entity<RainLog>().HasData(
            new RainLog { Id = -3001, SeasonId = 102, Date = new DateTime(2022, 9, 14), Liters = 3 },
            new RainLog { Id = -3002, SeasonId = 102, Date = new DateTime(2022, 9, 30), Liters = 5 },
            new RainLog { Id = -3003, SeasonId = 102, Date = new DateTime(2022, 10, 11), Liters = 6 },
            new RainLog { Id = -3004, SeasonId = 102, Date = new DateTime(2022, 10, 21), Liters = 4 },
            new RainLog { Id = -3005, SeasonId = 102, Date = new DateTime(2022, 11, 17), Liters = 11 },
            new RainLog { Id = -3006, SeasonId = 102, Date = new DateTime(2022, 11, 18), Liters = 4 },
            new RainLog { Id = -3007, SeasonId = 102, Date = new DateTime(2022, 11, 24), Liters = 8 },
            new RainLog { Id = -3008, SeasonId = 102, Date = new DateTime(2022, 12, 10), Liters = 33 },
            new RainLog { Id = -3009, SeasonId = 102, Date = new DateTime(2022, 12, 14), Liters = 27 },
            new RainLog { Id = -3010, SeasonId = 102, Date = new DateTime(2022, 12, 15), Liters = 40 },
            new RainLog { Id = -3011, SeasonId = 102, Date = new DateTime(2022, 12, 16), Liters = 23 },
            new RainLog { Id = -3012, SeasonId = 102, Date = new DateTime(2023, 1, 3), Liters = 4 },
            new RainLog { Id = -3013, SeasonId = 102, Date = new DateTime(2023, 1, 8), Liters = 12 },
            new RainLog { Id = -3014, SeasonId = 102, Date = new DateTime(2023, 1, 18), Liters = 6 },
            new RainLog { Id = -3015, SeasonId = 102, Date = new DateTime(2023, 2, 7), Liters = 4 },
            new RainLog { Id = -3016, SeasonId = 102, Date = new DateTime(2023, 3, 6), Liters = 7 },
            new RainLog { Id = -3017, SeasonId = 102, Date = new DateTime(2023, 3, 9), Liters = 3 },
            new RainLog { Id = -3018, SeasonId = 102, Date = new DateTime(2023, 5, 20), Liters = 3 },
            new RainLog { Id = -3019, SeasonId = 102, Date = new DateTime(2023, 5, 22), Liters = 20 },
            new RainLog { Id = -3020, SeasonId = 102, Date = new DateTime(2023, 5, 23), Liters = 7 },
            new RainLog { Id = -3021, SeasonId = 102, Date = new DateTime(2023, 5, 27), Liters = 15 },
            new RainLog { Id = -3022, SeasonId = 102, Date = new DateTime(2023, 5, 29), Liters = 7 },
            new RainLog { Id = -3023, SeasonId = 102, Date = new DateTime(2023, 6, 4), Liters = 3 },
            new RainLog { Id = -3024, SeasonId = 102, Date = new DateTime(2023, 6, 8), Liters = 10 },
            new RainLog { Id = -3025, SeasonId = 102, Date = new DateTime(2023, 6, 19), Liters = 4 }
        );

        // Seed season 23/24
        modelBuilder.Entity<Season>().HasData(
            new Season { Id = 103, Name = "23/24" }
        );

        // Seed rain logs
        modelBuilder.Entity<RainLog>().HasData(
            new RainLog { Id = -4001, SeasonId = 103, Date = new DateTime(2023, 9, 3), Liters = 30 },
            new RainLog { Id = -4002, SeasonId = 103, Date = new DateTime(2023, 9, 15), Liters = 6 },
            new RainLog { Id = -4003, SeasonId = 103, Date = new DateTime(2023, 9, 18), Liters = 2 },
            new RainLog { Id = -4004, SeasonId = 103, Date = new DateTime(2023, 9, 22), Liters = 6 },
            new RainLog { Id = -4005, SeasonId = 103, Date = new DateTime(2023, 10, 14), Liters = 6 },
            new RainLog { Id = -4006, SeasonId = 103, Date = new DateTime(2023, 10, 18), Liters = 6 },
            new RainLog { Id = -4007, SeasonId = 103, Date = new DateTime(2023, 10, 20), Liters = 40 },
            new RainLog { Id = -4008, SeasonId = 103, Date = new DateTime(2023, 10, 23), Liters = 7 },
            new RainLog { Id = -4009, SeasonId = 103, Date = new DateTime(2023, 10, 24), Liters = 3 },
            new RainLog { Id = -4010, SeasonId = 103, Date = new DateTime(2023, 10, 25), Liters = 3 },
            new RainLog { Id = -4011, SeasonId = 103, Date = new DateTime(2023, 10, 27), Liters = 5 },
            new RainLog { Id = -4012, SeasonId = 103, Date = new DateTime(2023, 10, 30), Liters = 5 },
            new RainLog { Id = -4013, SeasonId = 103, Date = new DateTime(2023, 11, 2), Liters = 4 },
            new RainLog { Id = -4014, SeasonId = 103, Date = new DateTime(2023, 11, 4), Liters = 2 },
            new RainLog { Id = -4015, SeasonId = 103, Date = new DateTime(2023, 12, 1), Liters = 22 },
            new RainLog { Id = -4016, SeasonId = 103, Date = new DateTime(2023, 12, 6), Liters = 16 },
            new RainLog { Id = -4017, SeasonId = 103, Date = new DateTime(2023, 12, 7), Liters = 6 },
            new RainLog { Id = -4018, SeasonId = 103, Date = new DateTime(2023, 12, 9), Liters = 3 },
            new RainLog { Id = -4019, SeasonId = 103, Date = new DateTime(2024, 1, 5), Liters = 10 },
            new RainLog { Id = -4020, SeasonId = 103, Date = new DateTime(2024, 1, 10), Liters = 5 },
            new RainLog { Id = -4021, SeasonId = 103, Date = new DateTime(2024, 1, 19), Liters = 19 },
            new RainLog { Id = -4022, SeasonId = 103, Date = new DateTime(2024, 1, 20), Liters = 3 },
            new RainLog { Id = -4023, SeasonId = 103, Date = new DateTime(2024, 2, 9), Liters = 31 },
            new RainLog { Id = -4024, SeasonId = 103, Date = new DateTime(2024, 2, 10), Liters = 9 },
            new RainLog { Id = -4025, SeasonId = 103, Date = new DateTime(2024, 2, 12), Liters = 14 },
            new RainLog { Id = -4026, SeasonId = 103, Date = new DateTime(2024, 2, 16), Liters = 9 },
            new RainLog { Id = -4027, SeasonId = 103, Date = new DateTime(2024, 2, 26), Liters = 18 },
            new RainLog { Id = -4028, SeasonId = 103, Date = new DateTime(2024, 3, 2), Liters = 7 },
            new RainLog { Id = -4029, SeasonId = 103, Date = new DateTime(2024, 3, 8), Liters = 11 },
            new RainLog { Id = -4030, SeasonId = 103, Date = new DateTime(2024, 3, 9), Liters = 24 },
            new RainLog { Id = -4031, SeasonId = 103, Date = new DateTime(2024, 3, 10), Liters = 5 },
            new RainLog { Id = -4032, SeasonId = 103, Date = new DateTime(2024, 3, 21), Liters = 1 },
            new RainLog { Id = -4033, SeasonId = 103, Date = new DateTime(2024, 3, 25), Liters = 9 },
            new RainLog { Id = -4034, SeasonId = 103, Date = new DateTime(2024, 3, 26), Liters = 10 },
            new RainLog { Id = -4035, SeasonId = 103, Date = new DateTime(2024, 3, 27), Liters = 28 },
            new RainLog { Id = -4036, SeasonId = 103, Date = new DateTime(2024, 3, 29), Liters = 12 },
            new RainLog { Id = -4037, SeasonId = 103, Date = new DateTime(2024, 3, 30), Liters = 21 },
            new RainLog { Id = -4038, SeasonId = 103, Date = new DateTime(2024, 3, 31), Liters = 31 },
            new RainLog { Id = -4039, SeasonId = 103, Date = new DateTime(2024, 4, 1), Liters = 3 },
            new RainLog { Id = -4040, SeasonId = 103, Date = new DateTime(2024, 4, 20), Liters = 11 },
            new RainLog { Id = -4041, SeasonId = 103, Date = new DateTime(2024, 4, 27), Liters = 3 },
            new RainLog { Id = -4042, SeasonId = 103, Date = new DateTime(2024, 5, 1), Liters = 12 },
            new RainLog { Id = -4043, SeasonId = 103, Date = new DateTime(2024, 6, 27), Liters = 4 },
            new RainLog { Id = -4044, SeasonId = 103, Date = new DateTime(2024, 8, 29), Liters = 2 }
        );


        // Seed season 24/25
        modelBuilder.Entity<Season>().HasData(
            new Season { Id = 104, Name = "24/25" }
        );

        // Seed rain logs
        modelBuilder.Entity<RainLog>().HasData(
            new RainLog { Id = -5001, SeasonId = 104, Date = new DateTime(2024, 9, 7), Liters = 8 },
            new RainLog { Id = -5002, SeasonId = 104, Date = new DateTime(2024, 10, 8), Liters = 11 },
            new RainLog { Id = -5003, SeasonId = 104, Date = new DateTime(2024, 10, 1), Liters = 1 },
            new RainLog { Id = -5004, SeasonId = 104, Date = new DateTime(2024, 10, 12), Liters = 9 },
            new RainLog { Id = -5005, SeasonId = 104, Date = new DateTime(2024, 10, 13), Liters = 6 },
            new RainLog { Id = -5006, SeasonId = 104, Date = new DateTime(2024, 10, 14), Liters = 13 },
            new RainLog { Id = -5007, SeasonId = 104, Date = new DateTime(2024, 10, 16), Liters = 6 },
            new RainLog { Id = -5008, SeasonId = 104, Date = new DateTime(2024, 10, 26), Liters = 7 },
            new RainLog { Id = -5009, SeasonId = 104, Date = new DateTime(2024, 10, 29), Liters = 23 },
            new RainLog { Id = -5010, SeasonId = 104, Date = new DateTime(2024, 10, 30), Liters = 3 },
            new RainLog { Id = -5011, SeasonId = 104, Date = new DateTime(2024, 10, 31), Liters = 3 },
            new RainLog { Id = -5012, SeasonId = 104, Date = new DateTime(2024, 11, 13), Liters = 48 },
            new RainLog { Id = -5013, SeasonId = 104, Date = new DateTime(2024, 11, 25), Liters = 3 },
            new RainLog { Id = -5014, SeasonId = 104, Date = new DateTime(2025, 1, 6), Liters = 9 },
            new RainLog { Id = -5015, SeasonId = 104, Date = new DateTime(2025, 1, 20), Liters = 17 },
            new RainLog { Id = -5016, SeasonId = 104, Date = new DateTime(2025, 1, 25), Liters = 6 },
            new RainLog { Id = -5017, SeasonId = 104, Date = new DateTime(2025, 1, 27), Liters = 11 },
            new RainLog { Id = -5018, SeasonId = 104, Date = new DateTime(2025, 1, 28), Liters = 10 },
            new RainLog { Id = -5019, SeasonId = 104, Date = new DateTime(2025, 2, 3), Liters = 35 },
            new RainLog { Id = -5020, SeasonId = 104, Date = new DateTime(2025, 2, 22), Liters = 4 },
            new RainLog { Id = -5021, SeasonId = 104, Date = new DateTime(2025, 2, 28), Liters = 11 },
            new RainLog { Id = -5022, SeasonId = 104, Date = new DateTime(2025, 3, 1), Liters = 2 },
            new RainLog { Id = -5023, SeasonId = 104, Date = new DateTime(2025, 3, 3), Liters = 7 },
            new RainLog { Id = -5024, SeasonId = 104, Date = new DateTime(2025, 3, 6), Liters = 9 },
            new RainLog { Id = -5025, SeasonId = 104, Date = new DateTime(2025, 3, 8), Liters = 27 },
            new RainLog { Id = -5026, SeasonId = 104, Date = new DateTime(2025, 3, 9), Liters = 5 },
            new RainLog { Id = -5027, SeasonId = 104, Date = new DateTime(2025, 3, 10), Liters = 23 },
            new RainLog { Id = -5028, SeasonId = 104, Date = new DateTime(2025, 3, 11), Liters = 21 },
            new RainLog { Id = -5029, SeasonId = 104, Date = new DateTime(2025, 3, 12), Liters = 4 },
            new RainLog { Id = -5030, SeasonId = 104, Date = new DateTime(2025, 3, 14), Liters = 11 },
            new RainLog { Id = -5031, SeasonId = 104, Date = new DateTime(2025, 3, 16), Liters = 3 },
            new RainLog { Id = -5032, SeasonId = 104, Date = new DateTime(2025, 3, 17), Liters = 40 },
            new RainLog { Id = -5033, SeasonId = 104, Date = new DateTime(2025, 3, 18), Liters = 6 },
            new RainLog { Id = -5034, SeasonId = 104, Date = new DateTime(2025, 3, 20), Liters = 10 },
            new RainLog { Id = -5035, SeasonId = 104, Date = new DateTime(2025, 3, 21), Liters = 7 },
            new RainLog { Id = -5036, SeasonId = 104, Date = new DateTime(2025, 3, 23), Liters = 15 },
            new RainLog { Id = -5037, SeasonId = 104, Date = new DateTime(2025, 4, 3), Liters = 37 },
            new RainLog { Id = -5038, SeasonId = 104, Date = new DateTime(2025, 4, 4), Liters = 10 },
            new RainLog { Id = -5039, SeasonId = 104, Date = new DateTime(2025, 4, 14), Liters = 4 },
            new RainLog { Id = -5040, SeasonId = 104, Date = new DateTime(2025, 4, 15), Liters = 17 },
            new RainLog { Id = -5041, SeasonId = 104, Date = new DateTime(2025, 5, 2), Liters = 18 },
            new RainLog { Id = -5042, SeasonId = 104, Date = new DateTime(2025, 5, 3), Liters = 3 },
            new RainLog { Id = -5043, SeasonId = 104, Date = new DateTime(2025, 5, 24), Liters = 18 }
        );


        // Seed season 25/26
        modelBuilder.Entity<Season>().HasData(
            new Season { Id = 105, Name = "25/26" }
        );

        // Seed rain logs
        modelBuilder.Entity<RainLog>().HasData(
            new RainLog { Id = -6001, SeasonId = 105, Date = new DateTime(2025, 9, 29), Liters = 1 },
            new RainLog { Id = -6002, SeasonId = 105, Date = new DateTime(2025, 10, 10), Liters = 5 },
            new RainLog { Id = -6003, SeasonId = 105, Date = new DateTime(2025, 10, 18), Liters = 3 },
            new RainLog { Id = -6004, SeasonId = 105, Date = new DateTime(2025, 10, 26), Liters = 6 },
            new RainLog { Id = -6005, SeasonId = 105, Date = new DateTime(2025, 10, 29), Liters = 40 },
            new RainLog { Id = -6006, SeasonId = 105, Date = new DateTime(2025, 11, 6), Liters = 3 },
            new RainLog { Id = -6007, SeasonId = 105, Date = new DateTime(2025, 11, 8), Liters = 2 },
            new RainLog { Id = -6008, SeasonId = 105, Date = new DateTime(2025, 11, 13), Liters = 21 },
            new RainLog { Id = -6009, SeasonId = 105, Date = new DateTime(2025, 11, 14), Liters = 18 },
            new RainLog { Id = -6010, SeasonId = 105, Date = new DateTime(2025, 11, 15), Liters = 25 },
            new RainLog { Id = -6011, SeasonId = 105, Date = new DateTime(2025, 11, 16), Liters = 15 },
            new RainLog { Id = -6012, SeasonId = 105, Date = new DateTime(2025, 11, 17), Liters = 22 },
            new RainLog { Id = -6013, SeasonId = 105, Date = new DateTime(2025, 12, 2), Liters = 15 },
            new RainLog { Id = -6014, SeasonId = 105, Date = new DateTime(2025, 12, 5), Liters = 6 },
            new RainLog { Id = -6015, SeasonId = 105, Date = new DateTime(2025, 12, 8), Liters = 2 },
            new RainLog { Id = -6016, SeasonId = 105, Date = new DateTime(2025, 12, 16), Liters = 21 },
            new RainLog { Id = -6017, SeasonId = 105, Date = new DateTime(2025, 12, 22), Liters = 25 },
            new RainLog { Id = -6018, SeasonId = 105, Date = new DateTime(2025, 12, 23), Liters = 12 },
            new RainLog { Id = -6019, SeasonId = 105, Date = new DateTime(2025, 12, 28), Liters = 7 },
            new RainLog { Id = -6020, SeasonId = 105, Date = new DateTime(2026, 1, 4), Liters = 8 },
            new RainLog { Id = -6021, SeasonId = 105, Date = new DateTime(2026, 1, 5), Liters = 8 },
            new RainLog { Id = -6022, SeasonId = 105, Date = new DateTime(2026, 1, 14), Liters = 2 },
            new RainLog { Id = -6023, SeasonId = 105, Date = new DateTime(2026, 1, 16), Liters = 5 },
            new RainLog { Id = -6024, SeasonId = 105, Date = new DateTime(2026, 1, 21), Liters = 10 },
            new RainLog { Id = -6025, SeasonId = 105, Date = new DateTime(2026, 1, 22), Liters = 18 },
            new RainLog { Id = -6026, SeasonId = 105, Date = new DateTime(2026, 1, 23), Liters = 18 },
            new RainLog { Id = -6027, SeasonId = 105, Date = new DateTime(2026, 1, 25), Liters = 14 },
            new RainLog { Id = -6028, SeasonId = 105, Date = new DateTime(2026, 1, 26), Liters = 10 },
            new RainLog { Id = -6029, SeasonId = 105, Date = new DateTime(2026, 1, 27), Liters = 41 },
            new RainLog { Id = -6030, SeasonId = 105, Date = new DateTime(2026, 1, 28), Liters = 26 },
            new RainLog { Id = -6031, SeasonId = 105, Date = new DateTime(2026, 1, 29), Liters = 9 },
            new RainLog { Id = -6032, SeasonId = 105, Date = new DateTime(2026, 1, 30), Liters = 2 },
            new RainLog { Id = -6033, SeasonId = 105, Date = new DateTime(2026, 2, 2), Liters = 10 },
            new RainLog { Id = -6034, SeasonId = 105, Date = new DateTime(2026, 2, 4), Liters = 50 },
            new RainLog { Id = -6035, SeasonId = 105, Date = new DateTime(2026, 2, 5), Liters = 6 },
            new RainLog { Id = -6036, SeasonId = 105, Date = new DateTime(2026, 2, 6), Liters = 16 },
            new RainLog { Id = -6037, SeasonId = 105, Date = new DateTime(2026, 2, 7), Liters = 25 },
            new RainLog { Id = -6038, SeasonId = 105, Date = new DateTime(2026, 2, 8), Liters = 6 },
            new RainLog { Id = -6039, SeasonId = 105, Date = new DateTime(2026, 2, 9), Liters = 3 },
            new RainLog { Id = -6040, SeasonId = 105, Date = new DateTime(2026, 2, 10), Liters = 3 },
            new RainLog { Id = -6041, SeasonId = 105, Date = new DateTime(2026, 2, 11), Liters = 8 },
            new RainLog { Id = -6042, SeasonId = 105, Date = new DateTime(2026, 2, 13), Liters = 11 },
            new RainLog { Id = -6043, SeasonId = 105, Date = new DateTime(2026, 3, 4), Liters = 11 },
            new RainLog { Id = -6044, SeasonId = 105, Date = new DateTime(2026, 3, 7), Liters = 7 },
            new RainLog { Id = -6045, SeasonId = 105, Date = new DateTime(2026, 3, 9), Liters = 28 },
            new RainLog { Id = -6046, SeasonId = 105, Date = new DateTime(2026, 3, 20), Liters = 7 },
            new RainLog { Id = -6047, SeasonId = 105, Date = new DateTime(2026, 4, 8), Liters = 45 },
            new RainLog { Id = -6048, SeasonId = 105, Date = new DateTime(2026, 4, 11), Liters = 11 },
            new RainLog { Id = -6049, SeasonId = 105, Date = new DateTime(2026, 5, 9), Liters = 2 },
            new RainLog { Id = -6050, SeasonId = 105, Date = new DateTime(2026, 5, 10), Liters = 13 }
        );


        // Seed olive tickets 25/26
        modelBuilder.Entity<OliveTicket>().HasData(
            new OliveTicket { Id = -6001, TicketNumber = 1297, UserId = 1, SeasonId = 105, Date = new DateTime(2025, 11, 22), Kilograms = 598, Product = "IGC Diciembre", State = "Árbol", Variety = "Picual", Efficiency = 15.85, TotalOil = 94.78, AcidityPercentage = 0.43, Grease = 40.98, OliveTrees = 27, Description = "Comienzo grada discos abajo" },
            new OliveTicket { Id = -6002, TicketNumber = 1357, UserId = 1, SeasonId = 105, Date = new DateTime(2025, 11, 23), Kilograms = 501, Product = "IGC Noviembre", State = "Árbol", Variety = "Picual", Efficiency = 15.76, TotalOil = 78.96, AcidityPercentage = 0.27, Grease = 42.98, OliveTrees = 30, Description = "Continuar huerta abajo" },
            new OliveTicket { Id = -6003, TicketNumber = 1937, UserId = 1, SeasonId = 105, Date = new DateTime(2025, 11, 30), Kilograms = 472, Product = "IGC Noviembre", State = "Árbol", Variety = "Picual", Efficiency = 19.22, TotalOil = 90.72, AcidityPercentage = 0.25, Grease = 48.18, OliveTrees = 22, Description = "Continuar huerta abajo" },
            new OliveTicket { Id = -6004, TicketNumber = 2412, UserId = 1, SeasonId = 105, Date = new DateTime(2025, 12, 7), Kilograms = 629, Product = "IGC Diciembre", State = "Árbol", Variety = "Picual", Efficiency = 17.62, TotalOil = 110.83, AcidityPercentage = 0.37, Grease = 43.85, OliveTrees = 30, Description = "Huerta abajo a la altura del peral" },
            new OliveTicket { Id = -6005, TicketNumber = 2582, UserId = 1, SeasonId = 105, Date = new DateTime(2025, 12, 8), Kilograms = 425, Product = "IGC Diciembre", State = "Árbol", Variety = "Picual", Efficiency = 18.41, TotalOil = 78.24, AcidityPercentage = 0.19, Grease = 45.23, OliveTrees = 27, Description = "Bajar peral" },
            new OliveTicket { Id = -6006, TicketNumber = 3219, UserId = 1, SeasonId = 105, Date = new DateTime(2025, 12, 13), Kilograms = 361, Product = "IGC Diciembre", State = "Árbol", Variety = "Picual", Efficiency = 18.41, TotalOil = 66.46, AcidityPercentage = 0.24, Grease = 44.73, OliveTrees = 35, Description = "Casi en el río" },
            new OliveTicket { Id = -6007, TicketNumber = 3482, UserId = 1, SeasonId = 105, Date = new DateTime(2025, 12, 16), Kilograms = 375, Product = "IGC Suelo", State = "Suelo", Variety = "Picual", Efficiency = 18.17, TotalOil = 68.14, AcidityPercentage = 0.23, Grease = 43.51, OliveTrees = 22, Description = "Río (suelo)" },
            new OliveTicket { Id = -6008, TicketNumber = 3976, UserId = 1, SeasonId = 105, Date = new DateTime(2025, 12, 26), Kilograms = 573, Product = "IGC Suelo", State = "Suelo", Variety = "Picual", Efficiency = 17.45, TotalOil = 99.99, AcidityPercentage = 0.55, Grease = 43.44, OliveTrees = 31, Description = "Bajo nave, terminar suelo huerta y algunos delante casa (suelo)" },
            new OliveTicket { Id = -6009, TicketNumber = 4115, UserId = 1, SeasonId = 105, Date = new DateTime(2025, 12, 27), Kilograms = 675, Product = "IGC Diciembre", State = "Árbol", Variety = "Picual", Efficiency = 18.03, TotalOil = 121.7, AcidityPercentage = 0.18, Grease = 39.04, OliveTrees = 14, Description = "Justo por encima del camino" },
            new OliveTicket { Id = -6010, TicketNumber = 4386, UserId = 1, SeasonId = 105, Date = new DateTime(2025, 12, 30), Kilograms = 770, Product = "IGC Suelo", State = "Suelo", Variety = "Picual", Efficiency = 20.79, TotalOil = 160.08, AcidityPercentage = 0.29, Grease = 44.82, OliveTrees = 26, Description = "Continuar hacia arriba" },
            new OliveTicket { Id = -6011, TicketNumber = 4515, UserId = 1, SeasonId = 105, Date = new DateTime(2025, 12, 31), Kilograms = 473, Product = "IGC Suelo", State = "Suelo", Variety = "Picual", Efficiency = 21.33, TotalOil = 100.89, AcidityPercentage = 0.35, Grease = 43.66, OliveTrees = 11, Description = "Justo por encima del camino" },
            new OliveTicket { Id = -6012, TicketNumber = 4691, UserId = 1, SeasonId = 105, Date = new DateTime(2026, 1, 2), Kilograms = 685, Product = "IGC Suelo", State = "Suelo", Variety = "Picual", Efficiency = 21.08, TotalOil = 144.4, AcidityPercentage = 0.24, Grease = 44.66, OliveTrees = 26, Description = "Hasta los palos y alrededor" },
            new OliveTicket { Id = -6013, TicketNumber = 4798, UserId = 1, SeasonId = 105, Date = new DateTime(2026, 1, 4), Kilograms = 903, Product = "IGC Enero", State = "Árbol", Variety = "Picual", Efficiency = 22.25, TotalOil = 200.92, AcidityPercentage = 0.21, Grease = 46.41, OliveTrees = 23, Description = "Delante de la casa y piscina" },
            new OliveTicket { Id = -6014, TicketNumber = 4805, UserId = 1, SeasonId = 105, Date = new DateTime(2026, 1, 5), Kilograms = 380, Product = "IGC Enero", State = "Árbol", Variety = "Picual", Efficiency = 17.0, TotalOil = 64.6, AcidityPercentage = 0.37, Grease = 38.21, OliveTrees = 11, Description = "Terminar vuelo por debajo de la piscina" },
            new OliveTicket { Id = -6015, TicketNumber = 4992, UserId = 1, SeasonId = 105, Date = new DateTime(2026, 1, 8), Kilograms = 241, Product = "IGC Suelo", State = "Suelo", Variety = "Picual", Efficiency = 22.23, TotalOil = 53.57, AcidityPercentage = 0.43, Grease = 46.13, OliveTrees = 16, Description = "Terminar al suelo arriba del todo" }
        );


        // Seed olive tickets 24/25
        modelBuilder.Entity<OliveTicket>().HasData(
            new OliveTicket { Id = -5001, TicketNumber = 1383, UserId = 1, SeasonId = 104, Date = new DateTime(2024, 11, 23), Kilograms = 917, Product = "IGC Octubre", State = "Árbol", Variety = "Picual", Efficiency = 15.5, TotalOil = 142.14, AcidityPercentage = 0.07, Grease = 38.71, OliveTrees = 19, Description = "Comienzo delante de la casa" },
            new OliveTicket { Id = -5002, TicketNumber = 1445, UserId = 1, SeasonId = 104, Date = new DateTime(2024, 11, 24), Kilograms = 1066, Product = "IGC Octubre", State = "Árbol", Variety = "Picual", Efficiency = 14.37, TotalOil = 153.18, AcidityPercentage = 0.17, Grease = 36.75, OliveTrees = 14, Description = "Zona huerto" },
            new OliveTicket { Id = -5003, TicketNumber = 1607, UserId = 1, SeasonId = 104, Date = new DateTime(2024, 11, 26), Kilograms = 851, Product = "IGC Octubre", State = "Árbol", Variety = "Picual", Efficiency = 13.66, TotalOil = 116.25, AcidityPercentage = 0.19, Grease = 35.99, OliveTrees = 10, Description = "Bajo grada discos" },
            new OliveTicket { Id = -5004, TicketNumber = 1991, UserId = 1, SeasonId = 104, Date = new DateTime(2024, 11, 30), Kilograms = 764, Product = "IGC Octubre", State = "Árbol", Variety = "Picual", Efficiency = 16.55, TotalOil = 126.44, AcidityPercentage = 0.3, Grease = 39.68, OliveTrees = 17, Description = "Alrededor de la casa" },
            new OliveTicket { Id = -5005, TicketNumber = 2050, UserId = 1, SeasonId = 104, Date = new DateTime(2024, 12, 1), Kilograms = 812, Product = "IGC Octubre", State = "Árbol", Variety = "Picual", Efficiency = 15.78, TotalOil = 128.13, AcidityPercentage = 0.14, Grease = 38.28, OliveTrees = 12, Description = "Continuar con la huerta" },
            new OliveTicket { Id = -5006, TicketNumber = 2615, UserId = 1, SeasonId = 104, Date = new DateTime(2024, 12, 6), Kilograms = 1112, Product = "IGC Octubre", State = "Árbol", Variety = "Picual", Efficiency = 17.26, TotalOil = 191.93, AcidityPercentage = 0.33, Grease = 40.26, OliveTrees = 15, Description = "Continuar con la huerta" },
            new OliveTicket { Id = -5007, TicketNumber = 2775, UserId = 1, SeasonId = 104, Date = new DateTime(2024, 12, 7), Kilograms = 1094, Product = "IGC Octubre", State = "Árbol", Variety = "Picual", Efficiency = 18.16, TotalOil = 198.67, AcidityPercentage = 0.33, Grease = 41.68, OliveTrees = 11, Description = "Continuar con la huerta" },
            new OliveTicket { Id = -5008, TicketNumber = 2843, UserId = 1, SeasonId = 104, Date = new DateTime(2024, 12, 8), Kilograms = 1048, Product = "IGC Octubre", State = "Árbol", Variety = "Picual", Efficiency = 17.49, TotalOil = 183.3, AcidityPercentage = 0.13, Grease = 41.63, OliveTrees = 11, Description = "Continuar con la huerta" },
            new OliveTicket { Id = -5009, TicketNumber = 2990, UserId = 1, SeasonId = 104, Date = new DateTime(2024, 12, 9), Kilograms = 1016, Product = "IGC Octubre", State = "Árbol", Variety = "Picual", Efficiency = 17.71, TotalOil = 179.93, AcidityPercentage = 0.23, Grease = 38.96, OliveTrees = 10, Description = "Continuar con la huerta" },
            new OliveTicket { Id = -5010, TicketNumber = 3540, UserId = 1, SeasonId = 104, Date = new DateTime(2024, 12, 14), Kilograms = 1015, Product = "IGC Diciembre", State = "Árbol", Variety = "Picual", Efficiency = 19.97, TotalOil = 202.7, AcidityPercentage = 0.11, Grease = 42.71, OliveTrees = 11, Description = "Continuar con la huerta" },
            new OliveTicket { Id = -5011, TicketNumber = 3621, UserId = 1, SeasonId = 104, Date = new DateTime(2024, 12, 15), Kilograms = 1228, Product = "IGC Diciembre", State = "Árbol", Variety = "Picual", Efficiency = 17.96, TotalOil = 220.55, AcidityPercentage = 0.16, Grease = 39.4, OliveTrees = 12, Description = "Continuar con la huerta, altura peral" },
            new OliveTicket { Id = -5012, TicketNumber = 4103, UserId = 1, SeasonId = 104, Date = new DateTime(2024, 12, 20), Kilograms = 752, Product = "IGC Diciembre", State = "Árbol", Variety = "Picual", Efficiency = 19.17, TotalOil = 144.16, AcidityPercentage = 0.27, Grease = 40.33, OliveTrees = 7, Description = "Continuar con la huerta" },
            new OliveTicket { Id = -5013, TicketNumber = 4305, UserId = 1, SeasonId = 104, Date = new DateTime(2024, 12, 21), Kilograms = 1076, Product = "IGC Diciembre", State = "Árbol", Variety = "Picual", Efficiency = 19.82, TotalOil = 213.26, AcidityPercentage = 0.45, Grease = 40.55, OliveTrees = 13, Description = "Continuar con la huerta" },
            new OliveTicket { Id = -5014, TicketNumber = 4629, UserId = 1, SeasonId = 104, Date = new DateTime(2024, 12, 24), Kilograms = 876, Product = "IGC Diciembre", State = "Árbol", Variety = "Picual", Efficiency = 19.28, TotalOil = 168.89, AcidityPercentage = 0.26, Grease = 39.38, OliveTrees = 9, Description = "Continuar con la huerta" },
            new OliveTicket { Id = -5015, TicketNumber = 4878, UserId = 1, SeasonId = 104, Date = new DateTime(2024, 12, 27), Kilograms = 825, Product = "IGC Diciembre", State = "Árbol", Variety = "Picual", Efficiency = 19.27, TotalOil = 158.98, AcidityPercentage = 0.32, Grease = 39.3, OliveTrees = 9, Description = "Continuar con la huerta" },
            new OliveTicket { Id = -5016, TicketNumber = 5020, UserId = 1, SeasonId = 104, Date = new DateTime(2024, 12, 28), Kilograms = 1091, Product = "IGC Diciembre", State = "Árbol", Variety = "Picual", Efficiency = 20.42, TotalOil = 222.78, AcidityPercentage = 0.34, Grease = 39.97, OliveTrees = 14, Description = "Continuar con la huerta" },
            new OliveTicket { Id = -5017, TicketNumber = 5125, UserId = 1, SeasonId = 104, Date = new DateTime(2024, 12, 29), Kilograms = 1221, Product = "IGC Diciembre", State = "Árbol", Variety = "Picual", Efficiency = 20.9, TotalOil = 255.19, AcidityPercentage = 0.23, Grease = 39.45, OliveTrees = 23, Description = "Continuar con la huerta" },
            new OliveTicket { Id = -5018, TicketNumber = 5318, UserId = 1, SeasonId = 104, Date = new DateTime(2024, 12, 31), Kilograms = 553, Product = "IGC Diciembre", State = "Árbol", Variety = "Picual", Efficiency = 21.49, TotalOil = 118.84, AcidityPercentage = 0.38, Grease = 40.25, OliveTrees = 11, Description = "Terminar en el río" },
            new OliveTicket { Id = -5019, TicketNumber = 5635, UserId = 1, SeasonId = 104, Date = new DateTime(2025, 1, 4), Kilograms = 952, Product = "IGC Enero", State = "Árbol", Variety = "Picual", Efficiency = 20.37, TotalOil = 193.92, AcidityPercentage = 0.67, Grease = 40.46, OliveTrees = 27, Description = "Terminar bajo casa" },
            new OliveTicket { Id = -5020, TicketNumber = 5794, UserId = 1, SeasonId = 104, Date = new DateTime(2025, 1, 5), Kilograms = 447, Product = "IGC Suelo", State = "Suelo", Variety = "Picual", Efficiency = 22.15, TotalOil = 99.01, AcidityPercentage = 1.86, Grease = 40.46, OliveTrees = 0, Description = "Suelo de toda la huerta" },
            new OliveTicket { Id = -5021, TicketNumber = 6252, UserId = 1, SeasonId = 104, Date = new DateTime(2025, 1, 10), Kilograms = 642, Product = "IGC Enero", State = "Árbol", Variety = "Picual", Efficiency = 19.4, TotalOil = 124.55, AcidityPercentage = 0.71, Grease = 37.25, OliveTrees = 12, Description = "Comenzar por encima del camino" },
            new OliveTicket { Id = -5022, TicketNumber = 6405, UserId = 1, SeasonId = 104, Date = new DateTime(2025, 1, 11), Kilograms = 1060, Product = "IGC Enero", State = "Árbol", Variety = "Picual", Efficiency = 19.47, TotalOil = 206.38, AcidityPercentage = 0.74, Grease = 37.85, OliveTrees = 15, Description = "Continuar encima del camino" },
            new OliveTicket { Id = -5023, TicketNumber = 6429, UserId = 1, SeasonId = 104, Date = new DateTime(2025, 1, 12), Kilograms = 336, Product = "IGC Suelo", State = "Suelo", Variety = "Picual", Efficiency = 21.81, TotalOil = 73.28, AcidityPercentage = 1.5, Grease = 37.89, OliveTrees = 0, Description = "Suelo de encima del camino" },
            new OliveTicket { Id = -5024, TicketNumber = 6482, UserId = 1, SeasonId = 104, Date = new DateTime(2025, 1, 12), Kilograms = 944, Product = "IGC Enero", State = "Árbol", Variety = "Picual", Efficiency = 18.39, TotalOil = 173.6, AcidityPercentage = 0.72, Grease = 35.4, OliveTrees = 13, Description = "Continuar encima del camino" },
            new OliveTicket { Id = -5025, TicketNumber = 7228, UserId = 1, SeasonId = 104, Date = new DateTime(2025, 1, 18), Kilograms = 1119, Product = "IGC Enero", State = "Árbol", Variety = "Picual", Efficiency = 21.28, TotalOil = 238.12, AcidityPercentage = 0.62, Grease = 38.0, OliveTrees = 23, Description = "Palos y arriba" },
            new OliveTicket { Id = -5026, TicketNumber = 7259, UserId = 1, SeasonId = 104, Date = new DateTime(2025, 1, 19), Kilograms = 527, Product = "IGC Enero", State = "Árbol", Variety = "Picual", Efficiency = 20.78, TotalOil = 109.51, AcidityPercentage = 0.51, Grease = 37.62, OliveTrees = 27, Description = "Terminar arriba vuelo" },
            new OliveTicket { Id = -5027, TicketNumber = 7321, UserId = 1, SeasonId = 104, Date = new DateTime(2025, 1, 19), Kilograms = 273, Product = "IGC Suelo", State = "Suelo", Variety = "Picual", Efficiency = 22.83, TotalOil = 62.33, AcidityPercentage = 1.49, Grease = 39.24, OliveTrees = 0, Description = "Suelo de los últimos olivos" }
        );

        // Seed olive tickets 23/24
        modelBuilder.Entity<OliveTicket>().HasData(
            new OliveTicket { Id = -4001, TicketNumber = 362, UserId = 1, SeasonId = 103, Date = new DateTime(2023, 11, 12), Kilograms = 342, Product = "IGC Noviembre", State = "Árbol", Variety = "Picual", Efficiency = 14.51, TotalOil = 49.62, AcidityPercentage = 0.18, Grease = 36.76, OliveTrees = 60 },
            new OliveTicket { Id = -4002, TicketNumber = 666, UserId = 1, SeasonId = 103, Date = new DateTime(2023, 11, 19), Kilograms = 663, Product = "IGC Noviembre", State = "Árbol", Variety = "Picual", Efficiency = 15.94, TotalOil = 105.68, AcidityPercentage = 0.11, Grease = 37.36, OliveTrees = 39 },
            new OliveTicket { Id = -4003, TicketNumber = 1054, UserId = 1, SeasonId = 103, Date = new DateTime(2023, 11, 26), Kilograms = 831, Product = "IGC Noviembre", State = "Árbol", Variety = "Picual", Efficiency = 17.38, TotalOil = 144.43, AcidityPercentage = 0.25, Grease = 36.56, OliveTrees = 41 },
            new OliveTicket { Id = -4004, TicketNumber = 1375, UserId = 1, SeasonId = 103, Date = new DateTime(2023, 12, 7), Kilograms = 336, Product = "IGC Diciembre", State = "Árbol", Variety = "Picual", Efficiency = 18.13, TotalOil = 60.92, AcidityPercentage = 0.42, Grease = 38.68, OliveTrees = 16 },
            new OliveTicket { Id = -4005, TicketNumber = 1501, UserId = 1, SeasonId = 103, Date = new DateTime(2023, 12, 10), Kilograms = 446, Product = "IGC Diciembre", State = "Árbol", Variety = "Picual", Efficiency = 15.81, TotalOil = 70.51, AcidityPercentage = 0.2, Grease = 38.79, OliveTrees = 64 },
            new OliveTicket { Id = -4006, TicketNumber = 1950, UserId = 1, SeasonId = 103, Date = new DateTime(2023, 12, 17), Kilograms = 720, Product = "IGC Diciembre", State = "Árbol", Variety = "Picual", Efficiency = 16.92, TotalOil = 121.82, AcidityPercentage = 0.24, Grease = 39.06, OliveTrees = 41 },
            new OliveTicket { Id = -4007, TicketNumber = 2451, UserId = 1, SeasonId = 103, Date = new DateTime(2023, 12, 24), Kilograms = 524, Product = "IGC Diciembre", State = "Árbol", Variety = "Picual", Efficiency = 17.62, TotalOil = 92.33, AcidityPercentage = 0.22, Grease = 36.9, OliveTrees = 48 },
            new OliveTicket { Id = -4008, TicketNumber = 2999, UserId = 1, SeasonId = 103, Date = new DateTime(2024, 1, 5), Kilograms = 168, Product = "IGC Suelo", State = "Suelo", Variety = "Picual", Efficiency = 19.94, TotalOil = 33.5, AcidityPercentage = 2.92, Grease = 43.0, OliveTrees = 0 },
            new OliveTicket { Id = -4009, TicketNumber = 0, UserId = 1, SeasonId = 103, Date = new DateTime(2023, 12, 8), Kilograms = 677, Product = "Molino", State = "Árbol", Variety = "Picual", Efficiency = 12.11, TotalOil = 81.98, AcidityPercentage = 0, Grease = 0, OliveTrees = 26, Description = "Viaje al molino para aceite propio" }
        );

        // Seed olive tickets 22/23
        modelBuilder.Entity<OliveTicket>().HasData(
            new OliveTicket { Id = -3001, TicketNumber = 939, UserId = 1, SeasonId = 102, Date = new DateTime(2022, 12, 4), Kilograms = 746, Product = "IGC Diciembre", State = "Árbol", Variety = "Picual", Efficiency = 19.67, TotalOil = 146.74, AcidityPercentage = 0.29, Grease = 43.08, OliveTrees = 31 },
            new OliveTicket { Id = -3002, TicketNumber = 1055, UserId = 1, SeasonId = 102, Date = new DateTime(2022, 12, 8), Kilograms = 400, Product = "IGC Diciembre", State = "Árbol", Variety = "Picual", Efficiency = 20.06, TotalOil = 80.24, AcidityPercentage = 0.27, Grease = 44.19, OliveTrees = 9 },
            new OliveTicket { Id = -3003, TicketNumber = 1074, UserId = 1, SeasonId = 102, Date = new DateTime(2022, 12, 10), Kilograms = 512, Product = "IGC Diciembre", State = "Árbol", Variety = "Picual", Efficiency = 19.17, TotalOil = 98.15, AcidityPercentage = 0.27, Grease = 42.89, OliveTrees = 12 },
            new OliveTicket { Id = -3004, TicketNumber = 1122, UserId = 1, SeasonId = 102, Date = new DateTime(2022, 12, 17), Kilograms = 628, Product = "IGC Diciembre", State = "Árbol", Variety = "Picual", Efficiency = 18.65, TotalOil = 117.12, AcidityPercentage = 0.35, Grease = 43.52, OliveTrees = 13 },
            new OliveTicket { Id = -3005, TicketNumber = 1173, UserId = 1, SeasonId = 102, Date = new DateTime(2022, 12, 18), Kilograms = 338, Product = "IGC Diciembre", State = "Árbol", Variety = "Picual", Efficiency = 19.16, TotalOil = 64.76, AcidityPercentage = 0.29, Grease = 46.38, OliveTrees = 19 },
            new OliveTicket { Id = -3006, TicketNumber = 1819, UserId = 1, SeasonId = 102, Date = new DateTime(2022, 12, 26), Kilograms = 808, Product = "IGC Diciembre", State = "Árbol", Variety = "Picual", Efficiency = 19.69, TotalOil = 159.1, AcidityPercentage = 0.27, Grease = 45.17, OliveTrees = 16 },
            new OliveTicket { Id = -3007, TicketNumber = 2271, UserId = 1, SeasonId = 102, Date = new DateTime(2022, 12, 31), Kilograms = 532, Product = "IGC Diciembre", State = "Árbol", Variety = "Picual", Efficiency = 20.31, TotalOil = 108.05, AcidityPercentage = 0.28, Grease = 44.74, OliveTrees = 11 },
            new OliveTicket { Id = -3008, TicketNumber = 2288, UserId = 1, SeasonId = 102, Date = new DateTime(2023, 1, 2), Kilograms = 620, Product = "IGC Diciembre", State = "Árbol", Variety = "Picual", Efficiency = 20.12, TotalOil = 124.74, AcidityPercentage = 0.28, Grease = 43.27, OliveTrees = 12 },
            new OliveTicket { Id = -3009, TicketNumber = 2513, UserId = 1, SeasonId = 102, Date = new DateTime(2023, 1, 7), Kilograms = 1095, Product = "IGC Diciembre", State = "Árbol", Variety = "Picual", Efficiency = 20.48, TotalOil = 224.26, AcidityPercentage = 0.26, Grease = 44.29, OliveTrees = 17 },
            new OliveTicket { Id = -3010, TicketNumber = 2617, UserId = 1, SeasonId = 102, Date = new DateTime(2023, 1, 7), Kilograms = 1077, Product = "IGC Diciembre", State = "Árbol", Variety = "Picual", Efficiency = 20.07, TotalOil = 216.15, AcidityPercentage = 0.26, Grease = 43.26, OliveTrees = 18 },
            new OliveTicket { Id = -3011, TicketNumber = 3045, UserId = 1, SeasonId = 102, Date = new DateTime(2023, 1, 14), Kilograms = 899, Product = "IGC Diciembre", State = "Árbol", Variety = "Picual", Efficiency = 20.81, TotalOil = 187.08, AcidityPercentage = 0.27, Grease = 44.47, OliveTrees = 28 },
            new OliveTicket { Id = -3012, TicketNumber = 3103, UserId = 1, SeasonId = 102, Date = new DateTime(2023, 1, 15), Kilograms = 1007, Product = "IGC Diciembre", State = "Árbol", Variety = "Picual", Efficiency = 21.63, TotalOil = 217.81, AcidityPercentage = 0.28, Grease = 45.32, OliveTrees = 22 },
            new OliveTicket { Id = -3013, TicketNumber = 3439, UserId = 1, SeasonId = 102, Date = new DateTime(2023, 1, 22), Kilograms = 683, Product = "IGC Suelo", State = "Suelo", Variety = "Picual", Efficiency = 22.16, TotalOil = 151.35, AcidityPercentage = 2.21, Grease = 44.12, OliveTrees = 0 },
            new OliveTicket { Id = -3014, TicketNumber = 3480, UserId = 1, SeasonId = 102, Date = new DateTime(2023, 1, 22), Kilograms = 347, Product = "IGC Diciembre", State = "Árbol", Variety = "Picual", Efficiency = 19.32, TotalOil = 67.04, AcidityPercentage = 0.44, Grease = 40.5, OliveTrees = 19 },
            new OliveTicket { Id = -3015, TicketNumber = 3881, UserId = 1, SeasonId = 102, Date = new DateTime(2023, 1, 29), Kilograms = 896, Product = "IGC Suelo", State = "Suelo", Variety = "Picual", Efficiency = 19.62, TotalOil = 175.8, AcidityPercentage = 0.71, Grease = 39.67, OliveTrees = 49 },
            new OliveTicket { Id = -3016, TicketNumber = 4137, UserId = 1, SeasonId = 102, Date = new DateTime(2023, 2, 5), Kilograms = 729, Product = "IGC Suelo", State = "Suelo", Variety = "Picual", Efficiency = 21.76, TotalOil = 158.63, AcidityPercentage = 0.49, Grease = 41.56, OliveTrees = 46 }
        );

        // Seed olive tickets 21/22
        modelBuilder.Entity<OliveTicket>().HasData(
            new OliveTicket { Id = -2001, TicketNumber = 2371, UserId = 1, SeasonId = 101, Date = new DateTime(2021, 12, 4), Kilograms = 690, Product = "Aceituna (1)", State = "Árbol", Variety = "Picual", Efficiency = 22.13, TotalOil = 152.7, AcidityPercentage = 0.19, Grease = 45.56, OliveTrees = 34 },
            new OliveTicket { Id = -2002, TicketNumber = 2717, UserId = 1, SeasonId = 101, Date = new DateTime(2021, 12, 7), Kilograms = 636, Product = "Aceituna (1)", State = "Árbol", Variety = "Picual", Efficiency = 24.86, TotalOil = 158.11, AcidityPercentage = 0.16, Grease = 48.61, OliveTrees = 28 },
            new OliveTicket { Id = -2003, TicketNumber = 2751, UserId = 1, SeasonId = 101, Date = new DateTime(2021, 12, 8), Kilograms = 563, Product = "Aceituna (1)", State = "Árbol", Variety = "Picual", Efficiency = 22.52, TotalOil = 126.79, AcidityPercentage = 0.11, Grease = 43.74, OliveTrees = 19 },
            new OliveTicket { Id = -2004, TicketNumber = 3113, UserId = 1, SeasonId = 101, Date = new DateTime(2021, 12, 11), Kilograms = 821, Product = "Aceituna (1)", State = "Árbol", Variety = "Picual", Efficiency = 22.48, TotalOil = 184.56, AcidityPercentage = 0.13, Grease = 42.39, OliveTrees = 22 },
            new OliveTicket { Id = -2005, TicketNumber = 3190, UserId = 1, SeasonId = 101, Date = new DateTime(2021, 12, 12), Kilograms = 676, Product = "Aceituna (1)", State = "Árbol", Variety = "Picual", Efficiency = 23.67, TotalOil = 160.01, AcidityPercentage = 0.15, Grease = 45.0, OliveTrees = 19 },
            new OliveTicket { Id = -2006, TicketNumber = 3936, UserId = 1, SeasonId = 101, Date = new DateTime(2021, 12, 18), Kilograms = 835, Product = "Aceituna (1)", State = "Árbol", Variety = "Picual", Efficiency = 23.16, TotalOil = 193.39, AcidityPercentage = 0.25, Grease = 41.16, OliveTrees = 29 },
            new OliveTicket { Id = -2007, TicketNumber = 4016, UserId = 1, SeasonId = 101, Date = new DateTime(2021, 12, 19), Kilograms = 929, Product = "Aceituna (1)", State = "Árbol", Variety = "Picual", Efficiency = 23.2, TotalOil = 215.53, AcidityPercentage = 0.22, Grease = 43.33, OliveTrees = 31 },
            new OliveTicket { Id = -2008, TicketNumber = 4265, UserId = 1, SeasonId = 101, Date = new DateTime(2021, 12, 26), Kilograms = 228, Product = "Aceituna (1)", State = "Árbol", Variety = "Picual", Efficiency = 19.97, TotalOil = 45.53, AcidityPercentage = 0.27, Grease = 39.57, OliveTrees = 9 },
            new OliveTicket { Id = -2009, TicketNumber = 4265, UserId = 1, SeasonId = 101, Date = new DateTime(2021, 12, 26), Kilograms = 485, Product = "Hojiblanca", State = "Árbol", Variety = "Hojiblanca", Efficiency = 19.97, TotalOil = 96.86, AcidityPercentage = 0.27, Grease = 39.57, OliveTrees = 18 },
            new OliveTicket { Id = -2010, TicketNumber = 4719, UserId = 1, SeasonId = 101, Date = new DateTime(2021, 12, 31), Kilograms = 709, Product = "Hojiblanca", State = "Árbol", Variety = "Hojiblanca", Efficiency = 17.75, TotalOil = 125.85, AcidityPercentage = 0.26, Grease = 36.55, OliveTrees = 21 },
            new OliveTicket { Id = -2011, TicketNumber = 4884, UserId = 1, SeasonId = 101, Date = new DateTime(2022, 1, 2), Kilograms = 661, Product = "Aceituna (1)", State = "Árbol", Variety = "Picual", Efficiency = 20.15, TotalOil = 133.19, AcidityPercentage = 0.26, Grease = 38.92, OliveTrees = 21 },
            new OliveTicket { Id = -2012, TicketNumber = 5328, UserId = 1, SeasonId = 101, Date = new DateTime(2022, 1, 7), Kilograms = 745, Product = "Hojiblanca", State = "Árbol", Variety = "Hojiblanca", Efficiency = 21.98, TotalOil = 163.75, AcidityPercentage = 0.26, Grease = 41.91, OliveTrees = 24 },
            new OliveTicket { Id = -2013, TicketNumber = 5574, UserId = 1, SeasonId = 101, Date = new DateTime(2022, 1, 8), Kilograms = 601, Product = "Aceituna (2)", State = "Árbol", Variety = "Picual", Efficiency = 24.71, TotalOil = 148.51, AcidityPercentage = 0.25, Grease = 44.4, OliveTrees = 13 }
        );

        // Seed olive tickets 20/21
        modelBuilder.Entity<OliveTicket>().HasData(
            new OliveTicket { Id = -1001, TicketNumber = 1378, UserId = 1, SeasonId = 100, Date = new DateTime(2020, 11, 21), Kilograms = 938, Product = "Aceituna (1)", State = "Árbol", Variety = "Picual", Efficiency = 15.74, TotalOil = 147.64, AcidityPercentage = 0.23, Grease = 32.58, OliveTrees = 17 },
            new OliveTicket { Id = -1002, TicketNumber = 1438, UserId = 1, SeasonId = 100, Date = new DateTime(2020, 11, 22), Kilograms = 939, Product = "Aceituna (1)", State = "Árbol", Variety = "Picual", Efficiency = 16.84, TotalOil = 158.13, AcidityPercentage = 0.19, Grease = 31.76, OliveTrees = 11 },
            new OliveTicket { Id = -1003, TicketNumber = 2356, UserId = 1, SeasonId = 100, Date = new DateTime(2020, 12, 5), Kilograms = 893, Product = "Aceituna (1)", State = "Árbol", Variety = "Picual", Efficiency = 16.53, TotalOil = 147.61, AcidityPercentage = 0.3, Grease = 36.75, OliveTrees = 12 },
            new OliveTicket { Id = -1004, TicketNumber = 2478, UserId = 1, SeasonId = 100, Date = new DateTime(2020, 12, 6), Kilograms = 958, Product = "Aceituna (1)", State = "Árbol", Variety = "Picual", Efficiency = 17.11, TotalOil = 163.91, AcidityPercentage = 0.34, Grease = 36.13, OliveTrees = 12 },
            new OliveTicket { Id = -1005, TicketNumber = 2740, UserId = 1, SeasonId = 100, Date = new DateTime(2020, 12, 12), Kilograms = 1042, Product = "Aceituna (1)", State = "Árbol", Variety = "Picual", Efficiency = 16.7, TotalOil = 174.01, AcidityPercentage = 0.2, Grease = 35.46, OliveTrees = 12 },
            new OliveTicket { Id = -1006, TicketNumber = 2899, UserId = 1, SeasonId = 100, Date = new DateTime(2020, 12, 13), Kilograms = 1152, Product = "Aceituna (1)", State = "Árbol", Variety = "Picual", Efficiency = 17.87, TotalOil = 205.86, AcidityPercentage = 0.23, Grease = 35.23, OliveTrees = 10 },
            new OliveTicket { Id = -1007, TicketNumber = 3700, UserId = 1, SeasonId = 100, Date = new DateTime(2020, 12, 19), Kilograms = 917, Product = "Aceituna (1)", State = "Árbol", Variety = "Picual", Efficiency = 16.33, TotalOil = 149.75, AcidityPercentage = 0.5, Grease = 36.93, OliveTrees = 9 },
            new OliveTicket { Id = -1008, TicketNumber = 3733, UserId = 1, SeasonId = 100, Date = new DateTime(2020, 12, 20), Kilograms = 761, Product = "Aceituna (1)", State = "Árbol", Variety = "Picual", Efficiency = 19.09, TotalOil = 145.28, AcidityPercentage = 0.29, Grease = 42.87, OliveTrees = 8 },
            new OliveTicket { Id = -1009, TicketNumber = 4451, UserId = 1, SeasonId = 100, Date = new DateTime(2020, 12, 24), Kilograms = 797, Product = "Aceituna (1)", State = "Árbol", Variety = "Picual", Efficiency = 18.81, TotalOil = 149.92, AcidityPercentage = 0.35, Grease = 39.28, OliveTrees = 10 },
            new OliveTicket { Id = -1010, TicketNumber = 4458, UserId = 1, SeasonId = 100, Date = new DateTime(2020, 12, 26), Kilograms = 916, Product = "Aceituna (1)", State = "Árbol", Variety = "Picual", Efficiency = 19.38, TotalOil = 177.52, AcidityPercentage = 0.26, Grease = 40.42, OliveTrees = 10 },
            new OliveTicket { Id = -1011, TicketNumber = 4648, UserId = 1, SeasonId = 100, Date = new DateTime(2020, 12, 26), Kilograms = 1002, Product = "Aceituna (1)", State = "Árbol", Variety = "Picual", Efficiency = 19.75, TotalOil = 197.9, AcidityPercentage = 0.3, Grease = 40.2, OliveTrees = 18 },
            new OliveTicket { Id = -1012, TicketNumber = 4837, UserId = 1, SeasonId = 100, Date = new DateTime(2020, 12, 27), Kilograms = 885, Product = "Aceituna (1)", State = "Árbol", Variety = "Picual", Efficiency = 20.38, TotalOil = 180.36, AcidityPercentage = 0.25, Grease = 39.27, OliveTrees = 9 },
            new OliveTicket { Id = -1013, TicketNumber = 5394, UserId = 1, SeasonId = 100, Date = new DateTime(2020, 12, 31), Kilograms = 891, Product = "Aceituna (1)", State = "Árbol", Variety = "Picual", Efficiency = 20.02, TotalOil = 178.38, AcidityPercentage = 0.24, Grease = 38.59, OliveTrees = 9 },
            new OliveTicket { Id = -1014, TicketNumber = 5682, UserId = 1, SeasonId = 100, Date = new DateTime(2021, 1, 3), Kilograms = 1054, Product = "Aceituna (1)", State = "Árbol", Variety = "Picual", Efficiency = 20.7, TotalOil = 218.18, AcidityPercentage = 0.26, Grease = 38.66, OliveTrees = 11 },
            new OliveTicket { Id = -1015, TicketNumber = 6072, UserId = 1, SeasonId = 100, Date = new DateTime(2021, 1, 7), Kilograms = 1234, Product = "Aceituna (1)", State = "Árbol", Variety = "Picual", Efficiency = 20.56, TotalOil = 253.71, AcidityPercentage = 0.26, Grease = 39.05, OliveTrees = 16 },
            new OliveTicket { Id = -1016, TicketNumber = 6134, UserId = 1, SeasonId = 100, Date = new DateTime(2021, 1, 10), Kilograms = 758, Product = "Aceituna (1)", State = "Árbol", Variety = "Picual", Efficiency = 22.2, TotalOil = 168.28, AcidityPercentage = 0.45, Grease = 43.12, OliveTrees = 10 },
            new OliveTicket { Id = -1017, TicketNumber = 6198, UserId = 1, SeasonId = 100, Date = new DateTime(2021, 1, 10), Kilograms = 789, Product = "Aceituna (1)", State = "Árbol", Variety = "Picual", Efficiency = 19.44, TotalOil = 153.38, AcidityPercentage = 0.23, Grease = 37.62, OliveTrees = 16 },
            new OliveTicket { Id = -1018, TicketNumber = 7201, UserId = 1, SeasonId = 100, Date = new DateTime(2021, 1, 16), Kilograms = 927, Product = "Aceituna (1)", State = "Árbol", Variety = "Picual", Efficiency = 23.01, TotalOil = 213.3, AcidityPercentage = 0.22, Grease = 41.84, OliveTrees = 22 },
            new OliveTicket { Id = -1019, TicketNumber = 7389, UserId = 1, SeasonId = 100, Date = new DateTime(2021, 1, 17), Kilograms = 1113, Product = "Aceituna (1)", State = "Árbol", Variety = "Picual", Efficiency = 22.03, TotalOil = 245.19, AcidityPercentage = 0.21, Grease = 40.09, OliveTrees = 16 },
            new OliveTicket { Id = -1020, TicketNumber = 7978, UserId = 1, SeasonId = 100, Date = new DateTime(2021, 1, 23), Kilograms = 806, Product = "Aceituna (2)", State = "Árbol", Variety = "Picual", Efficiency = 19.77, TotalOil = 159.35, AcidityPercentage = 0.22, Grease = 36.5, OliveTrees = 9 },
            new OliveTicket { Id = -1021, TicketNumber = 8580, UserId = 1, SeasonId = 100, Date = new DateTime(2021, 1, 30), Kilograms = 1139, Product = "Aceituna (2)", State = "Árbol", Variety = "Picual", Efficiency = 20.55, TotalOil = 234.07, AcidityPercentage = 0.17, Grease = 37.56, OliveTrees = 17 },
            new OliveTicket { Id = -1022, TicketNumber = 8623, UserId = 1, SeasonId = 100, Date = new DateTime(2021, 1, 31), Kilograms = 220, Product = "Aceituna (2)", State = "Suelo", Variety = "Picual", Efficiency = 20.5, TotalOil = 45.1, AcidityPercentage = 1.22, Grease = 36.36, OliveTrees = 0, Description = "12 suelo" },
            new OliveTicket { Id = -1023, TicketNumber = 8686, UserId = 1, SeasonId = 100, Date = new DateTime(2021, 1, 31), Kilograms = 1171, Product = "Aceituna (1)", State = "Árbol", Variety = "Picual", Efficiency = 20.61, TotalOil = 241.34, AcidityPercentage = 0.23, Grease = 38.26, OliveTrees = 18 },
            new OliveTicket { Id = -1024, TicketNumber = 9437, UserId = 1, SeasonId = 100, Date = new DateTime(2021, 2, 5), Kilograms = 459, Product = "Aceituna (2)", State = "Árbol", Variety = "Picual", Efficiency = 20.68, TotalOil = 94.92, AcidityPercentage = 0.91, Grease = 36.43, OliveTrees = 15 },
            new OliveTicket { Id = -1025, TicketNumber = 9550, UserId = 1, SeasonId = 100, Date = new DateTime(2021, 2, 6), Kilograms = 947, Product = "Aceituna (1)", State = "Árbol", Variety = "Picual", Efficiency = 18.89, TotalOil = 178.89, AcidityPercentage = 0.28, Grease = 36.75, OliveTrees = 21 },
            new OliveTicket { Id = -1026, TicketNumber = 9656, UserId = 1, SeasonId = 100, Date = new DateTime(2021, 2, 7), Kilograms = 508, Product = "Aceituna (2)", State = "Suelo", Variety = "Picual", Efficiency = 22.4, TotalOil = 113.79, AcidityPercentage = 1.24, Grease = 40.07, OliveTrees = 0, Description = "21 suelo" },
            new OliveTicket { Id = -1027, TicketNumber = 0, UserId = 1, SeasonId = 100, Date = new DateTime(2021, 1, 1), Kilograms = 588, Product = "Molino", State = "Árbol", Variety = "Mezcla", Efficiency = 10.9, TotalOil = 64.09, AcidityPercentage = 0, Grease = 0, OliveTrees = 21, Description = "Molino: 4 picudos (22.22%), 4 marteños (22.22%), 10 lucentinos (55.55%), resto lucentinos pequeños" }
        );
    }
}