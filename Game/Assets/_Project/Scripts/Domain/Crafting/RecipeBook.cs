using System;
using System.Collections.Generic;
using Minecraft.Domain.Contracts;

namespace Minecraft.Domain.Crafting
{
    /// <summary>
    /// Sách công thức chế tạo lưu trữ và cung cấp toàn bộ các công thức hợp lệ trong trò chơi.
    /// <para>
    /// <b>Nguyên lý OOP &amp; Kiến trúc áp dụng (dùng khi vấn đáp):</b>
    /// <list type="bullet">
    ///   <item><b>Quan hệ Kết tập (Aggregation - Tiêu chí 6):</b> <c>RecipeBook ◇ Recipe</c> — Sách công thức lưu trữ danh sách các công thức chế tạo, có thể thêm bớt công thức linh hoạt.</item>
    ///   <item><b>Dễ mở rộng (Open/Closed Principle - Tiêu chí 12):</b> Cho phép đăng ký thêm các công thức chế tạo mới (ví dụ: công cụ sắt, đuốc) mà không phải sửa logic xử lý túi đồ.</item>
    /// </list>
    /// </para>
    /// </summary>
    public sealed class RecipeBook
    {
        private readonly List<Recipe> _recipes = new List<Recipe>();
        private readonly List<ShapedRecipe> _shapedRecipes = new List<ShapedRecipe>();

        /// <summary>Danh sách chỉ đọc các công thức hiện có trong sách.</summary>
        public IReadOnlyList<Recipe> Recipes => _recipes;

        /// <summary>Danh sách chỉ đọc các công thức theo hình dạng (2×2 / 3×3).</summary>
        public IReadOnlyList<ShapedRecipe> ShapedRecipes => _shapedRecipes;

        /// <summary>
        /// Thêm một công thức chế tạo mới vào sách.
        /// </summary>
        public void AddRecipe(Recipe recipe)
        {
            if (recipe == null)
            {
                throw new ArgumentNullException(nameof(recipe));
            }

            _recipes.Add(recipe);
        }

        /// <summary>
        /// Thêm một công thức theo hình dạng (2×2 hoặc 3×3) vào sách.
        /// </summary>
        public void AddShapedRecipe(ShapedRecipe recipe)
        {
            if (recipe == null)
            {
                throw new ArgumentNullException(nameof(recipe));
            }

            _shapedRecipes.Add(recipe);
        }

        /// <summary>
        /// Tìm công thức theo hình dạng đầu tiên khớp với lưới chế tạo.
        /// </summary>
        public ShapedRecipe FindMatchingShaped(CraftingGrid grid)
        {
            if (grid == null)
            {
                return null;
            }

            for (int i = 0; i < _shapedRecipes.Count; i++)
            {
                if (_shapedRecipes[i].Matches(grid))
                {
                    return _shapedRecipes[i];
                }
            }

            return null;
        }

        /// <summary>
        /// Khởi tạo sách công thức mặc định chứa 5 công thức cốt lõi của trò chơi.
        /// </summary>
        public static RecipeBook CreateDefault()
        {
            RecipeBook book = new RecipeBook();

            // 1. Chế tạo Ván gỗ: 1 Wood Log -> 4 Wood Planks
            book.AddRecipe(new Recipe(
                recipeId: "planks_from_wood",
                ingredients: new[] { new RecipeIngredient(ItemId.Wood, 1) },
                outputItemId: ItemId.Planks,
                outputCount: 4
            ));

            // 2. Chế tạo Bàn chế tạo: 4 Wood Planks -> 1 Crafting Table
            book.AddRecipe(new Recipe(
                recipeId: "crafting_table_from_planks",
                ingredients: new[] { new RecipeIngredient(ItemId.Planks, 4) },
                outputItemId: ItemId.CraftingTable,
                outputCount: 1
            ));

            // 3. Chế tạo Cúp gỗ: 3 Wood Planks + 2 Wood -> 1 Wooden Pickaxe
            book.AddRecipe(new Recipe(
                recipeId: "wooden_pickaxe",
                ingredients: new[]
                {
                    new RecipeIngredient(ItemId.Planks, 3),
                    new RecipeIngredient(ItemId.Wood, 2)
                },
                outputItemId: ItemId.WoodenPickaxe,
                outputCount: 1
            ));

            // 4. Chế tạo Kiếm gỗ: 2 Wood Planks + 1 Wood -> 1 Wooden Sword
            book.AddRecipe(new Recipe(
                recipeId: "wooden_sword",
                ingredients: new[]
                {
                    new RecipeIngredient(ItemId.Planks, 2),
                    new RecipeIngredient(ItemId.Wood, 1)
                },
                outputItemId: ItemId.WoodenSword,
                outputCount: 1
            ));

            // 5. Chế tạo Cúp đá: 3 Cobblestone + 2 Wood -> 1 Stone Pickaxe
            book.AddRecipe(new Recipe(
                recipeId: "stone_pickaxe",
                ingredients: new[]
                {
                    new RecipeIngredient(ItemId.Cobblestone, 3),
                    new RecipeIngredient(ItemId.Wood, 2)
                },
                outputItemId: ItemId.StonePickaxe,
                outputCount: 1
            ));

            // 6. Chế tạo Kính (Glass): 2 Sand -> 2 Glass
            book.AddRecipe(new Recipe(
                recipeId: "glass_from_sand",
                ingredients: new[] { new RecipeIngredient(ItemId.Sand, 2) },
                outputItemId: ItemId.Glass,
                outputCount: 2
            ));

            // 7. Chế tạo Gạch (Bricks): 2 Dirt + 1 Cobblestone -> 4 Bricks
            book.AddRecipe(new Recipe(
                recipeId: "bricks_from_dirt",
                ingredients: new[]
                {
                    new RecipeIngredient(ItemId.Dirt, 2),
                    new RecipeIngredient(ItemId.Cobblestone, 1)
                },
                outputItemId: ItemId.Bricks,
                outputCount: 4
            ));

            // 8. Chế tạo Tủ sách (Bookshelf): 4 Planks + 1 Wood -> 2 Bookshelf
            book.AddRecipe(new Recipe(
                recipeId: "bookshelf",
                ingredients: new[]
                {
                    new RecipeIngredient(ItemId.Planks, 4),
                    new RecipeIngredient(ItemId.Wood, 1)
                },
                outputItemId: ItemId.Bookshelf,
                outputCount: 2
            ));

            // 9. Chế tạo Đá phát sáng (Glowstone): 2 Cobblestone + 1 CoalOre -> 2 Glowstone
            book.AddRecipe(new Recipe(
                recipeId: "glowstone",
                ingredients: new[]
                {
                    new RecipeIngredient(ItemId.Cobblestone, 2),
                    new RecipeIngredient(ItemId.CoalOre, 1)
                },
                outputItemId: ItemId.Glowstone,
                outputCount: 2
            ));

            // 10. Chế tạo Cúp Kim cương: 3 DiamondOre + 2 Wood -> 1 Diamond Pickaxe
            book.AddRecipe(new Recipe(
                recipeId: "diamond_pickaxe",
                ingredients: new[]
                {
                    new RecipeIngredient(ItemId.DiamondOre, 3),
                    new RecipeIngredient(ItemId.Wood, 2)
                },
                outputItemId: ItemId.DiamondPickaxe,
                outputCount: 1
            ));

            // 11. Luyện Thỏi sắt: 1 IronOre + 1 CoalOre -> 1 Iron Ingot
            book.AddRecipe(new Recipe(
                recipeId: "iron_ingot_from_ore",
                ingredients: new[]
                {
                    new RecipeIngredient(ItemId.IronOre, 1),
                    new RecipeIngredient(ItemId.CoalOre, 1)
                },
                outputItemId: ItemId.IronIngot,
                outputCount: 1
            ));

            // 12. Chế tạo Que gỗ: 2 Planks -> 4 Stick
            book.AddRecipe(new Recipe(
                recipeId: "stick_from_planks",
                ingredients: new[] { new RecipeIngredient(ItemId.Planks, 2) },
                outputItemId: ItemId.Stick,
                outputCount: 4
            ));

            // 13. Chế tạo Cúp sắt: 3 IronIngot + 2 Stick -> 1 Iron Pickaxe
            book.AddRecipe(new Recipe(
                recipeId: "iron_pickaxe",
                ingredients: new[]
                {
                    new RecipeIngredient(ItemId.IronIngot, 3),
                    new RecipeIngredient(ItemId.Stick, 2)
                },
                outputItemId: ItemId.IronPickaxe,
                outputCount: 1
            ));

            // --- Công thức theo hình dạng (Shaped Recipes) cho lưới 2×2 (Túi đồ) & 3×3 (Bàn chế tạo) ---
            ItemId _ = ItemId.None;

            // Vừa lưới 2×2 (và 3×3)
            book.AddShapedRecipe(new ShapedRecipe("shaped_planks", 1, 1, new[]
            {
                ItemId.Wood
            }, ItemId.Planks, 4));

            book.AddShapedRecipe(new ShapedRecipe("shaped_sticks", 1, 2, new[]
            {
                ItemId.Planks,
                ItemId.Planks
            }, ItemId.Stick, 4));

            book.AddShapedRecipe(new ShapedRecipe("shaped_crafting_table", 2, 2, new[]
            {
                ItemId.Planks, ItemId.Planks,
                ItemId.Planks, ItemId.Planks
            }, ItemId.CraftingTable, 1));

            book.AddShapedRecipe(new ShapedRecipe("shaped_glass", 1, 2, new[]
            {
                ItemId.Sand,
                ItemId.Sand
            }, ItemId.Glass, 2));

            book.AddShapedRecipe(new ShapedRecipe("shaped_iron_ingot", 2, 1, new[]
            {
                ItemId.IronOre, ItemId.CoalOre
            }, ItemId.IronIngot, 1));

            book.AddShapedRecipe(new ShapedRecipe("shaped_bricks", 2, 2, new[]
            {
                ItemId.Dirt, ItemId.Dirt,
                ItemId.Cobblestone, ItemId.Cobblestone
            }, ItemId.Bricks, 4));

            book.AddShapedRecipe(new ShapedRecipe("shaped_glowstone", 2, 2, new[]
            {
                ItemId.Cobblestone, ItemId.Cobblestone,
                ItemId.CoalOre, _
            }, ItemId.Glowstone, 2));

            // Bắt buộc lưới 3×3 (Bàn chế tạo)
            book.AddShapedRecipe(new ShapedRecipe("shaped_wooden_pickaxe", 3, 3, new[]
            {
                ItemId.Planks, ItemId.Planks, ItemId.Planks,
                _, ItemId.Stick, _,
                _, ItemId.Stick, _
            }, ItemId.WoodenPickaxe, 1));

            book.AddShapedRecipe(new ShapedRecipe("shaped_stone_pickaxe", 3, 3, new[]
            {
                ItemId.Cobblestone, ItemId.Cobblestone, ItemId.Cobblestone,
                _, ItemId.Stick, _,
                _, ItemId.Stick, _
            }, ItemId.StonePickaxe, 1));

            book.AddShapedRecipe(new ShapedRecipe("shaped_iron_pickaxe", 3, 3, new[]
            {
                ItemId.IronIngot, ItemId.IronIngot, ItemId.IronIngot,
                _, ItemId.Stick, _,
                _, ItemId.Stick, _
            }, ItemId.IronPickaxe, 1));

            book.AddShapedRecipe(new ShapedRecipe("shaped_diamond_pickaxe", 3, 3, new[]
            {
                ItemId.DiamondOre, ItemId.DiamondOre, ItemId.DiamondOre,
                _, ItemId.Stick, _,
                _, ItemId.Stick, _
            }, ItemId.DiamondPickaxe, 1));

            book.AddShapedRecipe(new ShapedRecipe("shaped_wooden_sword", 1, 3, new[]
            {
                ItemId.Planks,
                ItemId.Planks,
                ItemId.Stick
            }, ItemId.WoodenSword, 1));

            book.AddShapedRecipe(new ShapedRecipe("shaped_wooden_axe", 2, 3, new[]
            {
                ItemId.Planks, ItemId.Planks,
                ItemId.Planks, ItemId.Stick,
                _, ItemId.Stick
            }, ItemId.WoodenAxe, 1));

            book.AddShapedRecipe(new ShapedRecipe("shaped_bookshelf", 3, 3, new[]
            {
                ItemId.Planks, ItemId.Planks, ItemId.Planks,
                ItemId.Wood, ItemId.Wood, ItemId.Wood,
                ItemId.Planks, ItemId.Planks, ItemId.Planks
            }, ItemId.Bookshelf, 2));

            return book;
        }
    }
}

