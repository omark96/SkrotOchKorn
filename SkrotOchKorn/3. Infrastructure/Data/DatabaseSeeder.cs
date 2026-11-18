using Bogus;
using Bogus.Extensions.Sweden;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Data;

public class DatabaseSeeder
{
    private ApplicationDbContext context;
    private IEmployeeService employeeService;
    private ICustomerService customerService;
    private IMachineService machineService;
    private IBookingService bookingService;
    private IInvoiceService invoiceService;
    private RoleManager<IdentityRole> roleManager;
    private UserManager<ApplicationUser> userManager;
    private IEmploymentTypeService employmentTypeService;
    private ITitleService titleService;

    public DatabaseSeeder(IServiceProvider serviceProvider)
    {
        context = serviceProvider.GetRequiredService<ApplicationDbContext>();
        employmentTypeService = serviceProvider.GetRequiredService<IEmploymentTypeService>();
        titleService = serviceProvider.GetRequiredService<ITitleService>();
        employeeService = serviceProvider.GetRequiredService<IEmployeeService>();
        customerService = serviceProvider.GetRequiredService<ICustomerService>();
        bookingService = serviceProvider.GetRequiredService<IBookingService>();
        machineService = serviceProvider.GetRequiredService<IMachineService>();
        invoiceService = serviceProvider.GetRequiredService<IInvoiceService>();
        roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

    }

    public async Task Seed()
    {

        context.Database.Migrate();

        await GenerateRolesAsync();


        if (!context.Titles.Any())
        {
            var titles = GenerateTitles();
            await context.Titles.AddRangeAsync(titles);
            await context.SaveChangesAsync();
        }

        if (!context.EmploymentTypes.Any())
        {
            var employmentTypes = GenerateEmploymentTypes();
            await context.EmploymentTypes.AddRangeAsync(employmentTypes);
            await context.SaveChangesAsync();
        }

        if (!context.Employees.Any())
        {
            int employeeCount = 30;
            List<string> employeeNumbers = [];
            for (int i = 0; i < employeeCount; i++)
            {
                var employeeNumber = await employeeService.NewEmployeeNumber();
                employeeNumbers.Add(employeeNumber);
            }
            List<Title> titles = await titleService.GetAllAsync();
            List<EmploymentType> employmentTypes = await employmentTypeService.GetAllAsync();
            var employees = GenerateEmployees(titles, employmentTypes, employeeNumbers);
            await GenerateUsersForEmployeesAsync(employees);
            await context.AddRangeAsync(employees);
            await context.SaveChangesAsync();
        }

        if (!context.Customers.Any())
        {
            List<ApplicationUser> users = await GenerateUsersAsync(70, "Customer");

            List<string> customerNumbers = [];
            for (int i = 0; i < users.Count; i++)
            {
                var customerNumber = await customerService.NewCustomerNumber();
                customerNumbers.Add(customerNumber);
            }
            var customers = GenerateCustomers(users, customerNumbers);
            await context.Customers.AddRangeAsync(customers);
            await context.SaveChangesAsync();
        }


        if (!context.Machines.Any())
        {
            List<Employee> employees = await employeeService.GetAllWithTitleAsync("Machine Operator");
            var machines = GenerateMachines(employees);
            await context.Machines.AddRangeAsync(machines);
            await context.SaveChangesAsync();
        }

        if (!context.Bookings.Any())
        {
            List<string> invoiceNumbers = [];
            for (int i = 0; i < 30; i++)
            {
                var invoiceNumber = await invoiceService.NewInvoiceNumber();

                invoiceNumbers.Add(invoiceNumber);
            }

            List<Customer> customers = await customerService.GetAllAsync();
            List<Machine> machines = await machineService.GetAllAsync();

            var bookings = GenerateBookings(machines, customers, invoiceNumbers);

            await context.Bookings.AddRangeAsync(bookings);
            await context.SaveChangesAsync();
        }

        string password = "Test123!";

        await CreateTestUser("admin@example.com", "Admin", password);

        var testUser = await CreateTestUser("customer@example.com", "Customer", password);
        if (testUser is not null)
        {
            var testCustomerNumber = await customerService.NewCustomerNumber();
            var testCustomer = GenerateCustomers([testUser], [testCustomerNumber]);
            await context.Customers.AddRangeAsync(testCustomer);
            await context.SaveChangesAsync();
        }


        //Should the employees also get a generated employee?
        await CreateTestUser("employee@example.com", "Employee", password);
    }

    public async Task<ApplicationUser?> CreateTestUser(string testEmail, string role, string password)
    {

        if (await userManager.FindByEmailAsync(testEmail) is null)
        {
            var testUser = new ApplicationUser
            {
                UserName = testEmail,
                Email = testEmail,
                EmailConfirmed = true,
            };

            var result = await userManager.CreateAsync(testUser, password);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(testUser, role);
                return testUser;
            }
        }
        return null;
    }

    public async Task GenerateRolesAsync()
    {
        if (!await roleManager.RoleExistsAsync("Admin"))
        {
            await roleManager.CreateAsync(new IdentityRole("Admin"));
        }
        if (!await roleManager.RoleExistsAsync("Customer"))
        {
            await roleManager.CreateAsync(new IdentityRole("Customer"));
        }
        if (!await roleManager.RoleExistsAsync("Employee"))
        {
            await roleManager.CreateAsync(new IdentityRole("Employee"));
        }
    }

    public async Task<List<ApplicationUser>> GenerateUsersAsync(int amount, string role)
    {
        var userGenerator = new Faker<ApplicationUser>()
            .RuleFor(u => u.Email, f => f.Internet.Email())
            .RuleFor(u => u.UserName, (f, u) => u.Email)
            .RuleFor(u => u.EmailConfirmed, f => true);

        var users = userGenerator.Generate(amount);

        foreach (var user in users)
        {
            await userManager.CreateAsync(user, "Test123!");
            await userManager.AddToRoleAsync(user, role);
        }

        return users;
    }

    public async Task<string> GenerateUserAsync(string email, string password, string role)
    {
        ApplicationUser user = new()
        {
            Email = email,
            UserName = email,
            EmailConfirmed = true
        };

        await userManager.CreateAsync(user, password);

        await userManager.AddToRoleAsync(user, role);

        return user.Id;
    }

    public async Task GenerateUsersForEmployeesAsync(List<Employee> employees)
    {
        foreach (var employee in employees)
        {
            ApplicationUser user = new()
            {
                Email = employee.Email,
                UserName = employee.Email,
                EmailConfirmed = true
            };
            string role;
            if (employee.Title.Name == "CEO" || employee.Title.Name == "Administrator")
            {
                role = "Admin";
            }
            else
            {
                role = "Employee";
            }
            employee.UserId = await GenerateUserAsync(employee.Email, "Test123!", role);
        }
    }

    public List<Title> GenerateTitles()
    {
        List<string> titleNames = ["Machine Operator", "Administrator", "CEO"];

        List<Title> titles = [];

        for (int i = 0; i < titleNames.Count; i++)
        {
            titles.Add(new()
            {
                Name = titleNames[i]
            });
        }
        return titles;
    }

    public List<EmploymentType> GenerateEmploymentTypes()
    {
        List<string> employmentTypeNames = ["Permanent Employment", "Hourly Employment"];

        List<EmploymentType> employmentTypes = [];

        for (int i = 0; i < employmentTypeNames.Count; i++)
        {
            employmentTypes.Add(new()
            {
                Name = employmentTypeNames[i]
            });
        }

        return employmentTypes;
    }

    public List<Employee> GenerateEmployees(List<Title> titles, List<EmploymentType> employmentTypes, List<string> employeeNumbers)
    {
        int employeeId = 0;

        var employeeGenerator = new Faker<Employee>()
            .RuleFor(e => e.Name, f => f.Person.FullName)
            .RuleFor(e => e.SSN, f => f.Person.Personnummer())
            .RuleFor(e => e.PhoneNumber, f => f.Phone.PhoneNumber())
            .RuleFor(e => e.EmploymentDate, f => f.Date.Past(5))
            .RuleFor(e => e.Email, f => f.Internet.Email(f.Person.FirstName, f.Person.LastName, uniqueSuffix: employeeId.ToString()))
            .RuleFor(e => e.EmployeeNumber, f => employeeNumbers[employeeId])
            .RuleFor(e => e.EmploymentType, f => f.PickRandom(employmentTypes))
            .RuleFor(e => e.PayrollDetail, f => new PayrollDetail()
            {
                Salary = f.Random.Number(18000, 25000),
                BankAccount = f.Finance.Account(),
                TaxRate = 0.32m
            })
            .FinishWith((e, f) =>
            {
                employeeId++;
            });


        Employee ceo = employeeGenerator
            .RuleFor(e => e.Title, f => titles.Find(t => t.Name == "CEO"))
            .Generate();

        List<Employee> administrators = employeeGenerator
            .RuleFor(e => e.Title, f => titles.Find(t => t.Name == "Administrator"))
            .Generate(5);

        List<Employee> machineOperators = employeeGenerator
            .RuleFor(e => e.Title, f => titles.Find(t => t.Name == "Machine Operator"))
            .Generate(employeeNumbers.Count - employeeId);

        List<Employee> employees = [ceo, .. administrators, .. machineOperators];
        return employees;
    }

    public List<Customer> GenerateCustomers(List<ApplicationUser> users, List<string> customerNumbers)
    {
        int customerId = 0;

        var customerGenerator = new Faker<Customer>()
            .RuleFor(c => c.Name, f => f.Name.FullName())
            .RuleFor(c => c.Address, f => f.Address.StreetAddress())
            .RuleFor(c => c.PhoneNumber, f => f.Phone.PhoneNumber())
            .RuleFor(c => c.Email, f => users[customerId].Email)
            .RuleFor(c => c.UserId, f => users[customerId].Id)
            .RuleFor(c => c.CustomerNumber, f => customerNumbers[customerId++]);

        List<Customer> customers = customerGenerator.Generate(users.Count);

        return customers;
    }

    public List<Machine> GenerateMachines(List<Employee> employees)
    {

        List<string> machineNames = ["Forklift", "Bulldozer", "Excavator"];


        List<Machine> machines = [];

        for (int i = 0; i < employees.Count; i++)
        {

            int machineNumber = Random.Shared.Next(machineNames.Count);

            Machine machine = new()
            {
                Name = machineNames[machineNumber],
                PricePerHour = Random.Shared.Next(1000, 2000),
                Employee = employees[i]
            };
            machines.Add(machine);
        }
        return machines;
    }

    public List<Booking> GenerateBookings(List<Machine> machines, List<Customer> customers, List<string> invoiceNumbers)
    {
        int randomStartHour = Random.Shared.Next(8, 15);
        int randomEndHour = Random.Shared.Next(randomStartHour, 16);

        int invoiceIndex = 0;

        var bookingGenerator = new Faker<Booking>()
            .RuleFor(b => b.StartTime, f => new DateTime(2026, 11, f.Random.Number(1, 30), f.Random.Number(8, 15), 0, 0))
            .RuleFor(b => b.EndTime, (f, b) => new DateTime(2026, 11, b.StartTime.Day, f.Random.Number(b.StartTime.Hour, 16), 0, 0))
            .RuleFor(b => b.Machine, f => f.PickRandom(machines))
            .RuleFor(b => b.Customer, f => f.PickRandom(customers))
            .RuleFor(b => b.Address, (f, b) => b.Customer.Address)
            .RuleFor(b => b.BookedPricePerHour, (f, b) => b.Machine.PricePerHour)
            .FinishWith((f, b) =>
            {
                var invoice = new Invoice()
                {
                    InvoiceNumber = invoiceNumbers[invoiceIndex],
                    CreatedAt = b.EndTime,
                    DueAt = b.EndTime.AddDays(30),
                };

                b.Invoice = invoice;
                invoiceIndex++;
            });

        return bookingGenerator.Generate(invoiceNumbers.Count);
    }
}
