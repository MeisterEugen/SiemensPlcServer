using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace SiemensPlcServer.Data;

public sealed class PlcDbContextFactory : IDesignTimeDbContextFactory<PlcDbContext>
{
    public PlcDbContext CreateDbContext(string[] args)
    {
        var cs = Environment.GetEnvironmentVariable("ConnectionStrings__PlcDb")
                 ?? "Host=localhost;Database=plchmi;Username=plchmi;Password=dev";
        var o = new DbContextOptionsBuilder<PlcDbContext>().UseNpgsql(cs).Options;
        return new PlcDbContext(o);
    }
}
