using back.models;
using back.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace back.DataBase;

public class Context(DbContextOptions<Context> options) : IdentityDbContext<User, IdentityRole<int>, int>(options)
{
    public DbSet<Funko> Funkos { get; set; } = null!;
    public DbSet<Categoria> Categories { get; set; } = null!;
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder); // Necesario para Identity
        SeedData(modelBuilder); // Llamamos al metodo para poblar la BD
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        //CATEGORÍAS
        var idAnime = 1;
        var idVideojuegos = 2;
        var idPeliculas = 3;
        var idSeries = 4;
        var c1 = new Categoria { Id = idAnime, Nombre = "ANIME"};
        var c2 = new Categoria { Id = idVideojuegos, Nombre =  "VIDEOJUEGOS"};
        var c3 = new Categoria { Id = idPeliculas, Nombre = "PELÍCULAS" };
        var c4 = new Categoria { Id = idSeries, Nombre = "SERIES"};
        modelBuilder.Entity<Categoria>().HasData(c1, c2, c3, c4);

        //FUNKOS
        modelBuilder.Entity<Funko>().HasData(
            new Funko { 
                Id = 1, 
                Nombre = "Goku Super Saiyan", 
                Precio = 16.99, 
                CategoriaId = c1.Id, // ANIME
                Imagen = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRPDsAqCh5sNxAUxgPfgnKy0nuIEVD4pgEJ6IsdyABgMbbRONYmrYkNbt4r2oTnlZ5At342LOq4gNVoLhNrQ5XQXTtR1sCYBlr5htHLBFHo&s=10"
            },
            new Funko { 
                Id = 2, 
                Nombre = "Naruto Uzumaki", 
                Precio = 15.99, 
                CategoriaId = c1.Id, // ANIME
                Imagen = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTFEPE2vIVJKxh6henhGgK5IjSOgeMFZDKknC0puVmUKKRKOkzHnL4eSo7CnIncwcztqIqYK4eyq047-DB7g5Akkmm3cplqShRkjfHlDlgM&s=10"
            },
            new Funko { 
                Id = 3, 
                Nombre = "Master Chief (Halo)", 
                Precio = 18.50, 
                CategoriaId = c2.Id, // VIDEOJUEGOS
                Imagen = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcS8N7MHaSvV8vVLbZJnch7cakuru9DzvVeGCQus3zsc7akI6Th93ettXxu8i0t1qBKVoow4uPNVSLN4ArdPiE_3O5kCzVrA3VXNLVjbHNx3&s=10"
            },
            new Funko { 
                Id = 4, 
                Nombre = "Kratos (God of War)", 
                Precio = 19.99, 
                CategoriaId = c2.Id, // VIDEOJUEGOS
                Imagen = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSxEtcH2Z0sG7uqfLInnSczi27SoTLPNUsEHagYYTEBXTibn8tXLZp0f9_6Jiac6l_YEWFduRpIaAi5f5qtumrev5oOmzWyAhLSFTFfqpxw&s=10"
            },
            new Funko { 
                Id = 5, 
                Nombre = "Darth Vader", 
                Precio = 17.50, 
                CategoriaId = c3.Id, // PELÍCULAS
                Imagen = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQmygRUHDGY13ay262wr_n6zQNcNGQPFJC-WdlGkjB6eclDWZPXpidO7Ag4foLK0QNIJFLyIr7RrD_aZdRhvYoJB8t57yZZfMImOT2TDvpE&s=10"
            },
            new Funko { 
                Id = 6, 
                Nombre = "Harry Potter", 
                Precio = 14.99, 
                CategoriaId = c3.Id, // PELÍCULAS
                Imagen = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcROlUs5kT3DhH-f6ZH3NH0d1VE5Iac77HNqkPAhTEMmf-rGKBu_xhrM994moMz1VRM9M4o6gPWzHoT5sQsxoc6QhYEwSSTdy7TrT4frjSRQ0A&s=10"
            },
            new Funko { 
                Id = 7, 
                Nombre = "Batman (The Dark Knight)", 
                Precio = 16.50, 
                CategoriaId = c3.Id, // PELÍCULAS
                Imagen = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSGqDMS3OiAgqZaF85R8FL0NF29TuIf76K2bJg0zMWh87VxB3Z7yYbCJb1O85qezje_P_DmLsMNARTSR6u4t3w_aGgD_Ims91c-19CHKC-j&s=10https://i.imgur.com/DJgL0Qh.png"
            },
            new Funko { 
                Id = 8, 
                Nombre = "Walter White", 
                Precio = 15.50, 
                CategoriaId = c4.Id, // SERIES
                Imagen = "https://upload.wikimedia.org/wikipedia/en/0/03/Walter_White_S5B.png"
            },
            new Funko { 
                Id = 9, 
                Nombre = "Eleven (Stranger Things)", 
                Precio = 14.50, 
                CategoriaId = c4.Id, // SERIES
                Imagen = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSFctNOszK98_0rDZXbYlnLPvUNEIR1QFzsSI6TORQWu6LUfKFKs9a75um2WtVWAZF2NuCxwag75Z5d-Tu4uZjeFqPzRmJUerXLvVWXNPrh&s=10"
            },
            new Funko { 
                Id = 10, 
                Nombre = "Levi Ackerman", 
                Precio = 18.00, 
                CategoriaId = c1.Id, // ANIME
                Imagen = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcR0ozHYJ-T_0pL-FrXLESknmeNQHu_mx5QXWib9AML8XRwF1Wb3Bxr_z_m5BfFXGwSPWZ_6feNxZEocz9MJYruhq0PlRH5TgcJyx_Hq5gbz&s=10"
            }
        );
    }
}