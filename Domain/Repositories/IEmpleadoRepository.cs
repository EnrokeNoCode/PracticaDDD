using PracticaDDD.Domain.Entities;

namespace PracticaDDD.Domain.Repositories;

public interface IEmpleadoRepository
{
    Task<List<Empleado>> GetAll();
    Task<Empleado?> GetById(int id);
    Task<Empleado> Add(Empleado empleado);
    Task<Empleado> Update(Empleado empleado);
    Task<bool> Delete(int id);
}

