"""
Завдання 4. Інспекція функцій модуля через inspect
Мета: навчитися використовувати рефлексію для аналізу функцій у модулі.

"""

import inspect

import utils


# Рівень 1
def list_function_names(module):
    functions = inspect.getmembers(module, inspect.isfunction)
    print("Функції у модулі:", module.__name__)
    for name, _ in functions:
        print(f"  - {name}")


# Рівень 2
def print_function_info(module):
    functions = inspect.getmembers(module, inspect.isfunction)
    print("\nДетальна інформація про функції:")
    for name, func in functions:
        signature = inspect.signature(func)
        doc = inspect.getdoc(func) or "Документація відсутня"
        print(f"\nФункція: {name}")
        print(f"  Сигнатура: {name}{signature}")
        print(f"  Опис: {doc}")


# Рівень 3
def generate_doc(module, prefix=None):
    functions = inspect.getmembers(module, inspect.isfunction)
    if prefix:
        functions = [(n, f) for n, f in functions if n.startswith(prefix)]
        print(f"\nДокументація для функцій з префіксом '{prefix}':")
    else:
        print("\nДокументація для всіх функцій:")

    for name, func in functions:
        signature = inspect.signature(func)
        doc = inspect.getdoc(func) or "Документація відсутня"
        print(f"\nФункція: {name}")
        print(f"  Сигнатура: {name}{signature}")
        print(f"  Опис: {doc}")


if __name__ == "__main__":
    print("======== Рівень 1 ========")
    list_function_names(utils)

    print("\n======== Рівень 2 ========")
    print_function_info(utils)

    print("\n======== Рівень 3 ========")
    generate_doc(utils)  # усі функції
    generate_doc(utils, prefix="calc_")  # тільки calc_*
    generate_doc(utils, prefix="str_")   # тільки str_*

    print("""
Висновок (Рівень 3):
- Як подібний підхід можна використовувати для автогенерації документації
  в реальних проєктах: сканувати модулі, збирати сигнатури та опис
  функцій і формувати з них документацію (наприклад, у форматі Markdown або автоматизовані API-документації).
- Фільтрація за префіксом дозволяє документувати лише частину функцій
  (наприклад, тільки публічні API, функції певного блоку тощо).
""")
