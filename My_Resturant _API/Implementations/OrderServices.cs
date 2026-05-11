using Microsoft.EntityFrameworkCore;
using My_Resturant.Context;
using My_Resturant.DTOs.Order;
using My_Resturant.DTOs.OrderDetails;
using My_Resturant.DTOs.OrderMealDetails;
using My_Resturant.Entities;
using My_Resturant.Interfaces;

namespace My_Resturant.Implementations
{
    public class OrderServices : IOrderServices
    {
        private readonly RestDbContext _context;

        public OrderServices(RestDbContext context)
        {
            _context = context;
        }

        public async Task<List<GetOrderDTOs>> GetAllOrders()
        {
            var orders = await (
                from order in _context.Orders
                join status in _context.LookupItems on order.orderStatus equals status.id
                join customer in _context.People on order.personId equals customer.id
                join ratingLookup in _context.LookupItems
                    on order.rating equals ratingLookup.id into ratingGroup
                from ratingLookup in ratingGroup.DefaultIfEmpty()
                select new GetOrderDTOs
                {
                    id = order.id,
                    costumerId = order.personId,
                    customerName = customer.firstName + " " + customer.lastName,
                    deliveryAdress = order.deliveryAdress,
                    costumerNotes = order.costumerNotes,
                    netPrice = order.netPrice,
                    isActive = order.isActive,
                    orderStatus = status.name,
                    rating = order.rating == null ? null : ratingLookup.name,
                    discountCode = order.discountCode,
                    creationDate = order.creationDate,
                    modificationDate = order.modificationDate
                }).ToListAsync();

            return orders;
        }

        public async Task<GetOrderDTOs> GetOrderDetiales(int orderId)
        {
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.id == orderId);

            if (order == null)
                throw new Exception($"Order {orderId} not found");

            var status = await _context.LookupItems.FirstOrDefaultAsync(li => li.id == order.orderStatus);
            var rating = await _context.LookupItems.FirstOrDefaultAsync(li => li.id == order.rating);

            var orderItems = await _context.OrderItemDetails
                .Where(o => o.orderId == orderId)
                .Join(_context.Items,
                    od => od.itemId,
                    i => i.id,
                    (od, i) => new GetOrderItemDetailsDTOs
                    {
                        itemId = i.id,
                        name = i.name,
                        quantity = od.quantity,
                        image = i.image
                    }).ToListAsync();

            var orderMeals = await _context.OrderMealDetails
                .Where(o => o.id == orderId)
                .Join(_context.Meals,
                    om => om.mealId,
                    m => m.id,
                    (om, m) => new GetOrderMealDetailsDTOs
                    {
                        mealId = m.id,
                        name = m.name,
                        quantity = om.quantity,
                        image = m.image
                    }).ToListAsync();

            return new GetOrderDTOs
            {
                id = order.id,
                costumerId = order.personId,
                deliveryAdress = order.deliveryAdress,
                costumerNotes = order.costumerNotes,
                netPrice = order.netPrice,
                orderStatus = status?.name,
                rating = rating?.name,
                discountCode = order.discountCode,
                OrderItemDetails = orderItems,
                OrderMealDetiales = orderMeals
            };
        }

        public async Task<GetOrderDTOs> GetLastOrderDetiales()
        {
            var lastOrder = await _context.Orders
                .OrderByDescending(o => o.id)
                .FirstOrDefaultAsync();

            if (lastOrder == null)
                throw new Exception("No orders found");

            return await GetOrderDetiales(lastOrder.id);
        }

        public async Task CreateOrder(CreateOrderDTOs dto)
        {
            var status = await _context.LookupItems
                .FirstOrDefaultAsync(li => li.name == dto.orderStatus);

            var rating = await _context.LookupItems
                .FirstOrDefaultAsync(li => li.name == dto.rating);

            var order = new Order
            {
                personId = dto.costumerId,
                deliveryAdress = dto.deliveryAdress,
                costumerNotes = dto.costumerNotes,
                netPrice = dto.netPrice,
                orderStatus = status.id,
                rating = rating?.id,
                discountCode = dto.discountCode,
                isActive = true
            };

            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();

            int orderId = order.id;

            if (dto.cartItems != null)
            {
                foreach (var item in dto.cartItems)
                {
                    var dbItem = await _context.Items
                        .Include(i => i.itemIngrediantDetails)
                        .ThenInclude(ii => ii.Ingrediant)
                        .FirstOrDefaultAsync(i => i.id == item.itemId);

                    foreach (var ii in dbItem.itemIngrediantDetails)
                    {
                        var required = ii.quantityRequired * item.quantity;

                        if (ii.Ingrediant.availableQuantity < required)
                            throw new Exception($"Not enough {ii.Ingrediant.name}");

                        ii.Ingrediant.availableQuantity -= required;
                    }

                    await _context.OrderItemDetails.AddAsync(new OrderItemDetails
                    {
                        orderId = orderId,
                        itemId = item.itemId,
                        quantity = item.quantity
                    });
                }
            }

            if (dto.cartMeals != null)
            {
                foreach (var meal in dto.cartMeals)
                {
                    var dbMeal = await _context.Meals
                        .Include(m => m.mealItemDetails)
                        .ThenInclude(md => md.Item)
                        .ThenInclude(i => i.itemIngrediantDetails)
                        .ThenInclude(ii => ii.Ingrediant)
                        .FirstOrDefaultAsync(m => m.id == meal.mealId);

                    foreach (var mealItem in dbMeal.mealItemDetails)
                    {
                        foreach (var ii in mealItem.Item.itemIngrediantDetails)
                        {
                            var required = ii.quantityRequired * mealItem.quantity * meal.quantity;

                            if (ii.Ingrediant.availableQuantity < required)
                                throw new Exception($"Not enough {ii.Ingrediant.name}");

                            ii.Ingrediant.availableQuantity -= required;
                        }
                    }

                    await _context.OrderMealDetails.AddAsync(new OrderMealDetiales
                    {
                        orderId = orderId,
                        mealId = meal.mealId,
                        quantity = meal.quantity
                    });
                }
            }

            await _context.SaveChangesAsync();
        }

        public async Task UpdateOrder(int orderId, UpdateOrderDTOs dto)
        {
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.id == orderId);

            if (order == null)
                throw new Exception("Order not found");

            if (dto.rating != null)
            {
                var rating = await _context.LookupItems
                    .FirstOrDefaultAsync(li => li.name == dto.rating);

                if (rating != null)
                    order.rating = rating.id;
            }

            if (dto.customerNotes != null)
                order.costumerNotes = dto.customerNotes;

            if (dto.deliveryAdress != null)
                order.deliveryAdress = dto.deliveryAdress;

            await _context.SaveChangesAsync();
        }

        public async Task CancelOrder(int orderId)
        {
            var orderItems = await _context.OrderItemDetails
                .Where(o => o.orderId == orderId)
                .ToListAsync();

            var orderMeals = await _context.OrderMealDetails
                .Where(o => o.orderId == orderId)
                .ToListAsync();

            _context.OrderItemDetails.RemoveRange(orderItems);
            _context.OrderMealDetails.RemoveRange(orderMeals);

            var order = await _context.Orders
                .FirstOrDefaultAsync(o => o.id == orderId);

            if (order != null)
                _context.Orders.Remove(order);

            await _context.SaveChangesAsync();
        }
    }
}