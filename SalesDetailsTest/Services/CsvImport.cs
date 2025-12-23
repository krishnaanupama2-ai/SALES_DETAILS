using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.EntityFrameworkCore;
using SalesDetailsTest.Data;
using SalesDetailsTest.Models;
using System.Globalization;

namespace SalesDetailsTest.Services
{
    public class CsvImport
    {
        private readonly SalesDbContext _context;

        public CsvImport(SalesDbContext context)
        {
            _context = context;
        }

        public async Task ImportAsync(string filepath)
        {
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecordv = true,
                TrimOptions = TrimOptions.Trim,
                MissingFieldFound = null,
                BadDataFound = null
            };

            using var reader = new StreamReader(filepath);
            using var csv = new CsvReader(reader);

            var records = csv.GetRecords<CsvSalesRecord>();

            // ✅ CACHES to avoid duplicate tracking
            var categoryCache = new Dictionary<string, Category>();
            var productCache = new Dictionary<string, Product>();
            var customerCache = new Dictionary<string, Customer>();
            var regionCache = new Dictionary<string, Region>();
            var orderCache = new Dictionary<string, Order>();

            foreach (var r in records)
            {
                // -------- CATEGORY --------
                if (!categoryCache.TryGetValue(r.Category, out var category))
                {
                    category = await _context.Category
                        .FirstOrDefaultAsync(c => c.Name == r.Category);

                    if (category == null)
                    {
                        category = new Category { Name = r.Category };
                        _context.Category.Add(category);
                    }

                    categoryCache[r.Category] = category;
                }

                // -------- PRODUCT --------
                if (!productCache.TryGetValue(r.ProductId, out var product))
                {
                    product = await _context.Products
                        .FirstOrDefaultAsync(p => p.ProductId == r.ProductId);

                    if (product == null)
                    {
                        product = new Product
                        {
                            ProductId = r.ProductId,
                            ProductNmae= r.ProductNmae, // ✅ FIXED
                            UnitPrice = r.UnitPrice,
                            Category = category
                        };
                        _context.Products.Add(product);
                    }

                    productCache[r.ProductId] = product;
                }

                // -------- CUSTOMER --------
                if (!customerCache.TryGetValue(r.customerId,out var customer))
                {
                    customer = await _context.Customer
                        .FirstOrDefaultAsync(c => c.customerId== r.customerId);

                    if (customer == null)
                    {
                        customer = new Customer
                        {
                            customerId= r.customerId,
                            Name = r.CustomerName,
                            Email = r.CustomerEmail,
                            Address = r.CustomerAddress
                        };
                        _context.Customer.Add(customer);
                    }

                    customerCache[r.customerId] = customer;
                }

                // -------- REGION --------
                if (!regionCache.TryGetValue(r.Regions, out var region))
                {
                    region = await _context.Regions
                        .FirstOrDefaultAsync(x => x.Name == r.Regions);

                    if (region == null)
                    {
                        region = new Region { Name = r.Regions };
                        _context.Regions.Add(region);
                    }

                    regionCache[r.Regions]=region;
                }

                // -------- ORDER --------
                if (!orderCache.TryGetValue(r.OrderId, out var order))
                {
                    order = await _context.Orders
                        .Include(o => o.Items)
                        .FirstOrDefaultAsync(o => o.OrderId == r.OrderId);

                    if (order == null)
                    {
                        order = new Order
                        {
                            OrderId = r.OrderId,
                            Customer = customer,
                            Regions=region,
                            OrderDate = r.DateOfSale,
                            PaymentMthod= r.PaymentMethod, // ✅ FIXED
                            ShippingCost = r.ShippingCost,
                            Items = new List<OrderItem>()
                        };
                        _context.Orders.Add(order);
                    }

                    orderCache[r.OrderId] = order;
                }

                // -------- ORDER ITEM --------
                if (!order.Items.Any(i => i.ProductId == product.ProductId))
                {
                    order.Items.Add(new OrderItem
                    {
                        Product = product,
                        Quantity = r.QuantitySold,
                        Discount = r.Discount
                    });
                }
            }

            await _context.SaveChangesAsync();
        }
    }
}
