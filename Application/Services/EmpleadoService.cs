using PracticaDDD.Application.Interfaces;
using PracticaDDD.Domain.Entities;
using PracticaDDD.Domain.Repositories;

namespace PracticaDDD.Application.Services;

public class EmpleadoService : IEmpleadoService
{
    private readonly IEmpleadoRepository _repo;

    public EmpleadoService(IEmpleadoRepository repo)
    {
        _repo = repo;
    }

    public Task<List<Empleado>> GetAll() => _repo.GetAll();
    public Task<Empleado?> GetById(int id) => _repo.GetById(id);
    public Task<Empleado> Add(Empleado emp) => _repo.Add(emp);
    public Task<Empleado> Update(Empleado emp) => _repo.Update(emp);
    public Task<bool> Delete(int id) => _repo.Delete(id);
}
