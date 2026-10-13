using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QBurger.Shared.Constants;
using QBurger.Core.Models;

namespace QBurger.Infrastructure.Data
{
    // Seeds the real Q Burger menu (from the client's Instagram/menu screenshots)
    // so the site has actual data to render instead of empty tables.
    public static class SeedData
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            // Guard: only seed once. If categories already exist, skip the bulk seed —
            // but still run the image backfill below, which is idempotent and fixes
            // databases that were seeded before the artwork was wired up.
            if (context.Categories.Any())
            {
                await BackfillImagesAsync(context);
                return;
            }

            // 1. Branches (real locations)
            var branch1 = new Branch
            {
                Name = "Q Burger - New Cairo",
                Address = "Gamal Abd El Nasser, Qesm 1st New Cairo, Cairo",
                WhatsAppNumber = "+20 11 18309995",
                IsActive = true,
                AcceptsDelivery = true,
                AcceptsPickup = true
            };

            var branch2 = new Branch
            {
                Name = "Q Burger - Heliopolis",
                Address = "110 El Sayed El Merghany Street, Qesm Heliopolis, Cairo",
                WhatsAppNumber = "+20 11 18309995",
                IsActive = true,
                AcceptsDelivery = true,
                AcceptsPickup = true
            };

            var branch3 = new Branch
            {
                Name = "Q Burger - El Shorouk",
                Address = "El-Shorouk, Cairo",
                WhatsAppNumber = "+20 11 18309995",
                IsActive = true,
                AcceptsDelivery = true,
                AcceptsPickup = true
            };

            context.Branches.AddRange(branch1, branch2, branch3);

            // 2. Categories (order matches the site's real section order)
            var beefCategory = new Category { Name = "Beef Sandwiches", Slug = "beef-sandwiches", DisplayOrder = 1 };
            var chickenCategory = new Category { Name = "Chicken Sandwiches", Slug = "chicken-sandwiches", DisplayOrder = 2 };
            var mealsCategory = new Category { Name = "Meals", Slug = "meals", DisplayOrder = 3 };
            var kidsCategory = new Category { Name = "Kids Meal", Slug = "kids-meal", DisplayOrder = 4 };
            var sidesCategory = new Category { Name = "Side Items", Slug = "side-items", DisplayOrder = 5 };
            var drinksCategory = new Category { Name = "Drinks", Slug = "drinks", DisplayOrder = 6 };

            context.Categories.AddRange(
                beefCategory, chickenCategory, mealsCategory, kidsCategory, sidesCategory, drinksCategory);

            // 3. Products - real menu data, (name, description, price, offerPrice or null)
            var beefProducts = new (string Name, string Desc, decimal Price, decimal? OfferPrice)[]
            {
                ("Classic Burger", "Cheddar cheese, lettuce, onion, tomato, pickles, mayonnaise, ketchup, fries", 170m, 136m),
                ("Pastrami Kiri", "Kiri cheese, pastrami, onion, tomato, mayonnaise, fries", 190m, 152m),
                ("Bashmelo Beef", "Beef burger, tomato, bashmel sauce, lettuce, with fries", 180m, 144m),
                ("Big Tasty", "Cheddar cheese, lettuce, onion, tomato, big tasty sauce, fries", 180m, 144m),
                ("World End Beef", "Mozzarella sticks, beef bacon, cheddar cheese, lettuce, onion, tomatoes, pickles, mayonnaise and thousand island sauce", 200m, null),
                ("Rings Burger", "Cheddar cheese, lettuce, onion rings, pickles, mayonnaise sauce, mustard sauce, fries", 180m, null),
                ("Mushroom Burger", "Cheddar cheese, lettuce, onion, jalapeno, mayonnaise, barbecue, portobello mushroom, fries", 190m, 152m),
                ("Sweet Onion Burger", "Cheddar cheese, lettuce, caramelized onion, tomato, barbecue sauce, thousand island sauce, fries", 180m, null),
                ("Flat Burger", "Flat burger with cheddar cheese sauce", 97m, null),
            };

            var chickenProducts = new (string Name, string Desc, decimal Price, decimal? OfferPrice)[]
            {
                ("Chicken Zinger", "Thousand Island Sauce, Tiger Sauce, Cheddar Cheese, Lettuce, Tomato, Pickles", 165m, null),
                ("Chicken Ranch", "Turkey, cheddar cheese, lettuce, tomato, ranch sauce", 180m, 144m),
                ("Classic Chicken", "Cheddar cheese, lettuce, tomato, pickles, mayonnaise, ketchup", 160m, 128m),
                ("World End Chicken", "Mozzarella sticks, turkey, cheddar cheese, lettuce, tomato, pickles, mayonnaise, thousand island sauce", 200m, 160m),
                ("Flat Chicken", "Flat chicken with cheddar cheese sauce", 97m, null),
                ("Bashmelo Chicken", "Chicken, tomato, bashmel sauce, lettuce, with fries", 170m, null),
            };

            var mealProducts = new (string Name, string Desc, decimal Price, decimal? OfferPrice)[]
            {
                ("Duetto Combo", "Your choice of 2 single sandwiches and 2 fries, 2 V Cola", 380m, null),
                ("Chicken Strips Meal", "4 Chicken Strips, Fries, Coleslaw Salad, Special Rice, Cola", 215m, null),
            };

            var kidsProducts = new (string Name, string Desc, decimal Price, decimal? OfferPrice)[]
            {
                ("Chicken Nuggets", "Chicken Nuggets with fries & juice", 165m, null),
            };

            var sideProducts = new (string Name, string Desc, decimal Price, decimal? OfferPrice)[]
            {
                ("Chicken Rizo", "Flavorful chicken rizo topping with a mix of spices for an irresistible protein-packed boost.", 95m, 76m),
                ("French Fries", "Golden fries", 40m, null),
                ("Cheddar Cheese Fries", "Fries with cheddar cheese sauce", 60m, null),
                ("Jalapeno Cheese Fries", "Spicy cheese fries with jalapeno", 54m, null),
                ("Mozzarella Sticks", "Mozzarella sticks side item", 30m, null),
            };

            var drinkProducts = new (string Name, string Desc, decimal Price, decimal? OfferPrice)[]
            {
                ("V Cola", "Refreshing, fizzy V cola beverage for the perfect balance of sweetness and refreshment.", 25m, null),
            };

            var allBeef = AddProducts(context, beefCategory, beefProducts);
            var allChicken = AddProducts(context, chickenCategory, chickenProducts);
            AddProducts(context, mealsCategory, mealProducts);
            AddProducts(context, kidsCategory, kidsProducts);
            AddProducts(context, sidesCategory, sideProducts);
            AddProducts(context, drinksCategory, drinkProducts);

            // 4. Extras (real add-on sauces/toppings from the Extras section)
            var extrasData = new (string Name, string Desc, decimal Price)[]
            {
                ("Cheddar Cheese Sauce", "Rich, creamy cheddar cheese sauce that enhances any dish with indulgent flavor.", 35m),
                ("Jalapeno", "Spicy, tangy jalapeno slices add a fiery kick to your meal.", 23m),
                ("Sweet Chili", "Sweet chili sauce", 30m),
                ("Ranch", "Cool and creamy ranch dressing to complement or dip your favorite sides.", 35m),
                ("Onion Rings", "Crispy, golden-fried onion rings with a perfectly seasoned crunch in every bite.", 30m),
                ("Ketchup", "Ketchup sauce", 30m),
                ("BBQ", "Smoky Barbecue", 30m),
                ("Mustard", "Mustard sauce", 30m),
                ("Mayonnaise", "Mayonnaise sauce", 30m),
            };

            var extras = extrasData.Select(e => new Extra
            {
                Name = e.Name,
                Description = e.Desc,
                Price = e.Price,
                ImageUrl = ExtraImageFiles.TryGetValue(e.Name, out var extraImage)
                    ? $"/uploads/{extraImage}"
                    : null,
                IsAvailable = true
            }).ToList();
            context.Extras.AddRange(extras);

            // 5. Link every extra to every sandwich (beef + chicken) - customers can
            // add any sauce/topping to any sandwich, matching how the real menu works.
            foreach (var product in allBeef.Concat(allChicken))
            {
                foreach (var extra in extras)
                {
                    context.ProductExtras.Add(new ProductExtra { Product = product, Extra = extra });
                }
            }

            await context.SaveChangesAsync();
        }

        // Menu photos that ship with the repo in wwwroot/uploads. Without these rows the
        // products seed with no ProductImage and the site falls back to the burger emoji.
        //
        // Spelled out rather than derived from the product name: the files are served
        // straight off disk, and Linux (the container host) is case-sensitive, so
        // "Bashmelo-Beef.png" would 404 even though it works on Windows.
        private static readonly Dictionary<string, string> ProductImageFiles = new()
        {
            ["Classic Burger"] = "Classic-Burger.png",
            ["Pastrami Kiri"] = "Pastrami-Kiri.png",
            ["Bashmelo Beef"] = "Bashmelo-beef.png",
            ["Big Tasty"] = "Big-Tasty.png",
            ["World End Beef"] = "World-End-Beef.png",
            ["Rings Burger"] = "Rings-Burger.png",
            ["Mushroom Burger"] = "Mushroom-Burger.png",
            ["Sweet Onion Burger"] = "Sweet-Onion-Burger.png",
            ["Flat Burger"] = "Flat-Burger.png",

            ["Chicken Zinger"] = "Chicken-Zinger.png",
            ["Chicken Ranch"] = "Chicken-Ranch.png",
            ["Classic Chicken"] = "Classic-Chicken.png",
            ["World End Chicken"] = "World-End-Chicken.png",
            ["Flat Chicken"] = "Flat-Chicken.png",
            ["Bashmelo Chicken"] = "Bashmelo-chicken.png",

            ["Duetto Combo"] = "Duetto-Combo.png",
            ["Chicken Strips Meal"] = "Chicken-Strips-Meal.png",
            ["Chicken Nuggets"] = "Chicken-Nuggets.png",

            ["Chicken Rizo"] = "Chicken-Rizo.png",
            ["French Fries"] = "French-Fries.png",
            ["Cheddar Cheese Fries"] = "Cheddar-Cheese-Fries.png",
            ["Jalapeno Cheese Fries"] = "Jalapeno-Cheese-Fries.png",
            ["Mozzarella Sticks"] = "Mozzarella-Sticks.png",

            ["V Cola"] = "V-Cola.png"
        };

        // Drives the "الأكتر مبيعًا" row on the home page, which is hidden entirely when
        // nothing is flagged. Four entries fill exactly one row of the row-cols-md-4 grid.
        private static readonly HashSet<string> BestSellerNames = new()
        {
            "Classic Burger",
            "Chicken Zinger",
            "Big Tasty",
            "World End Beef"
        };

        // Onion Rings and Sweet Chili have no artwork in the repo yet, so they are
        // deliberately absent and render without an image.
        private static readonly Dictionary<string, string> ExtraImageFiles = new()
        {
            ["Cheddar Cheese Sauce"] = "Cheddar-Cheese-Sauce.png",
            ["Jalapeno"] = "Jalapeno.png",
            ["Ranch"] = "Ranch.png",
            ["Ketchup"] = "Ketchup.png",
            ["BBQ"] = "BBQ.png",
            ["Mustard"] = "Mustard.png",
            ["Mayonnaise"] = "Mayonnaise.png"
        };

        /// <summary>
        /// Attaches the bundled menu photos to any product or extra that has none.
        /// Idempotent: products that already carry an image are left alone, so this is
        /// safe on every startup and never overwrites an admin's uploaded artwork.
        /// </summary>
        private static async Task BackfillImagesAsync(ApplicationDbContext context)
        {
            var changed = false;

            var productsWithoutImage = await context.Products
                .Include(p => p.Images)
                .Where(p => !p.Images.Any())
                .ToListAsync();

            foreach (var product in productsWithoutImage)
            {
                if (!ProductImageFiles.TryGetValue(product.Name, out var file))
                    continue;

                product.Images.Add(new ProductImage
                {
                    Url = $"/uploads/{file}",
                    IsPrimary = true
                });
                changed = true;
            }

            // Only seed the best-seller flags when *nothing* is flagged, i.e. the site has
            // never had them configured. Re-applying unconditionally would silently undo
            // an admin un-flagging a product on every restart.
            if (!await context.Products.AnyAsync(p => p.IsBestSeller))
            {
                var defaults = await context.Products
                    .Where(p => BestSellerNames.Contains(p.Name))
                    .ToListAsync();

                foreach (var product in defaults)
                {
                    product.IsBestSeller = true;
                    changed = true;
                }
            }

            var extrasWithoutImage = await context.Extras
                .Where(e => e.ImageUrl == null)
                .ToListAsync();

            foreach (var extra in extrasWithoutImage)
            {
                if (!ExtraImageFiles.TryGetValue(extra.Name, out var file))
                    continue;

                extra.ImageUrl = $"/uploads/{file}";
                changed = true;
            }

            if (changed)
                await context.SaveChangesAsync();
        }

        private static List<Product> AddProducts(
            ApplicationDbContext context,
            Category category,
            (string Name, string Desc, decimal Price, decimal? OfferPrice)[] items)
        {
            var products = new List<Product>();

            foreach (var item in items)
            {
                var product = new Product
                {
                    Name = item.Name,
                    Description = item.Desc,
                    Price = item.Price,
                    Category = category,
                    IsAvailable = true,
                    IsBestSeller = BestSellerNames.Contains(item.Name)
                };

                if (ProductImageFiles.TryGetValue(item.Name, out var imageFile))
                {
                    product.Images.Add(new ProductImage
                    {
                        Url = $"/uploads/{imageFile}",
                        IsPrimary = true
                    });
                }

                if (item.OfferPrice.HasValue)
                {
                    product.Offers.Add(new Offer
                    {
                        DiscountedPrice = item.OfferPrice.Value,
                        StartDate = DateTime.UtcNow.AddDays(-1),
                        IsActive = true
                    });
                }

                context.Products.Add(product);
                products.Add(product);
            }

            return products;
        }




        // Add these usings at the top of the file:
        // using Microsoft.AspNetCore.Identity;
        // using QBurger.Core.Constants;

        public static async Task SeedRolesAndAdminAsync(
            RoleManager<IdentityRole> roleManager,
            UserManager<ApplicationUser> userManager,
            string? adminEmail,
            string? adminPassword,
            ILogger logger,
            bool resetPassword = false)
        {
            // 1) الأدوار
            foreach (var roleName in new[] { Roles.SuperAdmin, Roles.BranchManager, Roles.Cashier })
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                    await roleManager.CreateAsync(new IdentityRole(roleName));
            }

            var hasConfiguredAdmin =
                !string.IsNullOrWhiteSpace(adminEmail) && !string.IsNullOrWhiteSpace(adminPassword);

            // 2) إنهاء الحساب القديم المعروف (لو لسه بالباسورد القديم)
            const string legacyEmail = "admin@qburger.com";
            const string legacyPassword = "Admin@123";

            var legacy = await userManager.FindByEmailAsync(legacyEmail);
            if (legacy != null && await userManager.CheckPasswordAsync(legacy, legacyPassword))
            {
                if (!hasConfiguredAdmin)
                {
                    // Previously this only logged and left a SuperAdmin account live on a
                    // password that is in the source history. Logging is not a control:
                    // disable the account and let the operator configure AdminSeed.
                    await userManager.RemoveFromRoleAsync(legacy, Roles.SuperAdmin);
                    await userManager.SetLockoutEnabledAsync(legacy, true);
                    await userManager.SetLockoutEndDateAsync(legacy, DateTimeOffset.MaxValue);

                    logger.LogCritical(
                        "الحساب admin@qburger.com كان لسه بالباسورد المعروف — تم سحب صلاحياته وقفله. " +
                        "ضبّط AdminSeed:Email و AdminSeed:Password عشان يتعمل أدمن جديد.");
                }
                else if (string.Equals(adminEmail, legacyEmail, StringComparison.OrdinalIgnoreCase))
                {
                    // نفس الإيميل: غيّر الباسورد للجديد
                    var token = await userManager.GeneratePasswordResetTokenAsync(legacy);
                    var reset = await userManager.ResetPasswordAsync(legacy, token, adminPassword!);
                    if (reset.Succeeded)
                        logger.LogWarning("تم تغيير باسورد الأدمن القديم للباسورد الجديد من الإعدادات.");
                    else
                        logger.LogError("فشل تغيير باسورد الأدمن: {Errors}", string.Join(", ", reset.Errors.Select(e => e.Code)));
                }
                else
                {
                    // إيميل مختلف: شيل صلاحية الأدمن واقفل الحساب (مش بنحذفه عشان له أوردرات)
                    await userManager.RemoveFromRoleAsync(legacy, Roles.SuperAdmin);
                    await userManager.SetLockoutEnabledAsync(legacy, true);
                    await userManager.SetLockoutEndDateAsync(legacy, DateTimeOffset.MaxValue);
                    logger.LogWarning("تم سحب صلاحية الأدمن من الحساب القديم وقفله.");
                }
            }

            // 3) الأدمن الحقيقي من الإعدادات
            if (!hasConfiguredAdmin)
            {
                logger.LogWarning("AdminSeed مش مضبوط — مفيش حساب أدمن جديد اتعمل.");
                return;
            }

            var admin = await userManager.FindByEmailAsync(adminEmail!);
            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    FullName = "Q Burger Admin"
                };

                var created = await userManager.CreateAsync(admin, adminPassword!);
                if (!created.Succeeded)
                {
                    logger.LogError("فشل إنشاء الأدمن: {Errors}", string.Join(", ", created.Errors.Select(e => e.Code)));
                    return;
                }
            }
            else if (resetPassword)
            {
                var token = await userManager.GeneratePasswordResetTokenAsync(admin);
                var reset = await userManager.ResetPasswordAsync(admin, token, adminPassword!);
                if (reset.Succeeded)
                    logger.LogWarning("تم تعيين باسورد الأدمن من الإعدادات.");
                else
                    logger.LogError("فشل تعيين الباسورد: {Errors}", string.Join(", ", reset.Errors.Select(e => e.Code)));
            }
            if (!await userManager.IsInRoleAsync(admin, Roles.SuperAdmin))
                await userManager.AddToRoleAsync(admin, Roles.SuperAdmin);
        }








    }
}