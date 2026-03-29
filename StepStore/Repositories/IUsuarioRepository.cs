using System.Collections.Generic;
using StepStore.Models;

namespace StepStore.Repositories
{
    public interface IUsuarioRepository
    {
        Usuario ObtenerPorEmail(string email);
        Usuario ObtenerPorId(int id);
        IEnumerable<Usuario> ObtenerTodos();
        void Agregar(Usuario usuario);
        bool ExisteEmail(string email);
    }
}
