using Microsoft.EntityFrameworkCore;
using My_Resturant.Context;
using My_Resturant.DTOs.Ingredieants;
using My_Resturant.DTOs.Item;
using My_Resturant.DTOs.ItemIngrediantDTOs;
using My_Resturant.Entities;
using My_Resturant.Helper;
using My_Resturant.Interfaces;
using System.Linq;

namespace My_Resturant.Implementations
{
    public class ItemServices:IItemServices
    {
        private readonly RestDbContext _context;
        private readonly SaveImages _saveImages;
        public ItemServices(RestDbContext constext, SaveImages saveImages)
        {
            _context = constext;
            _saveImages = saveImages;
        }
        public async Task<List<GetItemDTOs>> GetAllItems()
        {
            var items = await _context.Items
                .Include(i => i.itemIngrediantDetails)
                    .ThenInclude(ii => ii.Ingrediant)
                .ToListAsync();

            if (!items.Any())
            {
                throw new Exception("There are no items.");
            }

            var categoryIds = items
                .Where(i => i.categoryId != null)
                .Select(i => i.categoryId.Value)
                .Distinct()
                .ToList();

            var categoryTable = await _context.Categories
                .Where(c => categoryIds.Contains(c.id))
                .ToListAsync();

            var lookupIds = categoryTable
                .Select(c => c.name)
                .Distinct()
                .ToList();

            var lookupItems = await _context.LookupItems
                .Where(li => lookupIds.Contains(li.id))
                .ToDictionaryAsync(li => li.id, li => li.name);

            var response = items.Select(item =>
            {
                string? categoryName = null;

                var category = categoryTable
                    .FirstOrDefault(c => c.id == item.categoryId);

                if (category != null &&
                    lookupItems.ContainsKey(category.name??0))
                {
                    categoryName = lookupItems[category.name ?? 0];
                }

                return new GetItemDTOs
                {
                    id = item.id,
                    name = item.name,
                    description = item.description,
                    price = item.price,
                    category = categoryName,
                    image = item.image,
                    stock = item.stock,
                    isActive = item.isActive,
                    creationDate = item.creationDate,
                    modificationDate = item.modificationDate,

                    ingrediants = item.itemIngrediantDetails.Select(ii => new GetItemIngrediantDTOs
                    {
                        ingrediantId = ii.Ingrediant.id,
                        ingrediantName = ii.Ingrediant.name,
                        requiredQuanttiy = ii.quantityRequired,
                        availableQuantity = ii.Ingrediant.availableQuantity,
                        expiryDate = ii.Ingrediant.expiryDate
                    }).ToList()
                };
            }).ToList();

            foreach (var item in response)
            {
                if (item.ingrediants.Any(i =>
                    i.availableQuantity <= 0 ||
                    i.expiryDate <= DateTime.Now))
                {
                    item.isActive = false;
                }
            }

            return response;
        }
        public async Task<GetItemDTOs> GetItem(int id)
        {
            var item = await _context.Items
                .Include(i => i.itemIngrediantDetails)
                    .ThenInclude(ii => ii.Ingrediant)
                .FirstOrDefaultAsync(i => i.id == id);

            if (item == null)
            {
                throw new Exception($"Item with ID {id} not found.");
            }

            var categoryName = await _context.LookupItems
                .Where(li => li.id == item.categoryId)
                .Select(li => li.name)
                .FirstOrDefaultAsync();

            var response = new GetItemDTOs
            {
                id = item.id,
                name = item.name,
                description = item.description,
                price = item.price,
                category = categoryName,
                image = item.image,
                stock = item.stock,
                isActive = item.isActive,
                creationDate = item.creationDate,
                modificationDate = item.modificationDate,
                ingrediants = item.itemIngrediantDetails.Select(ii => new GetItemIngrediantDTOs
                {
                    ingrediantId = ii.Ingrediant.id,
                    ingrediantName = ii.Ingrediant.name,
                    requiredQuanttiy = ii.quantityRequired,
                    availableQuantity = ii.Ingrediant.availableQuantity,
                    expiryDate = ii.Ingrediant.expiryDate
                }).ToList()
            };

            return response;
        }
        public async Task DeleteItem(int id)
        {
            var response = await _context.Items
                .FirstOrDefaultAsync(item => item.id == id);

            if (response == null)
            {
                throw new Exception($"Unable to delete item {id}");
            }

            var ingrediantRelations = await _context.Set<IngrediantItem>()
                .Where(ii => ii.ItemId == id)
                .ToListAsync();

            _context.RemoveRange(ingrediantRelations);
            _context.Items.Remove(response);

            await _context.SaveChangesAsync();
        }

        public async Task<string> UpdateItem(int id, UpdateItemDTOs item, IFormFile? image)
        {
            int changed = 0;

            var myItem = await _context.Items
                .Include(i => i.itemIngrediantDetails)
                .SingleOrDefaultAsync(i => i.id == id);

            if (myItem == null)
            {
                throw new Exception($"Couldn't find any item with id: {id}");
            }

            if (!string.IsNullOrWhiteSpace(item.category))
            {
                var category = await _context.LookupItems
                    .FirstOrDefaultAsync(li => li.name == item.category);

                if (category == null)
                    throw new Exception("Invalid category.");

                myItem.categoryId = category.id;
                changed++;
            }

            if (!string.IsNullOrWhiteSpace(item.name))
            {
                myItem.name = item.name;
                changed++;
            }

            if (!string.IsNullOrWhiteSpace(item.description))
            {
                myItem.description = item.description;
                changed++;
            }

            if (item.stock != null)
            {
                myItem.stock = item.stock.Value;
                changed++;
            }

            if (item.price != null)
            {
                myItem.price = item.price.Value;
                changed++;
            }

            if (image != null)
            {
                string newImage = await _saveImages.saveImages(image);
                myItem.image = newImage;
                changed++;
            }

            if (item.isActive != null)
            {
                myItem.isActive = item.isActive.Value;
                changed++;
            }

            if (item.ingrediantList != null)
            {
                var oldRelations = await _context.Set<IngrediantItem>()
                    .Where(ii => ii.ItemId == id)
                    .ToListAsync();

                _context.RemoveRange(oldRelations);

                var newRelations = item.ingrediantList.Select(i => new IngrediantItem
                {
                    ItemId = id,
                    IngrediantId = i.ingrediantId,
                    quantityRequired = i.requiredQuanttiy,
                    isActive = true,
                    creationDate = DateTime.Now
                }).ToList();

                await _context.AddRangeAsync(newRelations);
                changed++;
            }

            myItem.modificationDate = DateTime.Now;

            await _context.SaveChangesAsync();

            return $"{changed} elements have been changed";
        }

        public async Task AddItem(CreateItemDTOs item)
        {
            var category = await _context.LookupItems
                .FirstOrDefaultAsync(li => li.name == item.category);

            if (category == null)
                throw new Exception("Invalid category.");

            string? newImage = null;
            if (item.image != null)
            {
                newImage = await _saveImages.saveImages(item.image);
            }

            Item newItem = new Item()
            {
                categoryId = category.id,
                description = item.description,
                isActive = item.isActive,
                name = item.name,
                price = item.price,
                stock = item.stock,
                image = newImage
            };

            await _context.Items.AddAsync(newItem);
            await _context.SaveChangesAsync();

            if (item.ingrediantList != null && item.ingrediantList.Any())
            {
                var ingrediantItems = item.ingrediantList.Select(i => new IngrediantItem
                {
                    ItemId = newItem.id,
                    IngrediantId = i.ingrediantId,
                    quantityRequired = i.requiredQuanttiy,
                    isActive = true,
                    creationDate = DateTime.Now
                }).ToList();

                await _context.AddRangeAsync(ingrediantItems);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Item>> GetMostPopularItems()
        {
            var topItemIds = await _context.OrderItemDetails
                .GroupBy(o => o.itemId)
                .Select(g => new { ItemId = g.Key, TotalQuantity = g.Sum(x => x.quantity) }) // g is every group of ths same itemId 
                .OrderByDescending(x => x.TotalQuantity)
                .Take(3)
                .Select(x => x.ItemId)
                .ToListAsync();

            var items = await _context.Items
                .Where(i => topItemIds.Contains(i.id))
                .ToListAsync();

            return items.OrderBy(i => topItemIds.IndexOf(i.id)).ToList();
        }

    }
}
