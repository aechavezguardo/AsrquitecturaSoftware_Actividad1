using System;
using System.Collections.Generic;
using System.Linq;
using StepStore.Models;

namespace StepStore.Repositories
{
    public class UsuarioRepository : IUsuarioRepository, IDisposable
    {
        private readonly ApplicationDbContext _context;

        public UsuarioRepository()
        {
            _context = new ApplicationDbContext();
        }

        public Usuario ObtenerPorEmail(string email)
        {
            return _context.Usuarios.FirstOrDefault(u => u.Email == email && u.Activo);
        }

        public Usuario ObtenerPorId(int id)
        {
            return _context.Usuarios.Find(id);
        }

        public IEnumerable<Usuario> ObtenerTodos()
        {
            return _context.Usuarios.Where(u => u.Activo).OrderBy(u => u.Nombre).ToList();
        }

        public void Agregar(Usuario usuario)
        {
            _context.Usuarios.Add(usuario);
            _context.SaveChanges();
        }

        public bool ExisteEmail(string email)
        {
            return _context.Usuarios.Any(u => u.Email == email);
        }

        public void Dispose() { _context?.Dispose(); }
    }
}
