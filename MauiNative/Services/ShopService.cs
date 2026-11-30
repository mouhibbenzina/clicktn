using System.Security.Cryptography;
using System.Text.Json;

namespace ShopMobileMaui.Services;

public class ShopUser
{
    public int Id { get; set; }
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
    public bool PhoneVerified { get; set; }
    public string Role { get; set; } = "client";
}
public class ShopCategory { public int Id { get; set; } public string Name { get; set; } = ""; }
public class ShopProduct
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public double Price { get; set; }
    public int Stock { get; set; }
    public int? CategoryId { get; set; }
    public string Icon { get; set; } = "BX";
    public string Image { get; set; } = "bx.png";
    public double Rating { get; set; } = 4.5;
    public int ReviewCount { get; set; }
    public bool Featured { get; set; }
    public List<string> Images { get; set; } = new();
    public List<string> Sizes { get; set; } = new();
    public List<string> Colors { get; set; } = new();
}
public class ShopCartLine { public int Id { get; set; } public int ProductId { get; set; } public int Qty { get; set; } public string Size { get; set; } = ""; public string Color { get; set; } = ""; }
public class ShopOrderItem { public int ProductId { get; set; } public string Name { get; set; } = ""; public int Qty { get; set; } public double Price { get; set; } public string Size { get; set; } = ""; public string Color { get; set; } = ""; }
public class ShopOrder
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string UserEmail { get; set; } = "";
    public double Total { get; set; }
    public string Status { get; set; } = "payée";
    public string Method { get; set; } = "par carte";
    public string Address { get; set; } = "";
    public string? Promo { get; set; }
    public string Date { get; set; } = "";
    public int PaymentId { get; set; }
    public string Shipping { get; set; } = "standard";
    public string ReturnStatus { get; set; } = "";
    public List<ShopOrderItem> Items { get; set; } = new();
}
public class ShopReview { public int Id { get; set; } public int ProductId { get; set; } public int Rating { get; set; } public string Comment { get; set; } = ""; public bool Approved { get; set; } public string User { get; set; } = ""; }
public class ShopPromo { public int Id { get; set; } public string Code { get; set; } = ""; public double Discount { get; set; } public string Type { get; set; } = "percent"; public double MinAmount { get; set; } public string? Expiry { get; set; } }
public class ShopReturn { public int Id { get; set; } public int OrderId { get; set; } public string Reason { get; set; } = ""; public string Status { get; set; } = "demandé"; public string Date { get; set; } = ""; }
public class ShopNotification { public int Id { get; set; } public int UserId { get; set; } public string Message { get; set; } = ""; public bool Read { get; set; } }
public class ShopPayment { public int Id { get; set; } public int OrderId { get; set; } public string Method { get; set; } = "par carte"; public string Status { get; set; } = "payée"; public string TransactionId { get; set; } = ""; }
public class ShopAddress { public int Id { get; set; } public int UserId { get; set; } public string Label { get; set; } = "Domicile"; public string Rue { get; set; } = ""; public string Ville { get; set; } = ""; public string CodePostal { get; set; } = ""; public string Pays { get; set; } = "Tunisie"; }
public class ShopStatistic { public int Id { get; set; } public string Periode { get; set; } = ""; public double Ventes { get; set; } public int Commandes { get; set; } }

public class ShopData
{
    public List<ShopUser> Users { get; set; } = new();
    public List<ShopCategory> Categories { get; set; } = new();
    public List<ShopProduct> Products { get; set; } = new();
    public List<ShopCartLine> Cart { get; set; } = new();
    public List<ShopOrder> Orders { get; set; } = new();
    public List<ShopReview> Reviews { get; set; } = new();
    public List<ShopPromo> Promos { get; set; } = new();
    public List<ShopNotification> Notifications { get; set; } = new();
    public List<ShopPayment> Payments { get; set; } = new();
    public List<ShopAddress> Addresses { get; set; } = new();
    public List<ShopStatistic> Statistics { get; set; } = new();
    public List<ShopReturn> Returns { get; set; } = new();
    public List<int> RecentlyViewed { get; set; } = new();
    public List<int> Favorites { get; set; } = new();
}

public class ShopService
{
    private readonly string _file = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "shopmobile.json");
    private static readonly JsonSerializerOptions Opt = new(JsonSerializerDefaults.Web) { WriteIndented = true };
    public ShopData Data { get; private set; } = new();
    public ShopUser? CurrentUser { get; private set; }
    public string? LastError { get; private set; }
    public double ActiveDiscount { get; set; }
    public string? ActivePromo { get; set; }
    public event Action? Changed;

    public ShopService()
    {
        try { if (File.Exists(_file)) Data = JsonSerializer.Deserialize<ShopData>(File.ReadAllText(_file), Opt) ?? new ShopData(); } catch { }
        if (Data.Users.Count == 0) Seed();
        EnsureSeedProducts();
        MigrateOrderOwners();
        Save();
    }

    // Older local data had orders without an owner. Attach them to the demo client
    // so they never appear to visitors or to other accounts.
    private void MigrateOrderOwners()
    {
        var demo = Data.Users.FirstOrDefault(u => u.Role == "client");
        if (demo is null) return;
        foreach (var o in Data.Orders)
        {
            if (o.UserId == 0 && string.IsNullOrWhiteSpace(o.UserEmail))
            {
                o.UserId = demo.Id;
                o.UserEmail = demo.Email;
            }
        }
    }

    private void Seed()
    {
        Data.Users.Add(new ShopUser { Id = 1, Email = "client@clicktn.tn", PasswordHash = Hash("1234"), Name = "Marie Dupont", Phone = "+216 98 12 34 56", Role = "client" });
        Data.Users.Add(new ShopUser { Id = 2, Email = "admin@clicktn.tn", PasswordHash = Hash("1234"), Name = "Administrateur", Phone = "+216 71 12 34 56", Role = "admin" });
        Data.Addresses.Add(new ShopAddress { Id = 1, UserId = 1, Label = "Domicile", Rue = "12 Avenue Habib Bourguiba", Ville = "Tunis", CodePostal = "1000", Pays = "Tunisie" });
        Data.Addresses.Add(new ShopAddress { Id = 2, UserId = 1, Label = "Bureau", Rue = "Rue de la République", Ville = "Sfax", CodePostal = "3000", Pays = "Tunisie" });
        Data.Categories.AddRange(new[] { new ShopCategory { Id = 1, Name = "Électronique" }, new ShopCategory { Id = 2, Name = "Vêtements" }, new ShopCategory { Id = 3, Name = "Maison" } });
        EnsureSeedProducts();
        Data.Promos.Add(new ShopPromo { Id = 1, Code = "PROMO10", Discount = 10, Type = "percent", MinAmount = 0 });
        Data.Promos.Add(new ShopPromo { Id = 2, Code = "BIENVENUE5", Discount = 15.31, Type = "fixed", MinAmount = 61.25 });
        Data.Promos.Add(new ShopPromo { Id = 3, Code = "DCYBAGA", Discount = 50, Type = "percent", MinAmount = 0 });

        var proof = new (int product, int rating, string user, string comment)[] {
            (1, 5, "Camille", "Livraison rapide et son excellent, je recommande."),
            (1, 5, "Thomas", "Autonomie conforme, réduction de bruit bluffante."),
            (1, 4, "Sarah", "Très bon rapport qualité/prix."),
            (3, 5, "Julie", "Suivi santé très pratique au quotidien."),
            (3, 5, "Nicolas", "Autonomie de deux jours, parfait."),
            (3, 4, "Léa", "Jolie montre, légère et confortable."),
            (7, 5, "Ahmed", "Écran magnifique, photo au top."),
            (7, 5, "Emma", "Livré en 24h, emballage soigné."),
            (8, 5, "Antoine", "Machine très rapide pour ce prix."),
            (11, 5, "Inès", "Café parfumé, torréfaction parfaite."),
            (12, 4, "Hugo", "Bon son et étanche, idéal la piscine."),
            (2, 4, "Manon", "Tissu doux, taille bien."),
            (4, 5, "Romain", "Très confortables pour le running."),
            (6, 4, "Chloé", "Beaucoup de rangements, solide."),
            (9, 5, "Louis", "Photos nettes, objectif polyvalent.")
        };
        foreach (var r in proof)
            Data.Reviews.Add(new ShopReview { Id = Data.Reviews.Count + 1, ProductId = r.product, Rating = r.rating, Comment = r.comment, User = r.user, Approved = true });

        var history = new (int[] ids, int[] qty, string status, string date)[] {
            (new[] { 1, 3 }, new[] { 1, 1 }, "livrée", "02/11/2026"),
            (new[] { 7 }, new[] { 1 }, "livrée", "08/11/2026"),
            (new[] { 11, 11 }, new[] { 2, 1 }, "livrée", "14/11/2026"),
            (new[] { 12, 2 }, new[] { 1, 2 }, "expédiée", "20/11/2026"),
            (new[] { 8 }, new[] { 1 }, "livrée", "24/11/2026")
        };
        foreach (var h in history)
        {
            var order = new ShopOrder
            {
                Id = Data.Orders.Count == 0 ? 1 : Data.Orders.Max(o => o.Id) + 1,
                UserId = 1, UserEmail = "client@clicktn.tn",
                Status = h.status, Date = h.date, Address = "Tunis, Tunisie",
                Method = "par carte", Promo = null, Shipping = "standard"
            };
            for (int i = 0; i < h.ids.Length; i++)
            {
                var p = Product(h.ids[i]); if (p is null) continue;
                order.Items.Add(new ShopOrderItem { ProductId = p.Id, Name = p.Name, Qty = h.qty[i], Price = p.Price });
            }
            order.Total = Math.Round(order.Items.Sum(i => i.Price * i.Qty) + 15.28, 2);
            var payment = new ShopPayment { Id = Data.Payments.Count + 1, OrderId = order.Id, Method = "par carte", Status = "payée", TransactionId = Guid.NewGuid().ToString("N")[..12].ToUpperInvariant() };
            Data.Payments.Add(payment); order.PaymentId = payment.Id;
            Data.Orders.Insert(0, order);
        }
    }

    // Product photos are bundled drawables. Firestore may contain older or
    // web-sourced names, so pin every known product back to its local image.
    private static readonly Dictionary<int, string> SeedImages = new()
    {
        [1] = "headphones.png", [2] = "tshirt.png", [3] = "watch.png", [4] = "shoes.png",
        [5] = "lamp.png", [6] = "backpack.png", [7] = "phone.png", [8] = "laptop.png",
        [9] = "camera.png", [10] = "book.png", [11] = "coffee.png", [12] = "speaker.png"
    };

    private bool NormalizeImages()
    {
        bool changed = false;
        foreach (var p in Data.Products)
        {
            if (!SeedImages.TryGetValue(p.Id, out var img)) continue;
            if (p.Image == img && p.Images.Count == 3 && p.Images.All(x => x == img)) continue;
            p.Image = img;
            p.Images = new List<string> { img, img, img };
            changed = true;
        }
        return changed;
    }

    private bool EnsureSeedProducts()
    {
        bool changed = false;
        foreach (var c in new[] { (1, "Électronique"), (2, "Vêtements"), (3, "Maison") })
            if (!Data.Categories.Any(x => x.Id == c.Item1)) { Data.Categories.Add(new ShopCategory { Id = c.Item1, Name = c.Item2 }); changed = true; }

        var seed = new (int id, string n, string d, double p, int s, int c, string i, string img, double rating, bool featured, int reviews)[] {
            (1, "Casque Bluetooth Pro", "Casque sans fil, autonomie 30h, réduction de bruit active.", 275.58, 12, 1, "HP", "headphones.png", 4.8, true, 128),
            (2, "T-shirt Coton", "T-shirt 100% coton, plusieurs tailles disponibles.", 61.22, 30, 2, "TS", "tshirt.png", 4.3, false, 64),
            (3, "Montre Connectée", "Smartwatch avec suivi santé et notifications.", 395.04, 8, 1, "MC", "watch.png", 4.7, true, 215),
            (4, "Chaussures Sport", "Chaussures de running légères et confortables.", 183.71, 15, 2, "CH", "shoes.png", 4.5, false, 87),
            (5, "Lampe Bureau LED", "Lampe LED ajustable avec 3 températures de lumière.", 107.15, 20, 3, "LA", "lamp.png", 4.2, false, 42),
            (6, "Sac à dos", "Sac à dos ordinateur 15 pouces, multiple compartiments.", 137.80, 10, 2, "SB", "backpack.png", 4.4, false, 56),
            (7, "Smartphone X", "Écran 6.5 pouces, 128 Go, appareil photo 48 MP.", 1221.87, 6, 1, "PH", "phone.png", 4.9, true, 312),
            (8, "Laptop 14", "Ordinateur portable 14 pouces, 16 Go RAM, SSD 512 Go.", 2293.68, 4, 1, "LP", "laptop.png", 4.8, true, 94),
            (9, "Appareil Photo", "Appareil photo numérique 24 MP avec objectif 18-55mm.", 1313.74, 5, 1, "CM", "camera.png", 4.6, false, 73),
            (10, "Livre UML", "Guide pratique UML 2.0 et modélisation d'applications.", 76.53, 25, 3, "BK", "book.png", 4.1, false, 38),
            (11, "Café Premium", "Café en grains torréfié, pack de 1 kg.", 48.97, 40, 3, "CF", "coffee.png", 4.7, false, 176),
            (12, "Enceinte Bluetooth", "Enceinte sans fil étanche, 20h d'autonomie.", 214.33, 14, 1, "SP", "speaker.png", 4.5, false, 119)
        };
        foreach (var x in seed)
        {
            var p = Data.Products.FirstOrDefault(p => p.Id == x.id);
            if (p is null)
            {
                Data.Products.Add(new ShopProduct
                {
                    Id = x.id, Name = x.n, Description = x.d, Price = x.p, Stock = x.s,
                    CategoryId = x.c, Icon = x.i, Image = x.img, Rating = x.rating, Featured = x.featured,
                    ReviewCount = x.reviews,
                    Images = new List<string> { x.img, x.img, x.img },
                    Sizes = x.c == 2 ? new List<string> { "S", "M", "L", "XL" } : (x.c == 1 ? new List<string> { "Standard", "Pro" } : new List<string> { "Unique" }),
                    Colors = new List<string> { "Noir", "Bleu", "Rouge" }
                });
                changed = true;
                continue;
            }
            // A bad cloud record can overwrite a product with zero price/rating.
            // Restore those canonical values so no product ever displays 0.00 DT.
            if (p.Price <= 0) { p.Price = x.p; changed = true; }
            if (p.Rating <= 0) { p.Rating = x.rating; changed = true; }
            if (string.IsNullOrWhiteSpace(p.Name)) { p.Name = x.n; changed = true; }
            if (string.IsNullOrWhiteSpace(p.Description)) { p.Description = x.d; changed = true; }
            if (p.CategoryId is null or <= 0) { p.CategoryId = x.c; changed = true; }
        }
        return changed;
    }

    public static string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(Rfc2898DeriveBytes.Pbkdf2(password, salt, 10000, HashAlgorithmName.SHA256, 32));
    }
    public static bool Verify(string password, string stored)
    {
        var p = stored.Split(':');
        if (p.Length != 2) return false;
        var actual = Rfc2898DeriveBytes.Pbkdf2(password, Convert.FromBase64String(p[0]), 10000, HashAlgorithmName.SHA256, 32);
        return CryptographicOperations.FixedTimeEquals(actual, Convert.FromBase64String(p[1]));
    }

    private void Save() { try { File.WriteAllText(_file, JsonSerializer.Serialize(Data, Opt)); } catch { } }
    private void Done() { Save(); Changed?.Invoke(); }
    public bool IsAdmin => CurrentUser?.Role == "admin";
    public bool IsLogged => CurrentUser != null;

    public bool Register(string name, string email, string password, string? phone = null)
    {
        LastError = null;
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password)) { LastError = "Champs requis"; return false; }
        if (Data.Users.Any(u => u.Email == email)) { LastError = "Email déjà utilisé"; return false; }
        CurrentUser = new ShopUser { Id = Data.Users.Count == 0 ? 1 : Data.Users.Max(u => u.Id) + 1, Email = email, PasswordHash = Hash(password), Name = name, Phone = phone ?? "" };
        Data.Users.Add(CurrentUser); Done(); return true;
    }
    public bool Login(string email, string password)
    {
        var u = Data.Users.FirstOrDefault(x => x.Email == email);
        if (u == null || !Verify(password, u.PasswordHash)) { LastError = "Identifiants invalides"; return false; }
        CurrentUser = u; Changed?.Invoke(); return true;
    }
    public void GoogleLogin(string email, string name)
    {
        if (string.IsNullOrWhiteSpace(email)) return;
        var mail = email.Trim();
        var display = string.IsNullOrWhiteSpace(name) ? "Utilisateur Google" : name.Trim();
        var u = Data.Users.FirstOrDefault(x => x.Email == mail);
        if (u == null)
        {
            u = new ShopUser
            {
                Id = Data.Users.Count == 0 ? 1 : Data.Users.Max(x => x.Id) + 1,
                Email = mail,
                PasswordHash = Hash(Guid.NewGuid().ToString()),
                Name = display,
                Role = "client"
            };
            Data.Users.Add(u);
        }
        else if (!string.IsNullOrWhiteSpace(name)) u.Name = display;
        CurrentUser = u; Done();
    }

    public void MarkPhoneVerified(string phone)
    {
        if (CurrentUser is null || string.IsNullOrWhiteSpace(phone)) return;
        CurrentUser.Phone = phone.Trim();
        CurrentUser.PhoneVerified = true;
        Done();
    }

    public bool ResetPassword(string email, string password)
    {
        var u = Data.Users.FirstOrDefault(x => x.Email == email);
        if (u == null) { LastError = "Email inconnu"; return false; }
        u.PasswordHash = Hash(password); Done(); return true;
    }
    public void Logout() { CurrentUser = null; Changed?.Invoke(); }

    public bool UpdateProfile(string name, string email, string? password, string? phone = null)
    {
        if (CurrentUser is null) return false;
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email)) { LastError = "Nom et email requis"; return false; }
        if (Data.Users.Any(u => u.Email == email && u.Id != CurrentUser.Id)) { LastError = "Email déjà utilisé"; return false; }
        CurrentUser.Name = name;
        CurrentUser.Email = email;
        if (phone is not null) CurrentUser.Phone = phone.Trim();
        if (!string.IsNullOrWhiteSpace(password)) CurrentUser.PasswordHash = Hash(password);
        Done(); return true;
    }

    public List<ShopAddress> AddressesFor(int userId) => Data.Addresses.Where(a => a.UserId == userId).ToList();
    public List<ShopAddress> MyAddresses => CurrentUser is null ? new() : AddressesFor(CurrentUser.Id);
    public static string FormatAddress(ShopAddress a) =>
        Loc.T(a.Label) + " : " + a.Rue + ", " + a.CodePostal + " " + Loc.T(a.Ville) + ", " + Loc.T(a.Pays);

    public void AddAddress(string label, string rue, string ville, string codePostal, string pays)
    {
        if (CurrentUser is null) return;
        Data.Addresses.Insert(0, new ShopAddress
        {
            Id = Data.Addresses.Count == 0 ? 1 : Data.Addresses.Max(a => a.Id) + 1,
            UserId = CurrentUser.Id,
            Label = string.IsNullOrWhiteSpace(label) ? "Domicile" : label.Trim(),
            Rue = rue.Trim(), Ville = ville.Trim(), CodePostal = codePostal.Trim(),
            Pays = string.IsNullOrWhiteSpace(pays) ? "Tunisie" : pays.Trim()
        });
        Done();
    }
    public void DeleteAddress(int id)
    {
        if (CurrentUser is null) return;
        Data.Addresses.RemoveAll(a => a.Id == id && a.UserId == CurrentUser.Id);
        Done();
    }
    public void DeleteUser(int id) { Data.Users.RemoveAll(u => u.Id == id && u.Role != "admin"); Done(); }

    public string? CategoryName(ShopProduct p) => Data.Categories.FirstOrDefault(c => c.Id == p.CategoryId)?.Name;
    public List<ShopProduct> Search(string q, string cat)
    {
        var list = Data.Products.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(q)) list = list.Where(p => p.Name.Contains(q, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(cat) && cat != "Tous") list = list.Where(p => CategoryName(p) == cat);
        return list.ToList();
    }
    public ShopProduct? Product(int id) => Data.Products.FirstOrDefault(p => p.Id == id);
    public bool AddToCart(int id) => AddToCart(id, "", "");
    public bool AddToCart(int id, string size, string color)
    {
        var p = Product(id); if (p == null) return false;
        var line = Data.Cart.FirstOrDefault(c => c.ProductId == id);
        if (line != null) { if (line.Qty >= p.Stock) { LastError = "Stock insuffisant"; return false; } line.Qty++; }
        else { if (p.Stock < 1) { LastError = "Rupture de stock"; return false; } Data.Cart.Add(new ShopCartLine { Id = Data.Cart.Count + 1, ProductId = id, Qty = 1, Size = size, Color = color }); }
        Done(); return true;
    }
    public void ChangeQty(int id, int delta)
    {
        var line = Data.Cart.FirstOrDefault(c => c.Id == id); if (line == null) return;
        var p = Product(line.ProductId);
        line.Qty += delta;
        if (line.Qty <= 0) Data.Cart.Remove(line);
        else if (p != null && line.Qty > p.Stock) line.Qty = p.Stock;
        Done();
    }

    public void RemoveFromCart(int cartLineId)
    {
        Data.Cart.RemoveAll(c => c.Id == cartLineId);
        Done();
    }
    public double Subtotal => Data.Cart.Sum(c => { var p = Product(c.ProductId); return p == null ? 0 : p.Price * c.Qty; });
    public const double FreeShippingThreshold = 153.12;
    public double ShippingCost(string shipping = "standard") => shipping == "express" ? 30.59 : (Subtotal >= FreeShippingThreshold ? 0 : 15.28);
    public double FreeShippingRemaining => Math.Max(0, FreeShippingThreshold - Subtotal);
    public int CartCount => Data.Cart.Sum(c => c.Qty);
    public double Total(double discount, string shipping = "standard")
    {
        var promo = PromoValue(ActivePromo, Subtotal);
        if (promo <= 0 && discount > 0) promo = Subtotal * discount / 100;
        return Math.Max(0, Math.Round(Subtotal + ShippingCost(shipping) - promo, 2));
    }
    public ShopOrder? Checkout(string address, bool cash, string? promo, double discount, string shipping = "standard")
    {
        if (!IsLogged || Data.Cart.Count == 0) return null;
        foreach (var c in Data.Cart) { var p = Product(c.ProductId); if (p != null && c.Qty > p.Stock) { LastError = "Stock insuffisant pour " + p.Name; return null; } }
        var shippingCost = ShippingCost(shipping);
        var order = new ShopOrder
        {
            Id = Data.Orders.Count == 0 ? 1 : Data.Orders.Max(o => o.Id) + 1,
            UserId = CurrentUser.Id,
            UserEmail = CurrentUser.Email,
            Total = Math.Max(0, Math.Round(Subtotal + shippingCost - PromoValue(promo, Subtotal), 2)),
            Status = "payée", Method = cash ? "à la livraison" : "par carte",
            Address = address, Promo = promo, Date = DateTime.Now.ToString("dd/MM/yyyy"), Shipping = shipping
        };
        foreach (var c in Data.Cart)
        {
            var p = Product(c.ProductId); if (p == null) continue;
            order.Items.Add(new ShopOrderItem { ProductId = p.Id, Name = p.Name + (string.IsNullOrEmpty(c.Size) ? "" : " / " + c.Size) + (string.IsNullOrEmpty(c.Color) ? "" : " / " + c.Color), Qty = c.Qty, Price = p.Price, Size = c.Size, Color = c.Color });
            p.Stock -= c.Qty;
        }
        var payment = new ShopPayment
        {
            Id = Data.Payments.Count == 0 ? 1 : Data.Payments.Max(p => p.Id) + 1,
            OrderId = order.Id,
            Method = order.Method,
            Status = "payée",
            TransactionId = Guid.NewGuid().ToString("N").ToUpperInvariant()[..12]
        };
        Data.Payments.Add(payment);
        order.PaymentId = payment.Id;
        Data.Orders.Insert(0, order);
        Data.Cart.Clear();
        Notify("Commande #" + order.Id + " confirmée • paiement " + payment.Method);
        Done(); return order;
    }
    public void CancelOrder(int id)
    {
        var o = MyOrder(id); if (o == null || o.Status is not ("payée" or "expédiée")) return;
        foreach (var i in o.Items) { var p = Product(i.ProductId); if (p != null) p.Stock += i.Qty; }
        o.Status = "annulée";
        var payment = Data.Payments.FirstOrDefault(p => p.OrderId == o.Id);
        if (payment is not null) payment.Status = "annulée";
        Notify("Commande #" + id + " annulée, stock restitué"); Done();
    }
    public void SetStatus(int id, string status)
    {
        if (!IsAdmin) return;
        var o = Data.Orders.FirstOrDefault(x => x.Id == id); if (o == null) return;
        o.Status = status; Notify("Commande #" + id + " : " + status); Done();
    }
    private void Notify(string message)
    {
        if (CurrentUser == null) return;
        Data.Notifications.Insert(0, new ShopNotification { Id = Data.Notifications.Count + 1, UserId = CurrentUser.Id, Message = message });
    }
    public List<ShopNotification> MyNotifications => CurrentUser == null ? new() : Data.Notifications.Where(n => n.UserId == CurrentUser.Id).ToList();

    // Only the client who placed an order can see it. Visitors see nothing.
    public List<ShopOrder> MyOrders => CurrentUser is null
        ? new()
        : Data.Orders.Where(o => o.UserId == CurrentUser.Id ||
            (!string.IsNullOrWhiteSpace(o.UserEmail) && o.UserEmail == CurrentUser.Email)).ToList();

    public ShopOrder? MyOrder(int id) => CurrentUser is null
        ? null
        : Data.Orders.FirstOrDefault(o => o.Id == id &&
            (o.UserId == CurrentUser.Id ||
             (!string.IsNullOrWhiteSpace(o.UserEmail) && o.UserEmail == CurrentUser.Email)));
    public void ReadNotifications() { foreach (var n in MyNotifications) n.Read = true; Done(); }

    public bool IsFavorite(int id) => IsLogged && Data.Favorites.Contains(id);
    public void ToggleFavorite(int id)
    {
        if (Data.Favorites.Contains(id)) Data.Favorites.Remove(id); else Data.Favorites.Add(id);
        Done();
    }
    public List<ShopProduct> MyFavorites => Data.Products.Where(p => Data.Favorites.Contains(p.Id)).ToList();
    public void AddReview(int productId, int rating, string comment)
    {
        Data.Reviews.Insert(0, new ShopReview { Id = Data.Reviews.Count + 1, ProductId = productId, Rating = rating, Comment = comment, Approved = false, User = CurrentUser?.Name ?? "" });
        Done();
    }
    public List<ShopReview> ReviewsFor(int productId) => Data.Reviews.Where(r => r.ProductId == productId && r.Approved).ToList();
    public void ModerateReview(int id) { var r = Data.Reviews.FirstOrDefault(x => x.Id == id); if (r != null) { r.Approved = !r.Approved; Done(); } }
    public void DeleteReview(int id) { Data.Reviews.RemoveAll(r => r.Id == id); Done(); }

    public void SaveProduct(ShopProduct p)
    {
        if (p.Id == 0) { p.Id = Data.Products.Count == 0 ? 1 : Data.Products.Max(x => x.Id) + 1; Data.Products.Add(p); }
        Done();
    }
    public void DeleteProduct(int id) { Data.Products.RemoveAll(p => p.Id == id); Done(); }
    public void AddCategory(string name) { if (!string.IsNullOrWhiteSpace(name) && !Data.Categories.Any(c => c.Name == name)) { Data.Categories.Add(new ShopCategory { Id = Data.Categories.Count + 1, Name = name }); Done(); } }
    public void DeleteCategory(int id) { Data.Categories.RemoveAll(c => c.Id == id); Done(); }
    public void AddPromo(string code, double discount) { if (!string.IsNullOrWhiteSpace(code) && !Data.Promos.Any(p => p.Code == code.ToUpperInvariant())) { Data.Promos.Add(new ShopPromo { Id = Data.Promos.Count + 1, Code = code.ToUpperInvariant(), Discount = discount }); Done(); } }
    public void DeletePromo(int id) { Data.Promos.RemoveAll(p => p.Id == id); Done(); }
    public void MarkViewed(int id)
    {
        if (!Data.RecentlyViewed.Contains(id)) Data.RecentlyViewed.Insert(0, id);
        else { Data.RecentlyViewed.Remove(id); Data.RecentlyViewed.Insert(0, id); }
        if (Data.RecentlyViewed.Count > 8) Data.RecentlyViewed.RemoveAt(Data.RecentlyViewed.Count - 1);
        Save();
    }
    public List<ShopProduct> RecentlyViewedProducts => Data.RecentlyViewed.Select(Product).Where(p => p is not null).Cast<ShopProduct>().ToList();
    public List<ShopProduct> Recommendations()
    {
        var viewedCats = RecentlyViewedProducts.Select(p => p.CategoryId).ToList();
        var recs = Data.Products.Where(p => !Data.RecentlyViewed.Contains(p.Id) && viewedCats.Contains(p.CategoryId))
            .OrderByDescending(p => p.Rating).Take(6).ToList();
        return recs.Count > 0 ? recs : BestSellers;
    }

    // Conversion helpers: live social proof, scarcity and cross-sell.
    public static int Viewers(int productId) => 8 + Math.Abs((productId * 17 + DateTime.Now.Minute * 7) % 42);
    public int SoldCount(int productId) => Data.Orders.Where(o => o.Status != "annulée")
        .SelectMany(o => o.Items).Where(i => i.ProductId == productId).Sum(i => i.Qty);
    public List<ShopProduct> BestSellers => Data.Products
        .OrderByDescending(p => SoldCount(p.Id)).ThenByDescending(p => p.Rating).Take(6).ToList();
    public List<ShopProduct> BoughtTogether(int productId)
    {
        var p = Product(productId);
        if (p is null) return new List<ShopProduct>();
        return Data.Products.Where(x => x.Id != productId && x.CategoryId == p.CategoryId)
            .OrderByDescending(x => SoldCount(x.Id)).ThenByDescending(x => x.Rating).Take(3).ToList();
    }
    public int ReviewTotal(int productId)
    {
        var p = Product(productId);
        return (p?.ReviewCount ?? 0) + ReviewsFor(productId).Count;
    }
    public double PromoValue(string? code, double subtotal)
    {
        if (string.IsNullOrWhiteSpace(code)) return 0;
        var p = Data.Promos.FirstOrDefault(x => x.Code == code!.ToUpperInvariant());
        if (p is null || subtotal < p.MinAmount) return 0;
        if (!string.IsNullOrEmpty(p.Expiry) && DateTime.TryParse(p.Expiry, out var exp) && exp < DateTime.Now) return 0;
        return p.Type == "fixed" ? Math.Min(p.Discount, subtotal) : subtotal * p.Discount / 100;
    }
    public void RequestReturn(int orderId, string reason)
    {
        var o = MyOrder(orderId);
        if (o is null) return;
        Data.Returns.Add(new ShopReturn { Id = Data.Returns.Count + 1, OrderId = orderId, Reason = reason, Date = DateTime.Now.ToString("dd/MM/yyyy") });
        o.ReturnStatus = "demandé";
        Notify("Retour demandé pour la commande #" + orderId);
        Done();
    }
    public bool Reorder(int orderId)
    {
        var o = MyOrder(orderId);
        if (o is null || o.Items.Count == 0) return false;
        var added = 0;
        foreach (var item in o.Items)
        {
            var p = Product(item.ProductId); if (p is null) continue;
            for (int i = 0; i < item.Qty; i++) if (AddToCart(p.Id, item.Size, item.Color)) added++;
        }
        if (added == 0) { LastError = "Stock insuffisant"; return false; }
        return true;
    }

    public string InvoiceHtml(int orderId)
    {
        var o = MyOrder(orderId);
        if (o is null) return "<h1>Commande introuvable</h1>";
        var rows = string.Join("", o.Items.Select(i => "<tr><td>" + i.Name + "</td><td>" + i.Qty + "</td><td>" + i.Price.ToString("0.00") + " DT</td></tr>"));
        return "<html><head><meta charset='utf-8'><title>Facture #" + orderId + "</title></head><body>" +
               "<h1>Facture ClickTN #" + orderId + "</h1><p>Date : " + o.Date + "</p><p>Client : " + (CurrentUser?.Name ?? "") + "</p>" +
               "<table border='1' cellpadding='6'><tr><th>Produit</th><th>Qté</th><th>Prix</th></tr>" + rows + "</table>" +
               "<h2>Total : " + o.Total.ToString("0.00") + " DT</h2><p>Paiement : " + o.Method + "</p></body></html>";
    }
    public bool CloudReady { get; private set; }

    public async Task InitializeCloudAsync()
    {
        EnsureSeedProducts();
        var cloud = await FirestoreService.LoadProductsAsync().ConfigureAwait(false);
        bool cloudValid = cloud.Count > 0
            && cloud.Count >= Data.Products.Count
            && cloud.All(p => p.Id > 0 && !string.IsNullOrWhiteSpace(p.Name) && p.Price > 0 && p.Rating > 0);

        if (cloudValid)
        {
            Data.Products.Clear();
            foreach (var p in cloud) Data.Products.Add(p);
            CloudReady = true;
        }
        else
        {
            // Cloud is empty, partial or corrupted. Keep the full local catalog
            // and repair Firestore instead of replacing it with incomplete data.
            CloudReady = false;
        }
        // Repair bad numeric values after the cloud merge too, then push the
        // corrected catalog back so Firestore stops serving 0.00 DT products.
        bool repaired = EnsureSeedProducts();
        bool imagesChanged = NormalizeImages();
        if (!cloudValid || repaired || imagesChanged)
            CloudReady = await FirestoreService.UploadProductsAsync(Data.Products).ConfigureAwait(false);
        Save();
    }

    public async Task SaveOrderCloud(ShopOrder order)
    {
        await FirestoreService.SaveOrderAsync(order, CurrentUser?.Email ?? "", CurrentUser?.Id ?? 0).ConfigureAwait(false);
    }

    // Pull only the signed-in client's orders from Firestore and merge them locally.
    public async Task LoadMyOrdersCloudAsync()
    {
        if (CurrentUser is null || string.IsNullOrWhiteSpace(CurrentUser.Email)) return;
        var cloud = await FirestoreService.LoadOrdersAsync(CurrentUser.Email).ConfigureAwait(false);
        if (cloud.Count == 0) return;
        foreach (var o in cloud)
        {
            o.UserId = CurrentUser.Id;
            o.UserEmail = CurrentUser.Email;
            if (Data.Orders.Any(x => x.Id == o.Id)) continue;
            Data.Orders.Insert(0, o);
        }
        Save();
    }

    public (double sales, int orders, int users, int products) Stats => (Data.Orders.Where(o => o.Status != "annulée").Sum(o => o.Total), Data.Orders.Count, Data.Users.Count(u => u.Role == "client"), Data.Products.Count);
}