# Zion

**Zion** — это C#-библиотека включающая типы и функции для повседневной разработки: расширения, коллекции, векторы, парсер математических выражений и собственный бинарный формат сериализации **ADF (Adaptive Data Format)**.

- Целевая платформа: **.NET 10**
- Репозиторий: [ZelayDev/Zion](https://github.com/ZelayDev/Zion)
- NuGet: скоро
- Документация: [ZelayDev/Documentation](https://github.com/ZelayDev/Documentation)

## Модули

- Zion
- Zion.MathExpressions
- Zion.Geometry
- Zion.Serialization
- Zion.ADF

### Zion

Базовые типы, расширения и утилиты, которые используются в большинстве проектов.
#### Коллекции
	- Арены
		- ArenaArray
		- ArenaBuffer
		- ArenaList
		- ArenaQueue
		- ArenaStack
		- ArenaStream
	- Бинарные
		- BitArray
		- BitList
	- Матрицы
		- Matrix
		- Tensor
	- Деревья
		- Tree
		- Trie
	- Линейные
		- SortedList
		- GapBuffer
		- ResizableArray

#### Цвета
	- RGBColor
	- RGBAColor

#### Делегаты
	- AsyncAction
	- AsyncFunc
	- SafeConverter

И т.д.

### Zion.MathExpressions

Парсер и вычислитель математических выражений, который поддерживает:

- **Операторы:** `+`, `-`, `*`, `/`, `^` (степень), `!` (факториал), `!!` (двойной факториал), `%` (остаток), `//` (целочисленное деление).

- **Базовые функции:** `sqrt`, `round`, `floor`, `ceiling`, `abs`, `neg`, `sum`, `sumr`, `min`, `max`, `aver`, `trunc`, `sign`.

- **Расширяемость:** пользовательские функции и константы.

- Вложенные скобки, опущенное умножение

Работает с Fraction (BigInteger Division / BigInteger Devider)

### Zion.Geometry

Векторы, диапазоны и направления

- `Vector2<T>`, `Vector3<T>` — обобщённые векторы, работающие с любым типом `T`, для которого доступны нужные операторы (через `System.Numerics`).

- `Vector2`, `Vector3`, `Vector2Int`, `Vector3Int` — конкретные реализации.

- `Vector2Range`, `Vector3Range`, `Vector2IntRange`, `Vector3IntRange` — полуоткрытые диапазоны `[Start, End)`.

- `Directions` — перечисления направлений: `HorizontalDirection`, `VerticalDirection`, `DepthDirection`, `Direction`, `Direction3`, `Axes`.

### Zion.Serialization

Методы для записи объектов в `BinaryWriter` и чтения через `BinaryReader`. В основном покрыты коллекции

### Zion.ADF

**ADF (Adaptive Data Format)** — собственный бинарный формат хранения данных.

**Преимущества:**
- **Потоко-ориентированная запись** — не требует `seek`, подходит для pipe/network stream.

- Поддержка **ссылок** на объекты: повторно записанный объект сохраняется как ссылка, при десериализации восстанавливается единый экземпляр.

- Для чтения объекта не нужно читать весь файл, а только страницу с объектом и страницы до него.

- Поддержка разных режимов сериализации (ручной и автоматический).

- Может сериализовать **любой** объект, кроме делегатов.

- **Простота записи**: ADFWriter.Write для всего (есть перегрузки для примитивов и обобщённый вариант).

- **Единый формат объекта**: Формат объекта сохраняется только 1 раз (он не пишется каждый раз)

- **Сохранение структуры наследования**: каждый формат хранит формат родителя
	- Например при записи массива IInterface типы объектов будут сохранены и при десериализации типы можно будет восстановить
