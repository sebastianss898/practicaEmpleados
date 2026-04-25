namespace GestionEmployes.Data;

using GestionEmployes.Models;
using Microsoft.EntityFrameworkCore;

public class GestionEmployesContext: DbContext

{
    public GestionEmployesContext(DbContextOptions<GestionEmployesContext>options): base(options) { } 
    public DbSet<Empleado> Empleadospleados{get; set;}
    public DbSet<Proyecto> Proyectos{get; set;}
    public DbSet<Departamento> Departamentos{get; set;}
    public DbSet<AsignacionProyecto> AsignacionProyectos{get; set;}
}