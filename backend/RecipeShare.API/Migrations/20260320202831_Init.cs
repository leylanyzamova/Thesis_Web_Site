using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RecipeShare.API.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IconEmoji = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Tags",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tags", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AvatarUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Bio = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsAdmin = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Follows",
                columns: table => new
                {
                    FollowerId = table.Column<int>(type: "int", nullable: false),
                    FollowingId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Follows", x => new { x.FollowerId, x.FollowingId });
                    table.ForeignKey(
                        name: "FK_Follows_Users_FollowerId",
                        column: x => x.FollowerId,
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Follows_Users_FollowingId",
                        column: x => x.FollowingId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Recipes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PrepTimeMinutes = table.Column<int>(type: "int", nullable: true),
                    CookTimeMinutes = table.Column<int>(type: "int", nullable: true),
                    Servings = table.Column<int>(type: "int", nullable: true),
                    Difficulty = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AuthorId = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: true),
                    IsPublished = table.Column<bool>(type: "bit", nullable: false),
                    ApprovalStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AdminNote = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ViewCount = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recipes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Recipes_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Recipes_Users_AuthorId",
                        column: x => x.AuthorId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Comments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecipeId = table.Column<int>(type: "int", nullable: false),
                    AuthorId = table.Column<int>(type: "int", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Comments_Recipes_RecipeId",
                        column: x => x.RecipeId,
                        principalTable: "Recipes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Comments_Users_AuthorId",
                        column: x => x.AuthorId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Favorites",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    RecipeId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Favorites", x => new { x.UserId, x.RecipeId });
                    table.ForeignKey(
                        name: "FK_Favorites_Recipes_RecipeId",
                        column: x => x.RecipeId,
                        principalTable: "Recipes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Favorites_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Ingredients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecipeId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Amount = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Unit = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ingredients", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ingredients_Recipes_RecipeId",
                        column: x => x.RecipeId,
                        principalTable: "Recipes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Ratings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecipeId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Score = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ratings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ratings_Recipes_RecipeId",
                        column: x => x.RecipeId,
                        principalTable: "Recipes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Ratings_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "RecipeTags",
                columns: table => new
                {
                    RecipeId = table.Column<int>(type: "int", nullable: false),
                    TagId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecipeTags", x => new { x.RecipeId, x.TagId });
                    table.ForeignKey(
                        name: "FK_RecipeTags_Recipes_RecipeId",
                        column: x => x.RecipeId,
                        principalTable: "Recipes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RecipeTags_Tags_TagId",
                        column: x => x.TagId,
                        principalTable: "Tags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Steps",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecipeId = table.Column<int>(type: "int", nullable: false),
                    StepNumber = table.Column<int>(type: "int", nullable: false),
                    Instruction = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Steps", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Steps_Recipes_RecipeId",
                        column: x => x.RecipeId,
                        principalTable: "Recipes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "CreatedAt", "IconEmoji", "Name", "Slug" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "🍳", "Breakfast", "breakfast" },
                    { 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "🥗", "Lunch", "lunch" },
                    { 3, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "🍽️", "Dinner", "dinner" },
                    { 4, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "🍰", "Desserts", "desserts" },
                    { 5, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "🍿", "Snacks", "snacks" },
                    { 6, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "🥤", "Drinks", "drinks" },
                    { 7, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "🌱", "Vegan", "vegan" },
                    { 8, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "⚡", "Quick Meals", "quick-meals" }
                });

            migrationBuilder.InsertData(
                table: "Tags",
                columns: new[] { "Id", "Name", "Slug" },
                values: new object[,]
                {
                    { 1, "Gluten-Free", "gluten-free" },
                    { 2, "Dairy-Free", "dairy-free" },
                    { 3, "Keto", "keto" },
                    { 4, "Vegetarian", "vegetarian" },
                    { 5, "Spicy", "spicy" },
                    { 6, "Kid-Friendly", "kid-friendly" },
                    { 7, "Meal Prep", "meal-prep" },
                    { 8, "30 Minutes", "30-minutes" },
                    { 9, "Italian", "italian" },
                    { 10, "Asian", "asian" },
                    { 11, "High Protein", "high-protein" },
                    { 12, "Comfort Food", "comfort-food" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "AvatarUrl", "Bio", "CreatedAt", "DisplayName", "Email", "IsAdmin", "PasswordHash", "UpdatedAt", "Username" },
                values: new object[,]
                {
                    { 1, null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "RecipeShare Admin", "admin@recipeshare.com", true, "$2a$11$jiKbOVsLDpim7AW53JSRsOoBCzaSnfoJbwVTzndfN.iQI3BBLV2D6", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "admin" },
                    { 2, null, "Italian home cook. Pasta is my love language.", new DateTime(2026, 1, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Sofia Rossi", "sofia@example.com", false, "$2a$11$6GKyfjynuuNIIzwIe.4uqeE79PUBNlLeXuml.rDbhoEvIUv8RfC1.", new DateTime(2026, 1, 3, 0, 0, 0, 0, DateTimeKind.Utc), "sofia_kitchen" },
                    { 3, null, "Professional chef. Asian-fusion enthusiast.", new DateTime(2026, 1, 5, 0, 0, 0, 0, DateTimeKind.Utc), "Marco Chen", "marco@example.com", false, "$2a$11$zvhtVtibl2f1CKve/YdMMu8sqqXRcBylvcNJ3CI91HbdmHMj0seCa", new DateTime(2026, 1, 5, 0, 0, 0, 0, DateTimeKind.Utc), "chef_marco" },
                    { 4, null, "Pastry chef & dessert blogger. Life is sweet!", new DateTime(2026, 1, 7, 0, 0, 0, 0, DateTimeKind.Utc), "Amira Hassan", "amira@example.com", false, "$2a$11$nJVSOGzL/Snnl44iuRYSqutEqZZEdPAPWQtJ/GQRLI.3FeX6FstKW", new DateTime(2026, 1, 7, 0, 0, 0, 0, DateTimeKind.Utc), "amira_bakes" },
                    { 5, null, "Food lover. Cooking traditional Turkmen cuisine.", new DateTime(2026, 1, 9, 0, 0, 0, 0, DateTimeKind.Utc), "John Doea", "john@example.com", false, "$2a$11$/X.nL32fyWbB.MvnbIatsunTrktbZ5tnA2FVA/DWHMGzATzxw7.oC", new DateTime(2026, 1, 9, 0, 0, 0, 0, DateTimeKind.Utc), "john_eats" }
                });

            migrationBuilder.InsertData(
                table: "Recipes",
                columns: new[] { "Id", "AdminNote", "ApprovalStatus", "AuthorId", "CategoryId", "CookTimeMinutes", "CreatedAt", "Description", "Difficulty", "ImageUrl", "IsPublished", "PrepTimeMinutes", "ReviewedAt", "Servings", "Slug", "Title", "UpdatedAt", "ViewCount" },
                values: new object[,]
                {
                    { 1, null, "Approved", 2, 3, 20, new DateTime(2026, 1, 10, 0, 0, 0, 0, DateTimeKind.Utc), "The authentic Roman carbonara — silky, rich, and made without a single drop of cream. Just eggs, Pecorino Romano, guanciale, and black pepper creating the most indulgent pasta sauce you've ever tasted.", "Medium", "https://images.unsplash.com/photo-1612874742237-6526221588e3?w=900&q=80", true, 10, null, 2, "spaghetti-carbonara-r001", "Spaghetti Carbonara", new DateTime(2026, 1, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1842 },
                    { 2, null, "Approved", 3, 3, 15, new DateTime(2026, 1, 11, 0, 0, 0, 0, DateTimeKind.Utc), "Juicy marinated beef with charred pineapple served in warm corn tortillas with fresh salsa verde, pickled onions, and a squeeze of lime. Street food at its absolute best.", "Medium", "https://images.unsplash.com/photo-1565299585323-38d6b0865b47?w=900&q=80", true, 20, null, 4, "beef-tacos-al-pastor-r002", "Beef Tacos al Pastor", new DateTime(2026, 1, 11, 0, 0, 0, 0, DateTimeKind.Utc), 2103 },
                    { 3, null, "Approved", 4, 4, 12, new DateTime(2026, 1, 12, 0, 0, 0, 0, DateTimeKind.Utc), "Individual warm chocolate fondants with a gloriously molten center that flows like lava when you cut in. Elegant enough for dinner parties, easy enough to make on a weeknight craving.", "Hard", "https://images.unsplash.com/photo-1624353365286-3f8d62daad51?w=900&q=80", true, 15, null, 4, "chocolate-lava-cake-r003", "Chocolate Lava Cake", new DateTime(2026, 1, 12, 0, 0, 0, 0, DateTimeKind.Utc), 3411 },
                    { 4, null, "Approved", 2, 1, 3, new DateTime(2026, 1, 13, 0, 0, 0, 0, DateTimeKind.Utc), "A perfectly pale, silky-smooth French omelette with a creamy, custardy interior. Master this and you have mastered the fundamentals of French cooking. Technique over ingredients.", "Medium", "https://images.unsplash.com/photo-1510693206972-df098062cb71?w=900&q=80", true, 5, null, 1, "classic-french-omelette-r004", "Classic French Omelette", new DateTime(2026, 1, 13, 0, 0, 0, 0, DateTimeKind.Utc), 987 },
                    { 5, null, "Approved", 3, 7, 20, new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Utc), "Fragrant, creamy, and packed with vibrant vegetables in a coconut milk base. This Thai green curry uses a homemade paste that makes all the difference. Vegan, gluten-free, and ready in 30 minutes.", "Easy", "https://images.unsplash.com/photo-1455619452474-d2be8b1e70cd?w=900&q=80", true, 10, null, 4, "thai-green-curry-r005", "Thai Green Curry", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Utc), 2654 },
                    { 6, null, "Approved", 4, 1, 5, new DateTime(2026, 1, 15, 0, 0, 0, 0, DateTimeKind.Utc), "Perfectly creamy smashed avocado on toasted sourdough, topped with a runny poached egg, chili flakes, and microgreens. The ultimate brunch that actually keeps you full.", "Easy", "https://images.unsplash.com/photo-1525351484163-7529414344d8?w=900&q=80", true, 10, null, 1, "avocado-toast-poached-egg-r006", "Avocado Toast with Poached Egg", new DateTime(2026, 1, 15, 0, 0, 0, 0, DateTimeKind.Utc), 1723 },
                    { 7, null, "Approved", 2, 3, 35, new DateTime(2026, 1, 16, 0, 0, 0, 0, DateTimeKind.Utc), "Tender chunks of yogurt-marinated chicken in a rich, creamy tomato sauce spiced with garam masala, cumin, and fenugreek. Serve with fluffy basmati rice and warm naan.", "Medium", "https://images.unsplash.com/photo-1565557623262-b51c2513a641?w=900&q=80", true, 25, null, 4, "chicken-tikka-masala-r007", "Chicken Tikka Masala", new DateTime(2026, 1, 16, 0, 0, 0, 0, DateTimeKind.Utc), 3187 },
                    { 8, null, "Approved", 3, 2, 180, new DateTime(2026, 1, 17, 0, 0, 0, 0, DateTimeKind.Utc), "A deeply flavored tonkotsu-style broth simmered for hours, loaded with chashu pork belly, soft-boiled marinated eggs, nori, and green onions. A soul-warming bowl of pure comfort.", "Hard", "https://images.unsplash.com/photo-1569050467447-ce54b3bbc37d?w=900&q=80", true, 30, null, 4, "japanese-ramen-r008", "Japanese Ramen", new DateTime(2026, 1, 17, 0, 0, 0, 0, DateTimeKind.Utc), 4209 },
                    { 9, null, "Approved", 4, 4, 0, new DateTime(2026, 1, 18, 0, 0, 0, 0, DateTimeKind.Utc), "The definitive Italian dessert — espresso-soaked ladyfingers layered with a cloud-like mascarpone cream and dusted with bitter cocoa. No baking required, just patience while it chills.", "Medium", "https://images.unsplash.com/photo-1571877227200-a0d98ea607e9?w=900&q=80", true, 30, null, 8, "classic-tiramisu-r009", "Classic Tiramisu", new DateTime(2026, 1, 18, 0, 0, 0, 0, DateTimeKind.Utc), 2891 },
                    { 10, null, "Approved", 2, 3, 180, new DateTime(2026, 1, 19, 0, 0, 0, 0, DateTimeKind.Utc), "Julia Child's legendary French beef stew slow-braised in Burgundy wine with pearl onions, mushrooms, and lardons. The kind of dish that fills your kitchen with warmth and your guests with wonder.", "Hard", "https://images.unsplash.com/photo-1547592180-85f173990554?w=900&q=80", true, 40, null, 6, "beef-bourguignon-r010", "Beef Bourguignon", new DateTime(2026, 1, 19, 0, 0, 0, 0, DateTimeKind.Utc), 1654 },
                    { 11, null, "Approved", 3, 8, 20, new DateTime(2026, 1, 20, 0, 0, 0, 0, DateTimeKind.Utc), "Eggs poached directly in a spiced tomato and pepper sauce. This Middle Eastern breakfast is ready in 25 minutes, endlessly customizable, and eaten straight from the pan with crusty bread.", "Easy", "https://images.unsplash.com/photo-1590412200988-a436970781fa?w=900&q=80", true, 10, null, 2, "shakshuka-r011", "Shakshuka", new DateTime(2026, 1, 20, 0, 0, 0, 0, DateTimeKind.Utc), 2234 },
                    { 12, null, "Approved", 4, 5, 15, new DateTime(2026, 1, 21, 0, 0, 0, 0, DateTimeKind.Utc), "Golden, crispy on the outside and fluffy green on the inside. These authentic falafel are made from dried chickpeas (never canned), fresh herbs, and spices. Serve in pita with tahini.", "Medium", "https://images.unsplash.com/photo-1593001872095-7d5b3868fb1d?w=900&q=80", true, 20, null, 4, "crispy-falafel-r012", "Crispy Falafel", new DateTime(2026, 1, 21, 0, 0, 0, 0, DateTimeKind.Utc), 1456 },
                    { 13, null, "Approved", 2, 2, 10, new DateTime(2026, 1, 22, 0, 0, 0, 0, DateTimeKind.Utc), "The real Caesar — made tableside in a wooden bowl with a dressing of anchovy, garlic, raw egg yolk, Worcestershire, and lemon. Tossed with crisp romaine, house croutons, and shaved Parmesan.", "Easy", "https://images.unsplash.com/photo-1546793665-c74683f339c1?w=900&q=80", true, 20, null, 4, "caesar-salad-r013", "Caesar Salad", new DateTime(2026, 1, 22, 0, 0, 0, 0, DateTimeKind.Utc), 1893 },
                    { 14, null, "Approved", 3, 3, 15, new DateTime(2026, 1, 23, 0, 0, 0, 0, DateTimeKind.Utc), "Thailand's most beloved street noodle dish — rice noodles stir-fried with shrimp, tofu, eggs, and bean sprouts in a tamarind-fish sauce with a squeeze of lime and a handful of crushed peanuts.", "Medium", "https://images.unsplash.com/photo-1559314809-0d155014e29e?w=900&q=80", true, 20, null, 2, "pad-thai-r014", "Pad Thai", new DateTime(2026, 1, 23, 0, 0, 0, 0, DateTimeKind.Utc), 3102 },
                    { 15, null, "Approved", 5, 3, 40, new DateTime(2026, 1, 24, 0, 0, 0, 0, DateTimeKind.Utc), "Large steamed dumplings filled with spiced lamb and onion — the national pride of Turkmenistan. Served with tangy sour cream or tomato sauce. Every fold tells a story.", "Hard", "https://images.unsplash.com/photo-1496116218417-1a781b1c416c?w=900&q=80", true, 45, null, 6, "turkmen-manty-r015", "Turkmen Manty", new DateTime(2026, 1, 24, 0, 0, 0, 0, DateTimeKind.Utc), 743 },
                    { 16, null, "Approved", 4, 4, 90, new DateTime(2026, 1, 25, 0, 0, 0, 0, DateTimeKind.Utc), "Dense, creamy, and impossibly smooth — the iconic New York cheesecake baked low and slow in a water bath for a crack-free top. Graham cracker crust, pure cream cheese filling, and a sour cream topping.", "Hard", "https://images.unsplash.com/photo-1565958011703-44f9829ba187?w=900&q=80", true, 30, null, 12, "new-york-cheesecake-r016", "New York Cheesecake", new DateTime(2026, 1, 25, 0, 0, 0, 0, DateTimeKind.Utc), 2671 },
                    { 17, null, "Approved", 2, 7, 25, new DateTime(2026, 1, 26, 0, 0, 0, 0, DateTimeKind.Utc), "A nourishing bowl of roasted sweet potato, crispy chickpeas, quinoa, avocado, shredded purple cabbage, and a drizzle of creamy tahini dressing. Plant-based power in every bite.", "Easy", "https://images.unsplash.com/photo-1512621776951-a57141f2eefd?w=900&q=80", true, 20, null, 2, "buddha-bowl-r017", "Buddha Bowl", new DateTime(2026, 1, 26, 0, 0, 0, 0, DateTimeKind.Utc), 1987 },
                    { 18, null, "Approved", 3, 6, 0, new DateTime(2026, 1, 27, 0, 0, 0, 0, DateTimeKind.Utc), "Thick, chilled, and vibrantly orange — the classic Indian yogurt drink blended with ripe Alphonso mangoes, a touch of cardamom, and a pinch of saffron. The perfect cooling companion to spicy food.", "Easy", "https://images.unsplash.com/photo-1553530666-ba11a7da3888?w=900&q=80", true, 5, null, 2, "mango-lassi-r018", "Mango Lassi", new DateTime(2026, 1, 27, 0, 0, 0, 0, DateTimeKind.Utc), 1102 }
                });

            migrationBuilder.InsertData(
                table: "Ingredients",
                columns: new[] { "Id", "Amount", "Name", "RecipeId", "SortOrder", "Unit" },
                values: new object[,]
                {
                    { 1, "200", "Spaghetti", 1, 0, "g" },
                    { 2, "150", "Guanciale (or pancetta)", 1, 1, "g" },
                    { 3, "4", "Egg yolks", 1, 2, "large" },
                    { 4, "80", "Pecorino Romano, finely grated", 1, 3, "g" },
                    { 5, "2", "Freshly cracked black pepper", 1, 4, "tsp" },
                    { 6, "1", "Kosher salt", 1, 5, "tbsp" },
                    { 7, "600", "Beef sirloin, thinly sliced", 2, 0, "g" },
                    { 8, "200", "Pineapple, sliced", 2, 1, "g" },
                    { 9, "12", "Corn tortillas", 2, 2, "" },
                    { 10, "2", "Chipotle in adobo", 2, 3, "tbsp" },
                    { 11, "1", "Achiote paste", 2, 4, "tbsp" },
                    { 12, "1", "White onion, finely diced", 2, 5, "medium" },
                    { 13, "1", "Fresh cilantro", 2, 6, "bunch" },
                    { 14, "3", "Limes", 2, 7, "" },
                    { 15, "200", "Dark chocolate (70%)", 3, 0, "g" },
                    { 16, "100", "Unsalted butter", 3, 1, "g" },
                    { 17, "4", "Whole eggs", 3, 2, "" },
                    { 18, "100", "Caster sugar", 3, 3, "g" },
                    { 19, "60", "Plain flour", 3, 4, "g" },
                    { 20, "1", "Vanilla extract", 3, 5, "tsp" },
                    { 21, "2", "Cocoa powder, for dusting", 3, 6, "tbsp" },
                    { 22, "3", "Eggs", 4, 0, "large" },
                    { 23, "1", "Unsalted butter", 4, 1, "tbsp" },
                    { 24, "1", "Fleur de sel", 4, 2, "pinch" },
                    { 25, "2", "Fresh chives, finely snipped", 4, 3, "tbsp" },
                    { 26, "400", "Coconut milk, full-fat", 5, 0, "ml" },
                    { 27, "3", "Green curry paste", 5, 1, "tbsp" },
                    { 28, "400", "Tofu, firm, cubed", 5, 2, "g" },
                    { 29, "2", "Zucchini, sliced", 5, 3, "medium" },
                    { 30, "100", "Baby spinach", 5, 4, "g" },
                    { 31, "1", "Thai basil leaves", 5, 5, "handful" },
                    { 32, "2", "Fish sauce (or soy sauce)", 5, 6, "tbsp" },
                    { 33, "300", "Jasmine rice, to serve", 5, 7, "g" },
                    { 34, "2", "Sourdough bread", 6, 0, "thick slices" },
                    { 35, "1", "Ripe avocado", 6, 1, "large" },
                    { 36, "2", "Eggs", 6, 2, "" },
                    { 37, "1", "White wine vinegar", 6, 3, "tsp" },
                    { 38, "1", "Lemon juice", 6, 4, "tsp" },
                    { 39, "1", "Chili flakes", 6, 5, "pinch" },
                    { 40, "1", "Microgreens or rocket", 6, 6, "small handful" },
                    { 41, "700", "Chicken thighs, boneless", 7, 0, "g" },
                    { 42, "150", "Full-fat yogurt", 7, 1, "g" },
                    { 43, "2", "Garam masala", 7, 2, "tsp" },
                    { 44, "400", "Crushed tomatoes", 7, 3, "g" },
                    { 45, "150", "Heavy cream", 7, 4, "ml" },
                    { 46, "2", "Onion, diced", 7, 5, "large" },
                    { 47, "5", "Garlic cloves, minced", 7, 6, "" },
                    { 48, "2", "Fresh ginger, grated", 7, 7, "tbsp" },
                    { 49, "300", "Basmati rice, to serve", 7, 8, "g" },
                    { 50, "500", "Pork belly", 8, 0, "g" },
                    { 51, "400", "Ramen noodles", 8, 1, "g" },
                    { 52, "2", "Chicken stock", 8, 2, "litres" },
                    { 53, "4", "Soy sauce", 8, 3, "tbsp" },
                    { 54, "2", "Mirin", 8, 4, "tbsp" },
                    { 55, "4", "Eggs", 8, 5, "" },
                    { 56, "4", "Nori sheets", 8, 6, "" },
                    { 57, "4", "Spring onions, sliced", 8, 7, "" },
                    { 58, "500", "Mascarpone", 9, 0, "g" },
                    { 59, "300", "Ladyfinger biscuits (savoiardi)", 9, 1, "g" },
                    { 60, "6", "Egg yolks", 9, 2, "" },
                    { 61, "150", "Caster sugar", 9, 3, "g" },
                    { 62, "300", "Strong espresso, cooled", 9, 4, "ml" },
                    { 63, "3", "Dark rum or Marsala", 9, 5, "tbsp" },
                    { 64, "3", "Cocoa powder, for dusting", 9, 6, "tbsp" },
                    { 65, "500", "Plain flour", 15, 0, "g" },
                    { 66, "200", "Water, warm", 15, 1, "ml" },
                    { 67, "1", "Salt", 15, 2, "tsp" },
                    { 68, "600", "Lamb mince", 15, 3, "g" },
                    { 69, "3", "Onions, finely diced", 15, 4, "large" },
                    { 70, "1", "Cumin", 15, 5, "tsp" },
                    { 71, "1", "Black pepper", 15, 6, "tsp" },
                    { 72, "200", "Sour cream, to serve", 15, 7, "g" }
                });

            migrationBuilder.InsertData(
                table: "RecipeTags",
                columns: new[] { "RecipeId", "TagId" },
                values: new object[,]
                {
                    { 1, 9 },
                    { 1, 12 },
                    { 2, 5 },
                    { 2, 8 },
                    { 3, 12 },
                    { 4, 1 },
                    { 4, 9 },
                    { 5, 1 },
                    { 5, 4 },
                    { 5, 8 },
                    { 6, 4 },
                    { 6, 8 },
                    { 7, 11 },
                    { 7, 12 },
                    { 8, 10 },
                    { 8, 12 },
                    { 9, 9 },
                    { 10, 12 },
                    { 11, 4 },
                    { 11, 8 },
                    { 12, 1 },
                    { 12, 4 },
                    { 13, 8 },
                    { 14, 8 },
                    { 14, 10 },
                    { 17, 2 },
                    { 17, 4 },
                    { 18, 1 },
                    { 18, 4 }
                });

            migrationBuilder.InsertData(
                table: "Steps",
                columns: new[] { "Id", "ImageUrl", "Instruction", "RecipeId", "StepNumber" },
                values: new object[,]
                {
                    { 1, null, "Bring a large pot of heavily salted water to a boil. Cook spaghetti until al dente (1 minute less than package directions). Reserve 1 cup of starchy pasta water before draining.", 1, 1 },
                    { 2, null, "While pasta cooks, cut guanciale into lardons. Cook in a large skillet over medium heat, stirring occasionally, until fat has rendered and edges are crispy, about 7 minutes. Remove pan from heat.", 1, 2 },
                    { 3, null, "In a bowl, whisk together egg yolks, grated Pecorino, and a generous amount of black pepper until it forms a thick, pale paste.", 1, 3 },
                    { 4, null, "Add drained hot pasta directly to the guanciale pan. Toss to coat in the fat. Let it cool for 30 seconds — this is critical so the eggs don't scramble.", 1, 4 },
                    { 5, null, "Add the egg mixture to the pasta and toss vigorously, adding pasta water a splash at a time until you have a silky, flowing sauce that clings to every strand. Serve immediately.", 1, 5 },
                    { 6, null, "Preheat oven to 200°C (fan 180°C). Butter 4 ramekins generously, dust with cocoa powder, and tap out the excess. This prevents sticking.", 3, 1 },
                    { 7, null, "Melt chocolate and butter together in a heatproof bowl set over a pan of barely simmering water. Stir until smooth. Remove from heat and cool slightly.", 3, 2 },
                    { 8, null, "Whisk eggs and sugar together vigorously until pale and slightly thickened, about 3 minutes. Fold in the chocolate mixture, then sift in the flour and fold gently until just combined.", 3, 3 },
                    { 9, null, "Divide batter evenly among ramekins. At this point they can be refrigerated for up to 24 hours.", 3, 4 },
                    { 10, null, "Bake for exactly 12 minutes. The edges should be set and the centre should still have a slight wobble. Run a knife around the edge and immediately invert onto a warm plate. Serve with vanilla ice cream.", 3, 5 },
                    { 11, null, "Heat 2 tablespoons of the thick coconut cream (scooped from the top of the can) in a wok over high heat until it sizzles and separates.", 5, 1 },
                    { 12, null, "Add curry paste and fry, stirring constantly, for 2 minutes until fragrant and the oil turns green.", 5, 2 },
                    { 13, null, "Pour in remaining coconut milk and bring to a simmer. Add tofu and zucchini. Cook for 8 minutes.", 5, 3 },
                    { 14, null, "Season with fish sauce and a pinch of sugar. Stir in baby spinach and Thai basil. Cook for 1 minute until wilted. Serve over jasmine rice.", 5, 4 },
                    { 15, null, "Make the dough: combine flour, salt, and warm water in a bowl. Knead for 10 minutes until smooth and elastic. Cover with a damp cloth and rest for 30 minutes.", 15, 1 },
                    { 16, null, "Make the filling: combine lamb mince, finely diced onion, cumin, black pepper, and 1 tsp salt. Mix well with your hands.", 15, 2 },
                    { 17, null, "Roll dough out thinly (2mm). Cut into 10cm squares. Place a heaped tablespoon of filling in the center of each square.", 15, 3 },
                    { 18, null, "Fold the dough over the filling: bring opposite corners together and pinch to seal, then pinch the side seams closed. The shape should resemble a small parcel.", 15, 4 },
                    { 19, null, "Oil the steamer rack and steam manty in batches for 35-40 minutes until cooked through. Serve hot with generous dollops of sour cream.", 15, 5 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Comments_AuthorId",
                table: "Comments",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_RecipeId",
                table: "Comments",
                column: "RecipeId");

            migrationBuilder.CreateIndex(
                name: "IX_Favorites_RecipeId",
                table: "Favorites",
                column: "RecipeId");

            migrationBuilder.CreateIndex(
                name: "IX_Follows_FollowingId",
                table: "Follows",
                column: "FollowingId");

            migrationBuilder.CreateIndex(
                name: "IX_Ingredients_RecipeId",
                table: "Ingredients",
                column: "RecipeId");

            migrationBuilder.CreateIndex(
                name: "IX_Ratings_RecipeId_UserId",
                table: "Ratings",
                columns: new[] { "RecipeId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Ratings_UserId",
                table: "Ratings",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Recipes_AuthorId",
                table: "Recipes",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_Recipes_CategoryId",
                table: "Recipes",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Recipes_Slug",
                table: "Recipes",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RecipeTags_TagId",
                table: "RecipeTags",
                column: "TagId");

            migrationBuilder.CreateIndex(
                name: "IX_Steps_RecipeId",
                table: "Steps",
                column: "RecipeId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Comments");

            migrationBuilder.DropTable(
                name: "Favorites");

            migrationBuilder.DropTable(
                name: "Follows");

            migrationBuilder.DropTable(
                name: "Ingredients");

            migrationBuilder.DropTable(
                name: "Ratings");

            migrationBuilder.DropTable(
                name: "RecipeTags");

            migrationBuilder.DropTable(
                name: "Steps");

            migrationBuilder.DropTable(
                name: "Tags");

            migrationBuilder.DropTable(
                name: "Recipes");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
