public interface ICustomerService {
    Task<CustomerResult<IEnumerable<Customer>>> GetAllAsync();
    Task<CustomerResult<Customer>> GetByIdAsync(Guid id);
    Task<CustomerResult<Customer>> CreateAsync(Customer customer);
    Task<CustomerResult<Customer>> UpdateAsync(Guid id, Customer customer);
    Task<CustomerResult<bool>> DeleteAsync(Guid id);
}
