"""
Завдання 1. Декоратори для логування та вимірювання часу
Мета: закріпити розуміння декораторів, *args / **kwargs, замикань.

"""

import time
import functools


# Рівень 1
def log_call_v1(func):
    @functools.wraps(func)
    def wrapper(*args, **kwargs):
        print(f"Виклик функції: {func.__name__}")
        print(f"  аргументи: args={args}, kwargs={kwargs}")
        result = func(*args, **kwargs)
        print(f"  результат: {result}")
        return result
    return wrapper


@log_call_v1
def add_v1(a, b):
    return a + b


@log_call_v1
def multiply_v1(a, b, c=1):
    return a * b * c


@log_call_v1
def greet_v1(name, greeting="Привіт"):
    return f"{greeting}, {name}!"


# Рівень 2
def log_call_v2(debug=False):
    def decorator(func):
        @functools.wraps(func)
        def wrapper(*args, **kwargs):
            if debug:
                arg_types = ", ".join(
                    f"{a!r}: {type(a).__name__}" for a in args
                )
                kw_types = ", ".join(
                    f"{k}={v!r}: {type(v).__name__}" for k, v in kwargs.items()
                )
                print(f"--- Детальний лог виклику: {func.__name__} ---")
                print(f"  аргументи (типи): {arg_types}")
                if kw_types:
                    print(f"  іменовані аргументи (типи): {kw_types}")
            else:
                print(f"--> {func.__name__}(args={args}, kwargs={kwargs})")

            result = func(*args, **kwargs)

            if debug:
                print(f"  результат: {result!r} (тип: {type(result).__name__})")
                print(f"--- Кінець логу: {func.__name__} ---\n")
            else:
                print(f"--> результат: {result}\n")
            return result
        return wrapper
    return decorator


@log_call_v2(debug=True)
def add_v2(a, b):
    return a + b


@log_call_v2(debug=False)
def multiply_v2(a, b, c=1):
    return a * b * c


@log_call_v2(debug=True)
def greet_v2(name, greeting="Привіт"):
    return f"{greeting}, {name}!"


# Рівень 3
def measure_time(func):
    @functools.wraps(func)
    def wrapper(*args, **kwargs):
        start = time.time()
        result = func(*args, **kwargs)
        elapsed = time.time() - start
        print(f"[measure_time] {func.__name__} виконався за {elapsed:.6f} сек")
        return result
    return wrapper


@log_call_v2(debug=True)
@measure_time
def heavy_loop(n):
    total = 0
    for i in range(n):
        total += i
    return total


@measure_time
@log_call_v2(debug=True)
def heavy_loop_reversed(n):
    total = 0
    for i in range(n):
        total += i
    return total


if __name__ == "__main__":
    print("======== Рівень 1 ========")
    add_v1(2, 3)
    multiply_v1(2, 3, 4)
    greet_v1("Олена", greeting="Вітаю")
    greet_v1("Іван")

    print("\n======== Рівень 2 ========")
    add_v2(5, 7)
    multiply_v2(2, 3, c=4)
    greet_v2("Марія")

    print("\n======== Рівень 3 ========")
    print("--- @log_call_v2 над @measure_time ---")
    heavy_loop(1_000_000)
    print("--- @measure_time над @log_call_v2 ---")
    heavy_loop_reversed(1_000_000)
