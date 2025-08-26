using Azure;
using Azure.Data.Tables;
using ABC.API.Models;

namespace ABC.API.Repositories
{
    public class CustomerRepository
    {
        private readonly TableClient _table;

        public CustomerRepository(TableServiceClient serviceClient)
        {
            _table = serviceClient.GetTableClient("Customers");
            _table.CreateIfNotExists();
        }

        public async Task<CustomerEntity> AddAsync(CustomerEntity customer)
        {
            await _table.AddEntityAsync(customer);
            return customer;
        }

        public async Task<List<CustomerEntity>> GetAllAsync()
        {
            var list = new List<CustomerEntity>();
            await foreach (var e in _table.QueryAsync<CustomerEntity>(x => x.PartitionKey == "CUSTOMER"))
                list.Add(e);
            return list.OrderBy(x => x.LastName).ThenBy(x => x.FirstName).ToList();
        }

        public async Task<CustomerEntity?> GetByIdAsync(string id)
        {
            try
            {
                var resp = await _table.GetEntityAsync<CustomerEntity>("CUSTOMER", id);
                return resp.Value;
            }
            catch (RequestFailedException ex) when (ex.Status == 404)
            {
                return null;
            }
        }

        public async Task UpdateAsync(CustomerEntity customer)
        {
            await _table.UpdateEntityAsync(customer, customer.ETag, TableUpdateMode.Replace);
        }

        public async Task DeleteAsync(string id)
        {
            await _table.DeleteEntityAsync("CUSTOMER", id);
        }
    }
}
