"""
Завдання 5. Підрахунок викликів функцій через ast
Мета: познайомитися з абстрактним синтаксичним деревом і навчитися робити
простий аналіз коду.

"""

import ast


# Рівень 1
code = """
result = max(10, 20)
print("Hello, world!")
foo(1, 2, 3)
x = add(a, b)
"""

tree = ast.parse(code)
print("======== Рівень 1 ========")
print("Абстрактне синтаксичне дерево (ast.dump):")
print(ast.dump(tree, indent=2))


# Рівень 2
class CallCounter(ast.NodeVisitor):

    def __init__(self):
        self.count = 0

    def visit_Call(self, node):
        self.count += 1
        self.generic_visit(node)


counter = CallCounter()
counter.visit(tree)
print("\n======== Рівень 2 ========")
print(f"Кількість викликів функцій: {counter.count}")

# Змінити код і перевірити, як змінюється результат
code_modified = """
result = max(10, 20)
print("Hello, world!")
foo(1, 2, 3)
x = add(a, b)
y = len([1, 2, 3])
"""
tree_modified = ast.parse(code_modified)
counter2 = CallCounter()
counter2.visit(tree_modified)
print(f"Кількість викликів після зміни коду: {counter2.count}")


# Рівень 3
class CallCounterDetailed(ast.NodeVisitor):

    def __init__(self):
        self.count = 0
        self.names = []

    def visit_Call(self, node):
        self.count += 1
        if isinstance(node.func, ast.Name):
            self.names.append(node.func.id)
        elif isinstance(node.func, ast.Attribute):
            self.names.append(node.func.attr)
        self.generic_visit(node)


detailed = CallCounterDetailed()
detailed.visit(tree)
unique_names = set(detailed.names)

print("\n======== Рівень 3 ========")
print(f"Загальна кількість викликів: {detailed.count}")
print(f"Список імен викликаних функцій: {detailed.names}")
print(f"Множина унікальних імен: {unique_names}")

print("""
Висновок (Рівень 3):
- Аналіз через ast відрізняється від 'пошуку по тексту' тим, що розбирає
  структуру програми (дерево), а не шукає рядки. ast розуміє контекст:
  що є викликом функції, а що просто текстом або коментаром.
- Подібний підхід використовується в лінтерах (pylint),
  форматерах (black) та інструментах рефакторинга для аналізу
  та перетворення коду без його виконання.
""")
