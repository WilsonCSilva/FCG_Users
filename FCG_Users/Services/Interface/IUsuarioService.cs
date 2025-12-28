using FCG_Users.Models;

namespace FCG_Users.Services.Interface
{
    public interface IUsuarioService
    {
        Task<IEnumerable<Usuario>> ListarUsuariosAsync();
        Task<Usuario> BuscarPorIdAsync(int id);
        Task CriarUsuarioAsync(Usuario usuario);
        Task AtualizarUsuarioAsync(Usuario usuario);
        Task RemoverUsuarioAsync(int id);
    }
}
