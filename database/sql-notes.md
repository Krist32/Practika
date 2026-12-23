# SQL notes

Учебная БД: PracticeDB. Скрипт создания — init.sql.
Все запросы выполнялись в SSMS (SQL Server, localhost\SQLEXPRESS).

---

## Task 01 — Создание базы и таблиц

### SQL
SELECT name FROM sys.tables ORDER BY name;

### Результат
Departments, EmployeeProjects, Employees, Projects

### Вывод
База PracticeDB создана, 4 таблицы с PK/FK, включая самоссылку ManagerId → Employees.

---

## Task 02 — INSERT: заполнение данными

### SQL
SELECT 'Departments' AS T, COUNT(*) AS C FROM Departments
UNION ALL SELECT 'Employees', COUNT(*) FROM Employees
UNION ALL SELECT 'Projects', COUNT(*) FROM Projects
UNION ALL SELECT 'EmployeeProjects', COUNT(*) FROM EmployeeProjects;

### Результат
Departments 4, Employees 10, Projects 5, EmployeeProjects 14

### Вывод
Данные загружены через INSERT INTO ... VALUES (несколько строк в одном запросе).

---

## Task 03 — SELECT + WHERE

### SQL
SELECT EmployeeId, EmployeeName, Salary FROM Employees WHERE Salary > 50000;
SELECT EmployeeId, EmployeeName, HireDate FROM Employees WHERE YEAR(HireDate) = 2023;
SELECT EmployeeId, EmployeeName FROM Employees WHERE EmployeeName LIKE N'А%';
SELECT EmployeeId, EmployeeName FROM Employees WHERE DepartmentId = 2;
SELECT EmployeeId, EmployeeName, Salary FROM Employees WHERE Salary BETWEEN 40000 AND 60000;

### Результат
Запросы возвращают ожидаемых сотрудников (зарплата > 50000, 2023 год, имя на «А», отдел 2, диапазон 40000–60000).

### Вывод
WHERE, YEAR, LIKE, BETWEEN работают по условиям.

---

## Task 04 — ORDER BY + TOP

### SQL
SELECT TOP (3) EmployeeName, Salary FROM Employees ORDER BY Salary DESC;
SELECT TOP (5) EmployeeName, HireDate FROM Employees ORDER BY HireDate ASC;
SELECT EmployeeName, DepartmentId, Salary FROM Employees ORDER BY DepartmentId ASC, Salary DESC;

### Результат
Топ-3 по зарплате: Алексей Лебедев (90000), Пётр Сидоров (72000), Анна Иванова (65000).

### Вывод
TOP ограничивает число строк, ORDER BY задаёт порядок.

---

## Task 05 — Агрегация

### SQL
SELECT
    COUNT(*) AS TotalEmployees,
    SUM(Salary) AS SumSalary,
    ROUND(AVG(Salary), 2) AS AvgSalary,
    MIN(Salary) AS MinSalary,
    MAX(Salary) AS MaxSalary,
    SUM(CASE WHEN Salary > 50000 THEN 1 ELSE 0 END) AS Over50000
FROM Employees;

### Результат
TotalEmployees = 10, SumSalary = 589000.00, AvgSalary = 58900.00, MinSalary = 43000.00, MaxSalary = 90000.00, Over50000 = 6

### Вывод
Агрегатные функции считают по всем строкам; ROUND округляет; CASE внутри SUM — условный подсчёт.

---

## Task 06 — GROUP BY

### SQL
SELECT
    DepartmentId,
    COUNT(*) AS EmployeeCount,
    ROUND(AVG(Salary), 2) AS AvgSalary,
    SUM(Salary) AS TotalSalary
FROM Employees
GROUP BY DepartmentId
ORDER BY AvgSalary DESC;

### Результат
4 → 1 сотр., 90000; 1 → 4 сотр., 60000; 2 → 3 сотр., 57000; 3 → 2 сотр., 44000.

### Вывод
GROUP BY группирует строки по отделу; агрегаты считаются по группам.

---

## Task 07 — GROUP BY + HAVING

### SQL
SELECT DepartmentId, COUNT(*) AS Cnt FROM Employees GROUP BY DepartmentId HAVING COUNT(*) > 2;
SELECT DepartmentId, ROUND(AVG(Salary),2) AS AvgSal FROM Employees GROUP BY DepartmentId HAVING AVG(Salary) > 55000;
SELECT DepartmentId, SUM(Salary) AS SumSal FROM Employees GROUP BY DepartmentId HAVING SUM(Salary) > 150000;

### Результат
COUNT>2: отделы 1 и 2; AVG>55000: отделы 4 и 1; SUM>150000: отделы 1 и 2.

### Вывод
HAVING фильтрует группы после GROUP BY.

---

## Task 08 — INNER JOIN

### SQL
SELECT e.EmployeeName, d.DepartmentName, e.Salary
FROM Employees e
INNER JOIN Departments d ON e.DepartmentId = d.DepartmentId
ORDER BY d.DepartmentName ASC, e.Salary DESC;

### Результат
10 строк — у каждого сотрудника есть название отдела.

### Вывод
INNER JOIN возвращает только совпадающие строки.

---

## Task 09 — LEFT JOIN

### SQL
SELECT e.EmployeeId, e.EmployeeName
FROM Employees e
LEFT JOIN EmployeeProjects ep ON e.EmployeeId = ep.EmployeeId
WHERE ep.EmployeeId IS NULL;

### Результат
Сотрудники без проектов: Наталья Соколова (EmployeeId = 9).

### Вывод
LEFT JOIN + IS NULL — отсутствие связанных записей.

---

## Task 10 — Множественный JOIN
### SQL
SELECT e.EmployeeName, d.DepartmentName, p.ProjectName, ep.Hours
FROM Employees e
INNER JOIN Departments d ON e.DepartmentId = d.DepartmentId
INNER JOIN EmployeeProjects ep ON e.EmployeeId = ep.EmployeeId
INNER JOIN Projects p ON ep.ProjectId = p.ProjectId
ORDER BY d.DepartmentName ASC, e.EmployeeName ASC, p.ProjectName ASC;

### Результат
14 строк — все назначения с сотрудником, отделом, проектом и часами.

### Вывод
Множественный JOIN соединяет 4 таблицы по цепочке FK.

---

## Task 11 — Self-join: иерархия руководителей

### SQL
SELECT e.EmployeeName, m.EmployeeName AS ManagerName
FROM Employees e
LEFT JOIN Employees m ON e.ManagerId = m.EmployeeId
ORDER BY e.EmployeeId;

### Результат
Для сотрудников с ManagerId указан руководитель, для остальных — NULL.

### Вывод
Self-join — соединение таблицы с самой собой через алиасы.

---

## Task 12 — Подзапросы в WHERE

### SQL
SELECT EmployeeName, Salary FROM Employees
WHERE Salary > (SELECT AVG(Salary) FROM Employees);

SELECT EmployeeName, Salary FROM Employees
WHERE Salary = (SELECT MAX(Salary) FROM Employees);

### Результат
Выше средней зарплаты — 5 сотрудников; с максимальной — Алексей Лебедев (90000).

### Вывод
Подзапрос в WHERE вычисляется один раз и возвращает скаляр.

---

## Task 13 — Скалярный подзапрос в SELECT

### SQL
SELECT e.EmployeeName, e.Salary, e.DepartmentId,
       ROUND(e.Salary - (SELECT AVG(e2.Salary) FROM Employees e2 WHERE e2.DepartmentId = e.DepartmentId), 2) AS DiffFromAvg
FROM Employees e
ORDER BY e.DepartmentId, e.EmployeeName;

### Результат
Для каждого сотрудника — разница между его зарплатой и средней по его отделу.

### Вывод
Скалярный подзапрос в SELECT вычисляется для каждой строки.

---

## Task 14 — EXISTS / NOT EXISTS

### SQL
SELECT e.EmployeeId, e.EmployeeName FROM Employees e
WHERE EXISTS (SELECT 1 FROM EmployeeProjects ep WHERE ep.EmployeeId = e.EmployeeId);

SELECT e.EmployeeId, e.EmployeeName FROM Employees e
WHERE NOT EXISTS (SELECT 1 FROM EmployeeProjects ep WHERE ep.EmployeeId = e.EmployeeId);

### Результат
Совпадает с Task 08 (есть проекты) и Task 09 (нет проектов).

### Вывод
EXISTS проверяет наличие строки в коррелированном подзапросе.

---

## Task 15 — UNION / UNION ALL

### SQL
SELECT EmployeeName FROM Employees WHERE Salary > 60000
UNION
SELECT EmployeeName FROM Employees WHERE HireDate < '2022-01-01';

SELECT EmployeeName FROM Employees WHERE Salary > 60000
UNION ALL
SELECT EmployeeName FROM Employees WHERE HireDate < '2022-01-01';

### Результат
UNION — уникальные строки (меньше), UNION ALL — с дубликатами (больше).

### Вывод
UNION удаляет дубликаты, UNION ALL — нет.

---

## Task 16 — UPDATE

### SQL
SELECT EmployeeId, EmployeeName, Salary FROM Employees WHERE DepartmentId = 1;
UPDATE Employees SET Salary = Salary * 1.10 WHERE DepartmentId = 1;
SELECT EmployeeId, EmployeeName, Salary FROM Employees WHERE DepartmentId = 1;

SELECT EmployeeId, EmployeeName, Salary FROM Employees WHERE HireDate < '2022-01-01';
UPDATE Employees SET Salary = Salary + 5000 WHERE HireDate < '2022-01-01';
SELECT EmployeeId, EmployeeName, Salary FROM Employees WHERE HireDate < '2022-01-01';

UPDATE Employees SET HireDate = '2022-02-01' WHERE EmployeeId = 4;

### Результат
Зарплаты изменились только у целевых строк; SELECT до/после подтверждает.

### Вывод
UPDATE ... WHERE изменяет только подходящие строки.

---

## Task 17 — DELETE

### SQL
SELECT * FROM EmployeeProjects WHERE Hours = 0;
DELETE FROM EmployeeProjects WHERE Hours = 0;

SELECT * FROM Employees WHERE EmployeeId = 9;
DELETE FROM EmployeeProjects WHERE EmployeeId = 9;
DELETE FROM Employees WHERE EmployeeId = 9;

### Результат
Удалены только целевые строки, FK не нарушены.

### Вывод
Перед удалением родительской строки удаляются дочерние.

---

## Task 18 — Транзакция

### SQL
BEGIN TRANSACTION;
UPDATE Employees SET Salary = Salary + 1000 WHERE EmployeeId = 1;
SELECT Salary FROM Employees WHERE EmployeeId = 1;
ROLLBACK;

BEGIN TRANSACTION;
UPDATE Employees SET Salary = Salary + 1000 WHERE EmployeeId = 1;
COMMIT;
SELECT Salary FROM Employees WHERE EmployeeId = 1;
### Результат
После ROLLBACK значение исходное; после COMMIT — изменённое.

### Вывод
Транзакция позволяет откатить или зафиксировать изменения.

---

## Task 19 — VIEW

### SQL
CREATE VIEW vw_EmployeeDetails AS
SELECT e.EmployeeName, d.DepartmentName, p.ProjectName, ep.Hours
FROM Employees e
INNER JOIN Departments d ON e.DepartmentId = d.DepartmentId
INNER JOIN EmployeeProjects ep ON e.EmployeeId = ep.EmployeeId
INNER JOIN Projects p ON ep.ProjectId = p.ProjectId;
GO

SELECT * FROM vw_EmployeeDetails;

DROP VIEW vw_EmployeeDetails;

### Результат
Представление возвращает данные как обычный запрос; DROP VIEW выполняется без ошибок.

### Вывод
VIEW — сохранённый запрос, не хранит данные.

---

## Task 20 — Индексы

### SQL
CREATE INDEX IX_Employees_DepartmentId ON Employees(DepartmentId);
CREATE INDEX IX_Employees_Salary ON Employees(Salary);

SET STATISTICS IO ON;
SELECT EmployeeName, Salary FROM Employees WHERE DepartmentId = 1 AND Salary > 50000;
SET STATISTICS IO OFF;

### Результат
Сравнение logical reads до/после показывает уменьшение при использовании индексов.

### Вывод
Индексы ускоряют поиск, но замедляют INSERT/UPDATE.

---

## Task 21 — Хранимые процедуры

### SQL
CREATE PROCEDURE sp_GetEmployeesByDepartment @DeptId INT
AS BEGIN
    SELECT EmployeeId, EmployeeName, Salary FROM Employees WHERE DepartmentId = @DeptId;
END
GO

EXEC sp_GetEmployeesByDepartment @DeptId = 1;

CREATE PROCEDURE sp_GetAvgSalaryByDepartment @DeptId INT, @AvgSalary DECIMAL(10,2) OUTPUT
AS BEGIN
    SELECT @AvgSalary = AVG(Salary) FROM Employees WHERE DepartmentId = @DeptId;
END
GO

DECLARE @avg DECIMAL(10,2);
EXEC sp_GetAvgSalaryByDepartment @DeptId = 1, @AvgSalary = @avg OUTPUT;
SELECT @avg AS AvgSalary;

### Результат
Обе процедуры вызываются и возвращают корректные результаты.

### Вывод
Процедуры инкапсулируют SQL; OUTPUT-параметр возвращает значение.

---

## Task 22 — Функции

### SQL
CREATE FUNCTION fn_GetAnnualSalary(@MonthlySalary DECIMAL(10,2))
RETURNS DECIMAL(10,2) AS BEGIN RETURN @MonthlySalary * 12; END
GO

SELECT EmployeeName, Salary, dbo.fn_GetAnnualSalary(Salary) AS AnnualSalary FROM Employees;
GO

CREATE FUNCTION fn_GetEmployeesBySalaryRange(@Min DECIMAL(10,2), @Max DECIMAL(10,2))
RETURNS TABLE AS RETURN
    SELECT EmployeeId, EmployeeName, Salary FROM Employees WHERE Salary BETWEEN @Min AND @Max;
GO

SELECT * FROM dbo.fn_GetEmployeesBySalaryRange(40000, 60000);

### Результат
Скалярная функция работает в SELECT, табличная — в FROM.

### Вывод
Скалярная возвращает одно значение; табличная — таблицу.

---

## Task 23 — Оконные функции

### SQL
SELECT EmployeeName, DepartmentId, Salary,
       ROW_NUMBER() OVER (ORDER BY Salary DESC) AS rn,
       RANK() OVER (PARTITION BY DepartmentId ORDER BY Salary DESC) AS rnk,
       DENSE_RANK() OVER (PARTITION BY DepartmentId ORDER BY Salary DESC) AS drnk
FROM Employees
ORDER BY DepartmentId, Salary DESC;

### Результат
Ранги корректны; разница RANK и DENSE_RANK видна при равных зарплатах.

### Вывод
ROW_NUMBER — уникальный номер; RANK пропускает места; DENSE_RANK не пропускает.

---

## Task 24 — Оконные агрегаты

### SQL
SELECT EmployeeName, DepartmentId, Salary,
       SUM(Salary) OVER (PARTITION BY DepartmentId) AS DeptSum,
       AVG(Salary) OVER (PARTITION BY DepartmentId) AS DeptAvg,
       Salary - AVG(Salary) OVER (PARTITION BY DepartmentId) AS DiffFromAvg
FROM Employees
ORDER BY DepartmentId, Salary DESC;

### Результат
Оконные агрегаты совпадают с GROUP BY, отклонение корректно.

### Вывод
OVER (PARTITION BY ...) считает агрегат по группе без сворачивания строк.

---

## Task 25 — CTE

### SQL
WITH AvgSalary AS (SELECT AVG(Salary) AS AvgSal FROM Employees)
SELECT EmployeeName, Salary FROM Employees, AvgSalary WHERE Salary > AvgSal;

WITH DeptAvg AS (SELECT DepartmentId, AVG(Salary) AS AvgSal FROM Employees GROUP BY DepartmentId)
SELECT TOP (3) d.DepartmentName, da.AvgSal
FROM DeptAvg da INNER JOIN Departments d ON da.DepartmentId = d.DepartmentId
ORDER BY da.AvgSal DESC;

### Результат
CTE-версия возвращает тот же результат, что и подзапрос.
### Вывод
WITH делает запрос читаемее и переиспользуемым.

---

## Task 26 — CASE

### SQL
SELECT EmployeeName, Salary,
       CASE WHEN Salary > 60000 THEN 'High'
            WHEN Salary BETWEEN 40000 AND 60000 THEN 'Medium'
            ELSE 'Low' END AS SalaryLevel,
       HireDate,
       CASE WHEN HireDate < '2020-01-01' THEN 'Senior'
            WHEN HireDate BETWEEN '2020-01-01' AND '2022-12-31' THEN 'Mid'
            ELSE 'Junior' END AS Tenure
FROM Employees;

### Результат
Все категории назначены корректно.

### Вывод
CASE — условная логика в SELECT.

---

## Task 27 — Даты

### SQL
SELECT EmployeeName, HireDate,
       DATEDIFF(YEAR, HireDate, GETDATE()) AS YearsOfService,
       DATEDIFF(MONTH, HireDate, GETDATE()) AS MonthsOfService,
       DATEADD(YEAR, 1, HireDate) AS FirstAnniversary,
       FORMAT(HireDate, 'dd.MM.yyyy') AS HireDateFormatted
FROM Employees;

### Результат
Все вычисления корректны, формат даты соответствует шаблону.

### Вывод
DATEDIFF — разница в годах/месяцах; DATEADD — прибавить год; FORMAT — форматирование.

---

## Задания 28–30 (C# + SQL)

Код — в отдельном проекте DatabaseApp.  
Строка подключения — только через переменную окружения PRACTICE_DB_CONNECTION.