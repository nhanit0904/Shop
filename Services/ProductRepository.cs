using LaptopStore.Models;

namespace LaptopStore.Services;

/// <summary>Dữ liệu laptop mẫu (lưu trong bộ nhớ). Ảnh minh họa dạng SVG nằm ở wwwroot/images/products.</summary>
public static class ProductRepository
{
    public static readonly List<Product> All =
    [
        new() { Id = 1,  Brand = "Apple",  Name = "MacBook Air 13 M4 (2025)",        Category = "Mỏng nhẹ",  Price = 26990000,
                Cpu = "Apple M4 (10 nhân CPU)", Ram = 16, Storage = "SSD 256GB", Screen = "13.6\" Liquid Retina", Gpu = "GPU 8 nhân", Weight = 1.24,
                Rating = 4.9, IsNew = true, Popularity = 1, Image = "macbook-air-m4.svg", Background = "#eef0f3" },
        new() { Id = 2,  Brand = "Dell",   Name = "Dell Inspiron 15 3530",           Category = "Văn phòng", Price = 15490000, OldPrice = 16990000,
                Cpu = "Intel Core i5-1334U", Ram = 16, Storage = "SSD 512GB", Screen = "15.6\" FHD 120Hz", Gpu = "Intel Iris Xe", Weight = 1.62,
                Rating = 4.5, Popularity = 2, Image = "dell-inspiron-3530.svg", Background = "#e8eef7" },
        new() { Id = 3,  Brand = "Lenovo", Name = "Lenovo Legion 5 16IRX9",          Category = "Gaming",    Price = 42490000,
                Cpu = "Intel Core i7-14650HX", Ram = 32, Storage = "SSD 1TB", Screen = "16\" WQXGA 165Hz", Gpu = "NVIDIA RTX 4060 8GB", Weight = 2.40,
                Rating = 4.8, IsNew = true, Popularity = 3, Image = "lenovo-legion5.svg", Background = "#ececef" },
        new() { Id = 4,  Brand = "HP",     Name = "HP Victus 15-fa1139TX",           Category = "Gaming",    Price = 19990000, OldPrice = 22490000,
                Cpu = "Intel Core i5-12450H", Ram = 16, Storage = "SSD 512GB", Screen = "15.6\" FHD 144Hz", Gpu = "NVIDIA RTX 3050 6GB", Weight = 2.29,
                Rating = 4.6, Popularity = 4, Image = "hp-victus15.svg", Background = "#eef3f6" },
        new() { Id = 5,  Brand = "Asus",   Name = "Asus Vivobook 15 OLED A1505VA",   Category = "Văn phòng", Price = 16990000, OldPrice = 18490000,
                Cpu = "Intel Core i5-13500H", Ram = 16, Storage = "SSD 512GB", Screen = "15.6\" FHD OLED", Gpu = "Intel Iris Xe", Weight = 1.70,
                Rating = 4.6, Popularity = 5, Image = "asus-vivobook15-oled.svg", Background = "#eef3ee" },
        new() { Id = 6,  Brand = "Apple",  Name = "MacBook Pro 14 M4 Pro (2024)",    Category = "Đồ họa",    Price = 49990000,
                Cpu = "Apple M4 Pro (12 nhân CPU)", Ram = 24, Storage = "SSD 512GB", Screen = "14.2\" Liquid Retina XDR", Gpu = "GPU 16 nhân", Weight = 1.60,
                Rating = 4.9, Popularity = 6, Image = "macbook-pro14-m4pro.svg", Background = "#f1f1f1" },
        new() { Id = 7,  Brand = "Dell",   Name = "Dell XPS 13 9350",                Category = "Mỏng nhẹ",  Price = 42990000,
                Cpu = "Intel Core Ultra 7 258V", Ram = 16, Storage = "SSD 512GB", Screen = "13.4\" FHD+ 120Hz", Gpu = "Intel Arc 140V", Weight = 1.19,
                Rating = 4.7, Popularity = 7, Image = "dell-xps13.svg", Background = "#efede8" },
        new() { Id = 8,  Brand = "Asus",   Name = "Asus ROG Strix G16 G614JV",       Category = "Gaming",    Price = 38990000,
                Cpu = "Intel Core i7-13650HX", Ram = 16, Storage = "SSD 1TB", Screen = "16\" FHD+ 165Hz", Gpu = "NVIDIA RTX 4060 8GB", Weight = 2.50,
                Rating = 4.7, Popularity = 8, Image = "asus-rog-strix-g16.svg", Background = "#f3eeee" },
        new() { Id = 9,  Brand = "Lenovo", Name = "Lenovo ThinkPad E14 Gen 6",       Category = "Văn phòng", Price = 21990000,
                Cpu = "Intel Core Ultra 5 125U", Ram = 16, Storage = "SSD 512GB", Screen = "14\" WUXGA IPS", Gpu = "Intel Graphics", Weight = 1.44,
                Rating = 4.6, Popularity = 9, Image = "lenovo-thinkpad-e14.svg", Background = "#ececef" },
        new() { Id = 10, Brand = "Acer",   Name = "Acer Swift Go 14 SFG14-73",       Category = "Mỏng nhẹ",  Price = 21490000,
                Cpu = "Intel Core Ultra 5 125H", Ram = 16, Storage = "SSD 512GB", Screen = "14\" 2.8K OLED 90Hz", Gpu = "Intel Arc Graphics", Weight = 1.32,
                Rating = 4.5, IsNew = true, Popularity = 10, Image = "acer-swift-go14.svg", Background = "#e6f0f0" },
        new() { Id = 11, Brand = "MSI",    Name = "MSI Katana 15 B13VFK",            Category = "Gaming",    Price = 26490000, OldPrice = 28990000,
                Cpu = "Intel Core i7-13620H", Ram = 16, Storage = "SSD 512GB", Screen = "15.6\" FHD 144Hz", Gpu = "NVIDIA RTX 4060 8GB", Weight = 2.25,
                Rating = 4.5, Popularity = 11, Image = "msi-katana15.svg", Background = "#f5eeee" },
        new() { Id = 12, Brand = "HP",     Name = "HP Pavilion 14-dv2073TU",         Category = "Văn phòng", Price = 17290000,
                Cpu = "Intel Core i5-1235U", Ram = 16, Storage = "SSD 512GB", Screen = "14\" FHD IPS", Gpu = "Intel Iris Xe", Weight = 1.41,
                Rating = 4.4, Popularity = 12, Image = "hp-pavilion14.svg", Background = "#e8eef7" },
        new() { Id = 13, Brand = "Lenovo", Name = "Lenovo Yoga Pro 7 14IMH9",        Category = "Đồ họa",    Price = 32990000,
                Cpu = "Intel Core Ultra 7 155H", Ram = 32, Storage = "SSD 1TB", Screen = "14.5\" 3K 120Hz", Gpu = "Intel Arc Graphics", Weight = 1.49,
                Rating = 4.7, IsNew = true, Popularity = 13, Image = "lenovo-yoga-pro7.svg", Background = "#f4f0df" },
        new() { Id = 14, Brand = "Acer",   Name = "Acer Aspire 7 A715-76G",          Category = "Gaming",    Price = 17990000,
                Cpu = "Intel Core i5-12450H", Ram = 8, Storage = "SSD 512GB", Screen = "15.6\" FHD 144Hz", Gpu = "NVIDIA RTX 2050 4GB", Weight = 2.10,
                Rating = 4.3, Popularity = 14, Image = "acer-aspire7.svg", Background = "#eef3ea" },
        new() { Id = 15, Brand = "MSI",    Name = "MSI Modern 14 C13M",              Category = "Văn phòng", Price = 12990000, OldPrice = 14490000,
                Cpu = "Intel Core i5-1335U", Ram = 8, Storage = "SSD 512GB", Screen = "14\" FHD IPS", Gpu = "Intel Iris Xe", Weight = 1.40,
                Rating = 4.3, Popularity = 15, Image = "msi-modern14.svg", Background = "#eef0f3" },
    ];

    public static IEnumerable<string> Brands => All.Select(p => p.Brand).Distinct().Order();

    public static Product? Find(int id) => All.FirstOrDefault(p => p.Id == id);
}
