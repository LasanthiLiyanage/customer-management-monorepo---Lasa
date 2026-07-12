using Microsoft.EntityFrameworkCore;

public class CustomerService : ICustomerService {
    private readonly AppDbContext _db;

    public CustomerService(AppDbContext db) {
        _db = db;
    }

    public async Task<CustomerResult<IEnumerable<Customer>>> GetAllAsync() {
        var customers = await _db.Customers.ToListAsync();
        return CustomerResult<IEnumerable<Customer>>.Ok(customers);
    }

    public async Task<CustomerResult<Customer>> GetByIdAsync(Guid id) {
        var customer = await _db.Customers.FindAsync(id);
        if (customer is null) {
            return CustomerResult<Customer>.Fail(CustomerErrorType.NotFound, $"Customer '{id}' was not found.");
        }
        return CustomerResult<Customer>.Ok(customer);
    }

    public async Task<CustomerResult<Customer>> CreateAsync(Customer customer) {
        var validationError = Validate(customer);
        if (validationError is not null) {
            return CustomerResult<Customer>.Fail(CustomerErrorType.ValidationFailed, validationError);
        }

        if (await EmailExistsAsync(customer.Email, excludeId: null)) {
            return CustomerResult<Customer>.Fail(CustomerErrorType.DuplicateEmail, $"A customer with email '{customer.Email}' already exists.");
        }

        var entity = new Customer {
            Id = Guid.NewGuid(),
            FirstName = customer.FirstName,
            LastName = customer.LastName,
            Email = customer.Email,
            DateCreated = DateTime.UtcNow,
        };

        _db.Customers.Add(entity);
        await _db.SaveChangesAsync();
        return CustomerResult<Customer>.Ok(entity);
    }

    public async Task<CustomerResult<Customer>> UpdateAsync(Guid id, Customer customer) {
        var existing = await _db.Customers.FindAsync(id);
        if (existing is null) {
            return CustomerResult<Customer>.Fail(CustomerErrorType.NotFound, $"Customer '{id}' was not found.");
        }

        var validationError = Validate(customer);
        if (validationError is not null) {
            return CustomerResult<Customer>.Fail(CustomerErrorType.ValidationFailed, validationError);
        }

        if (await EmailExistsAsync(customer.Email, excludeId: id)) {
            return CustomerResult<Customer>.Fail(CustomerErrorType.DuplicateEmail, $"A customer with email '{customer.Email}' already exists.");
        }

        existing.FirstName = customer.FirstName;
        existing.LastName = customer.LastName;
        existing.Email = customer.Email;

        await _db.SaveChangesAsync();
        return CustomerResult<Customer>.Ok(existing);
    }

    public async Task<CustomerResult<bool>> DeleteAsync(Guid id) {
        var existing = await _db.Customers.FindAsync(id);
        if (existing is null) {
            return CustomerResult<bool>.Fail(CustomerErrorType.NotFound, $"Customer '{id}' was not found.");
        }

        _db.Customers.Remove(existing);
        await _db.SaveChangesAsync();
        return CustomerResult<bool>.Ok(true);
    }

    private static string? Validate(Customer customer) {
        if (string.IsNullOrWhiteSpace(customer.FirstName)) {
            return "FirstName is required.";
        }
        if (string.IsNullOrWhiteSpace(customer.LastName)) {
            return "LastName is required.";
        }
        if (string.IsNullOrWhiteSpace(customer.Email)) {
            return "Email is required.";
        }
        return null;
    }

    private Task<bool> EmailExistsAsync(string email, Guid? excludeId) {
        var normalized = email.ToLower();
        var query = _db.Customers.Where(c => c.Email.ToLower() == normalized);
        if (excludeId.HasValue) {
            query = query.Where(c => c.Id != excludeId.Value);
        }
        return query.AnyAsync();
    }
}
