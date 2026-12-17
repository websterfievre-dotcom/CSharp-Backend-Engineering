namespace User.API.Repository;

using Newtonsoft.Json;
using User.API.Models;

public class UserRepository : IUserRepository
{
    private static List<UserModel> _users = new List<UserModel>();
    public UserRepository()
    {
        LoadData();
    }
    public void Add(UserModel user)
    {
        var nextId = _users.First(x => x.Id == _users.Max(u => u.Id)).Id + 1;
        user.Id = nextId;
        _users.Add(user);
    }

    public UserModel? GetByEmail(string Email)
    {
        return _users.Where(u => u.Email == Email).FirstOrDefault();
    }
    private void LoadData()
    {
        using (StreamReader r = new StreamReader("data/users.json"))
        {
            string json = r.ReadToEnd();
            _users = JsonConvert.DeserializeObject<List<UserModel>>(json)!;
        }
    }
}