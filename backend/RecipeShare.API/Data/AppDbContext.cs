using Microsoft.EntityFrameworkCore;
using RecipeShare.API.Models;

namespace RecipeShare.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Recipe> Recipes => Set<Recipe>();
    public DbSet<Ingredient> Ingredients => Set<Ingredient>();
    public DbSet<Step> Steps => Set<Step>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<RecipeTag> RecipeTags => Set<RecipeTag>();
    public DbSet<Comment> Comments => Set<Comment>();
    public DbSet<Rating> Ratings => Set<Rating>();
    public DbSet<Favorite> Favorites => Set<Favorite>();
    public DbSet<Follow> Follows => Set<Follow>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<User>(e => {
            e.HasIndex(u => u.Username).IsUnique();
            e.HasIndex(u => u.Email).IsUnique();
        });

        mb.Entity<Recipe>(e => {
            e.HasIndex(r => r.Slug).IsUnique();
            e.Property(r => r.Difficulty).HasConversion<string>();
            e.Property(r => r.ApprovalStatus).HasConversion<string>();
            e.HasOne(r => r.Author).WithMany(u => u.Recipes)
             .HasForeignKey(r => r.AuthorId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(r => r.Category).WithMany(c => c.Recipes)
             .HasForeignKey(r => r.CategoryId).OnDelete(DeleteBehavior.SetNull);
        });

        mb.Entity<RecipeTag>(e => {
            e.HasKey(rt => new { rt.RecipeId, rt.TagId });
            e.HasOne(rt => rt.Recipe).WithMany(r => r.RecipeTags).HasForeignKey(rt => rt.RecipeId);
            e.HasOne(rt => rt.Tag).WithMany(t => t.RecipeTags).HasForeignKey(rt => rt.TagId);
        });

        mb.Entity<Favorite>(e => {
            e.HasKey(f => new { f.UserId, f.RecipeId });
            e.HasOne(f => f.User).WithMany(u => u.Favorites).HasForeignKey(f => f.UserId);
            e.HasOne(f => f.Recipe).WithMany(r => r.Favorites).HasForeignKey(f => f.RecipeId)
             .OnDelete(DeleteBehavior.NoAction);
        });

        mb.Entity<Follow>(e => {
            e.HasKey(f => new { f.FollowerId, f.FollowingId });
            e.HasOne(f => f.Follower).WithMany(u => u.Following)
             .HasForeignKey(f => f.FollowerId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne(f => f.Following).WithMany(u => u.Followers)
             .HasForeignKey(f => f.FollowingId).OnDelete(DeleteBehavior.NoAction);
        });

        mb.Entity<Rating>(e => {
            e.HasIndex(r => new { r.RecipeId, r.UserId }).IsUnique();
            e.HasOne(r => r.Recipe).WithMany(r => r.Ratings)
             .HasForeignKey(r => r.RecipeId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne(r => r.User).WithMany(u => u.Ratings)
             .HasForeignKey(r => r.UserId).OnDelete(DeleteBehavior.NoAction);
        });

        mb.Entity<Comment>(e => {
            e.HasOne(c => c.Author).WithMany(u => u.Comments)
             .HasForeignKey(c => c.AuthorId).OnDelete(DeleteBehavior.NoAction);
        });

        // ── SEED USERS ────────────────────────────────────────────────────────
        mb.Entity<User>().HasData(
            new User {
                Id=1, Username="admin", Email="admin@recipeshare.com",
                PasswordHash=BCrypt.Net.BCrypt.HashPassword("RecipeAdmin@2026!"),
                DisplayName="RecipeShare Admin", IsAdmin=true,
                CreatedAt=new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc),
                UpdatedAt=new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc)
            },
            new User {
                Id=2, Username="sofia_kitchen", Email="sofia@example.com",
                PasswordHash=BCrypt.Net.BCrypt.HashPassword("Sofia@123"),
                DisplayName="Sofia Rossi", IsAdmin=false,
                Bio="Italian home cook. Pasta is my love language.",
                CreatedAt=new DateTime(2026,1,3,0,0,0,DateTimeKind.Utc),
                UpdatedAt=new DateTime(2026,1,3,0,0,0,DateTimeKind.Utc)
            },
            new User {
                Id=3, Username="chef_marco", Email="marco@example.com",
                PasswordHash=BCrypt.Net.BCrypt.HashPassword("Marco@123"),
                DisplayName="Marco Chen", IsAdmin=false,
                Bio="Professional chef. Asian-fusion enthusiast.",
                CreatedAt=new DateTime(2026,1,5,0,0,0,DateTimeKind.Utc),
                UpdatedAt=new DateTime(2026,1,5,0,0,0,DateTimeKind.Utc)
            },
            new User {
                Id=4, Username="amira_bakes", Email="amira@example.com",
                PasswordHash=BCrypt.Net.BCrypt.HashPassword("Amira@123"),
                DisplayName="Amira Hassan", IsAdmin=false,
                Bio="Pastry chef & dessert blogger. Life is sweet!",
                CreatedAt=new DateTime(2026,1,7,0,0,0,DateTimeKind.Utc),
                UpdatedAt=new DateTime(2026,1,7,0,0,0,DateTimeKind.Utc)
            },
            new User {
                Id=5, Username="john_eats", Email="john@example.com",
                PasswordHash=BCrypt.Net.BCrypt.HashPassword("John@123"),
                DisplayName="John Doea", IsAdmin=false,
                Bio="Food lover. Cooking traditional Turkmen cuisine.",
                CreatedAt=new DateTime(2026,1,9,0,0,0,DateTimeKind.Utc),
                UpdatedAt=new DateTime(2026,1,9,0,0,0,DateTimeKind.Utc)
            }
        );

        // ── SEED CATEGORIES ───────────────────────────────────────────────────
        mb.Entity<Category>().HasData(
            new Category { Id=1, Name="Breakfast",   Slug="breakfast",   IconEmoji="🍳", CreatedAt=new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
            new Category { Id=2, Name="Lunch",       Slug="lunch",       IconEmoji="🥗", CreatedAt=new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
            new Category { Id=3, Name="Dinner",      Slug="dinner",      IconEmoji="🍽️", CreatedAt=new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
            new Category { Id=4, Name="Desserts",    Slug="desserts",    IconEmoji="🍰", CreatedAt=new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
            new Category { Id=5, Name="Snacks",      Slug="snacks",      IconEmoji="🍿", CreatedAt=new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
            new Category { Id=6, Name="Drinks",      Slug="drinks",      IconEmoji="🥤", CreatedAt=new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
            new Category { Id=7, Name="Vegan",       Slug="vegan",       IconEmoji="🌱", CreatedAt=new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
            new Category { Id=8, Name="Quick Meals", Slug="quick-meals", IconEmoji="⚡", CreatedAt=new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) }
        );

        // ── SEED TAGS ─────────────────────────────────────────────────────────
        mb.Entity<Tag>().HasData(
            new Tag { Id=1, Name="Gluten-Free",  Slug="gluten-free" },
            new Tag { Id=2, Name="Dairy-Free",   Slug="dairy-free" },
            new Tag { Id=3, Name="Keto",         Slug="keto" },
            new Tag { Id=4, Name="Vegetarian",   Slug="vegetarian" },
            new Tag { Id=5, Name="Spicy",        Slug="spicy" },
            new Tag { Id=6, Name="Kid-Friendly", Slug="kid-friendly" },
            new Tag { Id=7, Name="Meal Prep",    Slug="meal-prep" },
            new Tag { Id=8, Name="30 Minutes",   Slug="30-minutes" },
            new Tag { Id=9, Name="Italian",      Slug="italian" },
            new Tag { Id=10, Name="Asian",       Slug="asian" },
            new Tag { Id=11, Name="High Protein",Slug="high-protein" },
            new Tag { Id=12, Name="Comfort Food",Slug="comfort-food" }
        );

        // ── SEED RECIPES ──────────────────────────────────────────────────────
        mb.Entity<Recipe>().HasData(
            new Recipe {
                Id=1, AuthorId=2, CategoryId=3, Title="Spaghetti Carbonara",
                Slug="spaghetti-carbonara-r001",
                Description="The authentic Roman carbonara — silky, rich, and made without a single drop of cream. Just eggs, Pecorino Romano, guanciale, and black pepper creating the most indulgent pasta sauce you've ever tasted.",
                ImageUrl="https://images.unsplash.com/photo-1612874742237-6526221588e3?w=900&q=80",
                PrepTimeMinutes=10, CookTimeMinutes=20, Servings=2, Difficulty="Medium",
                IsPublished=true, ApprovalStatus=ApprovalStatus.Approved,
                ViewCount=1842, CreatedAt=new DateTime(2026,1,10,0,0,0,DateTimeKind.Utc), UpdatedAt=new DateTime(2026,1,10,0,0,0,DateTimeKind.Utc)
            },
            new Recipe {
                Id=2, AuthorId=3, CategoryId=3, Title="Beef Tacos al Pastor",
                Slug="beef-tacos-al-pastor-r002",
                Description="Juicy marinated beef with charred pineapple served in warm corn tortillas with fresh salsa verde, pickled onions, and a squeeze of lime. Street food at its absolute best.",
                ImageUrl="https://images.unsplash.com/photo-1565299585323-38d6b0865b47?w=900&q=80",
                PrepTimeMinutes=20, CookTimeMinutes=15, Servings=4, Difficulty="Medium",
                IsPublished=true, ApprovalStatus=ApprovalStatus.Approved,
                ViewCount=2103, CreatedAt=new DateTime(2026,1,11,0,0,0,DateTimeKind.Utc), UpdatedAt=new DateTime(2026,1,11,0,0,0,DateTimeKind.Utc)
            },
            new Recipe {
                Id=3, AuthorId=4, CategoryId=4, Title="Chocolate Lava Cake",
                Slug="chocolate-lava-cake-r003",
                Description="Individual warm chocolate fondants with a gloriously molten center that flows like lava when you cut in. Elegant enough for dinner parties, easy enough to make on a weeknight craving.",
                ImageUrl="https://images.unsplash.com/photo-1624353365286-3f8d62daad51?w=900&q=80",
                PrepTimeMinutes=15, CookTimeMinutes=12, Servings=4, Difficulty="Hard",
                IsPublished=true, ApprovalStatus=ApprovalStatus.Approved,
                ViewCount=3411, CreatedAt=new DateTime(2026,1,12,0,0,0,DateTimeKind.Utc), UpdatedAt=new DateTime(2026,1,12,0,0,0,DateTimeKind.Utc)
            },
            new Recipe {
                Id=4, AuthorId=2, CategoryId=1, Title="Classic French Omelette",
                Slug="classic-french-omelette-r004",
                Description="A perfectly pale, silky-smooth French omelette with a creamy, custardy interior. Master this and you have mastered the fundamentals of French cooking. Technique over ingredients.",
                ImageUrl="https://images.unsplash.com/photo-1510693206972-df098062cb71?w=900&q=80",
                PrepTimeMinutes=5, CookTimeMinutes=3, Servings=1, Difficulty="Medium",
                IsPublished=true, ApprovalStatus=ApprovalStatus.Approved,
                ViewCount=987, CreatedAt=new DateTime(2026,1,13,0,0,0,DateTimeKind.Utc), UpdatedAt=new DateTime(2026,1,13,0,0,0,DateTimeKind.Utc)
            },
            new Recipe {
                Id=5, AuthorId=3, CategoryId=7, Title="Thai Green Curry",
                Slug="thai-green-curry-r005",
                Description="Fragrant, creamy, and packed with vibrant vegetables in a coconut milk base. This Thai green curry uses a homemade paste that makes all the difference. Vegan, gluten-free, and ready in 30 minutes.",
                ImageUrl="https://images.unsplash.com/photo-1455619452474-d2be8b1e70cd?w=900&q=80",
                PrepTimeMinutes=10, CookTimeMinutes=20, Servings=4, Difficulty="Easy",
                IsPublished=true, ApprovalStatus=ApprovalStatus.Approved,
                ViewCount=2654, CreatedAt=new DateTime(2026,1,14,0,0,0,DateTimeKind.Utc), UpdatedAt=new DateTime(2026,1,14,0,0,0,DateTimeKind.Utc)
            },
            new Recipe {
                Id=6, AuthorId=4, CategoryId=1, Title="Avocado Toast with Poached Egg",
                Slug="avocado-toast-poached-egg-r006",
                Description="Perfectly creamy smashed avocado on toasted sourdough, topped with a runny poached egg, chili flakes, and microgreens. The ultimate brunch that actually keeps you full.",
                ImageUrl="https://images.unsplash.com/photo-1525351484163-7529414344d8?w=900&q=80",
                PrepTimeMinutes=10, CookTimeMinutes=5, Servings=1, Difficulty="Easy",
                IsPublished=true, ApprovalStatus=ApprovalStatus.Approved,
                ViewCount=1723, CreatedAt=new DateTime(2026,1,15,0,0,0,DateTimeKind.Utc), UpdatedAt=new DateTime(2026,1,15,0,0,0,DateTimeKind.Utc)
            },
            new Recipe {
                Id=7, AuthorId=2, CategoryId=3, Title="Chicken Tikka Masala",
                Slug="chicken-tikka-masala-r007",
                Description="Tender chunks of yogurt-marinated chicken in a rich, creamy tomato sauce spiced with garam masala, cumin, and fenugreek. Serve with fluffy basmati rice and warm naan.",
                ImageUrl="https://images.unsplash.com/photo-1565557623262-b51c2513a641?w=900&q=80",
                PrepTimeMinutes=25, CookTimeMinutes=35, Servings=4, Difficulty="Medium",
                IsPublished=true, ApprovalStatus=ApprovalStatus.Approved,
                ViewCount=3187, CreatedAt=new DateTime(2026,1,16,0,0,0,DateTimeKind.Utc), UpdatedAt=new DateTime(2026,1,16,0,0,0,DateTimeKind.Utc)
            },
            new Recipe {
                Id=8, AuthorId=3, CategoryId=2, Title="Japanese Ramen",
                Slug="japanese-ramen-r008",
                Description="A deeply flavored tonkotsu-style broth simmered for hours, loaded with chashu pork belly, soft-boiled marinated eggs, nori, and green onions. A soul-warming bowl of pure comfort.",
                ImageUrl="https://images.unsplash.com/photo-1569050467447-ce54b3bbc37d?w=900&q=80",
                PrepTimeMinutes=30, CookTimeMinutes=180, Servings=4, Difficulty="Hard",
                IsPublished=true, ApprovalStatus=ApprovalStatus.Approved,
                ViewCount=4209, CreatedAt=new DateTime(2026,1,17,0,0,0,DateTimeKind.Utc), UpdatedAt=new DateTime(2026,1,17,0,0,0,DateTimeKind.Utc)
            },
            new Recipe {
                Id=9, AuthorId=4, CategoryId=4, Title="Classic Tiramisu",
                Slug="classic-tiramisu-r009",
                Description="The definitive Italian dessert — espresso-soaked ladyfingers layered with a cloud-like mascarpone cream and dusted with bitter cocoa. No baking required, just patience while it chills.",
                ImageUrl="https://images.unsplash.com/photo-1571877227200-a0d98ea607e9?w=900&q=80",
                PrepTimeMinutes=30, CookTimeMinutes=0, Servings=8, Difficulty="Medium",
                IsPublished=true, ApprovalStatus=ApprovalStatus.Approved,
                ViewCount=2891, CreatedAt=new DateTime(2026,1,18,0,0,0,DateTimeKind.Utc), UpdatedAt=new DateTime(2026,1,18,0,0,0,DateTimeKind.Utc)
            },
            new Recipe {
                Id=10, AuthorId=2, CategoryId=3, Title="Beef Bourguignon",
                Slug="beef-bourguignon-r010",
                Description="Julia Child's legendary French beef stew slow-braised in Burgundy wine with pearl onions, mushrooms, and lardons. The kind of dish that fills your kitchen with warmth and your guests with wonder.",
                ImageUrl="https://images.unsplash.com/photo-1547592180-85f173990554?w=900&q=80",
                PrepTimeMinutes=40, CookTimeMinutes=180, Servings=6, Difficulty="Hard",
                IsPublished=true, ApprovalStatus=ApprovalStatus.Approved,
                ViewCount=1654, CreatedAt=new DateTime(2026,1,19,0,0,0,DateTimeKind.Utc), UpdatedAt=new DateTime(2026,1,19,0,0,0,DateTimeKind.Utc)
            },
            new Recipe {
                Id=11, AuthorId=3, CategoryId=8, Title="Shakshuka",
                Slug="shakshuka-r011",
                Description="Eggs poached directly in a spiced tomato and pepper sauce. This Middle Eastern breakfast is ready in 25 minutes, endlessly customizable, and eaten straight from the pan with crusty bread.",
                ImageUrl="https://images.unsplash.com/photo-1590412200988-a436970781fa?w=900&q=80",
                PrepTimeMinutes=10, CookTimeMinutes=20, Servings=2, Difficulty="Easy",
                IsPublished=true, ApprovalStatus=ApprovalStatus.Approved,
                ViewCount=2234, CreatedAt=new DateTime(2026,1,20,0,0,0,DateTimeKind.Utc), UpdatedAt=new DateTime(2026,1,20,0,0,0,DateTimeKind.Utc)
            },
            new Recipe {
                Id=12, AuthorId=4, CategoryId=5, Title="Crispy Falafel",
                Slug="crispy-falafel-r012",
                Description="Golden, crispy on the outside and fluffy green on the inside. These authentic falafel are made from dried chickpeas (never canned), fresh herbs, and spices. Serve in pita with tahini.",
                ImageUrl="https://images.unsplash.com/photo-1593001872095-7d5b3868fb1d?w=900&q=80",
                PrepTimeMinutes=20, CookTimeMinutes=15, Servings=4, Difficulty="Medium",
                IsPublished=true, ApprovalStatus=ApprovalStatus.Approved,
                ViewCount=1456, CreatedAt=new DateTime(2026,1,21,0,0,0,DateTimeKind.Utc), UpdatedAt=new DateTime(2026,1,21,0,0,0,DateTimeKind.Utc)
            },
            new Recipe {
                Id=13, AuthorId=2, CategoryId=2, Title="Caesar Salad",
                Slug="caesar-salad-r013",
                Description="The real Caesar — made tableside in a wooden bowl with a dressing of anchovy, garlic, raw egg yolk, Worcestershire, and lemon. Tossed with crisp romaine, house croutons, and shaved Parmesan.",
                ImageUrl="https://images.unsplash.com/photo-1546793665-c74683f339c1?w=900&q=80",
                PrepTimeMinutes=20, CookTimeMinutes=10, Servings=4, Difficulty="Easy",
                IsPublished=true, ApprovalStatus=ApprovalStatus.Approved,
                ViewCount=1893, CreatedAt=new DateTime(2026,1,22,0,0,0,DateTimeKind.Utc), UpdatedAt=new DateTime(2026,1,22,0,0,0,DateTimeKind.Utc)
            },
            new Recipe {
                Id=14, AuthorId=3, CategoryId=3, Title="Pad Thai",
                Slug="pad-thai-r014",
                Description="Thailand's most beloved street noodle dish — rice noodles stir-fried with shrimp, tofu, eggs, and bean sprouts in a tamarind-fish sauce with a squeeze of lime and a handful of crushed peanuts.",
                ImageUrl="https://images.unsplash.com/photo-1559314809-0d155014e29e?w=900&q=80",
                PrepTimeMinutes=20, CookTimeMinutes=15, Servings=2, Difficulty="Medium",
                IsPublished=true, ApprovalStatus=ApprovalStatus.Approved,
                ViewCount=3102, CreatedAt=new DateTime(2026,1,23,0,0,0,DateTimeKind.Utc), UpdatedAt=new DateTime(2026,1,23,0,0,0,DateTimeKind.Utc)
            },
            new Recipe {
                Id=15, AuthorId=5, CategoryId=3, Title="Turkmen Manty",
                Slug="turkmen-manty-r015",
                Description="Large steamed dumplings filled with spiced lamb and onion — the national pride of Turkmenistan. Served with tangy sour cream or tomato sauce. Every fold tells a story.",
                ImageUrl="https://upload.wikimedia.org/wikipedia/commons/thumb/5/57/Mantu_in_a_steamer.jpg/1280px-Mantu_in_a_steamer.jpg",
                PrepTimeMinutes=45, CookTimeMinutes=40, Servings=6, Difficulty="Hard",
                IsPublished=true, ApprovalStatus=ApprovalStatus.Approved,
                ViewCount=743, CreatedAt=new DateTime(2026,1,24,0,0,0,DateTimeKind.Utc), UpdatedAt=new DateTime(2026,1,24,0,0,0,DateTimeKind.Utc)
            },
            new Recipe {
                Id=16, AuthorId=4, CategoryId=4, Title="New York Cheesecake",
                Slug="new-york-cheesecake-r016",
                Description="Dense, creamy, and impossibly smooth — the iconic New York cheesecake baked low and slow in a water bath for a crack-free top. Graham cracker crust, pure cream cheese filling, and a sour cream topping.",
                ImageUrl="https://images.unsplash.com/photo-1565958011703-44f9829ba187?w=900&q=80",
                PrepTimeMinutes=30, CookTimeMinutes=90, Servings=12, Difficulty="Hard",
                IsPublished=true, ApprovalStatus=ApprovalStatus.Approved,
                ViewCount=2671, CreatedAt=new DateTime(2026,1,25,0,0,0,DateTimeKind.Utc), UpdatedAt=new DateTime(2026,1,25,0,0,0,DateTimeKind.Utc)
            },
            new Recipe {
                Id=17, AuthorId=2, CategoryId=7, Title="Buddha Bowl",
                Slug="buddha-bowl-r017",
                Description="A nourishing bowl of roasted sweet potato, crispy chickpeas, quinoa, avocado, shredded purple cabbage, and a drizzle of creamy tahini dressing. Plant-based power in every bite.",
                ImageUrl="https://images.unsplash.com/photo-1512621776951-a57141f2eefd?w=900&q=80",
                PrepTimeMinutes=20, CookTimeMinutes=25, Servings=2, Difficulty="Easy",
                IsPublished=true, ApprovalStatus=ApprovalStatus.Approved,
                ViewCount=1987, CreatedAt=new DateTime(2026,1,26,0,0,0,DateTimeKind.Utc), UpdatedAt=new DateTime(2026,1,26,0,0,0,DateTimeKind.Utc)
            },
            new Recipe {
                Id=18, AuthorId=3, CategoryId=6, Title="Mango Lassi",
                Slug="mango-lassi-r018",
                Description="Thick, chilled, and vibrantly orange — the classic Indian yogurt drink blended with ripe Alphonso mangoes, a touch of cardamom, and a pinch of saffron. The perfect cooling companion to spicy food.",
                ImageUrl="https://images.unsplash.com/photo-1553530666-ba11a7da3888?w=900&q=80",
                PrepTimeMinutes=5, CookTimeMinutes=0, Servings=2, Difficulty="Easy",
                IsPublished=true, ApprovalStatus=ApprovalStatus.Approved,
                ViewCount=1102, CreatedAt=new DateTime(2026,1,27,0,0,0,DateTimeKind.Utc), UpdatedAt=new DateTime(2026,1,27,0,0,0,DateTimeKind.Utc)
            }
        );

        // ── SEED INGREDIENTS ──────────────────────────────────────────────────
        mb.Entity<Ingredient>().HasData(
            // 1. Carbonara
            new Ingredient{Id=1,RecipeId=1,Name="Spaghetti",Amount="200",Unit="g",SortOrder=0},
            new Ingredient{Id=2,RecipeId=1,Name="Guanciale (or pancetta)",Amount="150",Unit="g",SortOrder=1},
            new Ingredient{Id=3,RecipeId=1,Name="Egg yolks",Amount="4",Unit="large",SortOrder=2},
            new Ingredient{Id=4,RecipeId=1,Name="Pecorino Romano, finely grated",Amount="80",Unit="g",SortOrder=3},
            new Ingredient{Id=5,RecipeId=1,Name="Freshly cracked black pepper",Amount="2",Unit="tsp",SortOrder=4},
            new Ingredient{Id=6,RecipeId=1,Name="Kosher salt",Amount="1",Unit="tbsp",SortOrder=5},
            // 2. Tacos
            new Ingredient{Id=7,RecipeId=2,Name="Beef sirloin, thinly sliced",Amount="600",Unit="g",SortOrder=0},
            new Ingredient{Id=8,RecipeId=2,Name="Pineapple, sliced",Amount="200",Unit="g",SortOrder=1},
            new Ingredient{Id=9,RecipeId=2,Name="Corn tortillas",Amount="12",Unit="",SortOrder=2},
            new Ingredient{Id=10,RecipeId=2,Name="Chipotle in adobo",Amount="2",Unit="tbsp",SortOrder=3},
            new Ingredient{Id=11,RecipeId=2,Name="Achiote paste",Amount="1",Unit="tbsp",SortOrder=4},
            new Ingredient{Id=12,RecipeId=2,Name="White onion, finely diced",Amount="1",Unit="medium",SortOrder=5},
            new Ingredient{Id=13,RecipeId=2,Name="Fresh cilantro",Amount="1",Unit="bunch",SortOrder=6},
            new Ingredient{Id=14,RecipeId=2,Name="Limes",Amount="3",Unit="",SortOrder=7},
            // 3. Lava Cake
            new Ingredient{Id=15,RecipeId=3,Name="Dark chocolate (70%)",Amount="200",Unit="g",SortOrder=0},
            new Ingredient{Id=16,RecipeId=3,Name="Unsalted butter",Amount="100",Unit="g",SortOrder=1},
            new Ingredient{Id=17,RecipeId=3,Name="Whole eggs",Amount="4",Unit="",SortOrder=2},
            new Ingredient{Id=18,RecipeId=3,Name="Caster sugar",Amount="100",Unit="g",SortOrder=3},
            new Ingredient{Id=19,RecipeId=3,Name="Plain flour",Amount="60",Unit="g",SortOrder=4},
            new Ingredient{Id=20,RecipeId=3,Name="Vanilla extract",Amount="1",Unit="tsp",SortOrder=5},
            new Ingredient{Id=21,RecipeId=3,Name="Cocoa powder, for dusting",Amount="2",Unit="tbsp",SortOrder=6},
            // 4. French Omelette
            new Ingredient{Id=22,RecipeId=4,Name="Eggs",Amount="3",Unit="large",SortOrder=0},
            new Ingredient{Id=23,RecipeId=4,Name="Unsalted butter",Amount="1",Unit="tbsp",SortOrder=1},
            new Ingredient{Id=24,RecipeId=4,Name="Fleur de sel",Amount="1",Unit="pinch",SortOrder=2},
            new Ingredient{Id=25,RecipeId=4,Name="Fresh chives, finely snipped",Amount="2",Unit="tbsp",SortOrder=3},
            // 5. Thai Green Curry
            new Ingredient{Id=26,RecipeId=5,Name="Coconut milk, full-fat",Amount="400",Unit="ml",SortOrder=0},
            new Ingredient{Id=27,RecipeId=5,Name="Green curry paste",Amount="3",Unit="tbsp",SortOrder=1},
            new Ingredient{Id=28,RecipeId=5,Name="Tofu, firm, cubed",Amount="400",Unit="g",SortOrder=2},
            new Ingredient{Id=29,RecipeId=5,Name="Zucchini, sliced",Amount="2",Unit="medium",SortOrder=3},
            new Ingredient{Id=30,RecipeId=5,Name="Baby spinach",Amount="100",Unit="g",SortOrder=4},
            new Ingredient{Id=31,RecipeId=5,Name="Thai basil leaves",Amount="1",Unit="handful",SortOrder=5},
            new Ingredient{Id=32,RecipeId=5,Name="Fish sauce (or soy sauce)",Amount="2",Unit="tbsp",SortOrder=6},
            new Ingredient{Id=33,RecipeId=5,Name="Jasmine rice, to serve",Amount="300",Unit="g",SortOrder=7},
            // 6. Avocado Toast
            new Ingredient{Id=34,RecipeId=6,Name="Sourdough bread",Amount="2",Unit="thick slices",SortOrder=0},
            new Ingredient{Id=35,RecipeId=6,Name="Ripe avocado",Amount="1",Unit="large",SortOrder=1},
            new Ingredient{Id=36,RecipeId=6,Name="Eggs",Amount="2",Unit="",SortOrder=2},
            new Ingredient{Id=37,RecipeId=6,Name="White wine vinegar",Amount="1",Unit="tsp",SortOrder=3},
            new Ingredient{Id=38,RecipeId=6,Name="Lemon juice",Amount="1",Unit="tsp",SortOrder=4},
            new Ingredient{Id=39,RecipeId=6,Name="Chili flakes",Amount="1",Unit="pinch",SortOrder=5},
            new Ingredient{Id=40,RecipeId=6,Name="Microgreens or rocket",Amount="1",Unit="small handful",SortOrder=6},
            // 7. Chicken Tikka Masala
            new Ingredient{Id=41,RecipeId=7,Name="Chicken thighs, boneless",Amount="700",Unit="g",SortOrder=0},
            new Ingredient{Id=42,RecipeId=7,Name="Full-fat yogurt",Amount="150",Unit="g",SortOrder=1},
            new Ingredient{Id=43,RecipeId=7,Name="Garam masala",Amount="2",Unit="tsp",SortOrder=2},
            new Ingredient{Id=44,RecipeId=7,Name="Crushed tomatoes",Amount="400",Unit="g",SortOrder=3},
            new Ingredient{Id=45,RecipeId=7,Name="Heavy cream",Amount="150",Unit="ml",SortOrder=4},
            new Ingredient{Id=46,RecipeId=7,Name="Onion, diced",Amount="2",Unit="large",SortOrder=5},
            new Ingredient{Id=47,RecipeId=7,Name="Garlic cloves, minced",Amount="5",Unit="",SortOrder=6},
            new Ingredient{Id=48,RecipeId=7,Name="Fresh ginger, grated",Amount="2",Unit="tbsp",SortOrder=7},
            new Ingredient{Id=49,RecipeId=7,Name="Basmati rice, to serve",Amount="300",Unit="g",SortOrder=8},
            // 8. Ramen
            new Ingredient{Id=50,RecipeId=8,Name="Pork belly",Amount="500",Unit="g",SortOrder=0},
            new Ingredient{Id=51,RecipeId=8,Name="Ramen noodles",Amount="400",Unit="g",SortOrder=1},
            new Ingredient{Id=52,RecipeId=8,Name="Chicken stock",Amount="2",Unit="litres",SortOrder=2},
            new Ingredient{Id=53,RecipeId=8,Name="Soy sauce",Amount="4",Unit="tbsp",SortOrder=3},
            new Ingredient{Id=54,RecipeId=8,Name="Mirin",Amount="2",Unit="tbsp",SortOrder=4},
            new Ingredient{Id=55,RecipeId=8,Name="Eggs",Amount="4",Unit="",SortOrder=5},
            new Ingredient{Id=56,RecipeId=8,Name="Nori sheets",Amount="4",Unit="",SortOrder=6},
            new Ingredient{Id=57,RecipeId=8,Name="Spring onions, sliced",Amount="4",Unit="",SortOrder=7},
            // 9. Tiramisu
            new Ingredient{Id=58,RecipeId=9,Name="Mascarpone",Amount="500",Unit="g",SortOrder=0},
            new Ingredient{Id=59,RecipeId=9,Name="Ladyfinger biscuits (savoiardi)",Amount="300",Unit="g",SortOrder=1},
            new Ingredient{Id=60,RecipeId=9,Name="Egg yolks",Amount="6",Unit="",SortOrder=2},
            new Ingredient{Id=61,RecipeId=9,Name="Caster sugar",Amount="150",Unit="g",SortOrder=3},
            new Ingredient{Id=62,RecipeId=9,Name="Strong espresso, cooled",Amount="300",Unit="ml",SortOrder=4},
            new Ingredient{Id=63,RecipeId=9,Name="Dark rum or Marsala",Amount="3",Unit="tbsp",SortOrder=5},
            new Ingredient{Id=64,RecipeId=9,Name="Cocoa powder, for dusting",Amount="3",Unit="tbsp",SortOrder=6},
            // 15. Manty
            new Ingredient{Id=65,RecipeId=15,Name="Plain flour",Amount="500",Unit="g",SortOrder=0},
            new Ingredient{Id=66,RecipeId=15,Name="Water, warm",Amount="200",Unit="ml",SortOrder=1},
            new Ingredient{Id=67,RecipeId=15,Name="Salt",Amount="1",Unit="tsp",SortOrder=2},
            new Ingredient{Id=68,RecipeId=15,Name="Lamb mince",Amount="600",Unit="g",SortOrder=3},
            new Ingredient{Id=69,RecipeId=15,Name="Onions, finely diced",Amount="3",Unit="large",SortOrder=4},
            new Ingredient{Id=70,RecipeId=15,Name="Cumin",Amount="1",Unit="tsp",SortOrder=5},
            new Ingredient{Id=71,RecipeId=15,Name="Black pepper",Amount="1",Unit="tsp",SortOrder=6},
            new Ingredient{Id=72,RecipeId=15,Name="Sour cream, to serve",Amount="200",Unit="g",SortOrder=7}
        );

        // ── SEED STEPS ────────────────────────────────────────────────────────
        mb.Entity<Step>().HasData(
            // 1. Carbonara
            new Step{Id=1,RecipeId=1,StepNumber=1,Instruction="Bring a large pot of heavily salted water to a boil. Cook spaghetti until al dente (1 minute less than package directions). Reserve 1 cup of starchy pasta water before draining."},
            new Step{Id=2,RecipeId=1,StepNumber=2,Instruction="While pasta cooks, cut guanciale into lardons. Cook in a large skillet over medium heat, stirring occasionally, until fat has rendered and edges are crispy, about 7 minutes. Remove pan from heat."},
            new Step{Id=3,RecipeId=1,StepNumber=3,Instruction="In a bowl, whisk together egg yolks, grated Pecorino, and a generous amount of black pepper until it forms a thick, pale paste."},
            new Step{Id=4,RecipeId=1,StepNumber=4,Instruction="Add drained hot pasta directly to the guanciale pan. Toss to coat in the fat. Let it cool for 30 seconds — this is critical so the eggs don't scramble."},
            new Step{Id=5,RecipeId=1,StepNumber=5,Instruction="Add the egg mixture to the pasta and toss vigorously, adding pasta water a splash at a time until you have a silky, flowing sauce that clings to every strand. Serve immediately."},
            // 3. Lava Cake
            new Step{Id=6,RecipeId=3,StepNumber=1,Instruction="Preheat oven to 200°C (fan 180°C). Butter 4 ramekins generously, dust with cocoa powder, and tap out the excess. This prevents sticking."},
            new Step{Id=7,RecipeId=3,StepNumber=2,Instruction="Melt chocolate and butter together in a heatproof bowl set over a pan of barely simmering water. Stir until smooth. Remove from heat and cool slightly."},
            new Step{Id=8,RecipeId=3,StepNumber=3,Instruction="Whisk eggs and sugar together vigorously until pale and slightly thickened, about 3 minutes. Fold in the chocolate mixture, then sift in the flour and fold gently until just combined."},
            new Step{Id=9,RecipeId=3,StepNumber=4,Instruction="Divide batter evenly among ramekins. At this point they can be refrigerated for up to 24 hours."},
            new Step{Id=10,RecipeId=3,StepNumber=5,Instruction="Bake for exactly 12 minutes. The edges should be set and the centre should still have a slight wobble. Run a knife around the edge and immediately invert onto a warm plate. Serve with vanilla ice cream."},
            // 5. Thai Green Curry
            new Step{Id=11,RecipeId=5,StepNumber=1,Instruction="Heat 2 tablespoons of the thick coconut cream (scooped from the top of the can) in a wok over high heat until it sizzles and separates."},
            new Step{Id=12,RecipeId=5,StepNumber=2,Instruction="Add curry paste and fry, stirring constantly, for 2 minutes until fragrant and the oil turns green."},
            new Step{Id=13,RecipeId=5,StepNumber=3,Instruction="Pour in remaining coconut milk and bring to a simmer. Add tofu and zucchini. Cook for 8 minutes."},
            new Step{Id=14,RecipeId=5,StepNumber=4,Instruction="Season with fish sauce and a pinch of sugar. Stir in baby spinach and Thai basil. Cook for 1 minute until wilted. Serve over jasmine rice."},
            // 15. Manty
            new Step{Id=15,RecipeId=15,StepNumber=1,Instruction="Make the dough: combine flour, salt, and warm water in a bowl. Knead for 10 minutes until smooth and elastic. Cover with a damp cloth and rest for 30 minutes."},
            new Step{Id=16,RecipeId=15,StepNumber=2,Instruction="Make the filling: combine lamb mince, finely diced onion, cumin, black pepper, and 1 tsp salt. Mix well with your hands."},
            new Step{Id=17,RecipeId=15,StepNumber=3,Instruction="Roll dough out thinly (2mm). Cut into 10cm squares. Place a heaped tablespoon of filling in the center of each square."},
            new Step{Id=18,RecipeId=15,StepNumber=4,Instruction="Fold the dough over the filling: bring opposite corners together and pinch to seal, then pinch the side seams closed. The shape should resemble a small parcel."},
            new Step{Id=19,RecipeId=15,StepNumber=5,Instruction="Oil the steamer rack and steam manty in batches for 35-40 minutes until cooked through. Serve hot with generous dollops of sour cream."}
        );

        // ── SEED RECIPE TAGS ──────────────────────────────────────────────────
        mb.Entity<RecipeTag>().HasData(
            new RecipeTag{RecipeId=1,TagId=9},   // Carbonara - Italian
            new RecipeTag{RecipeId=1,TagId=12},  // Carbonara - Comfort Food
            new RecipeTag{RecipeId=2,TagId=5},   // Tacos - Spicy
            new RecipeTag{RecipeId=2,TagId=8},   // Tacos - 30 Minutes
            new RecipeTag{RecipeId=3,TagId=12},  // Lava Cake - Comfort Food
            new RecipeTag{RecipeId=4,TagId=9},   // Omelette - Italian
            new RecipeTag{RecipeId=4,TagId=1},   // Omelette - Gluten Free
            new RecipeTag{RecipeId=5,TagId=4},   // Thai Curry - Vegetarian
            new RecipeTag{RecipeId=5,TagId=1},   // Thai Curry - Gluten Free
            new RecipeTag{RecipeId=5,TagId=8},   // Thai Curry - 30 Minutes
            new RecipeTag{RecipeId=6,TagId=4},   // Avo Toast - Vegetarian
            new RecipeTag{RecipeId=6,TagId=8},   // Avo Toast - 30 Minutes
            new RecipeTag{RecipeId=7,TagId=11},  // Tikka - High Protein
            new RecipeTag{RecipeId=7,TagId=12},  // Tikka - Comfort Food
            new RecipeTag{RecipeId=8,TagId=10},  // Ramen - Asian
            new RecipeTag{RecipeId=8,TagId=12},  // Ramen - Comfort Food
            new RecipeTag{RecipeId=9,TagId=9},   // Tiramisu - Italian
            new RecipeTag{RecipeId=10,TagId=12}, // Bourguignon - Comfort Food
            new RecipeTag{RecipeId=11,TagId=4},  // Shakshuka - Vegetarian
            new RecipeTag{RecipeId=11,TagId=8},  // Shakshuka - 30 Minutes
            new RecipeTag{RecipeId=12,TagId=4},  // Falafel - Vegetarian
            new RecipeTag{RecipeId=12,TagId=1},  // Falafel - Gluten Free
            new RecipeTag{RecipeId=13,TagId=8},  // Caesar - 30 Minutes
            new RecipeTag{RecipeId=14,TagId=10}, // Pad Thai - Asian
            new RecipeTag{RecipeId=14,TagId=8},  // Pad Thai - 30 Minutes
            new RecipeTag{RecipeId=17,TagId=4},  // Buddha Bowl - Vegetarian
            new RecipeTag{RecipeId=17,TagId=2},  // Buddha Bowl - Dairy Free
            new RecipeTag{RecipeId=18,TagId=4},  // Lassi - Vegetarian
            new RecipeTag{RecipeId=18,TagId=1}   // Lassi - Gluten Free
        );
    }
}