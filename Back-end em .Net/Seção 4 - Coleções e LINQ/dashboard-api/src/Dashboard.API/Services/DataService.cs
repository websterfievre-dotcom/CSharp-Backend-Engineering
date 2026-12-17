namespace Dashboard.API.Services;
using Dashboard.API.Repository;
using Dashboard.API.Models;

public class DataService
{
    private readonly IDataRepository _repository;
    public DataService(IDataRepository repository)
    {
        _repository = repository;
    }

}