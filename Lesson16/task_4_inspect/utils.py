def calc_add(a: int, b: int) -> int:
    return a + b


def calc_multiply(a: int, b: int) -> int:
    """Повертає добуток двох чисел."""
    return a * b


def str_greet(name: str, greeting: str = "Привіт") -> str:
    """Формує привітання для імені."""
    return f"{greeting}, {name}!"


def str_reverse(text: str) -> str:
    """Повертає рядок у зворотному порядку."""
    return text[::-1]


def no_doc_function(x, y):
    return x + y
