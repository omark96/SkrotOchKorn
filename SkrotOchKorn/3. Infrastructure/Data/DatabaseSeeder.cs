using System.Data;
using Application.Services;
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
            List<ApplicationUser> users = await GenerateUsersAsync(30, "Employee");
            
            List<string> employeeNumbers = [];
            for (int i = 0; i < users.Count; i++)
            {
                var employeeNumber = await employeeService.NewEmployeeNumber();
                employeeNumbers.Add(employeeNumber);
            }
            List<Title> titles = await titleService.GetAllAsync();
            List<EmploymentType> employmentTypes = await employmentTypeService.GetAllAsync();
            var employees = await GenerateEmployeesAsync(users, titles, employmentTypes, employeeNumbers);
            await context.Employees.AddRangeAsync(employees);
            await context.SaveChangesAsync();
        }

        if (!context.Customers.Any())
        {
            List<ApplicationUser> users = await GenerateUsersAsync(70, "Customer");

            List<string> customerNumbers = [];
            for(int i = 0; i < users.Count; i++)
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
        List<string> employmentTypeNames = ["Permanent employment", "Hourly Employment"];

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

    public async Task<List<Employee>> GenerateEmployeesAsync(List<ApplicationUser> users, List<Title> titles, List<EmploymentType> employmentTypes, List<string> employeeNumbers)
    {
        int employeeId = 0;

        var employeeGenerator = new Faker<Employee>()
            .RuleFor(e => e.Name, f => f.Name.FullName())
            .RuleFor(e => e.SSN, f => f.Person.Personnummer())
            .RuleFor(e => e.PhoneNumber, f => f.Phone.PhoneNumber())
            .RuleFor(e => e.EmploymentDate, f => f.Date.Past(5))
            .RuleFor(e => e.Email, f => users[employeeId].Email)
            .RuleFor(e => e.UserId, f => users[employeeId].Id)
            .RuleFor(e => e.EmployeeNumber, f => employeeNumbers[employeeId++])
            .RuleFor(e => e.Title, f => f.PickRandom(titles))
            .RuleFor(e => e.EmploymentType, f => f.PickRandom(employmentTypes));

        List<Employee> employees = employeeGenerator.Generate(users.Count);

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
}
