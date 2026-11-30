using System.Globalization;

namespace ShopMobileMaui.Services;

/// <summary>
/// Runtime UI localization. French is the default. English is the second
/// supported language. The choice is stored in the "lang" preference.
/// Every visible string is translated from the current value, so switching
/// language updates the current screen immediately.
/// </summary>
public static class Loc
{
    public static event Action? LanguageChanged;

    private static readonly Dictionary<string, string> ToEnglish = new(StringComparer.OrdinalIgnoreCase);
    private static readonly Dictionary<string, string> ToFrench = new(StringComparer.OrdinalIgnoreCase);

    static Loc()
    {
        // Shell / tabs
        Add("Accueil", "Home");
        Add("Panier", "Cart");
        Add("Commandes", "Orders");
        Add("Profil", "Profile");
        Add("Admin", "Admin");
        Add("Boutique", "Shop");

        // Cart
        Add("Votre panier", "Your Cart");
        Add("Vérifiez vos articles avant le paiement", "Review your items before checkout");
        Add("Votre panier est vide", "Your cart is empty");
        Add("Découvrez nos best-sellers et trouvez votre prochain coup de cœur.", "Discover our best-sellers and find your next favourite.");
        Add("Découvrir les produits", "Discover products");
        Add("Passer commande", "Proceed to checkout");
        Add("Sous-total : ", "Subtotal: ");
        Add("Livraison : ", "Shipping: ");
        Add("Offerte 🎉", "Free 🎉");
        Add("Réduction : -", "Discount: -");
        Add("Total : ", "Total: ");
        Add("Encore {0:0.00} DT pour la livraison offerte", "{0:0.00} DT away from free shipping");
        Add("✓ Livraison offerte débloquée", "✓ Free shipping unlocked");
        Add("✓ Coupon appliqué : -", "✓ Coupon applied: -");
        Add("Code invalide ou non éligible", "Invalid or ineligible code");
        Add("Ajouté au panier", "Added to cart");
        Add("⚠ Plus que ", "⚠ Only ");
        Add(" en stock", " in stock");
        Add("✓ En stock", "✓ In stock");
        Add("🛒 VOTRE PANIER", "🛒 YOUR CART");
        Add("Finaliser", "Finish");
        Add("Complétez votre commande", "Complete your order");
        Add("Coupon code (DCYBAGA)", "Coupon code (DCYBAGA)");
        Add("APPLIQUER", "APPLY");
        Add("Retirer", "Remove");
        Add("✕ Retirer", "✕ Remove");

        // Home
        Add("Découvrez nos produits", "Discover Our Products");
        Add("Adresse de livraison", "Delivery address");
        Add("Ajoutez une adresse de livraison", "Add a delivery address");
        Add("Rechercher un produit ou une catégorie...", "Search product or category...");
        Add("Tous", "All");
        Add("Ventes flash chaque jour", "Flash Sales Every Day");
        Add("Temps restant :", "Time left:");
        Add("Voir tout", "See All");
        Add("Produits", "Products");
        Add("Recommandés", "Recommended");
        Add("Prix croissant", "Price: low to high");
        Add("Prix décroissant", "Price: high to low");
        Add("Mieux notés", "Top rated");
        Add("Offres électroniques", "Electronic deals");
        Add("Top marques", "Top brands");
        Add("Catégories", "Categories");
        Add("Mode homme", "Men's fashion");
        Add("10k Produits", "10k Products");
        Add("Enfants", "Kids");
        Add("20k Produits", "20k Products");
        Add("Mode femme", "Woman's Fashion");
        Add("15k Produits", "15k Products");
        Add("Animaux", "Pets");
        Add("5k Produits", "5k Product");
        Add("Coupon", "Coupon");
        Add("-50%", "50% OFF");
        Add("Utilisez le code DCYBAGA", "Use code DCYBAGA");
        Add("Meilleures ventes 🔥", "Best sellers 🔥");
        Add("Les plus achetés cette semaine", "Most bought this week");
        Add("Recommandé pour vous ✨", "Recommended for you ✨");
        Add("Sélection basée sur vos dernières vues", "Based on your recent views");
        Add("Vus récemment", "Recently viewed");
        Add("Vous avez 1 article en attente. Finalisez votre commande.", "You have 1 item waiting. Complete your order.");
        Add("Vous avez {0} articles en attente. Finalisez votre commande.", "You have {0} items waiting. Complete your order.");
        Add("Coupon appliqué — -50% dans votre panier", "Coupon applied — 50% off in your cart");
        Add("Notifications", "Notifications");
        Add("Aucune nouvelle notification. Connectez-vous pour voir vos mises à jour.", "No new notifications. Sign in to see your updates.");

        // Product detail and catalog
        Add("Produit", "Product");
        Add("📷 Photo réelle du produit (source web)", "📷 Real product photo (web source)");
        Add("TAILLE", "SIZE");
        Add("COULEUR", "COLOR");
        Add("Quantité", "Quantity");
        Add("Souvent acheté ensemble", "Frequently bought together");
        Add("AVIS", "REVIEWS");
        Add("Votre avis", "Your review");
        Add("Publier l'avis", "Publish review");
        Add("Vous aimerez aussi", "You may also like");
        Add("Prix", "Price");
        Add("Ajouter au panier", "Add to cart");
        Add("Standard", "Standard");
        Add("Noir", "Black");
        Add("Bleu", "Blue");
        Add("Rouge", "Red");
        Add("({0} avis vérifiés)", "({0} verified reviews)");
        Add("personnes regardent", "people viewing");
        Add("vendus", "sold");
        Add("En stock : ", "In stock: ");
        Add("Rupture de stock", "Out of stock");
        Add(" en stock — vente rapide", " in stock — selling fast");
        Add("✓ Livraison offerte — livré demain", "✓ Free shipping — delivered tomorrow");
        Add("Livraison offerte dès ", "Free shipping from ");
        Add("98% recommandent", "98% recommend");
        Add("Retirer des favoris", "Remove from favourites");
        Add("Ajouter aux favoris", "Add to favourites");
        Add("+ Ajouter", "+ Add");
        Add("Stock maximum atteint", "Maximum stock reached");
        Add("Avis envoyé pour modération", "Review sent for moderation");
        Add("Erreur", "Error");
        Add("Champs requis", "Fields required");
        Add("Email déjà utilisé", "Email already used");
        Add("Identifiants invalides", "Invalid credentials");
        Add("Nom et email requis", "Name and email required");
        Add("Stock insuffisant", "Insufficient stock");

        // Categories and seed products
        Add("Électronique", "Electronics");
        Add("Vêtements", "Clothing");
        Add("Maison", "Home & Living");
        Add("Casque Bluetooth Pro", "Pro Bluetooth Headphones");
        Add("Casque sans fil, autonomie 30h, réduction de bruit active.", "Wireless headphones, 30h battery, active noise cancellation.");
        Add("T-shirt Coton", "Cotton T-shirt");
        Add("T-shirt 100% coton, plusieurs tailles disponibles.", "100% cotton T-shirt, available in several sizes.");
        Add("Montre Connectée", "Smartwatch");
        Add("Smartwatch avec suivi santé et notifications.", "Smartwatch with health tracking and notifications.");
        Add("Chaussures Sport", "Sports Shoes");
        Add("Chaussures de running légères et confortables.", "Lightweight and comfortable running shoes.");
        Add("Lampe Bureau LED", "LED Desk Lamp");
        Add("Lampe LED ajustable avec 3 températures de lumière.", "Adjustable LED lamp with 3 light temperatures.");
        Add("Sac à dos", "Backpack");
        Add("Sac à dos ordinateur 15 pouces, multiple compartiments.", "15-inch laptop backpack, multiple compartments.");
        Add("Smartphone X", "Smartphone X");
        Add("Écran 6.5 pouces, 128 Go, appareil photo 48 MP.", "6.5-inch screen, 128 GB, 48 MP camera.");
        Add("Laptop 14", "Laptop 14");
        Add("Ordinateur portable 14 pouces, 16 Go RAM, SSD 512 Go.", "14-inch laptop, 16 GB RAM, 512 GB SSD.");
        Add("Appareil Photo", "Camera");
        Add("Appareil photo numérique 24 MP avec objectif 18-55mm.", "24 MP digital camera with 18-55mm lens.");
        Add("Livre UML", "UML Book");
        Add("Guide pratique UML 2.0 et modélisation d'applications.", "Practical UML 2.0 guide and application modelling.");
        Add("Café Premium", "Premium Coffee");
        Add("Café en grains torréfié, pack de 1 kg.", "Roasted whole beans, 1 kg pack.");
        Add("Enceinte Bluetooth", "Bluetooth Speaker");
        Add("Enceinte sans fil étanche, 20h d'autonomie.", "Waterproof wireless speaker, 20h battery life.");

        // Checkout
        Add("Commande", "Order");
        Add("Paiement", "Checkout");
        Add("Presque terminé — vérifiez et payez", "Almost done — review and pay");
        Add("⚡ PAIEMENT EXPRESS", "⚡ EXPRESS PAYMENT");
        Add("Paiement en 1 tap", "1-tap payment");
        Add("✓ Panier", "✓ Cart");
        Add("✓ Adresse", "✓ Address");
        Add("● Paiement", "● Payment");
        Add("TITULAIRE", "CARDHOLDER");
        Add("EXPIRE", "EXPIRES");
        Add("AJOUTER UNE CARTE", "ADD A CARD");
        Add("CLICKTN CUSTOMER", "CLICKTN CUSTOMER");
        Add("Carte", "Card");
        Add("À la livraison", "On delivery");
        Add("Numéro de carte", "Card number");
        Add("ADRESSE DE LIVRAISON", "DELIVERY ADDRESS");
        Add("Choisir une adresse enregistrée", "Choose a saved address");
        Add("Gérer les adresses", "Manage addresses");
        Add("Adresse de livraison requise", "Delivery address required");
        Add("LIVRAISON", "DELIVERY");
        Add("Standard (15,28 DT)", "Standard (15.28 DT)");
        Add("Express (30,59 DT)", "Express (30.59 DT)");
        Add("Livraison express — demain avant 13h", "Express delivery — tomorrow before 1pm");
        Add("Livraison estimée sous 3-5 jours", "Estimated delivery in 3-5 days");
        Add("Coupon DCYBAGA", "Coupon DCYBAGA");
        Add("Ajoutez le code DCYBAGA dans le panier", "Add code DCYBAGA in the cart");
        Add("Code actif : ", "Active code: ");
        Add("Total à payer : ", "Total to pay: ");
        Add("Payer maintenant", "Pay now");
        Add("Numéro de carte requis", "Card number required");
        Add("Jeton sécurisé : ", "Secure token: ");
        Add("Confirmer le paiement sécurisé ?", "Confirm secure payment?");
        Add("Confirmer", "Confirm");
        Add("Annuler", "Cancel");
        Add("Paiement annulé", "Payment cancelled");
        Add("Payer en un seul geste avec ", "Pay in one tap with ");
        Add("Payer", "Pay");
        Add("Code appliqué à cette commande", "Coupon applied to this order");
        Add("Commande confirmée ✓", "Order confirmed ✓");
        Add("Commande #", "Order #");
        Add(" article(s)", " item(s)");
        Add("Facture disponible dans vos commandes.", "Invoice available in your orders.");
        Add("Suivre ma commande", "Track my order");

        // Orders
        Add("Mes commandes", "My orders");
        Add("NOTIFICATIONS", "NOTIFICATIONS");
        Add("Marquer comme lu", "Mark as read");
        Add("Connectez-vous pour voir vos commandes.", "Sign in to see your orders.");
        Add("Vous n'avez pas encore de commandes.", "You have no orders yet.");
        Add("Commande indisponible", "Order unavailable");
        Add("Vous n'avez pas accès à cette commande.", "You do not have access to this order.");
        Add("payée", "paid");
        Add("par carte", "by card");
        Add("expédiée", "shipped");
        Add("livrée", "delivered");
        Add("annulée", "cancelled");
        Add("✓ Livrée — merci pour votre confiance", "✓ Delivered — thank you for your trust");
        Add("🚚 En route — livraison prévue demain", "🚚 On the way — delivery expected tomorrow");
        Add("Commande annulée — stock restitué", "Order cancelled — stock restored");
        Add("⚡ Préparation en cours — expédition sous 24h", "⚡ Preparing — shipped within 24h");
        Add("Paiement : ", "Payment: ");
        Add("Livraison à : ", "Delivered to: ");
        Add("Retour : ", "Return: ");
        Add("↻ Recommander", "↻ Reorder");
        Add("⭐ Noter mes achats", "⭐ Rate my purchases");
        Add("Annuler la commande", "Cancel order");
        Add("Demander un retour", "Request a return");
        Add("Voir la facture", "View invoice");
        Add("Panier mis à jour", "Cart updated");
        Add("Vos articles ont été rajoutés au panier.", "Your items were added to the cart.");
        Add("Voir le panier", "View cart");
        Add("Stock", "Stock");
        Add("Retour", "Back");
        Add("Motif du retour", "Return reason");
        Add("Cette commande appartient à un autre client.", "This order belongs to another customer.");

        // Profile / addresses / account
        Add("Votre compte", "Your account");
        Add("Se connecter", "Sign in");
        Add("Bon retour", "Welcome back");
        Add("EMAIL", "EMAIL");
        Add("MOT DE PASSE", "PASSWORD");
        Add("Connexion via Google", "Auth via Google");
        Add("Créer un compte", "Create account");
        Add("Mot de passe oublié ?", "Forgot password?");
        Add("Connecté avec Google", "Signed in with Google");
        Add("Connexion Google impossible", "Google sign-in failed");
        Add("Connexion Google annulée", "Google sign-in cancelled");
        Add("Configuration Google requise : google-services.json", "Google configuration required: google-services.json");
        Add("Inscription", "Sign up");
        Add("Votre nom", "Your name");
        Add("Votre email", "Your email");
        Add("Mot de passe", "Password");
        Add("Numéro de téléphone", "Phone number");
        Add("✎ Modifier le profil", "✎ Edit profile");
        Add("Modifier le profil", "Edit profile");
        Add("📱 Vérifier le téléphone", "📱 Verify phone");
        Add("Vérifier le téléphone", "Verify phone");
        Add("✓ Téléphone vérifié", "✓ Phone verified");
        Add("Téléphone vérifié ✓", "Phone verified ✓");
        Add("📍 Mes adresses", "📍 My addresses");
        Add("Mes adresses", "My addresses");
        Add("❤️ Mes favoris", "❤️ My favourites");
        Add("Mes favoris", "My favourites");
        Add("⚙️ Administration", "⚙️ Administration");
        Add("🚪 Déconnexion", "🚪 Log out");
        Add("Déconnexion", "Log out");
        Add("✓ vérifié", "✓ verified");
        Add("vérifié", "verified");
        Add("Mode sombre activé", "Dark mode enabled");
        Add("Mode jour activé", "Light mode enabled");
        Add("Langue : ", "Language: ");
        Add("NOM", "NAME");
        Add("TÉLÉPHONE", "PHONE");
        Add("NOUVEAU MOT DE PASSE (optionnel)", "NEW PASSWORD (optional)");
        Add("Enregistrer", "Save");
        Add("Libellé (Domicile)", "Label (Home address)");
        Add("Rue", "Street");
        Add("Ville / Gouvernorat", "City / Governorate");
        Add("Code postal (ex. 1000)", "Postal code (e.g. 1000)");
        Add("Ajouter", "Add");
        Add("Domicile", "Home address");
        Add("Bureau", "Office");
        Add("Tunisie", "Tunisia");
        Add("Veuillez remplir la rue, la ville et le code postal.", "Please fill in the street, city and postal code.");
        Add("Aucune adresse enregistrée", "No saved address");
        Add("Adresse", "Address");
        Add("Connectez-vous pour enregistrer une adresse.", "Sign in to save an address.");

        // Reset / phone verification
        Add("Réinitialisation", "Reset");
        Add("Un lien de réinitialisation sera envoyé par email.", "A reset link will be sent by email.");
        Add("Envoyer le lien", "Send link");
        Add("NOUVEAU MOT DE PASSE", "NEW PASSWORD");
        Add("Modifier le mot de passe", "Change password");
        Add("Lien envoyé", "Link sent");
        Add("Email inconnu", "Unknown email");
        Add("Vérification du téléphone", "Phone verification");
        Add("Vérification par SMS", "SMS verification");
        Add("Nous envoyons un code par SMS pour confirmer votre numéro.", "We send a code by SMS to confirm your number.");
        Add("NUMÉRO DE TÉLÉPHONE", "PHONE NUMBER");
        Add("Envoyer le code", "Send code");
        Add("CODE SMS", "SMS CODE");
        Add("Vérifier", "Verify");
        Add("Échec de l'envoi", "Sending failed");
        Add("✓ Code envoyé par SMS", "✓ Code sent by SMS");
        Add("Code invalide", "Invalid code");
        Add("Votre numéro a été confirmé par SMS.", "Your number was confirmed by SMS.");

        // Onboarding
        Add("Passer", "Skip");
        Add("Suivant", "Next");
        Add("Découvrez des milliers de produits, de la mode à la technologie. Trouvez ce que vous aimez.", "Browse thousands of products from fashion to tech. Find what you love.");

        // Admin
        Add("Administration", "Administration");
        Add("↺ Stats", "↺ Stats");
        Add("← Boutique", "← Shop");
        Add("📊 Conversion", "📊 Conversion");
        Add("📈 Stats", "📈 Stats");
        Add("📦 Produits", "📦 Products");
        Add("🏷 Catégories", "🏷 Categories");
        Add("🧾 Commandes", "🧾 Orders");
        Add("👥 Utilisateurs", "👥 Users");
        Add("⭐ Avis", "⭐ Reviews");
        Add("🎟 Promos", "🎟 Promos");
        Add("Réinitialiser les stats", "Reset stats");
        Add("Effacer tout l'historique du funnel ?", "Clear all funnel history?");
        Add("Oui", "Yes");
        Add("Non", "No");
        Add("Entonnoir de conversion (temps réel)", "Conversion funnel (live)");
        Add("✓ Historique conservé après redémarrage   •   ↺ Stats pour réinitialiser", "✓ History kept after restart   •   ↺ Stats to reset");
        Add("Taux de conversion global : ", "Overall conversion rate: ");
        Add(" du top, ", " of top, ");
        Add(" de l'étape précédente", " from previous step");
        Add("{0}   {1}  ({2:0.0}% du top, {3:0.0}% de l'étape précédente)", "{0}   {1}  ({2:0.0}% of top, {3:0.0}% from previous step)");
        Add("Signaux", "Signals");
        Add("Ventes : {0:0.00} DT", "Sales: {0:0.00} DT");
        Add("Commandes : ", "Orders: ");
        Add("Utilisateurs : ", "Users: ");
        Add("Produits : ", "Products: ");
        Add("Nom", "Name");
        Add("Description", "Description");
        Add("Enregistrer le produit", "Save product");
        Add("Nouvelle catégorie", "New category");
        Add("Supprimer", "Delete");
        Add("Supprimer ", "Delete ");
        Add("Confirmation", "Confirmation");
        Add("Publié", "Published");
        Add("En attente", "Pending");
        Add("Dépublier", "Unpublish");
        Add("Approuver", "Approve");
        Add("Code", "Code");
        Add("Réduction %", "Discount %");
    }

    /// <summary>Registers a French/English pair. Only call it with French first.</summary>
    private static void Add(string fr, string en)
    {
        if (!string.IsNullOrWhiteSpace(fr)) ToEnglish[fr] = en;
        if (!string.IsNullOrWhiteSpace(en)) ToFrench[en] = fr;
    }

    public static string Language
    {
        get => Preferences.Get("lang", "fr");
        set
        {
            Preferences.Set("lang", value);
            SetCulture(value);
            LanguageChanged?.Invoke();
            var main = Application.Current?.MainPage;
            if (main is not null) Apply(main);
        }
    }

    public static void SetCulture(string? code)
    {
        try
        {
            var culture = new CultureInfo(code == "en" ? "en-US" : "fr-TN");
            CultureInfo.DefaultThreadCurrentCulture = culture;
            CultureInfo.DefaultThreadCurrentUICulture = culture;
            CultureInfo.CurrentCulture = culture;
            CultureInfo.CurrentUICulture = culture;
        }
        catch { /* locale not installed on device - keep device default */ }
    }

    public static string T(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return text ?? "";
        if (Language == "en")
            return ToEnglish.TryGetValue(text, out var en) ? en : text;
        return ToFrench.TryGetValue(text, out var fr) ? fr : text;
    }

    public static string Fmt(string key, params object[] args)
    {
        try { return string.Format(T(key), args); }
        catch { return T(key); }
    }

    public static void Apply(Element root)
    {
        if (root is not Microsoft.Maui.IVisualTreeElement vte) return;
        ApplyElement(root);
        foreach (var child in vte.GetVisualChildren())
            if (child is Element element) ApplyElement(element, true);
    }

    private static void ApplyElement(Element element, bool recursive = false)
    {
        switch (element)
        {
            case Shell shell: shell.Title = T(shell.Title); break;
            case ShellContent tab: tab.Title = T(tab.Title); break;
            case Tab tabItem: tabItem.Title = T(tabItem.Title); break;
            case NavigationPage nav: nav.Title = T(nav.Title); break;
            case ContentPage page: page.Title = T(page.Title); break;
            case Label label: label.Text = T(label.Text); break;
            case Button button: button.Text = T(button.Text); break;
            case Entry entry: entry.Placeholder = T(entry.Placeholder); break;
            case Editor editor: editor.Placeholder = T(editor.Placeholder); break;
            case SearchBar search: search.Placeholder = T(search.Placeholder); break;
            case Picker picker:
                picker.Title = T(picker.Title);
                // MAUI forbids editing Items when ItemsSource is bound (crashes on
                // ProductDetailPage's rating picker). Never touch bound pickers.
                if (picker.ItemsSource is null && picker.AutomationId != "NoTranslatePicker" && picker.Items.Count > 0)
                {
                    var items = picker.Items.ToList();
                    picker.Items.Clear();
                    foreach (var item in items) picker.Items.Add(T(item));
                }
                break;
        }
        if (recursive && element is Microsoft.Maui.IVisualTreeElement child)
            foreach (var sub in child.GetVisualChildren())
                if (sub is Element subElement) ApplyElement(subElement, true);
    }
}
