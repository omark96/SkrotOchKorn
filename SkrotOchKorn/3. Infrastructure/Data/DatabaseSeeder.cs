using Application.Interfaces;
using Bogus;
using Bogus.Extensions.Sweden;
using Domain.Entities;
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
        int maxAttempts = 20;
        for (int i = 0; ; i++)
        {
            try
            {
                context.Database.Migrate();
                break;
            }
            catch when (i < maxAttempts)
            {
                await Task.Delay(5000);
            }
        }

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
            string password = "Test123!";

            await GenerateUserAsync("admin@example.com", password, "Admin");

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
            int customerCount = 50;
            List<string> customerNumbers = [];
            for (int i = 0; i < customerCount; i++)
            {
                var customerNumber = await customerService.NewCustomerNumber();
                customerNumbers.Add(customerNumber);
            }
            var customers = GenerateCustomers(customerNumbers);
            await GenerateUsersForCustomersAsync(customers);


            var testCustomerNumber = await customerService.NewCustomerNumber();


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
            for (int i = 0; i < 60; i++)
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

    public async Task GenerateUsersForCustomersAsync(List<Customer> customers)
    {
        foreach (var customer in customers)
        {
            string role = "Customer";
            customer.UserId = await GenerateUserAsync(customer.Email, "Test123!", role);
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
            .Generate(employeeNumbers.Count - employeeId - 1);

        Employee testEmployee = new()
        {
            Name = "Employee Testsson",
            SSN = "198905238604",
            PhoneNumber = "070 123 45 67",
            EmploymentDate = new(2026, 01, 01),
            Email = "employee@example.com",
            EmployeeNumber = employeeNumbers.Last(),
            EmploymentType = employmentTypes[0],
            PayrollDetail = new PayrollDetail()
            {
                Salary = 25000,
                BankAccount = "80080080",
                TaxRate = 0.32m
            },
            Title = titles.Find(t => t.Name == "Machine Operator")!
        };

        List<Employee> employees = [ceo, .. administrators, .. machineOperators, testEmployee];

        return employees;
    }

    public List<Customer> GenerateCustomers(List<string> customerNumbers)
    {
        int customerId = 0;

        var customerGenerator = new Faker<Customer>()
            .RuleFor(c => c.Name, f => f.Person.FullName)
            .RuleFor(c => c.Address, f => f.Address.StreetAddress())
            .RuleFor(c => c.PhoneNumber, f => f.Phone.PhoneNumber())
            .RuleFor(c => c.Email, f => f.Person.Email)
            .RuleFor(c => c.CustomerNumber, f => customerNumbers[customerId++]);

        List<Customer> customers = customerGenerator.Generate(customerNumbers.Count - 1);

        var testCustomer = new Customer()
        {
            Name = "Customer Testsson",
            Address = "Testgatan 1",
            PhoneNumber = "070-123 45 67",
            Email = "customer@example.com",
            CustomerNumber = customerNumbers.Last()
        };

        customers.Add(testCustomer);

        return customers;
    }

    public List<Machine> GenerateMachines(List<Employee> employees)
    {

        List<string> machineNames = ["Forklift FL", "Bulldozer BD", "Excavator XV", "Cranelift CL", "Wheelloader WL", "Dumper D", "Tractor T"];


        List<Machine> machines = [];

        for (int i = 0; i < employees.Count; i++)
        {

            int machineNumber = Random.Shared.Next(machineNames.Count);

            Machine machine = new()
            {
                Name = machineNames[machineNumber] + Random.Shared.Next(0, 9999).ToString("0000"),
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

        DateTime startDate = new(2026, 12, 1);

        var bookingGenerator = new Faker<Booking>()
            .RuleFor(b => b.StartTime, f => startDate.AddDays(invoiceIndex).AddHours(f.Random.Number(8, 15)))
            .RuleFor(b => b.EndTime, (f, b) => new DateTime(b.StartTime.Year, b.StartTime.Month, b.StartTime.Day, f.Random.Number(b.StartTime.Hour + 1, 16), 0, 0))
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
                    CustomerName = b.Customer!.Name,
                    CustomerAddress = b.Customer.Address,
                    CustomerPhoneNumber = b.Customer.PhoneNumber,
                    CustomerEmail = b.Customer.Email,
                    CustomerNumber = b.Customer.CustomerNumber
                };

                b.Invoice = invoice;
                invoiceIndex++;
            });

        return bookingGenerator.Generate(invoiceNumbers.Count);
    }
}
