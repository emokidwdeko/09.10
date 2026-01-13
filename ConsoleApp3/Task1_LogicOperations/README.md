# Задание 1: Логические операции

## Постановка задачи
Реализовать функции для основных логических операций: AND, OR, NOT, импликация, эквивалентность.

## Алгоритм работы
- **AND**: true только когда оба операнда true
- **OR**: true когда хотя бы один операнд true  
- **NOT**: инвертирует значение
- **IMPLICATION**: false только когда a=true, b=false
- **EQUIVALENCE**: true когда оба операнда равны

## Пример использования
```csharp
bool result = LogicOperations.Implication(true, false); // false