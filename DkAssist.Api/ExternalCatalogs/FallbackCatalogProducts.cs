using DkAssist.Api.Models;

namespace DkAssist.Api.ExternalCatalogs;

internal static class FallbackCatalogProducts
{
    internal static List<ProveedorProducto> FakeStore() =>
    [
        new()
        {
            Id = 1,
            Title = "Fjallraven - Foldsack No. 1 Backpack",
            Price = 109.95m,
            Description = "Mochila de uso diario con compartimento para laptop.",
            Category = "men's clothing",
            Image = "https://fakestoreapi.com/img/81fPKd-2AYL._AC_SL1500_t.png",
            Source = "FakeStore API"
        },
        new()
        {
            Id = 2,
            Title = "Mens Casual Premium Slim Fit T-Shirts",
            Price = 22.30m,
            Description = "Playera casual ligera y cómoda para uso diario.",
            Category = "men's clothing",
            Image = "https://fakestoreapi.com/img/71-3HjGNDUL._AC_SY879._SX._UX._SY._UY_t.png",
            Source = "FakeStore API"
        },
        new()
        {
            Id = 9,
            Title = "WD 2TB Elements Portable External Hard Drive",
            Price = 64m,
            Description = "Disco duro externo portátil USB 3.0 de alta capacidad.",
            Category = "electronics",
            Image = "https://fakestoreapi.com/img/61IBBVJvSDL._AC_SY879_t.png",
            Source = "FakeStore API"
        }
    ];

    internal static List<ProveedorProducto> DummyJson() =>
    [
        new()
        {
            Id = 1,
            Title = "Essence Mascara Lash Princess",
            Price = 9.99m,
            Description = "Mascara conocida por volumen y longitud.",
            Category = "beauty",
            Image = "https://cdn.dummyjson.com/product-images/beauty/essence-mascara-lash-princess/thumbnail.webp",
            Source = "DummyJSON"
        },
        new()
        {
            Id = 6,
            Title = "Calvin Klein CK One",
            Price = 49.99m,
            Description = "Fragancia unisex fresca para uso diario.",
            Category = "fragrances",
            Image = "https://cdn.dummyjson.com/product-images/fragrances/calvin-klein-ck-one/thumbnail.webp",
            Source = "DummyJSON"
        },
        new()
        {
            Id = 11,
            Title = "Annibale Colombo Bed",
            Price = 1899.99m,
            Description = "Cama elegante fabricada con materiales premium.",
            Category = "furniture",
            Image = "https://cdn.dummyjson.com/product-images/furniture/annibale-colombo-bed/thumbnail.webp",
            Source = "DummyJSON"
        }
    ];
}
