# Changelog

Все заметные изменения проекта `OPD_Lab4` фиксируются в этом файле.

## [1.0.0] - 2026-12-17
### Added (Девопс — ortom-io)
- Выполнен `ResavePackages -fixupredirects` для `Content/`, проверены `Maps & Modes` (`/Game/ThirdPerson/Lvl_ThirdPerson`).
- Выполнена сборка и упаковка проекта (`Development`, `-nodebuginfo`) в `Builds/Linux/` и публикация `OPD_Lab4_Linux_Development.zip` в GitHub Releases (`v1.0.0`).

## [0.2.0] - 2026-12-17
### Changed (Сеньор — FelixFly69)
- Изменена геометрия, освещение и материалы (`MI_Manny_02_New`, `MI_Quinn_01`) на уровне `Lvl_ThirdPerson` в режиме World Partition / OFPA (PR #1).

### Added (Джуниор — MaxAj3100ITMO)
- Разделён уровень на 4 секции с помощью дверей (`BP_DoorFrame`), добавлены интерактивные Blueprint-объекты `BP_JumpPad` и `BP_WobbleTarget` (PR #2).

## [0.1.0] - 2026-12-11
### Added (Девопс — ortom-io)
- Инициализирован репозиторий `opd-lab-4` на базе шаблона Unreal Engine 5.9 (`Third Person`, C++).
- Настроен `.gitignore` для исключения служебных каталогов UE5 (`Binaries/`, `Intermediate/`, `Saved/`, `DerivedDataCache/`, `Builds/`, `.vs/`, `.vscode/`).
- Настроен Git LFS (`.gitattributes`) для всех бинарных расширений UE5 (`*.uasset`, `*.umap` и медиафайлы).
- Подключён и обновлён Git Submodule `ContentSharedAssets` (`ortom-io/opd-lab-4-shared-assets`).
- Реализован кроссплатформенный хук `.githooks/pre-commit` и скрипты инициализации `setup.sh` / `setup.ps1`.
- Добавлена базовая документация прототипа (`README.md`, `docs/architecture.md`, `docs/changelog.md`).
