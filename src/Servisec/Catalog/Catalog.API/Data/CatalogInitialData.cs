using Marten.Schema;
using Polly;
using Serilog;

namespace Catalog.API.Data
{
    public class CatalogInitialData : IInitialData
    {
        public async Task Populate(IDocumentStore store, CancellationToken cancellation)
        {
            var retry = Policy.Handle<Npgsql.NpgsqlException>()
                .Or<System.AggregateException>()
            .WaitAndRetry(
                retryCount: 5,
                sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                onRetry: (exception, retryCount, context) =>
                {
                    Log.Error($"Retry {retryCount} of {context.PolicyKey} at {context.OperationKey}, due to:{exception}.");
                });
            retry.Execute(() => Task.Run(()=>PopulateDo(store)).Wait());
            
        }

        private static async Task PopulateDo(IDocumentStore store)
        {
            using var session = store.LightweightSession();
            if (await session.Query<Product>().AnyAsync())
                return;

            // Marten UPSERT will cater for existing records
            session.Store<Product>(GetPreconfiguredProducts());
            await session.SaveChangesAsync();
        }

        private static IEnumerable<Product> GetPreconfiguredProducts() => new List<Product>(){
            new Product()
            {
                Id= new Guid("ea231763-7359-11ea-b861-005056c00008"),
                Name = "модель шкаф зеркальный 100",
                Description = "Габаритные размеры изделия, ш/г/в, в см: 100/ 17,4/ 80\r\nГабаритные размеры упаковки, ш/г/в, в см: 105/ 25/ 85\r\nФасад (материал+способ покрытия): экошпон/ зеркало\r\nБоковые стенки (материал+способ покрытия): экошпон\r\nПолки (материал, количество): стекло/ 6шт\r\nВнутренняя отделка : экошпон\r\nГарантийный срок, мес.: 24\r\nПетли/направляющие (наличие доводчиков): ПЕТЛИ С ДОВОДЧИКАМИ",
                ImageFile= "5c294ba184c2406925b35ac55171f115579844a85279bb4136c56114.jpeg",
                Price = 38493,
                Category = new List<string> { "!ЗЕРКАЛЬНЫЕ ШКАФЫ!" }
            },
            new Product()
            {
                Id= new Guid("8422e91e-7359-11ea-b861-005056c00008"),
                Name = "модель шкаф зеркальный 60",
                Description = "Габаритные размеры упаковки, ш/г/в, в см: 65/ 25/ 85\r\nФасад (материал+способ покрытия): экошпон/ зеркало\r\nБоковые стенки (материал+способ покрытия): экошпон\r\nПолки (материал, количество): стекло/ 2шт\r\nВнутренняя отделка : экошпон",
                ImageFile= "aac87ded23e6f967f0d74b032d84124cfb8706c0b56e879ca8333aad.jpeg",
                Price = 23430,
                Category = new List<string> { "!ЗЕРКАЛЬНЫЕ ШКАФЫ!" }
            },
            new Product()
            {
                Id= new Guid("ed2b233d-7358-11ea-b861-005056c00008"),
                Name = "модель шкаф зеркальный 80",
                Description = "Габаритные размеры изделия, ш/г/в, в см: 75,8/ 17,4/ 80\r\nГабаритные размеры упаковки, ш/г/в, в см: 85/ 25/ 85\r\nФасад (материал+способ покрытия): экошпон/ зеркало\r\nБоковые стенки (материал+способ покрытия): экошпон\r\nПолки (материал, количество): стекло/ 4шт\r\nВнутренняя отделка : экошпон",
                ImageFile= "295d32c33caec5989bb7ca22eb37bc0b42424b5e1bde3c7eae16d84d.jpeg",
                Price = 29713,
                Category = new List<string> { "!ЗЕРКАЛЬНЫЕ ШКАФЫ!" }
            },
            new Product()
            {
                Id= new Guid("cd78c2c5-341f-11e8-99e3-005056c00008"),
                Name = "модель Консоль",
                Description = "Габаритные размеры тумба + раковина, ш/г/в, в см: 61/ 52.5/ 93.7\r\nФасад (материал+способ покрытия): алюм. сплав / покрытие эмаль\r\nБоковые стенки (материал+способ покрытия): алюм. сплав / покрытие эмаль\r\nНожки (материал): алюм. сплав / покрытие эмаль",
                ImageFile= "8498cdb5af5f6ac45fe431c417f260dbc9aba98136acc5b017544ed0.jpeg",
                Price = 88767,
                Category = new List<string> { "!Консоли CAPRIGO!" }
            },
            new Product()
            {
                Id= new Guid("4d2895b5-bc7a-11ef-a521-005056c00008"),
                Name = "модель Консоль низкая (бронза) комплект",
                Description = "Габаритные размеры тумба + раковина, ш/г/в, в см: 74,5/ 54,5/ 57\r\nВарианты раковин: KR-7\r\nФорма поставки: Требует сборки",
                ImageFile= "c29ce7b16d99be0170f8033ff9e45ca5bbfb3d149bf2b3056db10391.jpeg",
                Price = 126758,
                Category = new List<string> { "!Консоли CAPRIGO!" }
            },
            new Product()
            {
                Id= new Guid("f9027ec1-bc7a-11ef-a521-005056c00008"),
                Name = "модель Консоль низкая (хром) комплект",
                Description = "Габаритные размеры тумба + раковина, ш/г/в, в см: 74,5/ 54,5/ 57\r\nВарианты раковин: KR-7\r\nФорма поставки: Требует сборки",
                ImageFile= "55abead937e17e116d36ee943a6159c1f1bc866d38eb97dd6b4ff81b.jpeg",
                Price = 148847,
                Category = new List<string> { "!Консоли CAPRIGO!" }
            },
            new Product()
            {
                Id= new Guid("7126b24f-bc7b-11ef-a521-005056c00008"),
                Name = "модель Консоль (хром) комплект",
                Description = "Габаритные размеры тумба + раковина, ш/г/в, в см: 74,5/ 54,5/ 94,5\r\nВарианты раковин: KR-7\r\nФорма поставки: Требует сборки",
                ImageFile= "9420fe75571b8e1e3ebe5758fd39feff879e66b4ab1869d1c47f88c6.jpeg",
                Price = 161894,
                Category = new List<string> { "!Консоли CAPRIGO!" }
            },
            new Product()
            {
                Id= new Guid("adba50ea-bc79-11ef-a521-005056c00008"),
                Name = "модель Консоль (хром) комплект с раковиной",
                Description = "Габаритные размеры тумба + раковина, ш/г/в, в см: 74,5/ 54,5/ 92,5\r\nВарианты раковин: KR-7\r\nФорма поставки: Требует сборки",
                ImageFile= "5ff0f0a3c05539aa5fb1d95ec27c4e708fca6e7f238ebb31fce46679.jpeg",
                Price = 184992,
                Category = new List<string> { "!Консоли CAPRIGO!" }
            }
        };
    }
}
