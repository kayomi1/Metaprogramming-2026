
# Рівень 1
class ProductV1:

    def __init__(self, price, quantity):
        if not isinstance(price, (int, float)) or isinstance(price, bool):
            raise TypeError("price має бути числом")
        if not isinstance(quantity, (int, float)) or isinstance(quantity, bool):
            raise TypeError("quantity має бути числом")
        if price < 0:
            raise ValueError("price не може бути менше 0")
        if quantity < 0:
            raise ValueError("quantity не може бути менше 0")
        self.price = price
        self.quantity = quantity


# Рівень 2
class NonNegativeNumber:

    def __set_name__(self, owner, name):
        self.name = name

    def __get__(self, instance, owner=None):
        if instance is None:
            return self
        return instance.__dict__.get(self.name)

    def __set__(self, instance, value):
        if isinstance(value, bool) or not isinstance(value, (int, float)):
            raise TypeError(f"{self.name} має бути числом (int або float)")
        if value < 0:
            raise ValueError(f"{self.name} не може бути менше 0")
        instance.__dict__[self.name] = value


class Product:

    price = NonNegativeNumber()
    quantity = NonNegativeNumber()
    discount = NonNegativeNumber()

    def __init__(self, price, quantity, discount=0):
        self.price = price
        self.quantity = quantity
        self.discount = discount


# Рівень 3 
class Order:

    total_amount = NonNegativeNumber()

    def __init__(self, total_amount, items=None):
        self.total_amount = total_amount
        self.items = items if items is not None else []


if __name__ == "__main__":
    print("======== Рівень 1 ========")
    try:
        p1 = ProductV1(100, 5)
        print("ProductV1 створено:", p1.price, p1.quantity)
    except (TypeError, ValueError) as e:
        print("Помилка:", e)

    print("\n======== Рівень 2 ========")
    try:
        p2 = Product(100, 5, discount=10)
        print("Продукт створено: Ціна=", p2.price, "кількість=", p2.quantity,
              "знижка=", p2.discount)
    except (TypeError, ValueError) as e:
        print("Помилка створення:", e)

    # спроба присвоїти від'ємну ціну
    try:
        p2.price = -50
    except ValueError as e:
        print("Від'ємна ціна відхилена:", e)

    # спроба присвоїти рядок замість числа
    try:
        p2.quantity = "п'ять"
    except TypeError as e:
        print("Рядок замість числа відхилено:", e)

    print("\n======== Рівень 3 ========")
    order = Order(total_amount=250, items=["хліб", "молоко"])
    print("Заказ створено: Всього заказів =", order.total_amount, "items=", order.items)

    try:
        order.total_amount = -100
    except ValueError as e:
        print("Від'ємна сума замовлення відхилена:", e)

    print("""
Висновок (Рівень 3):
- Один і той самий дескриптор NonNegativeNumber працює для різних класів
  (Product, Order) і різних полів (price, quantity, discount, total_amount).
- Дескриптор кращий за дублювання логіки в кожному __init__: валідацію
  потрібно писати один раз, а перевірка центральна.
- Це підхід метапрограмування: ми 'програмуємо' поведінку атрибутів на рівні
  класу, а не в кожному екземплярі.
""")
