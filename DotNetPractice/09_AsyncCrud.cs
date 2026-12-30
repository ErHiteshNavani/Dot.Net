// 9_asyncCrud.cs - CRUD in memory with async / await.
using System.Diagnostics;

namespace DotNetPractice;

public static class AsyncCrud
{
    public static async Task RunAsync(string[] args)
    {
        var repository = new PersonRepository([new(1, "Asha", 30), new(2, "Ravi", 40), new(3, "Meera", 25)]);

        while (true)
        {
            var choice = Ask("\n1 = create, 2 = list, 3 = update, 4 = delete, 5 = read many at once, Q = quit").ToUpper();
            if (choice == "Q") break;
            try
            {
                if (choice == "1")
                    Console.WriteLine($"Created id {await repository.Create(Ask("Name"), int.Parse(Ask("Age")))}");
                else if (choice == "2")
                    foreach (var p in await repository.ReadAll()) Console.WriteLine($"  {p}");
                else if (choice == "3")
                    Console.WriteLine(await repository.Update(new(int.Parse(Ask("Id")), Ask("Name"), int.Parse(Ask("Age")))) ? "Updated" : "Not found");
                else if (choice == "4")
                    Console.WriteLine(await repository.Delete(int.Parse(Ask("Id"))) ? "Deleted" : "Not found");
                else if (choice == "5")
                {
                    var ids = Ask("Ids separated by commas").Split(',').Select(int.Parse);
                    var watch = Stopwatch.StartNew();
                    // All reads start now and are awaited together, so it takes about 1 second, not 1 per id.
                    foreach (var p in await Task.WhenAll(ids.Select(repository.Read)))
                        Console.WriteLine($"  {p?.ToString() ?? "not found"}");
                    Console.WriteLine($"Took {watch.Elapsed.TotalSeconds:F2} s");
                }
            }
            catch (FormatException) { Console.WriteLine("Please type a number."); }
        }

        static string Ask(string label)
        {
            Console.Write($"{label}: ");
            return Console.ReadLine()?.Trim() ?? "Q";
        }
    }

    record Person(int Id, string Name, int Age);

    class PersonRepository(Person[] seed)
    {
        static readonly TimeSpan Delay = TimeSpan.FromSeconds(1);        // wait added to every read and change, to act like a slow database
        readonly Dictionary<int, Person> persons = seed.ToDictionary(p => p.Id);
        readonly SemaphoreSlim changes = new(1);                         // one change at a time (like asyncio.Lock)

        public async Task<Person?> Read(int id) { await Task.Delay(Delay); return persons.GetValueOrDefault(id); }
        public async Task<List<Person>> ReadAll() { await Task.Delay(Delay); return [.. persons.Values]; }

        public Task<int> Create(string name, int age) => Change(() =>
        {
            var id = persons.Keys.DefaultIfEmpty(0).Max() + 1;
            persons[id] = new(id, name, age);
            return id;
        });

        public Task<bool> Update(Person person) => Change(() =>
        {
            if (!persons.ContainsKey(person.Id)) return false;
            persons[person.Id] = person;
            return true;
        });

        public Task<bool> Delete(int id) => Change(() => persons.Remove(id));

        async Task<T> Change<T>(Func<T> action)
        {
            await changes.WaitAsync();
            try { await Task.Delay(Delay); return action(); }
            finally { changes.Release(); }
        }
    }
}
