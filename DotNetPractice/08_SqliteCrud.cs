// 8_sqliteCrud.cs - CRUD on SQLite for Person and Employee, with transactions.
using Microsoft.Data.Sqlite;

namespace DotNetPractice;

public static class SqliteCrud
{
    public static void Run(string[] args)
    {
        var folder = Path.Combine(Paths.Root, "Data");
        Directory.CreateDirectory(folder);
        using var db = new SqliteConnection($"Data Source={Path.Combine(folder, "crud.db")};Foreign Keys=True");
        db.Open();

        Run("CREATE TABLE IF NOT EXISTS person (id INTEGER PRIMARY KEY AUTOINCREMENT, name TEXT NOT NULL, age INTEGER NOT NULL CHECK (age BETWEEN 0 AND 150))");
        Run("CREATE TABLE IF NOT EXISTS employee (person_id INTEGER PRIMARY KEY REFERENCES person(id) ON DELETE CASCADE, emp_id TEXT NOT NULL UNIQUE COLLATE NOCASE, salary REAL NOT NULL CHECK (salary >= 0))");

        while (true)
        {
            var choice = Ask("\n1 = create person, 2 = create employee, 3 = list, 4 = update, 5 = delete, Q = quit").ToUpper();
            if (choice == "Q") break;
            try
            {
                switch (choice)
                {
                    case "1":
                        Run("INSERT INTO person (name, age) VALUES ($n, $a)", null, ("$n", Ask("Name")), ("$a", int.Parse(Ask("Age"))));
                        break;
                    case "2":
                        // Two inserts in one transaction: both are saved, or neither.
                        using (var transaction = db.BeginTransaction())
                        {
                            Run("INSERT INTO person (name, age) VALUES ($n, $a)", transaction, ("$n", Ask("Name")), ("$a", int.Parse(Ask("Age"))));
                            Run("INSERT INTO employee VALUES (last_insert_rowid(), $e, $s)", transaction, ("$e", Ask("EmpId")), ("$s", double.Parse(Ask("Salary"))));
                            transaction.Commit();   // without this, leaving the block rolls back
                        }
                        break;
                    case "3":
                        List();
                        break;
                    case "4":
                        Run("UPDATE person SET name = $n, age = $a WHERE id = $id", null,
                            ("$id", int.Parse(Ask("Id"))), ("$n", Ask("New name")), ("$a", int.Parse(Ask("New age"))));
                        break;
                    case "5":
                        Run("DELETE FROM person WHERE id = $id", null, ("$id", int.Parse(Ask("Id"))));
                        break;
                }
            }
            catch (Exception error) when (error is SqliteException or FormatException)
            {
                Console.WriteLine($"Nothing was changed: {error.Message}");
            }
        }

        static string Ask(string label)
        {
            Console.Write($"{label}: ");
            return Console.ReadLine()?.Trim() ?? "Q";
        }

        void Run(string sql, SqliteTransaction? transaction = null, params (string Name, object Value)[] parameters)
        {
            using var command = db.CreateCommand();
            command.CommandText = sql;
            command.Transaction = transaction;
            foreach (var p in parameters) command.Parameters.AddWithValue(p.Name, p.Value);   // parameters stop SQL injection
            var rows = command.ExecuteNonQuery();
            if (!sql.StartsWith("CREATE")) Console.WriteLine($"{rows} row(s) affected.");
        }

        void List()
        {
            using var command = db.CreateCommand();
            command.CommandText = "SELECT p.id, p.name, p.age, e.emp_id, e.salary FROM person p LEFT JOIN employee e ON e.person_id = p.id ORDER BY p.id";
            using var reader = command.ExecuteReader();
            while (reader.Read())
                Console.WriteLine($"  {reader["id"]}: {reader["name"]}, {reader["age"]} {reader["emp_id"]} {reader["salary"]}");
        }
    }
}
