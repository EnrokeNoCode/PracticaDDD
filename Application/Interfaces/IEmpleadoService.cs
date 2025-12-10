using PracticaDDD.Domain.Entities;

namespace PracticaDDD.Application.Interfaces;

public interface IEmpleadoService
{
    Task<List<Empleado>> GetAll();
    Task<Empleado?> GetById(int id);
    Task<Empleado> Add(Empleado empleado);
    Task<Empleado> Update(Empleado empleado);
    Task<bool> Delete(int id);
}
