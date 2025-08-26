using SpecialChem.Models;

namespace SpecialChem.Repositories;

public interface IUserRepository
{
    IEnumerable<User> GetAll();
    User? GetById(int id);
    User Add(User user);
    User? Update(User user);
    bool Delete(int id);

}
