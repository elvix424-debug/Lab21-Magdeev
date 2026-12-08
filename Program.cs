bool InsertTaskSafe(List<string> tasks, int index, string title)
{
    if (index < 0 || index > tasks.Count)
    {
        return false;
    }

    tasks.Insert(index, title);
    return true;
}

void PrintTasks(List<string> tasks)
{
    if (tasks.Count == 0)
    {
        Console.WriteLine("Список пуст");
        return;
    }

    for (int i = 0; i < tasks.Count; i++)
    {
        Console.WriteLine($"{i}: {tasks[i]}");
    }
}

bool RemoveTaskAtSafe(List<string> tasks, int index)
{
    if (index < 0 || index >= tasks.Count)
    {
        return false;
    }

    tasks.RemoveAt(index);
    return true;

}



Console.Write("Сколько задач добавить сначала: ");
int count = Convert.ToInt32(Console.ReadLine());

List<string> tasks = new List<string>();

for (int i = 0; i < count; i++)
{
    Console.Write($"Задача {i + 1}: ");
    string title = Console.ReadLine() ?? "";
    tasks.Add(title);
}

// 1
PrintTasks(tasks);

// 2
Console.Write("Название новой задачи: ");
string newTask = Console.ReadLine();
tasks.Add(newTask);
Console.WriteLine("Задача добавлена");

// 3
Console.Write("Название задачи для вставки: ");
string insTitle = Console.ReadLine() ?? "";
Console.Write("Индекс вставки: ");
int insIndex = Convert.ToInt32(Console.ReadLine());

if (InsertTaskSafe(tasks, insIndex, insTitle))
    Console.WriteLine("Задача вставлена.");
else
    Console.WriteLine("Недопустимый индекс вставки.");

// 4
Console.Write("Название задачи для удаления: ");
string RemTask = Console.ReadLine() ?? "";
if (tasks.Remove(RemTask))
{
    Console.WriteLine("Первое совпадение удалено");
}
else
{
    Console.WriteLine("Задача не найдена");
}

// 5
Console.Write("Введите индекс задачи для удаления: ");
int RemIndex = Convert.ToInt32(Console.ReadLine());

if (RemoveTaskAtSafe(tasks, RemIndex))
{
    Console.WriteLine("Задача по индексу удалена");
}
else
{
    Console.WriteLine("Недопустимый индекс удаления");
}

// 6
Console.Write("Название задачи для поиска: ");
string searchTit = Console.ReadLine() ?? "";

int foundIndex = tasks.IndexOf(searchTit);

if (foundIndex != -1)
    Console.WriteLine($"Первый индекс: {foundIndex}");
else
    Console.WriteLine("Задача не найдена.");

// 7
Console.WriteLine($"Количество элементов: {tasks.Count}");
PrintTasks(tasks);


