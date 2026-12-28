# JumpingBallGame (Unity 6 / 2022.3 LTS+)

Учебный 3D-проект аркадного платформера **JumpingBallGame** для лабораторных работ №2–8 по дисциплине «Основы прототипирования игр».

## Сцены проекта (`Assets/Scenes/`)
- `MenuScene.unity` — главное меню, система рекордов (`PlayerPrefs`), окна подтверждений и настройки имени/цвета шарика.
- `SampleScene.unity` — основной 4-зонный уровень со всеми механиками ЛР 3–8 (управление с Coyote Time и Jump Buffering, `CameraFollow`, интерактивный рычаг `[E]`, трамплин, враги `EnemyAI`, ловушки `Trap`, `PlayerHealth` с `IFrames`, чекпоинт, монеты/аптечки `Pickup`, магазин `[B]`, меню паузы `[Esc]`, `SaveSystem`, `BulletPool`, `CameraShake`).
- `Lab2_CameraAndUI.unity` — учебная сцена ЛР 2 с переключением 5 режимов камеры (`1`–`5`), префабами и `UIController`.

## Запуск и сборка
Откройте папку проекта в **Unity Hub** (Unity `6000.x` или `2022.3 LTS+`). В верхнем меню редактора доступен пункт **`JumpingBallGame`** для автоматической настройки сцен/префабов и сборки `Build/JumpingBallGame.exe`.
