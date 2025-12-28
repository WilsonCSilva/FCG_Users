using FCG_Users.Models;

namespace FCG_Users.Repositories.Interface
{
    public interface IUsuarioRepository
    {
        Task<IEnumerable<Usuario>> GetAllAsync();
        Task<Usuario> GetByIdAsync(int id);
        Task AddAsync(Usuario usuario);
        Task AddRangeAsync(IEnumerable<Usuario> usuarios);
        Task UpdateAsync(Usuario usuario);
        Task DeleteAsync(int id);
    }
}
