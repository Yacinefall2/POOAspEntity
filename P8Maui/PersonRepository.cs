using SQLite;
namespace P8Maui;

public class Person
{
    [PrimaryKey, AutoIncrement] public int Id { get; set; }
    [MaxLength(200)] public string Name { get; set; } = "";
}

public class PersonRepository
{
    readonly SQLiteAsyncConnection connection;
    readonly Lazy<Task<CreateTableResult>> initialization;
    public PersonRepository(string databasePath)
    {
        connection = new SQLiteAsyncConnection(databasePath);
        initialization = new Lazy<Task<CreateTableResult>>(() => connection.CreateTableAsync<Person>());
    }
    public async Task AddNewPerson(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Saisissez un nom.");
        await initialization.Value;
        await connection.InsertAsync(new Person { Name = name.Trim() });
    }
    public async Task<List<Person>> GetAllPeople()
    {
        await initialization.Value;
        return await connection.Table<Person>().OrderBy(p => p.Name).ToListAsync();
    }
}
