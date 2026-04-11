# Primitive Knight (Unity 2D)

Минимальный прототип 2D-экшен-платформера в стиле Hollow Knight с примитивной визуализацией (цветные прямоугольники), чтобы быстро проверить core-loop: движение, прыжок, атака, враги, урон и камера.

## Требования

- Unity Hub
- Unity **2022.3.21f1** (LTS)
- Установленный модуль платформы для целевого билда (например, Windows Build Support)

## Как запустить в Editor

1. Откройте папку репозитория в Unity Hub.
2. Создайте пустую сцену.
3. Создайте пустой объект `Bootstrap` и добавьте на него компонент `GameBootstrap`.
4. Нажмите Play.

## Управление

- Движение: `A/D` или стрелки
- Прыжок: `Space`
- Атака: `J` или ЛКМ

## Что реализовано

- Runtime-генерация уровня (земля, платформы)
- Игрок с физикой и прыжком
- Ближняя атака по области
- Патрулирующие враги с уроном при контакте
- Здоровье игрока и врагов
- Простое HUD-отображение HP
- Камера, следующая за игроком

## Сборка (Build)

### Вариант 1 — из Unity Editor

1. Откройте `File -> Build Settings`.
2. Выберите платформу и нажмите `Switch Platform`.
3. Нажмите `Build`.

### Вариант 2 — автоматическая сборка через BuildScript

В проект добавлен `Assets/Editor/BuildScript.cs`, который автоматически создаёт сцену `Assets/Scenes/GeneratedMain.unity` с объектом `Bootstrap` и собирает игру.

- Windows (batchmode):

```bash
UNITY_BIN="/path/to/Unity" ./scripts/build_windows.sh
```

Пример для Linux:

```bash
./scripts/build_windows.sh "/opt/unity/Editor/Unity"
```

После успешной сборки exe окажется в `Builds/Windows/PrimitiveKnight.exe`.

Также можно собрать Linux-билд:

```bash
UNITY_BIN="/path/to/Unity" ./scripts/build_linux.sh
```

Скрипт Windows пробует автоматически найти Unity в путях `Unity/Editor/Unity`, `Tools/Unity/Editor/Unity`, `/opt/unity/Editor/Unity`, а также в `.tools` после распаковки архива.

### Если Unity Editor передан архивом `unity-cli-main.zip`

1. Положите `unity-cli-main.zip` в корень репозитория.

Если архива ещё нет локально, его можно скачать:

```bash
./scripts/fetch_unity_zip.sh <URL_к_unity-cli-main.zip>
```


2. Выполните:

```bash
./scripts/prepare_unity_from_zip.sh
```

3. Если скрипт нашёл `Unity`/`Unity.exe`, запустите сборку как обычно. Если не нашёл — архив содержит только CLI-обёртку, и нужно указать путь к реальному Unity Editor через `UNITY_BIN`.



> Этот проект сделан как кодовый каркас. Для production-версии добавьте анимации, state machine, полноценные hitbox/hurtbox и контент-пайплайн.
