"""
Завдання 2. Клас даних з @dataclass та анотаціями типів
Мета: показати, як @dataclass автоматично створює конструктор, __repr__, __eq__
на основі анотацій типів.
"""

from dataclasses import dataclass, fields
from typing import Optional


# Рівень 1
@dataclass
class User:
    id: int
    name: str
    age: int
    active: bool = True


# Рівень 2
@dataclass
class UserV2:
    id: int
    name: str
    age: int
    active: bool = True
    email: Optional[str] = None


def public_fields(user) -> dict:
    result = {}
    for field in fields(user):
        name = field.name
        if not name.startswith("_"):
            result[name] = getattr(user, name)
    return result


# Рівень 3
class UserManual:

    def __init__(self, id: int, name: str, age: int, active: bool = True, email: Optional[str] = None):
        self.id = id
        self.name = name
        self.age = age
        self.active = active
        self.email = email

    def __repr__(self) -> str:
        return (
            f"UserManual(id={self.id!r}, name={self.name!r}, "
            f"age={self.age!r}, active={self.active!r}, email={self.email!r})"
        )

    def __eq__(self, other) -> bool:
        if not isinstance(other, UserManual):
            return NotImplemented
        return (
            self.id == other.id
            and self.name == other.name
            and self.age == other.age
            and self.active == other.active
            and self.email == other.email
        )


if __name__ == "__main__":
    print("======== Рівень 1 ========")
    u1 = User(1, "Олена", 25)
    u2 = User(2, "Іван", 30, active=False)
    u3 = User(3, "Марія", 22)

    print(u1)
    print(u2)
    print(u3)

    print("\n" + "u1 == u2 (різні об'єкти):", u1 == u2)
    print("User(1, 'Олена', 25) == User(1, 'Олена', 25):", User(1, "Олена", 25) == User(1, "Олена", 25))

    print("\n======== Рівень 2 ========")
    v1 = UserV2(1, "Олена", 25, email="olena@example.com")
    v2 = UserV2(2, "Іван", 30)
    print(v1)
    print(v2)
    print("UserV2.__annotations__:", UserV2.__annotations__)
    print("public_fields(v1):", public_fields(v1))
    print("public_fields(v2):", public_fields(v2))

    print("\n======== Рівень 3 ========")
    m1 = UserManual(1, "Олена", 25, email="olena@example.com")
    m2 = UserManual(1, "Олена", 25, email="olena@example.com")
    m3 = UserManual(2, "Іван", 30)
    print(m1)
    print("m1 == m2 (однакові поля):", m1 == m2)
    print("m1 == m3 (різні поля):", m1 == m3)

    print("""
    Висновок:
- Варіант з @dataclass набагато коротший (один декоратор замість
  ручного __init__, __repr__, __eq__).
- Це особливо важливо в реальних проєктах з великою кількістю моделей:
  менше коду - менше помилок, легше підтримувати та змінювати поля.""")
