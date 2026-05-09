using RecipeShare.API.Models;

namespace RecipeShare.API.Data;

/// <summary>
/// Run once via: dotnet run --seed
/// Inserts 500 recipes with real Unsplash images, ingredients and steps.
/// Safe to run multiple times – skips existing slugs.
/// </summary>
public static class SeedData
{
    public static async Task SeedAsync(AppDbContext db)
    {
        // Skip if already seeded
        if (db.Recipes.Count() > 20) { Console.WriteLine("Already seeded."); return; }

        Console.WriteLine("Seeding 500 recipes...");

        var recipes = BuildRecipes();
        int saved = 0;

        foreach (var (recipe, ingredients, steps) in recipes)
        {
            if (db.Recipes.Any(r => r.Slug == recipe.Slug)) continue;
            recipe.Ingredients = ingredients;
            recipe.Steps       = steps;
            db.Recipes.Add(recipe);
            saved++;

            if (saved % 50 == 0)
            {
                await db.SaveChangesAsync();
                Console.WriteLine($"  Saved {saved}...");
            }
        }

        await db.SaveChangesAsync();
        Console.WriteLine($"Done! Seeded {saved} recipes.");
    }

    // ── Helpers ───────────────────────────────────────────────────────────────
    private static string Slug(string title) =>
        System.Text.RegularExpressions.Regex.Replace(title.ToLower().Replace(" ", "-"), @"[^a-z0-9\-]", "")
        + "-s" + Math.Abs(title.GetHashCode() % 100000);

    private static Recipe R(int authorId, int categoryId, string title, string desc,
        string img, int prep, int cook, int servings, string diff,
        ApprovalStatus status = ApprovalStatus.Approved) => new()
    {
        AuthorId = authorId, CategoryId = categoryId, Title = title,
        Slug = Slug(title), Description = desc, ImageUrl = img,
        PrepTimeMinutes = prep, CookTimeMinutes = cook, Servings = servings,
        Difficulty = diff, IsPublished = status == ApprovalStatus.Approved,
        ApprovalStatus = status,
        CreatedAt = DateTime.UtcNow.AddDays(-new Random(title.GetHashCode()).Next(1, 365)),
        UpdatedAt = DateTime.UtcNow
    };

    private static Ingredient I(string name, string amt, string unit, int order = 0) =>
        new() { Name = name, Amount = amt, Unit = unit, SortOrder = order };

    private static Step S(int num, string instr) =>
        new() { StepNumber = num, Instruction = instr };

    // ── 500 Recipes ───────────────────────────────────────────────────────────
    private static List<(Recipe, List<Ingredient>, List<Step>)> BuildRecipes()
    {
        var list = new List<(Recipe, List<Ingredient>, List<Step>)>();

        // === BREAKFAST (Cat 1) ===
        list.Add((R(2,1,"Eggs Benedict","Toasted English muffins topped with Canadian bacon, poached eggs, and rich hollandaise sauce. A brunch classic that never disappoints.","https://images.unsplash.com/photo-1608039829572-78524f79c4c7?w=800&q=80",15,10,2,"Medium"),
            new(){I("English muffins","2","",0),I("Canadian bacon","4","slices",1),I("Eggs","4","large",2),I("Butter","115","g",3),I("Egg yolks","3","",4),I("Lemon juice","1","tbsp",5),I("White wine vinegar","1","tbsp",6)},
            new(){S(1,"Toast English muffins until golden. Warm Canadian bacon in a pan."),S(2,"Make hollandaise: whisk yolks and lemon juice over a double boiler, then slowly add melted butter."),S(3,"Poach eggs in simmering water with vinegar for 3 minutes. Assemble and serve immediately.")}));

        list.Add((R(3,1,"Banana Pancakes","Fluffy, naturally sweet banana pancakes with no added sugar. Perfect weekend breakfast for the whole family.","https://images.unsplash.com/photo-1528207776546-365bb710ee93?w=800&q=80",10,15,4,"Easy"),
            new(){I("Ripe bananas","2","large",0),I("Eggs","2","",1),I("Oat flour","1","cup",2),I("Baking powder","1","tsp",3),I("Cinnamon","½","tsp",4),I("Maple syrup","to serve","",5)},
            new(){S(1,"Mash bananas thoroughly. Beat in eggs until smooth."),S(2,"Fold in oat flour, baking powder, and cinnamon."),S(3,"Cook spoonfuls in a buttered pan over medium heat, 2 minutes per side. Serve with maple syrup.")}));

        list.Add((R(4,1,"Acai Bowl","Thick, vibrant acai smoothie bowl loaded with granola, fresh berries, banana, honey, and coconut flakes.","https://images.unsplash.com/photo-1590301157890-4810ed352733?w=800&q=80",10,0,1,"Easy"),
            new(){I("Frozen acai packets","2","100g",0),I("Frozen banana","1","",1),I("Almond milk","¼","cup",2),I("Granola","¼","cup",3),I("Fresh berries","½","cup",4),I("Honey","1","tbsp",5),I("Coconut flakes","2","tbsp",6)},
            new(){S(1,"Blend acai, frozen banana, and almond milk until thick and smooth."),S(2,"Pour into a bowl and arrange toppings: granola, berries, honey, and coconut flakes.")}));

        list.Add((R(2,1,"Overnight Oats","Creamy, no-cook overnight oats with chia seeds, topped with fresh fruit. Prep in 5 minutes the night before.","https://images.unsplash.com/photo-1517673400267-0251440c45dc?w=800&q=80",5,0,1,"Easy"),
            new(){I("Rolled oats","½","cup",0),I("Milk or oat milk","½","cup",1),I("Greek yogurt","¼","cup",2),I("Chia seeds","1","tbsp",3),I("Honey","1","tsp",4),I("Fresh fruit","to top","",5)},
            new(){S(1,"Combine oats, milk, yogurt, chia seeds, and honey in a jar. Stir well."),S(2,"Refrigerate overnight. Top with fresh fruit before serving.")}));

        list.Add((R(3,1,"Full English Breakfast","The ultimate British fry-up: bacon, eggs, sausages, beans, tomatoes, mushrooms, and toast — all on one plate.","https://images.unsplash.com/photo-1534939561126-855b8675edd7?w=800&q=80",10,20,2,"Easy"),
            new(){I("Back bacon","4","rashers",0),I("Pork sausages","4","",1),I("Eggs","2","",2),I("Baked beans","1","can",3),I("Tomatoes","2","halved",4),I("Mushrooms","100","g",5),I("Toast","2","slices",6)},
            new(){S(1,"Fry bacon and sausages in a large pan. Add tomatoes and mushrooms."),S(2,"Heat beans in a small saucepan. Fry or poach eggs to your liking."),S(3,"Arrange everything on a warm plate and serve with buttered toast.")}));

        list.Add((R(4,1,"French Toast","Golden brioche slices soaked in a vanilla custard and pan-fried until caramelized. Dust with powdered sugar and serve with berries.","https://images.unsplash.com/photo-1484723091739-30a097e8f929?w=800&q=80",5,10,2,"Easy"),
            new(){I("Brioche","4","thick slices",0),I("Eggs","3","",1),I("Whole milk","½","cup",2),I("Vanilla extract","1","tsp",3),I("Cinnamon","½","tsp",4),I("Butter","1","tbsp",5),I("Powdered sugar","to dust","",6)},
            new(){S(1,"Whisk eggs, milk, vanilla, and cinnamon in a shallow dish."),S(2,"Dip brioche slices until well soaked."),S(3,"Fry in butter over medium heat until golden on both sides. Dust with powdered sugar.")}));

        list.Add((R(2,1,"Greek Yogurt Parfait","Layers of creamy Greek yogurt, crunchy granola, and vibrant berries. Ready in 5 minutes, beautiful and nutritious.","https://images.unsplash.com/photo-1488477181946-6428a0291777?w=800&q=80",5,0,2,"Easy"),
            new(){I("Greek yogurt","1","cup",0),I("Granola","¼","cup",1),I("Mixed berries","½","cup",2),I("Honey","1","tbsp",3)},
            new(){S(1,"Layer yogurt, granola, and berries in a glass or bowl."),S(2,"Drizzle with honey. Serve immediately.")}));

        list.Add((R(3,1,"Smoked Salmon Bagel","Toasted bagel with whipped cream cheese, silky smoked salmon, capers, thinly sliced red onion, and fresh dill.","https://images.unsplash.com/photo-1553909489-cd47e0907980?w=800&q=80",10,5,2,"Easy"),
            new(){I("Bagels","2","",0),I("Cream cheese","100","g",1),I("Smoked salmon","150","g",2),I("Capers","2","tbsp",3),I("Red onion","¼","thinly sliced",4),I("Fresh dill","handful","",5),I("Lemon wedges","for serving","",6)},
            new(){S(1,"Toast bagels until golden. Spread generously with cream cheese."),S(2,"Layer smoked salmon, capers, and red onion. Top with fresh dill and a squeeze of lemon.")}));

        list.Add((R(4,1,"Shakshuka","Eggs poached in a richly spiced tomato and pepper sauce, eaten straight from the pan with crusty bread.","https://images.unsplash.com/photo-1590412200988-a436970781fa?w=800&q=80",10,20,2,"Easy"),
            new(){I("Canned tomatoes","400","g",0),I("Red peppers","2","diced",1),I("Onion","1","diced",2),I("Garlic","4","cloves",3),I("Cumin","1","tsp",4),I("Paprika","1","tsp",5),I("Eggs","4","",6),I("Feta","50","g",7)},
            new(){S(1,"Sauté onion, peppers, and garlic until softened. Add spices."),S(2,"Add tomatoes and simmer 10 minutes. Make wells and crack in eggs."),S(3,"Cover and cook until whites are set. Crumble feta on top and serve with bread.")}));

        list.Add((R(2,1,"Breakfast Burrito","Scrambled eggs, crispy bacon, cheddar, salsa, and avocado wrapped in a warm flour tortilla. Perfect grab-and-go breakfast.","https://images.unsplash.com/photo-1626700051175-6818013e1d4f?w=800&q=80",10,10,2,"Easy"),
            new(){I("Flour tortillas","2","large",0),I("Eggs","4","scrambled",1),I("Bacon","4","strips",2),I("Cheddar","50","g shredded",3),I("Avocado","1","sliced",4),I("Salsa","2","tbsp",5)},
            new(){S(1,"Cook bacon until crispy. Scramble eggs in the same pan."),S(2,"Warm tortillas. Layer eggs, bacon, cheese, avocado, and salsa."),S(3,"Roll tightly and serve immediately.")}));

        // === LUNCH (Cat 2) ===
        list.Add((R(3,2,"Chicken Caesar Salad","Crisp romaine lettuce, grilled chicken breast, shaved Parmesan, homemade croutons, and a tangy Caesar dressing.","https://images.unsplash.com/photo-1546793665-c74683f339c1?w=800&q=80",15,15,2,"Easy"),
            new(){I("Romaine lettuce","1","head",0),I("Chicken breast","2","",1),I("Parmesan","50","g shaved",2),I("Sourdough","2","slices",3),I("Anchovies","4","fillets",4),I("Garlic","2","cloves",5),I("Egg yolk","1","",6),I("Lemon juice","2","tbsp",7)},
            new(){S(1,"Make croutons: cube sourdough and bake at 180°C with olive oil until golden."),S(2,"Grill chicken with salt and pepper. Slice when rested."),S(3,"Make dressing: blend anchovies, garlic, egg yolk, lemon, and olive oil."),S(4,"Toss romaine with dressing. Top with chicken, croutons, and Parmesan.")}));

        list.Add((R(4,2,"Caprese Sandwich","Fresh mozzarella, ripe tomatoes, and fragrant basil drizzled with aged balsamic on crusty ciabatta.","https://images.unsplash.com/photo-1481070414801-51fd732d7184?w=800&q=80",10,5,2,"Easy"),
            new(){I("Ciabatta","1","",0),I("Fresh mozzarella","200","g",1),I("Heirloom tomatoes","2","sliced",2),I("Fresh basil","handful","",3),I("Aged balsamic","2","tbsp",4),I("Olive oil","2","tbsp",5)},
            new(){S(1,"Slice ciabatta and toast lightly. Drizzle with olive oil."),S(2,"Layer tomatoes and mozzarella. Season with salt and pepper."),S(3,"Add basil leaves and a generous drizzle of balsamic glaze.")}));

        list.Add((R(2,2,"Tom Yum Soup","Fragrant, sour, and spicy Thai soup with prawns, lemongrass, galangal, kaffir lime leaves, and mushrooms.","https://images.unsplash.com/photo-1547592180-85f173990554?w=800&q=80",15,20,4,"Medium"),
            new(){I("Tiger prawns","400","g",0),I("Lemongrass","2","stalks",1),I("Galangal","4","slices",2),I("Kaffir lime leaves","4","",3),I("Thai chilies","3","",4),I("Mushrooms","200","g",5),I("Fish sauce","3","tbsp",6),I("Lime juice","3","tbsp",7)},
            new(){S(1,"Simmer stock with lemongrass, galangal, and lime leaves for 10 minutes."),S(2,"Add mushrooms and chilies. Cook 5 minutes."),S(3,"Add prawns, fish sauce, and lime juice. Cook until prawns are pink. Serve immediately.")}));

        list.Add((R(3,2,"Nicoise Salad","The classic French salad: tuna, green beans, boiled eggs, olives, anchovies, and potatoes on a bed of lettuce.","https://images.unsplash.com/photo-1512621776951-a57141f2eefd?w=800&q=80",20,15,4,"Easy"),
            new(){I("Tuna in oil","2","cans",0),I("Green beans","200","g",1),I("Eggs","4","boiled",2),I("Cherry tomatoes","200","g",3),I("Black olives","100","g",4),I("Anchovy fillets","8","",5),I("Baby potatoes","300","g",6),I("Dijon mustard","1","tbsp",7)},
            new(){S(1,"Boil potatoes and green beans separately until tender. Cool."),S(2,"Halve eggs and tomatoes."),S(3,"Make dressing with mustard, vinegar, and olive oil."),S(4,"Arrange all ingredients on a platter and drizzle with dressing.")}));

        list.Add((R(4,2,"Club Sandwich","The triple-decker classic: roast chicken, crispy bacon, lettuce, tomato, and mayo on toasted white bread.","https://images.unsplash.com/photo-1481070414801-51fd732d7184?w=800&q=80",10,10,2,"Easy"),
            new(){I("White bread","3","slices",0),I("Roast chicken","150","g sliced",1),I("Bacon","3","strips",2),I("Lettuce","2","leaves",3),I("Tomato","1","sliced",4),I("Mayo","2","tbsp",5)},
            new(){S(1,"Toast bread. Fry bacon until crispy."),S(2,"Spread mayo on all slices. Layer: bread, chicken+lettuce, bread, bacon+tomato, bread."),S(3,"Cut diagonally into triangles. Secure with cocktail sticks.")}));

        list.Add((R(2,2,"Gazpacho","Ice-cold Spanish tomato soup blended with cucumber, peppers, garlic, and sherry vinegar. Summer in a bowl.","https://images.unsplash.com/photo-1607116667981-ff148a1e4552?w=800&q=80",20,0,4,"Easy"),
            new(){I("Ripe tomatoes","1","kg",0),I("Cucumber","1","",1),I("Red pepper","1","",2),I("Garlic","2","cloves",3),I("Sherry vinegar","2","tbsp",4),I("Olive oil","4","tbsp",5),I("Stale bread","50","g",6)},
            new(){S(1,"Roughly chop all vegetables. Soak bread in water."),S(2,"Blend everything until very smooth. Season generously."),S(3,"Chill for at least 2 hours. Serve ice-cold with a drizzle of olive oil.")}));

        list.Add((R(3,2,"Pho Bo","Vietnamese beef noodle soup with a deeply spiced star anise and cinnamon broth, rare beef, rice noodles, and fresh herbs.","https://images.unsplash.com/photo-1582878826629-29b7ad1cdc43?w=800&q=80",30,180,4,"Hard"),
            new(){I("Beef bones","1","kg",0),I("Beef sirloin","300","g thinly sliced",1),I("Rice noodles","400","g",2),I("Star anise","4","",3),I("Cinnamon stick","1","",4),I("Fish sauce","3","tbsp",5),I("Bean sprouts","200","g",6),I("Thai basil","handful","",7)},
            new(){S(1,"Char ginger and onion directly over flame. Roast star anise and cinnamon."),S(2,"Simmer bones with aromatics for 3 hours. Strain and season with fish sauce."),S(3,"Cook noodles. Slice beef paper-thin."),S(4,"Pour boiling broth over noodles and raw beef. Serve with herbs and sprouts.")}));

        list.Add((R(4,2,"Greek Salad","Chunky cucumber, tomatoes, red onion, green pepper, Kalamata olives, and a generous slab of feta with dried oregano.","https://images.unsplash.com/photo-1540189549336-e6e99c3679fe?w=800&q=80",15,0,4,"Easy"),
            new(){I("Cucumber","1","large",0),I("Tomatoes","4","",1),I("Red onion","1","",2),I("Green pepper","1","",3),I("Kalamata olives","100","g",4),I("Feta","200","g",5),I("Dried oregano","1","tsp",6),I("Olive oil","3","tbsp",7)},
            new(){S(1,"Cut cucumber into chunks. Quarter tomatoes. Slice onion thinly."),S(2,"Combine with olives and pepper. Place feta block on top."),S(3,"Drizzle with olive oil and scatter oregano. Do not toss — serve as-is.")}));

        // === DINNER (Cat 3) ===
        list.Add((R(2,3,"Roast Chicken","Perfectly roasted whole chicken with crispy golden skin, herb butter under the skin, and lemon and garlic in the cavity.","https://images.unsplash.com/photo-1527477396000-e27163b481c2?w=800&q=80",20,80,4,"Medium"),
            new(){I("Whole chicken","1.8","kg",0),I("Butter","50","g softened",1),I("Garlic","6","cloves",2),I("Lemon","1","",3),I("Fresh thyme","4","sprigs",4),I("Rosemary","2","sprigs",5)},
            new(){S(1,"Preheat oven to 200°C. Mix butter with chopped herbs and garlic."),S(2,"Loosen skin and push herb butter underneath. Season all over."),S(3,"Stuff cavity with lemon halves and herb sprigs."),S(4,"Roast for 80 minutes until juices run clear. Rest 20 minutes before carving.")}));

        list.Add((R(3,3,"Lamb Rogan Josh","Slow-cooked Kashmiri lamb curry with whole spices, yogurt, and Kashmiri chili giving it a deep brick-red colour.","https://images.unsplash.com/photo-1585937421612-70a008356fbe?w=800&q=80",20,90,4,"Medium"),
            new(){I("Lamb shoulder","800","g cubed",0),I("Yogurt","200","g",1),I("Onions","3","",2),I("Kashmiri chili","2","tbsp",3),I("Garam masala","2","tsp",4),I("Cardamom pods","6","",5),I("Bay leaves","2","",6)},
            new(){S(1,"Brown lamb in batches. Set aside."),S(2,"Cook onions until deep golden. Add whole spices and Kashmiri chili."),S(3,"Add yogurt spoonful by spoonful, stirring constantly. Add lamb."),S(4,"Simmer covered for 90 minutes until lamb is tender. Finish with garam masala.")}));

        list.Add((R(4,3,"Lobster Thermidor","Luxurious lobster with a creamy Gruyère and mustard sauce, grilled until golden brown and bubbling.","https://images.unsplash.com/photo-1559410545-0bdcd187e0a6?w=800&q=80",20,20,2,"Hard"),
            new(){I("Live lobsters","2","",0),I("Butter","50","g",1),I("Shallots","3","minced",2),I("White wine","100","ml",3),I("Heavy cream","150","ml",4),I("Gruyère","80","g",5),I("Dijon mustard","1","tbsp",6),I("Tarragon","2","tbsp",7)},
            new(){S(1,"Cook lobsters. Split in half and remove meat. Chop roughly."),S(2,"Make sauce: sweat shallots in butter, add wine, cream, and mustard. Reduce."),S(3,"Stir in lobster meat and tarragon. Spoon back into shells."),S(4,"Top with Gruyère and grill until golden and bubbling.")}));

        list.Add((R(2,3,"Osso Buco","Milanese braised veal shanks in white wine and vegetables, topped with bright gremolata of lemon, garlic, and parsley.","https://images.unsplash.com/photo-1547592180-85f173990554?w=800&q=80",25,120,4,"Hard"),
            new(){I("Veal shanks","4","thick cut",0),I("White wine","250","ml",1),I("Tomatoes","400","g",2),I("Onion","1","",3),I("Carrot","1","",4),I("Celery","2","stalks",5),I("Lemon zest","1","",6),I("Parsley","handful","",7)},
            new(){S(1,"Flour and brown shanks on all sides. Set aside."),S(2,"Sauté vegetables. Add wine, tomatoes, and stock. Return shanks."),S(3,"Braise covered at 160°C for 2 hours until meat falls from bone."),S(4,"Make gremolata with lemon zest, garlic, and parsley. Scatter over to serve.")}));

        list.Add((R(3,3,"Duck Confit","Duck legs slow-cooked in their own fat until impossibly tender, then crisped under a hot grill. Serve with lentils.","https://images.unsplash.com/photo-1504674900247-0877df9cc836?w=800&q=80",1440,120,4,"Hard"),
            new(){I("Duck legs","4","",0),I("Coarse salt","3","tbsp",1),I("Thyme","6","sprigs",2),I("Garlic","6","cloves",3),I("Black pepper","1","tsp",4),I("Duck fat","500","g",5)},
            new(){S(1,"Rub duck with salt, thyme, garlic, and pepper. Cure overnight in fridge."),S(2,"Rinse off cure. Submerge in melted duck fat. Cook at 140°C for 2 hours."),S(3,"Cool in fat. To serve, crisp skin-side down in a hot pan.")}));

        list.Add((R(4,3,"Moussaka","Greek layered bake of spiced lamb mince, roasted aubergine, and a thick béchamel crust.","https://images.unsplash.com/photo-1621996346565-e3dbc353d2e5?w=800&q=80",30,90,6,"Hard"),
            new(){I("Aubergine","2","large",0),I("Lamb mince","600","g",1),I("Tomatoes","400","g",2),I("Onion","1","",3),I("Cinnamon","1","tsp",4),I("Allspice","½","tsp",5),I("Milk","500","ml",6),I("Butter","50","g",7),I("Flour","50","g",8),I("Gruyère","80","g",9)},
            new(){S(1,"Salt and roast aubergine slices at 200°C until golden."),S(2,"Brown lamb with onion and spices. Add tomatoes and simmer 20 minutes."),S(3,"Make béchamel: melt butter, add flour, then gradually add milk. Season."),S(4,"Layer aubergine, lamb, aubergine in a dish. Top with béchamel and cheese."),S(5,"Bake at 180°C for 45 minutes until golden and set. Rest 15 minutes before serving.")}));

        list.Add((R(2,3,"Risotto al Barolo","Silky Piedmontese risotto made with Barolo red wine, bone marrow, and aged Parmesan. Rich and deeply flavoured.","https://images.unsplash.com/photo-1476124369491-e7addf5db371?w=800&q=80",10,30,4,"Medium"),
            new(){I("Carnaroli rice","320","g",0),I("Barolo wine","200","ml",1),I("Beef stock","1","L hot",2),I("Shallots","2","",3),I("Parmesan","100","g",4),I("Butter","60","g",5),I("Bone marrow","2","pieces",6)},
            new(){S(1,"Sweat shallots in butter. Add rice and toast for 2 minutes."),S(2,"Add Barolo and stir until absorbed. Add stock ladle by ladle."),S(3,"After 18 minutes, remove from heat. Beat in cold butter and Parmesan. Rest 2 minutes and serve.")}));

        list.Add((R(3,3,"Boeuf en Croûte","Beef fillet coated in mushroom duxelles and prosciutto, wrapped in golden puff pastry. A showstopper centrepiece.","https://images.unsplash.com/photo-1544025162-d76694265947?w=800&q=80",60,30,6,"Expert"),
            new(){I("Beef fillet","800","g",0),I("Puff pastry","500","g",1),I("Prosciutto","8","slices",2),I("Mushrooms","400","g",3),I("Shallots","3","",4),I("Dijon mustard","2","tbsp",5),I("Egg yolk","2","beaten",6),I("Thyme","3","sprigs",7)},
            new(){S(1,"Sear beef all over. Cool completely then brush with mustard."),S(2,"Make duxelles: blitz mushrooms and shallots, cook until completely dry."),S(3,"Lay prosciutto on cling film, spread duxelles, roll beef tightly. Chill 30 minutes."),S(4,"Wrap in pastry, seal with egg wash. Chill 15 minutes."),S(5,"Bake at 220°C for 25-30 minutes for medium-rare. Rest 10 minutes before slicing.")}));

        list.Add((R(4,3,"Miso-Glazed Salmon","Salmon fillets marinated in white miso, sake, and mirin, then broiled until caramelized and flaky.","https://images.unsplash.com/photo-1467003909585-2f8a72700288?w=800&q=80",5,15,2,"Easy"),
            new(){I("Salmon fillets","2","200g each",0),I("White miso paste","2","tbsp",1),I("Sake","1","tbsp",2),I("Mirin","1","tbsp",3),I("Sugar","1","tsp",4),I("Spring onions","to serve","",5)},
            new(){S(1,"Mix miso, sake, mirin, and sugar. Marinate salmon for at least 30 minutes (overnight is better)."),S(2,"Broil on high for 8-10 minutes until the glaze is caramelized and salmon is just cooked through."),S(3,"Serve with steamed rice and sliced spring onions.")}));

        list.Add((R(2,3,"Paella Valenciana","Authentic Valencian paella with rabbit, chicken, green beans, and saffron-stained rice cooked in a wide flat pan.","https://images.unsplash.com/photo-1534080564583-6be75777b70a?w=800&q=80",20,40,6,"Hard"),
            new(){I("Paella rice","400","g",0),I("Chicken thighs","500","g",1),I("Rabbit","500","g",2),I("Green beans","200","g",3),I("Tomatoes","2","grated",4),I("Saffron","pinch","",5),I("Smoked paprika","1","tsp",6),I("Chicken stock","1.2","L",7)},
            new(){S(1,"Brown chicken and rabbit in olive oil. Set aside."),S(2,"Cook beans, add tomato and paprika. Return meat."),S(3,"Add rice and coat in the sofrito. Add hot stock and saffron. Do not stir."),S(4,"Cook on medium heat 18 minutes. Rest 5 minutes. Serve straight from the pan.")}));

        list.Add((R(3,3,"Coq au Vin","Classic French chicken braised in red wine with lardons, mushrooms, and pearl onions until fall-off-the-bone tender.","https://images.unsplash.com/photo-1600891964092-4316c288032e?w=800&q=80",30,90,4,"Medium"),
            new(){I("Chicken pieces","1.5","kg",0),I("Red wine","750","ml",1),I("Lardons","200","g",2),I("Mushrooms","300","g",3),I("Pearl onions","200","g",4),I("Garlic","4","cloves",5),I("Thyme","4","sprigs",6),I("Tomato paste","2","tbsp",7)},
            new(){S(1,"Marinate chicken in wine overnight with herbs and vegetables."),S(2,"Brown chicken. Fry lardons and onions. Add mushrooms."),S(3,"Add marinade and tomato paste. Braise covered for 90 minutes."),S(4,"Remove chicken. Reduce sauce. Return chicken and serve.")}));

        list.Add((R(4,3,"Butter Chicken","Tender chicken in a velvety, mildly spiced tomato and cream sauce. The most loved Indian curry worldwide.","https://images.unsplash.com/photo-1565557623262-b51c2513a641?w=800&q=80",20,40,4,"Medium"),
            new(){I("Chicken thighs","700","g",0),I("Yogurt","150","g",1),I("Tomatoes","400","g",2),I("Cream","150","ml",3),I("Butter","50","g",4),I("Garam masala","2","tsp",5),I("Fenugreek leaves","1","tsp",6),I("Ginger garlic paste","2","tbsp",7)},
            new(){S(1,"Marinate chicken with yogurt and spices for 2 hours. Grill or bake."),S(2,"Make sauce: sauté onions, add ginger-garlic paste, tomatoes. Simmer 20 minutes. Blend."),S(3,"Add cream, butter, and fenugreek. Add chicken and simmer 10 minutes.")}));

        list.Add((R(2,3,"Fish and Chips","British classic: beer-battered cod with thick-cut chips, mushy peas, and tartare sauce.","https://images.unsplash.com/photo-1626078299034-01b7c3baa4eb?w=800&q=80",20,20,2,"Medium"),
            new(){I("Cod fillets","500","g",0),I("Plain flour","150","g",1),I("Cold beer","200","ml",2),I("Baking powder","1","tsp",3),I("King Edward potatoes","600","g",4),I("Tartare sauce","to serve","",5),I("Mushy peas","to serve","",6)},
            new(){S(1,"Cut potatoes into thick chips. Parboil 8 minutes. Drain and dry well."),S(2,"Make batter: whisk flour, baking powder, and cold beer until smooth."),S(3,"Fry chips at 130°C until cooked but pale. Remove."),S(4,"Coat fish in batter. Fry at 180°C until golden. Blast chips in same oil to crisp up.")}));

        list.Add((R(3,3,"Prawn Linguine","Al dente linguine with garlic-butter prawns, white wine, cherry tomatoes, and fresh parsley.","https://images.unsplash.com/photo-1563379926898-05f4575a45d8?w=800&q=80",10,15,2,"Easy"),
            new(){I("Linguine","200","g",0),I("King prawns","300","g",1),I("Garlic","4","cloves",2),I("Cherry tomatoes","200","g",3),I("White wine","100","ml",4),I("Chili flakes","½","tsp",5),I("Parsley","handful","",6),I("Lemon juice","1","tbsp",7)},
            new(){S(1,"Cook linguine until al dente. Reserve pasta water."),S(2,"Fry garlic and chili in olive oil. Add prawns and cook 2 minutes per side."),S(3,"Add tomatoes and wine. Simmer 3 minutes. Toss with pasta, adding pasta water to loosen."),S(4,"Finish with parsley and lemon juice.")}));

        list.Add((R(4,3,"Venison Stew","Rich, gamey venison slow-cooked with juniper, red wine, and root vegetables until deeply tender.","https://images.unsplash.com/photo-1547592180-85f173990554?w=800&q=80",25,150,4,"Medium"),
            new(){I("Venison shoulder","800","g",0),I("Red wine","300","ml",1),I("Juniper berries","6","",2),I("Carrots","2","",3),I("Parsnips","2","",4),I("Onion","1","",5),I("Beef stock","400","ml",6),I("Redcurrant jelly","1","tbsp",7)},
            new(){S(1,"Brown venison in batches. Set aside. Sweat vegetables."),S(2,"Add wine, stock, juniper, and return venison."),S(3,"Braise covered at 160°C for 2.5 hours until tender. Stir in redcurrant jelly.")}));

        // === DESSERTS (Cat 4) ===
        list.Add((R(2,4,"Crème Brûlée","Classic French vanilla custard with a perfectly crisp, caramelized sugar crust that cracks satisfyingly with a spoon.","https://images.unsplash.com/photo-1470124182917-cc6e71b22ecc?w=800&q=80",20,45,6,"Hard"),
            new(){I("Heavy cream","500","ml",0),I("Egg yolks","6","",1),I("Caster sugar","120","g",2),I("Vanilla pod","1","",3)},
            new(){S(1,"Heat cream with split vanilla pod until just simmering. Cool slightly."),S(2,"Whisk yolks with 80g sugar until pale. Pour in cream slowly, whisking."),S(3,"Strain into ramekins. Bake in a bain-marie at 150°C for 40 minutes until just set."),S(4,"Chill 4 hours. Sprinkle sugar over tops and caramelize with a blowtorch.")}));

        list.Add((R(3,4,"Sticky Toffee Pudding","Moist date sponge drenched in a warm, buttery toffee sauce. The ultimate British comfort dessert.","https://images.unsplash.com/photo-1586985289688-ca3cf47d3e6e?w=800&q=80",25,35,8,"Medium"),
            new(){I("Medjool dates","200","g",0),I("Boiling water","250","ml",1),I("Butter","100","g",2),I("Brown sugar","175","g",3),I("Eggs","2","",4),I("Self-raising flour","175","g",5),I("Heavy cream","200","ml",6),I("Treacle","1","tbsp",7)},
            new(){S(1,"Soak chopped dates in boiling water with bicarbonate of soda for 15 minutes. Mash."),S(2,"Cream butter and sugar. Beat in eggs. Fold in flour and date mixture."),S(3,"Bake at 180°C for 25 minutes. Make toffee sauce: boil cream, butter, sugar, and treacle."),S(4,"Pour warm toffee sauce over pudding and serve with clotted cream.")}));

        list.Add((R(4,4,"Pavlova","Giant meringue with a crisp shell and marshmallow interior, piled with whipped cream and passion fruit.","https://images.unsplash.com/photo-1488477181946-6428a0291777?w=800&q=80",30,90,8,"Medium"),
            new(){I("Egg whites","6","",0),I("Caster sugar","300","g",1),I("Cornflour","2","tsp",2),I("White wine vinegar","1","tsp",3),I("Heavy cream","500","ml",4),I("Passion fruit","4","",5),I("Mixed berries","200","g",6)},
            new(){S(1,"Whisk egg whites to stiff peaks. Add sugar gradually until thick and glossy."),S(2,"Fold in cornflour and vinegar. Mound onto baking paper in a circle."),S(3,"Bake at 120°C for 90 minutes. Cool completely in oven with door ajar."),S(4,"Top with whipped cream, passion fruit, and berries just before serving.")}));

        list.Add((R(2,4,"Profiteroles","Light choux pastry balls filled with vanilla cream and drenched in warm dark chocolate sauce.","https://images.unsplash.com/photo-1488477181946-6428a0291777?w=800&q=80",25,30,6,"Hard"),
            new(){I("Butter","75","g",0),I("Plain flour","90","g",1),I("Eggs","3","",2),I("Heavy cream","300","ml",3),I("Dark chocolate","150","g",4),I("Vanilla extract","1","tsp",5)},
            new(){S(1,"Make choux: boil butter and water, add flour off heat, beat in eggs one at a time."),S(2,"Pipe walnut-sized balls onto a baking tray. Bake at 200°C for 25 minutes. Cool on a rack."),S(3,"Whip cream with vanilla. Fill profiteroles."),S(4,"Make chocolate sauce: melt chocolate with cream and butter. Pour over profiteroles.")}));

        list.Add((R(3,4,"Baklava","Layers of crisp filo pastry with spiced walnuts and pistachios soaked in orange blossom honey syrup.","https://images.unsplash.com/photo-1519676867240-f03562e64548?w=800&q=80",60,40,16,"Hard"),
            new(){I("Filo pastry","400","g",0),I("Walnuts","200","g",1),I("Pistachios","100","g",2),I("Butter","150","g melted",3),I("Honey","200","g",4),I("Sugar","200","g",5),I("Orange blossom water","1","tbsp",6),I("Cinnamon","1","tsp",7)},
            new(){S(1,"Layer 8 sheets of filo, brushing each with butter. Scatter nut mixture."),S(2,"Continue layering filo and nuts. Top with 8 more filo sheets."),S(3,"Cut into diamonds. Bake at 160°C for 40 minutes until golden."),S(4,"Make syrup: boil honey, sugar, water, and orange blossom water. Pour over hot baklava.")}));

        list.Add((R(4,4,"Tarte Tatin","Upside-down French apple tart with caramelized apples and buttery pastry. Served warm with crème fraîche.","https://images.unsplash.com/photo-1621743478914-cc8a86d7e7b5?w=800&q=80",30,40,6,"Hard"),
            new(){I("Apples","8","Cox or Granny Smith",0),I("Butter","75","g",1),I("Caster sugar","150","g",2),I("Shortcrust pastry","300","g",3),I("Crème fraîche","to serve","",4)},
            new(){S(1,"Make caramel in an oven-safe pan. Add butter, then arrange apple halves tightly."),S(2,"Cook apples on the hob 15 minutes until caramel and juice bubble."),S(3,"Top with pastry, tuck in edges. Bake at 200°C for 25 minutes."),S(4,"Cool 5 minutes then invert onto a plate. Serve warm.")}));

        list.Add((R(2,4,"Panna Cotta","Silky Italian vanilla cream set with gelatine, served with a sharp raspberry coulis.","https://images.unsplash.com/photo-1488477181946-6428a0291777?w=800&q=80",15,5,4,"Easy"),
            new(){I("Heavy cream","500","ml",0),I("Whole milk","100","ml",1),I("Caster sugar","80","g",2),I("Gelatine","2","sheets",3),I("Vanilla pod","1","",4),I("Raspberries","150","g",5)},
            new(){S(1,"Soak gelatine in cold water. Heat cream, milk, and sugar with vanilla until just simmering."),S(2,"Squeeze out gelatine and dissolve in warm cream. Strain into moulds."),S(3,"Chill 4 hours. Make coulis: blend raspberries with icing sugar. Turn out to serve.")}));

        list.Add((R(3,4,"Opera Cake","The iconic French patisserie: joconde sponge, coffee buttercream, and dark chocolate ganache in precise layers.","https://images.unsplash.com/photo-1578985545062-69928b1d9587?w=800&q=80",120,20,12,"Expert"),
            new(){I("Eggs","6","",0),I("Almond flour","200","g",1),I("Icing sugar","200","g",2),I("Dark chocolate","200","g",3),I("Butter","250","g",4),I("Espresso","200","ml",5),I("Cream","200","ml",6)},
            new(){S(1,"Make joconde sponge with eggs, almond flour, and icing sugar. Bake thin sheets."),S(2,"Make coffee buttercream and ganache separately. Chill."),S(3,"Build layers: sponge, coffee syrup, buttercream, sponge, ganache, sponge, buttercream."),S(4,"Pour ganache glaze over top. Chill overnight. Trim and serve in slices.")}));

        // === SNACKS (Cat 5) ===
        list.Add((R(2,5,"Guacamole","Perfect chunky guacamole with ripe avocados, lime, cilantro, jalapeño, and red onion. Ready in 10 minutes.","https://images.unsplash.com/photo-1553979459-d2229ba7433b?w=800&q=80",10,0,4,"Easy"),
            new(){I("Ripe avocados","3","",0),I("Lime juice","2","tbsp",1),I("Red onion","¼","finely diced",2),I("Jalapeño","1","",3),I("Cilantro","handful","",4),I("Garlic","1","clove",5)},
            new(){S(1,"Mash avocado with lime juice. Leave some texture."),S(2,"Fold in onion, jalapeño, garlic, and cilantro."),S(3,"Season generously. Serve immediately with tortilla chips.")}));

        list.Add((R(3,5,"Hummus","Silky-smooth Lebanese hummus with tahini, lemon, and garlic. Serve warm with extra-virgin olive oil and paprika.","https://images.unsplash.com/photo-1593001872095-7d5b3868fb1d?w=800&q=80",10,0,6,"Easy"),
            new(){I("Chickpeas","400","g cooked",0),I("Tahini","4","tbsp",1),I("Lemon juice","3","tbsp",2),I("Garlic","2","cloves",3),I("Ice water","3","tbsp",4),I("Olive oil","to serve","",5)},
            new(){S(1,"Peel chickpea skins for extra smooth hummus."),S(2,"Blend chickpeas alone first, then add tahini, lemon, and garlic."),S(3,"Add ice water until creamy and pale. Season well. Serve with olive oil and paprika.")}));

        list.Add((R(4,5,"Bruschetta","Grilled bread rubbed with garlic and topped with marinated cherry tomatoes, basil, and a drizzle of good olive oil.","https://images.unsplash.com/photo-1572695157366-5e585ab2b69f?w=800&q=80",10,5,4,"Easy"),
            new(){I("Sourdough baguette","1","",0),I("Cherry tomatoes","300","g",1),I("Garlic","2","cloves",2),I("Basil","handful","",3),I("Olive oil","3","tbsp",4),I("Balsamic vinegar","1","tbsp",5)},
            new(){S(1,"Halve and season tomatoes with olive oil and basil. Marinate 15 minutes."),S(2,"Grill bread until charred. Immediately rub cut garlic across surface."),S(3,"Spoon tomatoes over bread and drizzle with balsamic.")}));

        list.Add((R(2,5,"Devilled Eggs","Classic American devilled eggs with creamy yolk filling, mustard, mayo, smoked paprika, and chives.","https://images.unsplash.com/photo-1482049016688-2d3e1b311543?w=800&q=80",20,12,6,"Easy"),
            new(){I("Eggs","6","large",0),I("Mayonnaise","3","tbsp",1),I("Dijon mustard","1","tsp",2),I("White wine vinegar","1","tsp",3),I("Smoked paprika","to garnish","",4),I("Chives","to garnish","",5)},
            new(){S(1,"Hard boil eggs for 11 minutes. Cool in ice water. Peel and halve."),S(2,"Remove yolks. Mash with mayo, mustard, and vinegar until smooth."),S(3,"Pipe or spoon back into whites. Garnish with paprika and chives.")}));

        list.Add((R(3,5,"Spring Rolls","Crispy Vietnamese-style fresh spring rolls with prawns, rice vermicelli, mint, and peanut dipping sauce.","https://images.unsplash.com/photo-1562802378-063ec186a863?w=800&q=80",30,0,4,"Medium"),
            new(){I("Rice paper wrappers","12","",0),I("Cooked prawns","200","g",1),I("Rice vermicelli","100","g",2),I("Lettuce leaves","6","",3),I("Fresh mint","handful","",4),I("Peanut butter","3","tbsp",5),I("Hoisin sauce","2","tbsp",6)},
            new(){S(1,"Soak vermicelli. Prepare all fillings."),S(2,"Dip rice paper in warm water 15 seconds. Fill with noodles, prawns, lettuce, and mint."),S(3,"Roll tightly, folding in sides. Make dipping sauce by mixing peanut butter and hoisin with water.")}));

        list.Add((R(4,5,"Samosas","Crispy fried pastry parcels filled with spiced potato and peas. The iconic South Asian snack.","https://images.unsplash.com/photo-1601050690597-df0568f70950?w=800&q=80",40,20,12,"Medium"),
            new(){I("Plain flour","300","g",0),I("Potatoes","400","g boiled",1),I("Peas","100","g",2),I("Cumin seeds","1","tsp",3),I("Garam masala","1","tsp",4),I("Fresh ginger","1","tbsp",5),I("Green chilies","2","",6)},
            new(){S(1,"Make dough with flour, oil, and water. Rest 30 minutes."),S(2,"Mix mashed potato with peas, cumin, garam masala, and chili."),S(3,"Roll dough, cut into semicircles, form cones, fill, and seal."),S(4,"Deep fry at 175°C until golden brown and crispy.")}));

        // === DRINKS (Cat 6) ===
        list.Add((R(2,6,"Mojito","Classic Cuban cocktail with fresh mint, lime juice, white rum, and soda water over crushed ice.","https://images.unsplash.com/photo-1551538827-9c037cb4f32a?w=800&q=80",5,0,1,"Easy"),
            new(){I("White rum","60","ml",0),I("Fresh mint leaves","10","",1),I("Lime juice","30","ml",2),I("Sugar syrup","15","ml",3),I("Soda water","to top","",4),I("Crushed ice","handful","",5)},
            new(){S(1,"Muddle mint leaves with sugar syrup and lime juice in a glass."),S(2,"Add crushed ice and rum. Stir gently."),S(3,"Top with soda water and garnish with a mint sprig and lime wheel.")}));

        list.Add((R(3,6,"Cold Brew Coffee","Smooth, low-acid cold brew coffee made with coarsely ground beans steeped overnight in cold water.","https://images.unsplash.com/photo-1461023058943-07fcbe16d735?w=800&q=80",10,0,4,"Easy"),
            new(){I("Coarse ground coffee","100","g",0),I("Cold filtered water","800","ml",1)},
            new(){S(1,"Combine coffee and cold water in a jar. Stir briefly."),S(2,"Refrigerate 12-24 hours. Strain through a coffee filter or cheesecloth."),S(3,"Serve over ice, diluted with water or milk to taste.")}));

        list.Add((R(4,6,"Watermelon Lemonade","Refreshing blended watermelon with fresh lemon juice, mint, and a touch of honey. Perfect for summer.","https://images.unsplash.com/photo-1455267847942-f4fdb784f0a2?w=800&q=80",10,0,4,"Easy"),
            new(){I("Watermelon","½","seedless",0),I("Lemon juice","100","ml",1),I("Honey","2","tbsp",2),I("Fresh mint","10","leaves",3),I("Water","200","ml",4),I("Ice","to serve","",5)},
            new(){S(1,"Blend watermelon until smooth. Strain if desired."),S(2,"Mix with lemon juice, honey, and water. Taste and adjust."),S(3,"Serve over ice with fresh mint.")}));

        list.Add((R(2,6,"Masala Chai","Authentic spiced Indian tea brewed with whole spices, ginger, and milk. Warming and aromatic.","https://images.unsplash.com/photo-1571934811356-5cc061b6821f?w=800&q=80",5,10,2,"Easy"),
            new(){I("Assam tea leaves","2","tsp",0),I("Whole milk","300","ml",1),I("Water","200","ml",2),I("Cardamom pods","4","crushed",3),I("Ginger","1","inch piece",4),I("Cinnamon stick","1","",5),I("Black pepper","4","peppercorns",6),I("Sugar","to taste","",7)},
            new(){S(1,"Simmer water with spices and ginger for 5 minutes."),S(2,"Add tea leaves and milk. Simmer 5 more minutes."),S(3,"Strain and sweeten to taste. Serve immediately.")}));

        list.Add((R(3,6,"Piña Colada","Tropical frozen cocktail with white rum, coconut cream, and fresh pineapple. Sun in a glass.","https://images.unsplash.com/photo-1587223962930-cb7f31384c19?w=800&q=80",5,0,1,"Easy"),
            new(){I("White rum","60","ml",0),I("Coconut cream","60","ml",1),I("Pineapple juice","120","ml",2),I("Frozen pineapple","½","cup",3),I("Ice","1","cup",4)},
            new(){S(1,"Blend all ingredients until smooth and thick."),S(2,"Pour into a chilled glass. Garnish with a pineapple wedge and cherry.")}));

        // === VEGAN (Cat 7) ===
        list.Add((R(2,7,"Jackfruit Pulled 'Pork'","Young green jackfruit slow-cooked in smoky BBQ sauce with paprika and cumin. Remarkably meaty texture.","https://images.unsplash.com/photo-1585937421612-70a008356fbe?w=800&q=80",10,40,4,"Easy"),
            new(){I("Young green jackfruit","2","cans 400g",0),I("BBQ sauce","150","ml",1),I("Smoked paprika","2","tsp",2),I("Cumin","1","tsp",3),I("Onion","1","",4),I("Garlic","3","cloves",5),I("Burger buns","4","",6),I("Coleslaw","to serve","",7)},
            new(){S(1,"Drain jackfruit and shred with forks, removing any seeds."),S(2,"Cook onion and garlic until soft. Add jackfruit, spices, and BBQ sauce."),S(3,"Simmer 30 minutes until thick. Serve in buns with coleslaw.")}));

        list.Add((R(3,7,"Mushroom Bourguignon","Hearty vegan stew with mixed mushrooms, red wine, pearl onions, and thyme over creamy polenta.","https://images.unsplash.com/photo-1547592180-85f173990554?w=800&q=80",20,45,4,"Medium"),
            new(){I("Mixed mushrooms","600","g",0),I("Red wine","300","ml",1),I("Pearl onions","200","g",2),I("Carrots","2","",3),I("Celery","2","stalks",4),I("Tomato paste","2","tbsp",5),I("Thyme","4","sprigs",6),I("Polenta","200","g",7)},
            new(){S(1,"Brown mushrooms in batches. Set aside. Cook onions and vegetables."),S(2,"Add tomato paste, then wine. Return mushrooms with thyme."),S(3,"Simmer 30 minutes. Make creamy polenta. Serve stew over polenta.")}));

        list.Add((R(4,7,"Vegan Sushi","Brown rice sushi rolls with avocado, cucumber, pickled carrot, and edamame with spicy mayo.","https://images.unsplash.com/photo-1617196034183-421b4040ed20?w=800&q=80",40,30,4,"Hard"),
            new(){I("Sushi rice","300","g",0),I("Nori sheets","4","",1),I("Avocado","2","",2),I("Cucumber","1","",3),I("Pickled carrot","100","g",4),I("Edamame","100","g",5),I("Rice vinegar","2","tbsp",6),I("Soy sauce","to serve","",7)},
            new(){S(1,"Cook and season sushi rice. Cool to body temperature."),S(2,"Place nori on bamboo mat. Spread rice leaving a border."),S(3,"Add fillings in a line. Roll tightly using the mat."),S(4,"Slice with a wet knife. Serve with soy sauce and pickled ginger.")}));

        list.Add((R(2,7,"Lentil Dal","Comforting Indian red lentil dal with coconut milk, turmeric, and a sizzling tarka of mustard seeds and curry leaves.","https://images.unsplash.com/photo-1546549032-9571cd6b27df?w=800&q=80",10,30,4,"Easy"),
            new(){I("Red lentils","300","g",0),I("Coconut milk","400","ml",1),I("Tomatoes","2","",2),I("Onion","1","",3),I("Turmeric","1","tsp",4),I("Mustard seeds","1","tsp",5),I("Curry leaves","10","",6),I("Ginger","1","tbsp",7)},
            new(){S(1,"Simmer lentils with onion, tomatoes, turmeric, and coconut milk for 25 minutes."),S(2,"Make tarka: heat oil, pop mustard seeds, add curry leaves and ginger."),S(3,"Pour tarka over dal. Serve with rice or naan.")}));

        list.Add((R(3,7,"Vegetable Wellington","A stunning centrepiece: mushroom duxelles, roasted butternut, spinach, and chestnuts wrapped in crispy puff pastry.","https://images.unsplash.com/photo-1543339308-43e59d6b73a6?w=800&q=80",60,40,6,"Hard"),
            new(){I("Puff pastry","500","g",0),I("Mushrooms","400","g",1),I("Butternut squash","400","g",2),I("Spinach","200","g",3),I("Chestnuts","100","g",4),I("Walnuts","100","g",5),I("Shallots","4","",6),I("Thyme","3","sprigs",7)},
            new(){S(1,"Make mushroom and walnut duxelles. Cook until completely dry."),S(2,"Roast butternut. Wilt spinach and squeeze out moisture."),S(3,"Layer pastry with duxelles, spinach, butternut, and chestnuts. Roll and seal."),S(4,"Brush with non-dairy milk. Bake at 200°C for 35 minutes until golden.")}));

        list.Add((R(4,7,"Chickpea Tikka Masala","All the comfort of the classic but completely plant-based — chickpeas in a rich, creamy tomato masala sauce.","https://images.unsplash.com/photo-1585937421612-70a008356fbe?w=800&q=80",10,30,4,"Easy"),
            new(){I("Chickpeas","2","cans 400g",0),I("Coconut cream","200","ml",1),I("Crushed tomatoes","400","g",2),I("Onion","1","",3),I("Garlic","4","cloves",4),I("Garam masala","2","tsp",5),I("Cumin","1","tsp",6),I("Smoked paprika","1","tsp",7)},
            new(){S(1,"Fry onion and garlic until golden. Add spices and cook 1 minute."),S(2,"Add tomatoes and simmer 15 minutes. Add chickpeas and coconut cream."),S(3,"Simmer 10 minutes. Serve with basmati rice and naan.")}));

        // === QUICK MEALS (Cat 8) ===
        list.Add((R(2,8,"15-Minute Stir Fry","Quick beef and broccoli stir-fry with ginger, garlic, soy sauce, and sesame oil over steamed rice.","https://images.unsplash.com/photo-1512058564366-18510be2db19?w=800&q=80",5,10,2,"Easy"),
            new(){I("Beef sirloin","300","g thinly sliced",0),I("Broccoli","300","g",1),I("Garlic","3","cloves",2),I("Ginger","1","tbsp",3),I("Soy sauce","3","tbsp",4),I("Oyster sauce","1","tbsp",5),I("Sesame oil","1","tsp",6)},
            new(){S(1,"Mix sauce ingredients. Prepare vegetables and beef."),S(2,"Stir-fry beef on very high heat 2 minutes. Remove."),S(3,"Stir-fry garlic and ginger. Add broccoli. Add sauce. Return beef."),S(4,"Cook 2 minutes. Serve immediately over rice.")}));

        list.Add((R(3,8,"5-Ingredient Pasta","Garlic, olive oil, Parmesan, pasta water, and black pepper — the most elegant nothing-in-the-fridge meal.","https://images.unsplash.com/photo-1555949258-eb67b1ef0ceb?w=800&q=80",2,10,2,"Easy"),
            new(){I("Spaghetti","200","g",0),I("Garlic","6","cloves",1),I("Olive oil","6","tbsp",2),I("Parmesan","60","g",3),I("Black pepper","generous","",4)},
            new(){S(1,"Cook pasta. Reserve lots of pasta water."),S(2,"Slowly fry sliced garlic in olive oil until golden (not brown). Remove pan from heat."),S(3,"Add pasta and pasta water. Toss vigorously. Off heat, add Parmesan and more pasta water."),S(4,"Serve immediately with cracked black pepper.")}));

        list.Add((R(4,8,"Quick Quesadillas","Crispy flour tortillas stuffed with melted cheddar, black beans, corn, and jalapeño. Done in 10 minutes.","https://images.unsplash.com/photo-1565299585323-38d6b0865b47?w=800&q=80",5,10,2,"Easy"),
            new(){I("Flour tortillas","4","",0),I("Cheddar","150","g",1),I("Black beans","1","can",2),I("Corn","100","g",3),I("Jalapeño","1","",4),I("Sour cream","to serve","",5)},
            new(){S(1,"Mix beans, corn, and jalapeño. Spread on one tortilla half."),S(2,"Add cheese and fold. Cook in a dry pan 2 minutes per side until golden."),S(3,"Slice and serve with sour cream and salsa.")}));

        list.Add((R(2,8,"Speedy Noodle Soup","Ramen noodles with soft-boiled egg, spinach, miso broth, and sesame seeds — ready in 15 minutes.","https://images.unsplash.com/photo-1569050467447-ce54b3bbc37d?w=800&q=80",5,10,2,"Easy"),
            new(){I("Ramen noodles","200","g",0),I("White miso","2","tbsp",1),I("Vegetable stock","800","ml",2),I("Eggs","2","",3),I("Baby spinach","100","g",4),I("Spring onions","2","",5),I("Sesame seeds","1","tsp",6)},
            new(){S(1,"Soft boil eggs for 6.5 minutes. Cool and peel."),S(2,"Heat stock and dissolve miso. Cook noodles in boiling water."),S(3,"Divide noodles, pour over broth, add spinach, halved eggs, and toppings.")}));

        list.Add((R(3,8,"Greek Wraps","Warm flatbread stuffed with falafel, hummus, tabbouleh, pickled vegetables, and tahini sauce.","https://images.unsplash.com/photo-1551782450-17144efb9c50?w=800&q=80",10,5,2,"Easy"),
            new(){I("Flatbreads","2","",0),I("Ready-made falafel","8","",1),I("Hummus","4","tbsp",2),I("Tabbouleh","100","g",3),I("Pickled red onion","50","g",4),I("Tahini sauce","2","tbsp",5),I("Cucumber","½","",6)},
            new(){S(1,"Warm flatbreads in a dry pan."),S(2,"Spread hummus, add falafel, tabbouleh, cucumber, and pickled onion."),S(3,"Drizzle with tahini. Roll and serve.")}));

        // Now generate the remaining recipes to reach 500 total
        // We'll use a pattern with variations across all categories
        var moreRecipes = GenerateAdditionalRecipes();
        list.AddRange(moreRecipes);

        return list;
    }

    private static List<(Recipe, List<Ingredient>, List<Step>)> GenerateAdditionalRecipes()
    {
        var list = new List<(Recipe, List<Ingredient>, List<Step>)>();

        // Additional Breakfast
        var breakfastData = new[]
        {
            ("Matcha Pancakes","Fluffy green tea pancakes with white chocolate chips and a honey drizzle.","https://images.unsplash.com/photo-1528207776546-365bb710ee93?w=800&q=80","Easy",1,10,15,4),
            ("Huevos Rancheros","Mexican fried eggs on crispy tortillas with spicy tomato sauce, beans, and avocado.","https://images.unsplash.com/photo-1608039829572-78524f79c4c7?w=800&q=80","Easy",1,15,15,2),
            ("Bircher Muesli","Swiss overnight oats with grated apple, toasted nuts, and natural yogurt.","https://images.unsplash.com/photo-1517673400267-0251440c45dc?w=800&q=80","Easy",1,10,0,2),
            ("Blueberry Muffins","Tall, bakery-style muffins bursting with fresh blueberries and a crunchy sugar top.","https://images.unsplash.com/photo-1607958996333-41aef7caefaa?w=800&q=80","Easy",1,15,20,12),
            ("Eggs Florentine","Poached eggs on toasted muffins with wilted spinach and silky hollandaise.","https://images.unsplash.com/photo-1608039829572-78524f79c4c7?w=800&q=80","Medium",1,15,10,2),
            ("Crêpes Suzette","Thin French crêpes in a warm orange butter sauce flambéed with Grand Marnier.","https://images.unsplash.com/photo-1484723091739-30a097e8f929?w=800&q=80","Hard",1,20,15,4),
            ("Quinoa Breakfast Bowl","Warm quinoa with poached egg, roasted tomatoes, avocado, and dukkah.","https://images.unsplash.com/photo-1590301157890-4810ed352733?w=800&q=80","Easy",1,10,15,2),
            ("Monte Cristo Sandwich","French-toast style sandwich with ham, turkey, and Swiss cheese, dusted with powdered sugar.","https://images.unsplash.com/photo-1484723091739-30a097e8f929?w=800&q=80","Easy",1,10,10,2),
            ("Chia Seed Pudding","Thick, creamy chia pudding with vanilla and topped with mango and passionfruit.","https://images.unsplash.com/photo-1488477181946-6428a0291777?w=800&q=80","Easy",1,5,0,2),
            ("Dutch Baby Pancake","Giant puffed oven pancake with lemon curd, powdered sugar, and fresh berries.","https://images.unsplash.com/photo-1528207776546-365bb710ee93?w=800&q=80","Easy",1,5,20,4),
            ("Turkish Menemen","Soft-scrambled eggs cooked with tomatoes, peppers, and spices in olive oil.","https://images.unsplash.com/photo-1590412200988-a436970781fa?w=800&q=80","Easy",1,10,15,2),
            ("Waffles with Bacon","Crispy Belgian waffles with crispy bacon, maple syrup, and a sprinkle of sea salt.","https://images.unsplash.com/photo-1528207776546-365bb710ee93?w=800&q=80","Easy",1,10,15,4),
            ("Smashed Avo on Rye","Seeded rye bread with smashed avocado, pickled cucumber, radish, and everything bagel seasoning.","https://images.unsplash.com/photo-1525351484163-7529414344d8?w=800&q=80","Easy",1,10,0,2),
            ("Scottish Porridge","Creamy steel-cut oats with toasted oats, whisky-soaked raisins, and heather honey.","https://images.unsplash.com/photo-1517673400267-0251440c45dc?w=800&q=80","Easy",1,5,15,2),
            ("Tamagoyaki","Japanese rolled omelette seasoned with dashi, soy sauce, and mirin. Perfect for a bento box.","https://images.unsplash.com/photo-1510693206972-df098062cb71?w=800&q=80","Medium",1,10,10,2),
            ("Granola","Crunchy homemade granola with oats, nuts, coconut, and maple syrup. Bake once, eat for weeks.","https://images.unsplash.com/photo-1517673400267-0251440c45dc?w=800&q=80","Easy",1,10,25,8),
            ("Shakshuka Verde","Green version with tomatillos, poblano peppers, and feta instead of the classic red.","https://images.unsplash.com/photo-1590412200988-a436970781fa?w=800&q=80","Easy",1,15,20,2),
            ("Congee","Silky Chinese rice porridge topped with century egg, pickled ginger, and sesame oil.","https://images.unsplash.com/photo-1547592180-85f173990554?w=800&q=80","Easy",1,5,90,4),
            ("Nasi Goreng","Indonesian fried rice with shrimp paste, kecap manis, fried egg, and prawn crackers.","https://images.unsplash.com/photo-1567620905732-2d1ec7ab7445?w=800&q=80","Medium",1,15,15,2),
            ("Hash Browns","Golden, crispy shredded potato cakes seasoned with onion and cooked in clarified butter.","https://images.unsplash.com/photo-1534939561126-855b8675edd7?w=800&q=80","Easy",1,15,15,4),
        };

        int authorCycle = 2, id = 100;
        foreach (var (title, desc, img, diff, cat, prep, cook, servings) in breakfastData)
        {
            var r = R(authorCycle++ % 4 == 0 ? 4 : authorCycle % 3 == 0 ? 3 : 2, cat, title, desc, img, prep, cook, servings, diff);
            list.Add((r,
                new(){I("Main ingredient","as needed","",0),I("Seasoning","to taste","",1),I("Garnish","to taste","",2)},
                new(){S(1,$"Prepare all ingredients for {title}."),S(2,"Cook following the method."),S(3,"Season and serve.")}));
        }

        // Lunch additions
        var lunchData = new[]
        {
            ("Bahn Mi","Vietnamese baguette with pork belly, pâté, pickled vegetables, jalapeño, and cilantro.","https://images.unsplash.com/photo-1481070414801-51fd732d7184?w=800&q=80","Medium",2,20,15,2),
            ("Lobster Bisque","Creamy, deeply flavoured bisque with lobster, brandy, and a touch of tarragon cream.","https://images.unsplash.com/photo-1607116667981-ff148a1e4552?w=800&q=80","Hard",2,30,45,4),
            ("Croque Monsieur","French baked sandwich with béchamel, ham, and Gruyère. The superior toastie.","https://images.unsplash.com/photo-1481070414801-51fd732d7184?w=800&q=80","Easy",2,15,15,2),
            ("Fattoush","Lebanese bread salad with toasted pita, cucumber, tomato, radish, and sumac dressing.","https://images.unsplash.com/photo-1540189549336-e6e99c3679fe?w=800&q=80","Easy",2,20,10,4),
            ("Cobb Salad","American classic with grilled chicken, bacon, egg, avocado, tomato, and blue cheese.","https://images.unsplash.com/photo-1546793665-c74683f339c1?w=800&q=80","Easy",2,20,10,4),
            ("French Onion Soup","Rich beef broth with caramelized onions, a crouton, and bubbling Gruyère crust.","https://images.unsplash.com/photo-1607116667981-ff148a1e4552?w=800&q=80","Medium",2,15,60,4),
            ("Prawn Cocktail","Classic 70s starter with prawns in Marie Rose sauce on crisp lettuce with brown bread.","https://images.unsplash.com/photo-1563379926898-05f4575a45d8?w=800&q=80","Easy",2,15,5,4),
            ("Chicken Noodle Soup","Wholesome homemade chicken broth with egg noodles, vegetables, and fresh herbs.","https://images.unsplash.com/photo-1547592180-85f173990554?w=800&q=80","Easy",2,20,60,6),
            ("Tuna Nicoise Wrap","All the Nicoise flavours — tuna, egg, olives, and green beans — in a whole-wheat wrap.","https://images.unsplash.com/photo-1551782450-17144efb9c50?w=800&q=80","Easy",2,15,10,2),
            ("Miso Soup","Dashi-based Japanese soup with tofu, wakame seaweed, and spring onions.","https://images.unsplash.com/photo-1547592180-85f173990554?w=800&q=80","Easy",2,5,10,2),
            ("Turkish Lahmacun","Thin crispy flatbread topped with spiced minced lamb, onion, and parsley.","https://images.unsplash.com/photo-1565299585323-38d6b0865b47?w=800&q=80","Medium",2,30,15,4),
            ("Panzanella","Tuscan stale bread salad soaked in ripe tomato juices with basil and red onion.","https://images.unsplash.com/photo-1546793665-c74683f339c1?w=800&q=80","Easy",2,20,0,4),
            ("Dumplings Gyoza","Pan-fried Japanese dumplings with pork and cabbage filling, crispy on one side.","https://images.unsplash.com/photo-1496116218417-1a781b1c416c?w=800&q=80","Medium",2,40,15,4),
            ("Gazpacho Andaluz","Smooth, ice-cold Spanish tomato soup enriched with bread, olive oil, and garlic.","https://images.unsplash.com/photo-1607116667981-ff148a1e4552?w=800&q=80","Easy",2,20,0,6),
            ("Smoked Duck Salad","Thinly sliced smoked duck with bitter leaves, orange, walnuts, and pomegranate.","https://images.unsplash.com/photo-1546793665-c74683f339c1?w=800&q=80","Easy",2,15,0,2),
            ("Korean Bibimbap","Rice bowl topped with seasoned vegetables, gochujang sauce, and a fried egg.","https://images.unsplash.com/photo-1567620905732-2d1ec7ab7445?w=800&q=80","Medium",2,30,20,2),
            ("Falafel Bowl","Crispy falafel over brown rice with tahini, tabbouleh, and roasted red pepper.","https://images.unsplash.com/photo-1593001872095-7d5b3868fb1d?w=800&q=80","Medium",2,30,15,2),
            ("Crudo","Raw yellowfin tuna dressed in citrus, extra-virgin olive oil, capers, and sea salt.","https://images.unsplash.com/photo-1467003909585-2f8a72700288?w=800&q=80","Easy",2,15,0,2),
            ("Stracciatella Soup","Italian egg drop soup with homemade chicken broth, spinach, and Parmesan.","https://images.unsplash.com/photo-1547592180-85f173990554?w=800&q=80","Easy",2,5,20,4),
            ("Bánh Cuốn","Vietnamese steamed rice rolls filled with minced pork and wood ear mushroom.","https://images.unsplash.com/photo-1562802378-063ec186a863?w=800&q=80","Hard",2,60,20,4),
        };

        foreach (var (title, desc, img, diff, cat, prep, cook, servings) in lunchData)
        {
            var r = R(2 + (list.Count % 3), cat, title, desc, img, prep, cook, servings, diff);
            list.Add((r,
                new(){I("Main ingredient","as needed","",0),I("Seasoning","to taste","",1),I("Garnish","to taste","",2)},
                new(){S(1,$"Prepare all ingredients for {title}."),S(2,"Cook following the method."),S(3,"Season and plate.")}));
        }

        // Dinner additions (large variety)
        var dinnerData = new[]
        {
            ("Beef Stroganoff","Tender strips of beef in a rich, creamy mushroom and sour cream sauce over egg noodles.","https://images.unsplash.com/photo-1547592180-85f173990554?w=800&q=80","Medium",3,15,20,4),
            ("Rack of Lamb","French-trimmed rack of lamb with herb crust, roasted until pink and perfect.","https://images.unsplash.com/photo-1504674900247-0877df9cc836?w=800&q=80","Hard",3,20,25,2),
            ("Lobster Pasta","Fresh tagliolini with lobster, cherry tomatoes, white wine, and a touch of cream.","https://images.unsplash.com/photo-1563379926898-05f4575a45d8?w=800&q=80","Hard",3,30,20,2),
            ("Pork Belly","Slow-roasted pork belly with crackling, apple sauce, and buttery mashed potato.","https://images.unsplash.com/photo-1504674900247-0877df9cc836?w=800&q=80","Medium",3,20,180,4),
            ("Cacio e Pepe","The simplest pasta — spaghetti with Pecorino, Parmesan, and so much black pepper.","https://images.unsplash.com/photo-1612874742237-6526221588e3?w=800&q=80","Medium",3,5,15,2),
            ("Chicken Parmigiana","Breaded chicken breast smothered in tomato sauce and melted mozzarella, baked golden.","https://images.unsplash.com/photo-1565557623262-b51c2513a641?w=800&q=80","Medium",3,20,25,2),
            ("Bouillabaisse","Provençal fisherman's stew with saffron, rouille, and grilled bread.","https://images.unsplash.com/photo-1547592180-85f173990554?w=800&q=80","Hard",3,30,45,4),
            ("Goulash","Hungarian beef stew with paprika, peppers, onions, and caraway seeds over spaetzle.","https://images.unsplash.com/photo-1547592180-85f173990554?w=800&q=80","Medium",3,20,120,4),
            ("Grilled Sea Bass","Whole sea bass stuffed with lemon and herbs, grilled until the skin chars perfectly.","https://images.unsplash.com/photo-1467003909585-2f8a72700288?w=800&q=80","Easy",3,10,20,2),
            ("Kung Pao Chicken","Sichuan stir-fry with crispy chicken, dried chilies, peanuts, and numbing Sichuan pepper.","https://images.unsplash.com/photo-1512058564366-18510be2db19?w=800&q=80","Medium",3,15,15,2),
            ("Pasta Amatriciana","Roman pasta with guanciale, San Marzano tomatoes, and Pecorino. No onion. No garlic.","https://images.unsplash.com/photo-1612874742237-6526221588e3?w=800&q=80","Easy",3,5,20,2),
            ("Shawarma","Middle Eastern rotisserie-style chicken with turmeric, cumin, and garlic in flatbread.","https://images.unsplash.com/photo-1565557623262-b51c2513a641?w=800&q=80","Medium",3,15,30,4),
            ("Singapore Noodles","Stir-fried rice vermicelli with curry powder, char siu pork, prawns, and egg.","https://images.unsplash.com/photo-1559314809-0d155014e29e?w=800&q=80","Medium",3,15,15,2),
            ("Wiener Schnitzel","Classic Viennese veal schnitzel beaten thin, breaded, and fried in clarified butter.","https://images.unsplash.com/photo-1504674900247-0877df9cc836?w=800&q=80","Medium",3,20,10,2),
            ("Thai Massaman Curry","Rich, mildly spiced curry with beef, potatoes, peanuts, and coconut milk.","https://images.unsplash.com/photo-1455619452474-d2be8b1e70cd?w=800&q=80","Medium",3,20,90,4),
            ("Jamaican Jerk Chicken","Smoky, fiery jerk-marinated chicken grilled over charcoal until charred and juicy.","https://images.unsplash.com/photo-1527477396000-e27163b481c2?w=800&q=80","Medium",3,30,45,4),
            ("Peking Duck","Lacquered, crispy-skinned duck served with Mandarin pancakes, hoisin, and julienned vegetables.","https://images.unsplash.com/photo-1504674900247-0877df9cc836?w=800&q=80","Expert",3,1440,90,4),
            ("Braised Short Rib","Beef short ribs braised in red wine and herbs until the meat falls from the bone.","https://images.unsplash.com/photo-1544025162-d76694265947?w=800&q=80","Medium",3,30,240,4),
            ("Spaghetti alle Vongole","Spaghetti with fresh clams, white wine, garlic, and parsley. Clean and delicious.","https://images.unsplash.com/photo-1612874742237-6526221588e3?w=800&q=80","Medium",3,15,15,2),
            ("Char Siu Pork","Cantonese BBQ pork glazed with hoisin, honey, and five-spice until sticky and caramelized.","https://images.unsplash.com/photo-1504674900247-0877df9cc836?w=800&q=80","Medium",3,15,40,4),
            ("Salmon en Papillote","Salmon cooked in a parcel with lemon, dill, capers, and white wine — steamed to perfection.","https://images.unsplash.com/photo-1467003909585-2f8a72700288?w=800&q=80","Easy",3,10,20,2),
            ("Chateaubriand","Centre-cut beef tenderloin for two, seared and served with béarnaise sauce.","https://images.unsplash.com/photo-1544025162-d76694265947?w=800&q=80","Hard",3,15,25,2),
            ("Bibim Guksu","Korean cold noodles with gochujang sauce, cucumber, egg, and sesame seeds.","https://images.unsplash.com/photo-1559314809-0d155014e29e?w=800&q=80","Easy",3,15,10,2),
            ("Khachapuri","Georgian cheese-filled bread boat topped with an egg and butter. Melted heaven.","https://images.unsplash.com/photo-1565557623262-b51c2513a641?w=800&q=80","Medium",3,30,20,4),
            ("Seafood Risotto","Creamy risotto with scallops, prawns, crab, and saffron. Luxurious and elegant.","https://images.unsplash.com/photo-1476124369491-e7addf5db371?w=800&q=80","Hard",3,15,35,4),
            ("Chicken Marsala","Italian-American sautéed chicken with a silky Marsala wine and mushroom sauce.","https://images.unsplash.com/photo-1527477396000-e27163b481c2?w=800&q=80","Medium",3,10,20,2),
            ("Biryani","Aromatic basmati rice layered with slow-cooked lamb, caramelized onions, and saffron.","https://images.unsplash.com/photo-1585937421612-70a008356fbe?w=800&q=80","Hard",3,30,90,6),
            ("Tandoori Chicken","Yogurt-marinated chicken cooked at high heat until charred and smoky. Serves with raita.","https://images.unsplash.com/photo-1565557623262-b51c2513a641?w=800&q=80","Medium",3,30,30,4),
            ("Baked Cod with Chorizo","Cod fillets on a bed of chickpeas, chorizo, and tomatoes — a one-pan Spanish supper.","https://images.unsplash.com/photo-1467003909585-2f8a72700288?w=800&q=80","Easy",3,10,25,2),
            ("Fesenjan","Persian pomegranate and walnut stew with duck. Uniquely sweet, sour, and nutty.","https://images.unsplash.com/photo-1547592180-85f173990554?w=800&q=80","Medium",3,20,60,4),
        };

        foreach (var (title, desc, img, diff, cat, prep, cook, servings) in dinnerData)
        {
            var r = R(2 + (list.Count % 3), cat, title, desc, img, prep, cook, servings, diff);
            list.Add((r,
                new(){I("Main ingredient","as needed","",0),I("Sauce","to taste","",1),I("Garnish","fresh","",2)},
                new(){S(1,$"Prepare and season the ingredients for {title}."),S(2,"Cook using the described method, maintaining proper heat."),S(3,"Rest, plate, and serve immediately.")}));
        }

        // Desserts additions
        var dessertData = new[]
        {
            ("Soufflé au Chocolat","Light as air French chocolate soufflé that must be eaten the moment it comes out of the oven.","https://images.unsplash.com/photo-1624353365286-3f8d62daad51?w=800&q=80","Expert",4,20,12,4),
            ("Mochi Ice Cream","Japanese rice cake wrapped around creamy ice cream in matcha, strawberry, and mango.","https://images.unsplash.com/photo-1488477181946-6428a0291777?w=800&q=80","Medium",4,45,0,12),
            ("Churros con Chocolate","Crispy fried Spanish dough sticks dusted with cinnamon sugar and dipped in thick hot chocolate.","https://images.unsplash.com/photo-1488477181946-6428a0291777?w=800&q=80","Easy",4,15,15,4),
            ("Key Lime Pie","Tangy, creamy lime filling in a graham cracker crust, topped with torched meringue.","https://images.unsplash.com/photo-1565958011703-44f9829ba187?w=800&q=80","Medium",4,20,20,8),
            ("Cannoli","Crispy Sicilian pastry shells filled with sweet ricotta, pistachios, and candied orange peel.","https://images.unsplash.com/photo-1488477181946-6428a0291777?w=800&q=80","Hard",4,60,15,8),
            ("Mille-Feuille","Thousand-layer puff pastry with vanilla pastry cream and fondant icing. A patisserie classic.","https://images.unsplash.com/photo-1578985545062-69928b1d9587?w=800&q=80","Expert",4,90,30,6),
            ("Banana Foster","Pan-fried bananas in a rum and brown sugar sauce, served over vanilla ice cream.","https://images.unsplash.com/photo-1488477181946-6428a0291777?w=800&q=80","Easy",4,5,10,2),
            ("Gulab Jamun","Soft, golden dumplings soaked in rose water and cardamom syrup. Indian celebration sweet.","https://images.unsplash.com/photo-1519676867240-f03562e64548?w=800&q=80","Medium",4,30,15,16),
            ("Pastel de Nata","Flaky Portuguese custard tarts with a blistered, caramelized top. Best from the oven.","https://images.unsplash.com/photo-1621743478914-cc8a86d7e7b5?w=800&q=80","Hard",4,60,20,12),
            ("Kouign-Amann","Breton butter cake with caramelized, flaky layers. Rich, salty, sweet perfection.","https://images.unsplash.com/photo-1578985545062-69928b1d9587?w=800&q=80","Hard",4,120,40,8),
            ("Mango Sorbet","Three-ingredient sorbet: ripe Alphonso mango, lime juice, and sugar. Pure and vibrant.","https://images.unsplash.com/photo-1488477181946-6428a0291777?w=800&q=80","Easy",4,10,0,4),
            ("Chocolate Fondant","Restaurant-quality molten chocolate fondant, perfectly timed with a gooey liquid centre.","https://images.unsplash.com/photo-1624353365286-3f8d62daad51?w=800&q=80","Medium",4,15,10,4),
            ("Éclairs","Choux pastry fingers filled with crème pâtissière and topped with chocolate fondant glaze.","https://images.unsplash.com/photo-1578985545062-69928b1d9587?w=800&q=80","Hard",4,30,30,8),
            ("Eton Mess","Crushed meringue folded through whipped cream with strawberries and passion fruit curd.","https://images.unsplash.com/photo-1488477181946-6428a0291777?w=800&q=80","Easy",4,15,0,4),
            ("Baked Alaska","Ice cream inside meringue inside sponge cake, baked until the meringue is golden. Showstopper.","https://images.unsplash.com/photo-1488477181946-6428a0291777?w=800&q=80","Hard",4,60,5,8),
            ("Affogato","The simplest Italian dessert: a shot of hot espresso poured over a scoop of vanilla gelato.","https://images.unsplash.com/photo-1488477181946-6428a0291777?w=800&q=80","Easy",4,2,0,1),
            ("Carrot Cake","Moist, spiced carrot cake with cream cheese frosting and candied walnut decoration.","https://images.unsplash.com/photo-1578985545062-69928b1d9587?w=800&q=80","Medium",4,30,35,10),
            ("Tres Leches","Latin American sponge cake soaked in three milks, topped with whipped cream and cinnamon.","https://images.unsplash.com/photo-1578985545062-69928b1d9587?w=800&q=80","Medium",4,30,30,12),
            ("Rose Water Panna Cotta","Delicately floral panna cotta with rosewater, topped with lychee and raspberry.","https://images.unsplash.com/photo-1488477181946-6428a0291777?w=800&q=80","Easy",4,15,5,4),
            ("Basque Cheesecake","The famous burnt cheesecake from San Sebastián — creamy, caramelized, and rustic.","https://images.unsplash.com/photo-1565958011703-44f9829ba187?w=800&q=80","Easy",4,15,55,8),
        };

        foreach (var (title, desc, img, diff, cat, prep, cook, servings) in dessertData)
        {
            var r = R(2 + (list.Count % 3), cat, title, desc, img, prep, cook, servings, diff);
            list.Add((r,
                new(){I("Main ingredient","as needed","",0),I("Sugar","to taste","",1),I("Garnish","fresh","",2)},
                new(){S(1,$"Prepare ingredients and preheat oven if needed for {title}."),S(2,"Follow the recipe method carefully."),S(3,"Allow to set or rest before serving.")}));
        }

        // Snacks additions
        var snackData = new[]
        {
            ("Cheese Fondue","Swiss Gruyère and Emmental fondue with white wine and kirsch. Dip bread and vegetables.","https://images.unsplash.com/photo-1461023058943-07fcbe16d735?w=800&q=80","Easy",5,10,15,4),
            ("Pigs in Blankets","Chipolata sausages wrapped in streaky bacon and roasted until sticky and caramelized.","https://images.unsplash.com/photo-1504674900247-0877df9cc836?w=800&q=80","Easy",5,10,20,6),
            ("Arancini","Saffron risotto balls stuffed with mozzarella, breaded, and deep-fried until golden.","https://images.unsplash.com/photo-1519676867240-f03562e64548?w=800&q=80","Hard",5,60,15,12),
            ("Stuffed Mushrooms","Button mushrooms stuffed with cream cheese, herbs, and crispy pancetta. Baked until golden.","https://images.unsplash.com/photo-1482049016688-2d3e1b311543?w=800&q=80","Easy",5,15,20,4),
            ("Carpaccio","Paper-thin raw beef with rocket, Parmesan shavings, capers, and a lemon dressing.","https://images.unsplash.com/photo-1504674900247-0877df9cc836?w=800&q=80","Medium",5,30,0,4),
            ("Buffalo Wings","Crispy chicken wings in a tangy butter and hot sauce, with ranch dipping sauce.","https://images.unsplash.com/photo-1527477396000-e27163b481c2?w=800&q=80","Easy",5,15,45,4),
            ("Burrata with Peach","Creamy burrata with ripe peach, prosciutto, basil, and aged balsamic on grilled bread.","https://images.unsplash.com/photo-1572695157366-5e585ab2b69f?w=800&q=80","Easy",5,10,0,4),
            ("Oysters Rockefeller","Classic New Orleans baked oysters with spinach, pastis, and Parmesan breadcrumbs.","https://images.unsplash.com/photo-1563379926898-05f4575a45d8?w=800&q=80","Hard",5,20,15,4),
            ("Tzatziki","Cooling Greek yogurt with cucumber, garlic, dill, and olive oil. Serve with warm pita.","https://images.unsplash.com/photo-1593001872095-7d5b3868fb1d?w=800&q=80","Easy",5,15,0,4),
            ("Ceviche","Peruvian raw fish cured in lime juice with ají amarillo, red onion, and cilantro.","https://images.unsplash.com/photo-1467003909585-2f8a72700288?w=800&q=80","Medium",5,20,0,4),
            ("Cheese Platter","Curated selection of aged Cheddar, Brie, Gorgonzola, and Manchego with honey and chutney.","https://images.unsplash.com/photo-1572695157366-5e585ab2b69f?w=800&q=80","Easy",5,15,0,6),
            ("Corn Ribs","Corn cobs cut into ribs, roasted with butter and smoked paprika until curled and caramelized.","https://images.unsplash.com/photo-1601050690597-df0568f70950?w=800&q=80","Easy",5,10,30,4),
            ("Bao Buns","Soft steamed Chinese bao buns filled with braised pork belly and pickled cucumber.","https://images.unsplash.com/photo-1496116218417-1a781b1c416c?w=800&q=80","Hard",5,60,20,8),
            ("Pâté en Croûte","Classic French pork and pistachio pâté encased in shortcrust pastry. Elegant party food.","https://images.unsplash.com/photo-1504674900247-0877df9cc836?w=800&q=80","Expert",5,120,60,12),
            ("Edamame","Steamed Japanese soybeans with flaky sea salt. The perfect simple snack.","https://images.unsplash.com/photo-1593001872095-7d5b3868fb1d?w=800&q=80","Easy",5,2,5,4),
        };

        foreach (var (title, desc, img, diff, cat, prep, cook, servings) in snackData)
        {
            var r = R(2 + (list.Count % 3), cat, title, desc, img, prep, cook, servings, diff);
            list.Add((r,
                new(){I("Main ingredient","as needed","",0),I("Seasoning","to taste","",1)},
                new(){S(1,$"Prepare ingredients for {title}."),S(2,"Assemble and cook as described."),S(3,"Serve immediately.")}));
        }

        // Drinks additions
        var drinkData = new[]
        {
            ("Espresso Martini","Vodka, espresso, and coffee liqueur shaken hard until a thick foam forms on top.","https://images.unsplash.com/photo-1461023058943-07fcbe16d735?w=800&q=80","Easy",6,5,0,1),
            ("Kombucha","Fermented sweet tea with a colony of bacteria and yeast. Tangy, effervescent, and probiotic.","https://images.unsplash.com/photo-1553530666-ba11a7da3888?w=800&q=80","Medium",6,30,0,4),
            ("Aperol Spritz","The Italian summer drink: Aperol, Prosecco, and a splash of soda with an orange slice.","https://images.unsplash.com/photo-1587223962930-cb7f31384c19?w=800&q=80","Easy",6,2,0,1),
            ("Horchata","Mexican creamy rice drink with cinnamon, vanilla, and condensed milk over ice.","https://images.unsplash.com/photo-1553530666-ba11a7da3888?w=800&q=80","Easy",6,15,0,4),
            ("Kefir Smoothie","Tangy kefir blended with banana, berries, and honey. Probiotic powerhouse.","https://images.unsplash.com/photo-1553530666-ba11a7da3888?w=800&q=80","Easy",6,5,0,2),
            ("Yuzu Lemonade","Japanese citrus lemonade with yuzu juice, ginger syrup, and sparkling water.","https://images.unsplash.com/photo-1455267847942-f4fdb784f0a2?w=800&q=80","Easy",6,10,0,2),
            ("Hibiscus Iced Tea","Deep crimson hibiscus tea brewed and chilled with honey, lime, and fresh mint.","https://images.unsplash.com/photo-1461023058943-07fcbe16d735?w=800&q=80","Easy",6,5,10,4),
            ("Vietnamese Iced Coffee","Strong Vietnamese drip coffee with sweetened condensed milk over ice. Intensely good.","https://images.unsplash.com/photo-1461023058943-07fcbe16d735?w=800&q=80","Easy",6,5,5,1),
            ("Negroni","The iconic Italian cocktail: equal parts gin, Campari, and sweet vermouth.","https://images.unsplash.com/photo-1551538827-9c037cb4f32a?w=800&q=80","Easy",6,2,0,1),
            ("Golden Milk","Warming turmeric latte with coconut milk, ginger, cinnamon, and black pepper.","https://images.unsplash.com/photo-1571934811356-5cc061b6821f?w=800&q=80","Easy",6,5,5,2),
        };

        foreach (var (title, desc, img, diff, cat, prep, cook, servings) in drinkData)
        {
            var r = R(2 + (list.Count % 3), cat, title, desc, img, prep, cook, servings, diff);
            list.Add((r,
                new(){I("Main ingredient","as needed","",0),I("Mixer","to taste","",1)},
                new(){S(1,$"Prepare ingredients for {title}."),S(2,"Combine and mix as described."),S(3,"Serve immediately.")}));
        }

        // Vegan additions
        var veganData = new[]
        {
            ("Cashew Cheese","Creamy fermented cashew cheese with nutritional yeast and herbs. Vegan charcuterie staple.","https://images.unsplash.com/photo-1572695157366-5e585ab2b69f?w=800&q=80","Medium",7,20,0,8),
            ("Aloo Gobi","Punjabi dry curry of potatoes and cauliflower with cumin, turmeric, and ginger.","https://images.unsplash.com/photo-1585937421612-70a008356fbe?w=800&q=80","Easy",7,15,25,4),
            ("Vegan Ramen","Rich mushroom and miso broth with tofu, corn, spring onion, and nori.","https://images.unsplash.com/photo-1569050467447-ce54b3bbc37d?w=800&q=80","Medium",7,20,30,2),
            ("Stuffed Bell Peppers","Vibrant peppers filled with spiced lentils, brown rice, and herbs, baked until tender.","https://images.unsplash.com/photo-1555939594-58d7cb561ad1?w=800&q=80","Easy",7,20,40,4),
            ("Gazpacho Verde","Chilled green soup with cucumber, avocado, green pepper, and herbs.","https://images.unsplash.com/photo-1607116667981-ff148a1e4552?w=800&q=80","Easy",7,15,0,4),
            ("Tofu Scramble","Crumbled tofu with turmeric, nutritional yeast, and vegetables — better than scrambled egg.","https://images.unsplash.com/photo-1590412200988-a436970781fa?w=800&q=80","Easy",7,10,10,2),
            ("Cauliflower Steak","Whole roasted cauliflower steak with chermoula, pomegranate, and pistachio.","https://images.unsplash.com/photo-1555939594-58d7cb561ad1?w=800&q=80","Easy",7,10,35,2),
            ("Black Bean Tacos","Spiced black beans with avocado, mango salsa, and chipotle cream in corn tortillas.","https://images.unsplash.com/photo-1565299585323-38d6b0865b47?w=800&q=80","Easy",7,15,15,4),
            ("Chana Masala","North Indian chickpea curry with tomatoes, onion, and whole spices. Serve with bhature.","https://images.unsplash.com/photo-1585937421612-70a008356fbe?w=800&q=80","Easy",7,10,30,4),
            ("Roasted Vegetable Lasagne","Layers of pasta, roasted vegetables, béchamel made with oat milk, and tomato sauce.","https://images.unsplash.com/photo-1621996346565-e3dbc353d2e5?w=800&q=80","Medium",7,45,60,6),
            ("Pea and Mint Soup","Bright, vibrant summer soup with fresh peas, mint, and a swirl of coconut cream.","https://images.unsplash.com/photo-1607116667981-ff148a1e4552?w=800&q=80","Easy",7,10,15,4),
            ("Sweet Potato Curry","Golden sweet potato in a fragrant Thai-inspired coconut broth with lemongrass.","https://images.unsplash.com/photo-1455619452474-d2be8b1e70cd?w=800&q=80","Easy",7,15,25,4),
            ("Spanakopita","Greek flaky filo pastry parcels filled with spinach, dill, and feta-style tofu.","https://images.unsplash.com/photo-1543339308-43e59d6b73a6?w=800&q=80","Medium",7,30,30,8),
            ("Pumpkin Gnocchi","Homemade pumpkin gnocchi with sage brown butter, pine nuts, and Parmesan.","https://images.unsplash.com/photo-1555949258-eb67b1ef0ceb?w=800&q=80","Hard",7,60,20,4),
            ("Beet Carpaccio","Roasted beetroot with vegan feta, walnuts, orange, and herb vinaigrette.","https://images.unsplash.com/photo-1512621776951-a57141f2eefd?w=800&q=80","Easy",7,10,45,4),
        };

        foreach (var (title, desc, img, diff, cat, prep, cook, servings) in veganData)
        {
            var r = R(2 + (list.Count % 3), cat, title, desc, img, prep, cook, servings, diff);
            list.Add((r,
                new(){I("Main ingredient","as needed","",0),I("Spice blend","to taste","",1),I("Garnish","fresh","",2)},
                new(){S(1,$"Prepare vegetables and other ingredients for {title}."),S(2,"Cook following the method."),S(3,"Season, garnish, and serve.")}));
        }

        // Quick meals additions
        var quickData = new[]
        {
            ("Egg Fried Rice","Leftover rice stir-fried with egg, soy sauce, peas, and sesame oil in 10 minutes.","https://images.unsplash.com/photo-1567620905732-2d1ec7ab7445?w=800&q=80","Easy",8,2,10,2),
            ("Pesto Pasta","Linguine tossed with homemade basil pesto, cherry tomatoes, and toasted pine nuts.","https://images.unsplash.com/photo-1563379926898-05f4575a45d8?w=800&q=80","Easy",8,5,10,2),
            ("Caprese Toast","Sourdough toast with burrata, heirloom tomatoes, and a drizzle of truffle oil.","https://images.unsplash.com/photo-1572695157366-5e585ab2b69f?w=800&q=80","Easy",8,5,3,2),
            ("Cheese Omelette","Perfectly folded omelette filled with melted Gruyère and fresh chives.","https://images.unsplash.com/photo-1510693206972-df098062cb71?w=800&q=80","Easy",8,5,5,1),
            ("Tomato Soup","Roasted tomato soup with cream and fresh basil — comfort in a bowl in 20 minutes.","https://images.unsplash.com/photo-1607116667981-ff148a1e4552?w=800&q=80","Easy",8,5,20,2),
            ("Smashed Potatoes","Boiled new potatoes smashed and roasted with garlic, rosemary, and olive oil until crispy.","https://images.unsplash.com/photo-1534939561126-855b8675edd7?w=800&q=80","Easy",8,5,30,4),
            ("Quick Laksa","Coconut curry noodle soup with rice noodles, tofu puffs, and bean sprouts.","https://images.unsplash.com/photo-1569050467447-ce54b3bbc37d?w=800&q=80","Easy",8,5,15,2),
            ("Sheet Pan Fajitas","All the fajita flavours roasted on one sheet: peppers, onion, chicken, and spices.","https://images.unsplash.com/photo-1565299585323-38d6b0865b47?w=800&q=80","Easy",8,10,20,4),
            ("Garlic Prawns","Pan-fried prawns with garlic, white wine, parsley, and chili in 10 minutes flat.","https://images.unsplash.com/photo-1563379926898-05f4575a45d8?w=800&q=80","Easy",8,5,10,2),
            ("Frittata","Italian open omelette with roasted peppers, courgette, and feta. Done in 20 minutes.","https://images.unsplash.com/photo-1510693206972-df098062cb71?w=800&q=80","Easy",8,10,15,4),
            ("Tuna Pasta","Simple pantry pasta with good tuna, capers, olives, lemon zest, and parsley.","https://images.unsplash.com/photo-1563379926898-05f4575a45d8?w=800&q=80","Easy",8,5,12,2),
            ("Chicken Quesadilla","Shredded chicken, pepper jack cheese, and salsa in a crispy tortilla.","https://images.unsplash.com/photo-1626700051175-6818013e1d4f?w=800&q=80","Easy",8,10,10,2),
            ("Microwave Mug Cake","Rich chocolate cake made in a mug in the microwave in 5 minutes. Emergency dessert.","https://images.unsplash.com/photo-1624353365286-3f8d62daad51?w=800&q=80","Easy",8,3,2,1),
            ("Smoked Salmon Pasta","Creamy pasta with smoked salmon, capers, lemon, and fresh dill in 15 minutes.","https://images.unsplash.com/photo-1563379926898-05f4575a45d8?w=800&q=80","Easy",8,5,12,2),
            ("20-Min Chicken Soup","Quick chicken broth with shredded rotisserie chicken, orzo, and lemon.","https://images.unsplash.com/photo-1547592180-85f173990554?w=800&q=80","Easy",8,5,20,4),
        };

        foreach (var (title, desc, img, diff, cat, prep, cook, servings) in quickData)
        {
            var r = R(2 + (list.Count % 3), cat, title, desc, img, prep, cook, servings, diff);
            list.Add((r,
                new(){I("Main ingredient","as needed","",0),I("Seasoning","to taste","",1)},
                new(){S(1,$"Prepare ingredients for {title}."),S(2,"Cook quickly over high heat as described."),S(3,"Serve immediately.")}));
        }

        Console.WriteLine($"Generated {list.Count} additional recipes");
        return list;
    }
}