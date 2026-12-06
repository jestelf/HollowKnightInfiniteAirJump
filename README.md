# Hollow Knight Infinite Air Jump

**Русский** · [English](#english)

Мод для оригинального Hollow Knight с Modding API. Повторно нажимай обычную кнопку прыжка в воздухе, чтобы прыгать сколько угодно раз. Монаршие крылья не нужны.

## Установка

1. Установи Hollow Knight Modding API.
2. Скачай [релиз](https://github.com/jestelf/HollowKnightInfiniteAirJump/releases/tag/v1.0.0) и распакуй папку InfiniteAirJump в `hollow_knight_Data/Managed/Mods`.
3. Перезапусти игру и проверь, что Infinite Air Jump включён в меню модов.

## English

A mod for the original Hollow Knight with the Modding API. Press the normal jump button again in midair to jump repeatedly. Monarch Wings are optional.

Install the Modding API, download the [release](https://github.com/jestelf/HollowKnightInfiniteAirJump/releases/tag/v1.0.0), extract the InfiniteAirJump folder into `hollow_knight_Data/Managed/Mods` and restart the game.

## Сборка / Build

```powershell
dotnet build -c Release -p:HollowKnightManaged='C:\path\to\hollow_knight_Data\Managed'
```

Сборка проверена с DLL установленного Modding API. Эффект в игре не перепроверялся во время публикации.

Built against the installed Modding API. Gameplay was not retested for publication.

[MIT License](LICENSE)
