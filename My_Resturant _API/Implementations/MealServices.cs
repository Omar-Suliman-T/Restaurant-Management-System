using Microsoft.EntityFrameworkCore;
using My_Resturant.Context;
using My_Resturant.DTOs.Meal;
using My_Resturant.DTOs.MealItemDTOs;
using My_Resturant.Entities;
using My_Resturant.Helper;
using My_Resturant.Interfaces;
using System.Linq;

namespace My_Resturant.Implementations
{
    public class MealServices : IMealServices
    {
        private readonly RestDbContext _context;
        private readonly SaveImages _saveImages;

        public MealServices(RestDbContext context, SaveImages saveImages)
        {
            _context = context;
            _saveImages = saveImages;
        }

        public async Task AddMeal(AddMealDTOs meal)
        {
            string? imageUrl = null;

            if (meal.image != null)
            {
                imageUrl = await _saveImages.saveImages(meal.image);
            }

            var category = await _context.LookupItems
            .FirstOrDefaultAsync(x => x.name == meal.categoryName);

            if (category == null)
            {
                throw new Exception("Category not found in LookupItems");
            }

            Meal myMeal = new Meal
            {
                name = meal.name,
                categoryId = category.id, 
                price = meal.price,
                description = meal.description,
                image = imageUrl,
                stock = meal.stock,
                isActive =meal.isActive
            };

            await _context.Meals.AddAsync(myMeal);
            await _context.SaveChangesAsync();

            if (meal.MealItemDTOs != null && meal.MealItemDTOs.Any())
            {
                var mealDetailsList = meal.MealItemDTOs.Select(item => new mealDetials
                {
                    mealID = myMeal.id,
                    itemID = item.itemId,
                    quantity = item.quantity,
                    isActive = true,
                    creationDate = DateTime.Now
                }).ToList();

                await _context.MealDetials.AddRangeAsync(mealDetailsList);
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteMeal(int id)
        {
            var theMeal = await _context.Meals
                .FirstOrDefaultAsync(meal => meal.id == id);

            if (theMeal == null)
            {
                throw new Exception($"There is no meal with the id: {id}");
            }

            var mealDetails = await _context.MealDetials
                .Where(md => md.mealID == id)
                .ToListAsync();

            _context.MealDetials.RemoveRange(mealDetails);
            _context.Meals.Remove(theMeal);

            await _context.SaveChangesAsync();
        }

        public async Task<List<GetMealDTOs>> GetAllMeals()
        {
            var meals = await _context.Meals.ToListAsync();

            if (meals == null || !meals.Any())
            {
                throw new Exception("There are no meals.");
            }

            var mealIds = meals.Select(m => m.id).ToList();
            var categoryIds = meals.Select(m => m.categoryId).Distinct().ToList();

            var categories = await _context.LookupItems
                .Where(li => categoryIds.Contains(li.id))
                .ToDictionaryAsync(li => li.id, li => li.name);

            var mealDetails = await _context.MealDetials
                .Where(md => mealIds.Contains(md.mealID))
                .Join(
                    _context.Items,
                    md => md.itemID,
                    item => item.id,
                    (md, item) => new
                    {
                        md.mealID,
                        md.itemID,
                        md.quantity,
                        itemName = item.name,
                        item.image
                    })
                .ToListAsync();

            var response = meals.Select(meal => new GetMealDTOs
            {
                Id = meal.id,
                name = meal.name,
                description = meal.description,
                image = meal.image,
                isActive = meal.isActive,
                category = categories.ContainsKey(meal.categoryId ??0) ? categories[meal.categoryId??0] : null,
                price = meal.price,
                stock = meal.stock,
                mealDetails = mealDetails
                    .Where(md => md.mealID == meal.id)
                    .Select(md => new GetMealItemDTOs
                    {
                        itemId = md.itemID,
                        quantity = md.quantity
                    }).ToList()
            }).ToList();

            return response;
        }

        public async Task<string> UpdateMeal(int id, UpdateMealDTOs meal)
        {
            int changed = 0;

            var myMeal = await _context.Meals
                .Include(m => m.mealItemDetails)
                .FirstOrDefaultAsync(m => m.id == id);

            if (myMeal == null)
                throw new Exception($"Meal with id {id} not found");

            if (!string.IsNullOrWhiteSpace(meal.name))
            {
                myMeal.name = meal.name;
                changed++;
            }

            if (!string.IsNullOrWhiteSpace(meal.description))
            {
                myMeal.description = meal.description;
                changed++;
            }

            if (!string.IsNullOrWhiteSpace(meal.categoryName))
            {
                var category = await _context.LookupItems
                    .FirstOrDefaultAsync(x => x.name == meal.categoryName);

                if (category == null)
                    throw new Exception("Category not found in LookupItems");

                myMeal.categoryId = category.id;
                changed++;
            }

            if (meal.stock != null)
            {
                myMeal.stock = meal.stock.Value;
                changed++;
            }

            if (meal.isActive != null)
            {
                myMeal.isActive = meal.isActive.Value;
                changed++;
            }

            if (meal.image != null)
            {
                string newImage = await _saveImages.saveImages(meal.image);
                myMeal.image = newImage;
                changed++;
            }


            if (meal.CreateOrUpdateMealItemDTOs != null)
            {
                var oldDetails = await _context.MealDetials
                    .Where(md => md.mealID == id)
                    .ToListAsync();

                _context.MealDetials.RemoveRange(oldDetails);

                var newDetails = meal.CreateOrUpdateMealItemDTOs
                    .Where(x => x.quantity != null && x.quantity > 0)
                    .Select(x => new mealDetials
                    {
                        mealID = id,
                        itemID = x.itemId,
                        quantity = x.quantity,
                        isActive = true,
                        creationDate = DateTime.Now
                    }).ToList();

                await _context.MealDetials.AddRangeAsync(newDetails);

                changed++;
            }

            myMeal.modificationDate = DateTime.Now;

            await _context.SaveChangesAsync();

            return $"{changed} elements have been changed";
        }

        public async Task<GetMealDTOs> GetSpecificMealDetiales(int mealid)
        {
            var meal = await _context.Meals
                .FirstOrDefaultAsync(m => m.id == mealid);

            if (meal == null)
            {
                throw new Exception($"Meal with ID {mealid} not found.");
            }

            var categoryName = await _context.LookupItems
                .Where(li => li.id == meal.categoryId)
                .Select(li => li.name)
                .FirstOrDefaultAsync();

            var mealDetails = await _context.MealDetials
                .Where(md => md.mealID == mealid)
                .Join(
                    _context.Items,
                    md => md.itemID,
                    item => item.id,
                    (md, item) => new GetMealItemDTOs
                    {
                        itemId = item.id,
                        itemName = item.name,
                        quantity = md.quantity,
                        image = item.image
                    })
                .ToListAsync();

            var response = new GetMealDTOs
            {
                category = categoryName,
                description = meal.description,
                name = meal.name,
                image = meal.image,
                mealDetails = mealDetails,
                price = meal.price,
                stock = meal.stock,
                isActive = meal.isActive
            };

            return response;
        }
        public async Task<List<GetMealItemDTOs>> GetMealItems(int mealId) { 
            var response = await (from detail in _context.MealDetials join item in _context.Items on detail.itemID equals item.id where detail.mealID == mealId 
                                  select new GetMealItemDTOs { itemId = item.id, itemName = item.name, quantity = detail.quantity, image = item.image })
                                  .ToListAsync(); return response; }
    }
}