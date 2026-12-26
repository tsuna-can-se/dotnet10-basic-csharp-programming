using Ex15_02;

// OrderByを2回つなげて並べ替える回答例
// OrderByを続けて呼び出すと、後に記述したOrderByの並べ替えが優先されます。
// そのため、部署コードの昇順に並んだうえで、同じ部署内では年齢の昇順に並びます。
//var youngWorkers = Data.Employees
//    .Where(employee => employee.Age < 40)
//    .OrderBy(employee => employee.Age)
//    .OrderBy(employee => employee.DepartmentCode)
//    .Select(employee => new Worker(
//        employee.LastName + " " + employee.FirstName,
//        employee.Age,
//        Data.Departments[employee.DepartmentCode]));

// ThenByを利用して並べ替える回答例
// 部署コードの昇順に並べ替え、同じ部署内では年齢の昇順に並べ替えます。
var youngWorkers = Data.Employees
    .Where(employee => employee.Age < 40)
    .OrderBy(employee => employee.DepartmentCode)
    .ThenBy(employee => employee.Age)
    .Select(employee => new Worker(
        employee.LastName + " " + employee.FirstName,
        employee.Age,
        Data.Departments[employee.DepartmentCode]));

foreach (var worker in youngWorkers)
{
    Console.WriteLine(worker);
}
