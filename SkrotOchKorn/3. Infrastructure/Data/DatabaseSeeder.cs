using Bogus;
using Bogus.Extensions.Sweden;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Data;

public class DatabaseSeeder
{
    private ApplicationDbContext context;
    private IEmployeeService employeeService;
    private IEmploymentTypeService employmentTypeService;
    private ITitleService titleService;

    public DatabaseSeeder(IServiceProvider serviceProvider)
    {
        context = serviceProvider.GetRequiredService<ApplicationDbContext>();
        employmentTypeService = serviceProvider.GetRequiredService<IEmploymentTypeService>();
        titleService = serviceProvider.GetRequiredService<ITitleService>();
        employeeService = serviceProvider.GetRequiredService<IEmployeeService>();
    }

    public async Task Seed()
    {

        context.Database.Migrate();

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
            int employeeCount = 20;
            List<string> employeeNumbers = [];
            for (int i = 0; i < employeeCount; i++)
            {
                var employeeNumber = await employeeService.NewEmployeeNumber();
                employeeNumbers.Add(employeeNumber);
            }
            List<Title> titles = await titleService.GetAllAsync();
            List<EmploymentType> employmentTypes = await employmentTypeService.GetAllAsync();
            var employees = await GenerateEmployeesAsync(20, titles, employmentTypes, employeeNumbers);
            await context.Employees.AddRangeAsync(employees);
            await context.SaveChangesAsync();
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

    public async Task<List<Employee>> GenerateEmployeesAsync(int amount, List<Title> titles, List<EmploymentType> employmentTypes, List<string> employeeNumbers)
    {
        int employeeId = 0;

        var employeeGenerator = new Faker<Employee>()
            .RuleFor(e => e.Name, f => f.Name.FullName())
            .RuleFor(e => e.SSN, f => f.Person.Personnummer())
            .RuleFor(e => e.Email, f => f.Internet.Email())
            .RuleFor(e => e.PhoneNumber, f => f.Phone.PhoneNumber())
            .RuleFor(e => e.EmploymentDate, f => f.Date.Past(5))
            .RuleFor(e => e.EmployeeNumber, f => employeeNumbers[employeeId++])
            .RuleFor(e => e.UserId, f => employeeId.ToString())
            .RuleFor(e => e.Title, f => f.PickRandom(titles))
            .RuleFor(e => e.EmploymentType, f => f.PickRandom(employmentTypes));

        List<Employee> employees = employeeGenerator.Generate(amount);

        return employees;
    }

    public async Task<List<Machine>> GenerateMachines(int amount)
    {
        List<Machine> machines = [];
        for (int i = 0; i < amount; i++)
        {
            Machine machine = new()
            {

            };
            machines.Add(machine);
        }
        return machines;
    }
}
