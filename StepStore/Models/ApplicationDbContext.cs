using System;
using System.Data.Entity;
using System.Security.Cryptography;
using System.Text;

namespace StepStore.Models
{
    /// <summary>
    /// PATRÓN SINGLETON aplicado: Una única instancia del contexto por request.
    /// PATRÓN REPOSITORY: Este contexto es consumido únicamente por los repositorios.
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext() : base("StepStoreContext")
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<ItemPedido> ItemsPedido { get; set; }
        public DbSet<Inventario> Inventario { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Pedido>()
                .HasMany(p => p.Items)
                .WithRequired(i => i.Pedido)
                .HasForeignKey(i => i.PedidoId)
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<Producto>()
                .HasOptional(p => p.Inventario)
                .WithRequired(i => i.Producto);

            modelBuilder.Entity<Inventario>()
                .HasRequired(i => i.Producto)
                .WithOptional(p => p.Inventario);

            base.OnModelCreating(modelBuilder);
        }

        // Factory Method para crear instancia
        public static ApplicationDbContext Create()
        {
            return new ApplicationDbContext();
        }
    }

    /// <summary>
    /// Inicializador de base de datos con datos semilla.
    /// Se ejecuta una vez al iniciar la app si la BD no existe.
    /// </summary>
    public class StepStoreDbInitializer : CreateDatabaseIfNotExists<ApplicationDbContext>
    {
        protected override void Seed(ApplicationDbContext context)
        {
            // ---- USUARIOS SEMILLA ----
            var admin = new Usuario
            {
                Nombre = "Administrador Sistema",
                Email = "admin@stepstore.com",
                PasswordHash = HashPassword("admin123"),
                Rol = "admin",
                FechaRegistro = DateTime.Now
            };
            var cliente = new Usuario
            {
                Nombre = "Carlos Pérez",
                Email = "carlos@demo.com",
                PasswordHash = HashPassword("demo123"),
                Rol = "cliente",
                FechaRegistro = DateTime.Now
            };
            context.Usuarios.Add(admin);
            context.Usuarios.Add(cliente);
            context.SaveChanges();

            // ---- PRODUCTOS SEMILLA ----
            var productos = new[]
            {
                new Producto { Nombre = "Air Runner Pro", Marca = "Nike", Categoria = "Deportivos", Precio = 320000, Stock = 15, Tallas = "38,39,40,41,42,43", Colores = "Negro,Blanco,Rojo", Icono = "", Rating = 4.8m, Descripcion = "Zapatilla de alto rendimiento para corredores profesionales. Suela de goma con amortiguacion Air Max." },
                new Producto { Nombre = "Velocity X", Marca = "Adidas", Categoria = "Deportivos", Precio = 280000, Stock = 8, Tallas = "37,38,39,40,41,42", Colores = "Azul,Negro,Gris", Icono = "", Rating = 4.6m, Descripcion = "Diseñada para maxima velocidad y comodidad en pista. Tecnologia Boost." },
                new Producto { Nombre = "ClassicStep", Marca = "Clarks", Categoria = "Casuales", Precio = 195000, Stock = 20, Tallas = "38,39,40,41,42,43,44", Colores = "Marrón,Beige,Negro", Icono = "", Rating = 4.5m, Descripcion = "Elegancia casual para el dia a dia con suela de cuero genuino." },
                new Producto { Nombre = "UrbanWalk", Marca = "Vans", Categoria = "Casuales", Precio = 150000, Stock = 30, Tallas = "36,37,38,39,40,41,42", Colores = "Blanco,Negro,Verde", Icono = "", Rating = 4.3m, Descripcion = "El clasico urbano perfecto para cualquier atuendo. Lona resistente." },
                new Producto { Nombre = "Executive Oxford", Marca = "Bally", Categoria = "Formales", Precio = 480000, Stock = 10, Tallas = "39,40,41,42,43,44", Colores = "Negro,Marron", Icono = "", Rating = 4.9m, Descripcion = "Oxford de cuero genuino para ocasiones formales y corporativas. Acabado premium." },
                new Producto { Nombre = "Derby Elite", Marca = "Florsheim", Categoria = "Formales", Precio = 390000, Stock = 12, Tallas = "38,39,40,41,42,43", Colores = "Negro,Cafe", Icono = "", Rating = 4.7m, Descripcion = "Elegancia atemporal con la comodidad moderna. Cuero italiano." },
                new Producto { Nombre = "TrailBlazer", Marca = "Merrell", Categoria = "Deportivos", Precio = 260000, Stock = 18, Tallas = "38,39,40,41,42,43,44", Colores = "Verde,Gris,Naranja", Icono = "", Rating = 4.4m, Descripcion = "Bota deportiva para senderismo y aventura extrema. Impermeable." },
                new Producto { Nombre = "SlipOn Classic", Marca = "Toms", Categoria = "Casuales", Precio = 120000, Stock = 25, Tallas = "36,37,38,39,40,41", Colores = "Azul,Rojo,Amarillo", Icono = "", Rating = 4.2m, Descripcion = "Comodo y ligero, perfecto para el calor colombiano." },
            };

            foreach (var p in productos)
            {
                context.Productos.Add(p);
            }
            context.SaveChanges();

            // ---- INVENTARIO SEMILLA ----
            foreach (var p in productos)
            {
                context.Inventario.Add(new Inventario
                {
                    ProductoId = p.ProductoId,
                    StockActual = p.Stock,
                    StockMinimo = 5,
                    UltimaActualizacion = DateTime.Now
                });
            }
            context.SaveChanges();

            base.Seed(context);
        }

        /// <summary>
        /// SEGURIDAD: Hash SHA256 para contraseñas (en producción usar BCrypt o PBKDF2)
        /// </summary>
        public static string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password + "StepStore_Salt_2024"));
                var sb = new StringBuilder();
                foreach (var b in bytes) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
    }
}
