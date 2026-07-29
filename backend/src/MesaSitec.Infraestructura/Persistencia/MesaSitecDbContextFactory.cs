using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MesaSitec.Infraestructura.Persistencia;

/// <summary>Permite `dotnet ef migrations add` sin depender del host de la Api.</summary>
public class MesaSitecDbContextFactory : IDesignTimeDbContextFactory<MesaSitecDbContext>
{
    public MesaSitecDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<MesaSitecDbContext>();
        optionsBuilder.UseSqlite("Data Source=mesasitec_design.db");
        return new MesaSitecDbContext(optionsBuilder.Options, new NoOpCurrentUsuario());
    }
}
