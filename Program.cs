// See https://aka.ms/new-console-template for more information
using ConsoleApp1;

Console.WriteLine("Hello, World!");
var _db = new RestaurantContext();

await _db.Ingridients.AddAsync(new ConsoleApp1.Entities.Ingridient() { Name ="sdfsf "});


// add-migration NameMigration -- создание миграции
// update-database -- обновление БД до ПОСЛЕДНЕЙ добавленной миграции
// update-database -migration:InitialCreate -- обновление до конкретной миграции
// remove migration -- удаление последней добавленной миграции