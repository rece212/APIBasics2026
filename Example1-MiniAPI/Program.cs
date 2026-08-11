
namespace Example1_MiniAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddAuthorization();

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            var items = new List<Item>
                {
                    new Item { Id = 1, Name = "Laptop", Price = 999.99m },
                    new Item { Id = 2, Name = "Mouse", Price = 25.50m }
                };

            //Read All (GET/items)
            app.MapGet("/items", () =>
                Results.Ok(items)
            );

            //Read by ID (Get /items/{id})
            app.MapGet("/items/{id}", (int id) =>
            {
                var item = items.FirstOrDefault(i => i.Id == id);
                if (item != null)
                {
                    return Results.Ok(item);
                }
                else
                {
                    return Results.NotFound();
                }
            });

            //Create (POST /items)
            app.MapPost("/items", (Item newItem) =>
            {
                if (items.Count > 0)
                {
                    newItem.Id = items.Max(i => i.Id) + 1;
                }
                else
                {
                    newItem.Id = 1;
                }

                return Results.Created($"/items/{newItem.Id}", newItem);
            });
            //Update (PUT /items/{id})
            app.MapPut("/items/{id}", (int id, Item updatedItem) =>
            {
                var exisitingItem = items.FirstOrDefault(i => i.Id == id);
                if (exisitingItem is null)
                {
                    return Results.NotFound();

                }
                else
                {
                    exisitingItem.Name = updatedItem.Name;
                    exisitingItem.Price = updatedItem.Price;
                    return Results.NoContent();

                }
            });

            //delete (DELETE /items/{id})
            app.MapDelete("/items/{id}", (int id) =>
            {
                var item = items.FirstOrDefault(i => i.Id == id);
                if (item is null)
                {
                    return Results.NotFound();
                }
                else
                {
                    items.Remove(item);
                    return Results.NoContent();
                }
            });

            app.Run();
        }
    }
}
