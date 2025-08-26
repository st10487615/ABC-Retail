using Azure.Data.Tables;
using ABC.API.Models;

namespace ABC.API.Repositories
{
    public class ProductRepository
    {
        private readonly TableClient _table;

        public ProductRepository(TableServiceClient client)
        {
            _table = client.GetTableClient("Products");
            _table.CreateIfNotExists();
        }

        public async Task<ProductEntity> AddAsync(ProductEntity entity)
        {
            await _table.AddEntityAsync(entity);
            return entity;
        }

        public async Task<List<ProductEntity>> GetAllAsync()
        {
            var list = new List<ProductEntity>();
            await foreach (var e in _table.QueryAsync<ProductEntity>(x => x.PartitionKey == "PRODUCT"))
                list.Add(e);
            return list.OrderBy(x => x.Name).ToList();
        }
    }
}
