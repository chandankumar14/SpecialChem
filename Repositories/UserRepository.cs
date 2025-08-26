using SpecialChem.Models;
using SpecialChem.Data;
using System.Collections.Generic;
using System.Linq;
using SpecialChem.Repositories;
namespace SpecialChem.Repositories;

public class UserRepository : IUserRepository
{
    private readonly List<User> _users;

    public UserRepository()
    {
        _users = UserData.Users;
    }

    public IEnumerable<User> GetAll() => _users;

    public User? GetById(int id) => _users.FirstOrDefault(u => u.Id == id);

    public User Add(User user)
    {
        user.Id = _users.Max(u => u.Id) + 1;
        _users.Add(user);
        return user;
    }

    public User? Update(User user)
    {
        var existing = GetById(user.Id);
        if (existing != null)
        {
            _users.Remove(existing);
            _users.Add(user);
            return user;
        }
        return null;
    }

    public bool Delete(int id)
    {
        var user = GetById(id);
        if (user != null)
        {
            _users.Remove(user);
            return true;
        }
        return false;
    }
}
