using PracticaDDD.Domain.Entities;
using PracticaDDD.Domain.Repositories;
using PracticaDDD.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace PracticaDDD.Infrastructure.Repositories;

public class EmpleadoRepository : IEmpleadoRepository
{
    private readonly DbConector _context;

    public EmpleadoRepository(DbConector context)
    {
        _context = context;
    }

    public async Task<List<Empleado>> GetAll()
        => await _context.Empleados.ToListAsync();

    public async Task<Empleado?> GetById(int id)
        => await _context.Empleados.FindAsync(id);

    public async Task<Empleado> Add(Empleado empleado)
    {
        _context.Empleados.Add(empleado);
        await _context.SaveChangesAsync();
        return empleado;
    }

    public async Task<Empleado> Update(Empleado empleado)
    {
        _context.Empleados.Update(empleado);
        await _context.SaveChangesAsync();
        return empleado;
    }

    public async Task<bool> Delete(int id)
    {
        var emp = await _context.Empleados.FindAsync(id);
        if (emp == null) return false;

        _context.Empleados.Remove(emp);
        await _context.SaveChangesAsync();
        return true;
    }
}