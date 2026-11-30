using System.Text.Json;
using Firebase.Firestore;
using GmsTask = Android.Gms.Tasks.Task;
using JavaHashMap = Java.Util.HashMap;

namespace ShopMobileMaui.Services;

/// <summary>
/// Cloud backend for ClickTN using Firebase Firestore.
/// Falls back silently to the local ShopService cache when offline.
/// </summary>
public static class FirestoreService
{
    private static readonly JsonSerializerOptions Opt = new(JsonSerializerDefaults.Web);

    public static bool IsAvailable
    {
        get
        {
            try { return FirebaseFirestore.Instance is not null; }
            catch { return false; }
        }
    }

    public static async Task<bool> UploadProductsAsync(IEnumerable<ShopProduct> products)
    {
        if (!IsAvailable) return false;
        try
        {
            var col = FirebaseFirestore.Instance.Collection("products");
            foreach (var p in products)
            {
                var map = new JavaHashMap();
                Put(map, "Name", p.Name);
                Put(map, "Description", p.Description);
                Put(map, "Price", p.Price);
                Put(map, "Stock", p.Stock);
                if (p.CategoryId.HasValue) Put(map, "CategoryId", p.CategoryId.Value);
                Put(map, "Icon", p.Icon);
                Put(map, "Image", p.Image);
                Put(map, "Rating", p.Rating);
                Put(map, "ReviewCount", p.ReviewCount);
                Put(map, "Featured", p.Featured);
                Put(map, "ImagesJson", JsonSerializer.Serialize(p.Images, Opt));
                Put(map, "SizesJson", JsonSerializer.Serialize(p.Sizes, Opt));
                Put(map, "ColorsJson", JsonSerializer.Serialize(p.Colors, Opt));
                await Await(col.Document(p.Id.ToString()).Set(map)).ConfigureAwait(false);
            }
            return true;
        }
        catch { return false; }
    }

    public static async Task<List<ShopProduct>> LoadProductsAsync()
    {
        var result = new List<ShopProduct>();
        if (!IsAvailable) return result;
        try
        {
            var snap = await Await(FirebaseFirestore.Instance.Collection("products").Get(), typeof(QuerySnapshot)) as QuerySnapshot;
            if (snap is null) return result;
            foreach (var doc in snap.Documents)
                result.Add(ToProduct(doc));
            return result.OrderBy(p => p.Id).ToList();
        }
        catch { return result; }
    }

    public static async Task<bool> SaveOrderAsync(ShopOrder order, string userEmail, int userId)
    {
        if (!IsAvailable) return false;
        try
        {
            var map = new JavaHashMap();
            Put(map, "userEmail", userEmail ?? "");
            Put(map, "userId", userId);
            Put(map, "orderId", order.Id);
            Put(map, "status", order.Status);
            Put(map, "date", order.Date);
            Put(map, "address", order.Address);
            Put(map, "method", order.Method);
            Put(map, "shipping", order.Shipping);
            Put(map, "promo", order.Promo ?? "");
            Put(map, "total", order.Total);
            Put(map, "itemsJson", JsonSerializer.Serialize(order.Items, Opt));
            var id = DateTime.UtcNow.Ticks.ToString();
            await Await(FirebaseFirestore.Instance.Collection("orders").Document(id).Set(map)).ConfigureAwait(false);
            return true;
        }
        catch { return false; }
    }

    public static async Task<List<ShopOrder>> LoadOrdersAsync(string userEmail)
    {
        var result = new List<ShopOrder>();
        if (!IsAvailable || string.IsNullOrWhiteSpace(userEmail)) return result;
        try
        {
            var query = FirebaseFirestore.Instance.Collection("orders").WhereEqualTo("userEmail", userEmail);
            var snap = await Await(query.Get(), typeof(QuerySnapshot)) as QuerySnapshot;
            if (snap is null) return result;
            foreach (var doc in snap.Documents)
            {
                var id = Int(doc, "orderId");
                if (id <= 0) continue; // legacy documents without an owner are ignored
                var items = JsonSerializer.Deserialize<List<ShopOrderItem>>(Str(doc, "itemsJson") ?? "[]", Opt) ?? new();
                result.Add(new ShopOrder
                {
                    Id = id,
                    UserId = Int(doc, "userId"),
                    UserEmail = Str(doc, "userEmail") ?? "",
                    Status = Str(doc, "status") ?? "payée",
                    Date = Str(doc, "date") ?? "",
                    Address = Str(doc, "address") ?? "",
                    Method = Str(doc, "method") ?? "",
                    Shipping = Str(doc, "shipping") ?? "standard",
                    Promo = Str(doc, "promo"),
                    Total = Dbl(doc, "total"),
                    Items = items
                });
            }
            return result.OrderByDescending(o => o.Date).ToList();
        }
        catch { return result; }
    }

    private static ShopProduct ToProduct(DocumentSnapshot doc) => new()
    {
        Id = int.TryParse(doc.Id, out var id) ? id : 0,
        Name = Str(doc, "Name") ?? "",
        Description = Str(doc, "Description") ?? "",
        Price = Dbl(doc, "Price"),
        Stock = Int(doc, "Stock"),
        CategoryId = doc.Get("CategoryId") is null ? null : Int(doc, "CategoryId"),
        Icon = Str(doc, "Icon") ?? "📦",
        Image = Str(doc, "Image") ?? "",
        Rating = Dbl(doc, "Rating"),
        ReviewCount = Int(doc, "ReviewCount"),
        Featured = Bool(doc, "Featured"),
        Images = JsonSerializer.Deserialize<List<string>>(Str(doc, "ImagesJson") ?? "[]", Opt) ?? new(),
        Sizes = JsonSerializer.Deserialize<List<string>>(Str(doc, "SizesJson") ?? "[]", Opt) ?? new(),
        Colors = JsonSerializer.Deserialize<List<string>>(Str(doc, "ColorsJson") ?? "[]", Opt) ?? new()
    };

    private static string? Str(DocumentSnapshot d, string key) => d.Get(key)?.ToString();
    private static double Dbl(DocumentSnapshot d, string key) => double.TryParse(Str(d, key), out var v) ? v : 0;
    private static int Int(DocumentSnapshot d, string key) => int.TryParse(Str(d, key), out var v) ? v : 0;
    private static bool Bool(DocumentSnapshot d, string key) => bool.TryParse(Str(d, key), out var v) && v;

    private static void Put(JavaHashMap map, string key, string value) => map.Put(new Java.Lang.String(key), new Java.Lang.String(value));
    private static void Put(JavaHashMap map, string key, double value) => map.Put(new Java.Lang.String(key), new Java.Lang.Double(value));
    private static void Put(JavaHashMap map, string key, int value) => map.Put(new Java.Lang.String(key), new Java.Lang.Long(value));
    private static void Put(JavaHashMap map, string key, bool value) => map.Put(new Java.Lang.String(key), new Java.Lang.Boolean(value));

    private static async System.Threading.Tasks.Task<Java.Lang.Object?> Await(GmsTask task, Type? type = null)
    {
        var guard = 0;
        while (!task.IsComplete && guard++ < 240)
            await Task.Delay(25).ConfigureAwait(false);
        if (!task.IsSuccessful) return null;
        return task.GetResult(type is null ? null : Java.Lang.Class.FromType(type)) as Java.Lang.Object;
    }
}
