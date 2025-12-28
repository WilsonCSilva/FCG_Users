using FCG_Users.Models;

namespace FCG_Users.Data
{
    public static class SeedData
    {
        public static IEnumerable<Usuario> GetUsuarios()
        {
            var usuarios = new List<Usuario>
            {
                // Perfis Administrativos
                new Usuario { Nome = "Admin", Email = "admin@fcg.com", SenhaHash = "A9dFj2LpZ7q", Perfil = "Admin" },
                new Usuario { Nome = "Editor", Email = "editor@fcg.com", SenhaHash = "BhYw3eR8tU9", Perfil = "Editor" },
                
                // Perfis de Clientes e Testers
                new Usuario { Nome = "João Silva", Email = "joao.silva45@email.com", SenhaHash = "gT6sP1kVnZ4", Perfil = "Cliente" },
                new Usuario { Nome = "Maria Santos", Email = "maria.santos02@email.com", SenhaHash = "jX2cM7qB3aT", Perfil = "Cliente" },
                new Usuario { Nome = "Pedro Oliveira", Email = "pedro.oliveira89@email.com", SenhaHash = "dL8pK5oN0eQ", Perfil = "Tester" },
                new Usuario { Nome = "Ana Souza", Email = "ana.souza12@email.com", SenhaHash = "hR1tY6uI9oP", Perfil = "Cliente" },
                new Usuario { Nome = "Carlos Rodrigues", Email = "carlos.rodrigues34@email.com", SenhaHash = "wE7zX2cV5bN", Perfil = "Cliente" },
                new Usuario { Nome = "Juliana Ferreira", Email = "juliana.ferreira67@email.com", SenhaHash = "qZ9aS4dF6gH", Perfil = "Tester" },
                new Usuario { Nome = "Lucas Alves", Email = "lucas.alves50@email.com", SenhaHash = "lP3oI1uY8tR", Perfil = "Cliente" },
                new Usuario { Nome = "Fernanda Pereira", Email = "fernanda.pereira23@email.com", SenhaHash = "mB5vC0xZ9qW", Perfil = "Cliente" }
            };
            return usuarios;
        }
    }
}