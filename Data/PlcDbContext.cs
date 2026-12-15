using System;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace SiemensPlcServer.Data;

[Table("plc_event")]
[Index(nameof(TsUtc))]
[Index(nameof(Code), nameof(TsUtc))]
public sealed class PlcEventRecord
{
    [Column("id")]      public long Id { get; set; }
    [Column("ts")]      public DateTime TsUtc { get; set; }
    [Column("code")]    public int Code { get; set; }        // 0x2101…0x2803
    [Column("name")]    public string Name { get; set; } = "";
    [Column("is_on")]   public bool IsOn { get; set; }       // фронт 0→1 / 1→0
}

[Table("plc_command")]
[Index(nameof(TsUtc))]
[Index(nameof(Tag), nameof(TsUtc))]
public sealed class PlcCommandRecord
{
    [Column("id")]            public long Id { get; set; }
    [Column("ts")]            public DateTime TsUtc { get; set; }
    [Column("request_id")]    public Guid RequestId { get; set; }
    [Column("tag")]           public string Tag { get; set; } = "";
    [Column("value", TypeName = "jsonb")] public string ValueJson { get; set; } = "null";
    [Column("plc_type")]      public string? PlcType { get; set; }   // Real / Int / Bool
    [Column("clr_type")]      public string? ClrType { get; set; }   // Single / Int16 / Boolean
    [Column("pulse_ms")]      public int PulseMs { get; set; }
    [Column("ok")]            public bool Ok { get; set; }
    [Column("error")]         public string? Error { get; set; }
    [Column("user_name")]     public string? User { get; set; }
    [Column("connection_id")] public string? ConnectionId { get; set; }
}

[Table("telemetry_1s")]
[PrimaryKey(nameof(TsUtc), nameof(Channel))]
public sealed class TelemetrySecond
{
    [Column("ts")]          public DateTime TsUtc { get; set; }
    [Column("channel")]     public short Channel { get; set; }
    [Column("samples")]     public int Samples { get; set; }
    [Column("t_avg")]       public double TAvg { get; set; }
    [Column("t_min")]       public double TMin { get; set; }
    [Column("t_max")]       public double TMax { get; set; }
    [Column("temp_avg")]    public double TempAvg { get; set; }
    [Column("i_avg")]       public double IFiltAvg { get; set; }
    [Column("valid_ratio")] public double ValidRatio { get; set; }   // доля кадров с valid=TRUE
}
public sealed class PlcDbContext : DbContext
{
    public PlcDbContext(DbContextOptions<PlcDbContext> options) : base(options) { }

    public DbSet<PlcEventRecord> Events => Set<PlcEventRecord>();
    public DbSet<PlcCommandRecord> Commands => Set<PlcCommandRecord>();
    public DbSet<TelemetrySecond> Telemetry => Set<TelemetrySecond>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<PlcEventRecord>().Property(x => x.Id).UseIdentityAlwaysColumn();
        b.Entity<PlcEventRecord>().Property(x => x.Name).HasMaxLength(64);

        b.Entity<PlcCommandRecord>().Property(x => x.Id).UseIdentityAlwaysColumn();
        b.Entity<PlcCommandRecord>().Property(x => x.Tag).HasMaxLength(256);
        b.Entity<PlcCommandRecord>().Property(x => x.Error).HasMaxLength(1024);
    }
}
