# Assignment 13 — Juice Pass: setup and real-device checks

## Установка (Unity 6.3 LTS, URP/Shader Graph 17.3.0)

1. В GitHub Desktop проверь ветку `feature/week13-juice-pass`. Сохрани и закрой Unity.
2. Распакуй патч в корень существующего `Ninja_Sky_Trial`, где уже находятся `Assets`, `Packages`, `ProjectSettings`. Подтверди замену файлов. Не удаляй существующую папку Assets; архив содержит только изменения, а не весь проект.
3. Открой проект. Проверь Console: не должно быть красных ошибок. Если они есть, не запускай сборку — пришли скриншот первой ошибки.
4. В Unity (не Play Mode) нажми **Tools > Ninja Week 13 > Create Hit Flash Shader Graph**. Команда создаёт настоящий URP Lit Shader Graph и материал в `Assets/Resources/Week13`. Дождись окончания импорта; Console должна сообщить об успешном импорте. В Project открой `HitFlashGraph.shadergraph` двойным кликом: узлы Base Color, Flash Color, Flash Amount, Lerp соединены с Fragment/Base Color. Убедись в отсутствии ошибок графа. `HitFlash.mat` должен использовать этот граф.
5. Запусти `Main menu` и Level1. Справа ниже Pause должны появиться FPS и кнопка FX ON. Проверь движение, прыжок, приземление, подбор монеты, урон, паузу/возврат, смерть и победу на уровне. Переключи FX OFF: новых частиц, тряски, hit stop и постобработки быть не должно; звук и игровой процесс должны оставаться прежними. На Level3 при попадании по Guardian должен быть краткий белый flash. Повтори с FX OFF — граф остаётся на модели, но `_FlashAmount` равен 0.

### Если автоматическое создание Shader Graph не сработало

Генератор использует внутренние API Shader Graph 17.3; их вызов не проверен запуском Unity в среде подготовки патча. Не заменяй граф обычным `.shader`.

- Если появился ошибочный `HitFlashGraph.shadergraph`, удали только этот созданный граф и соответствующий `HitFlash.mat` в Project. Не удаляй `ParticleBurst.shader`.
- В `Assets/Resources/Week13`: правый клик > Create > Shader Graph > URP > Lit Shader Graph. Назови `HitFlashGraph`.
- Открой граф. В Blackboard добавь Color `Base Color` (Reference `_BaseColor`, цвет #EB4299), Color `Flash Color` (Reference `_FlashColor`, белый), Float `Flash Amount` (Reference `_FlashAmount`, Slider 0–1, default 0). Все свойства Exposed.
- Перетащи три свойства в рабочую область. Добавь Lerp. Подключи Base Color → A, Flash Color → B, Flash Amount → T, Out → Fragment/Base Color. Сохрани Save Asset.
- Повторно нажми Tools > Ninja Week 13 > Create Hit Flash Shader Graph: существующий граф не перезаписывается; команда создаст материал и проверит обязательные свойства. Если ошибка остаётся, пришли Console и граф. Сборка блокируется до наличия реального импортированного графа и материала.

## Проверки до сборки

- В Play Mode на Level1 выбери Global Volume: runtime profile содержит Bloom, Color Adjustments, Vignette. Поставь FX OFF и ON; камера и Volume переключаются.
- Несколько раз получи урон и нажми Pause/Resume. Hit Stop должен автоматически закончиться; пауза не должна самопроизвольно сниматься. Restart/Main Menu также должны работать.
- Проверь звук, Music/SFX, сохранение уровня и управление из Week 12. Не очищай существующие сохранения ради проверки, если это мешает прогрессу.
- Во время удара, сбора монеты и победы FPS не должен быть искусственно задан: цифра — измерение кадров за 0.5 секунды.

## Android, FPS и Profiler

1. Подключи Redmi A3 по USB, включи USB debugging, подтверди разрешение на телефоне. Unity: File > Build Profiles > Android. Выбери Development Build и Autoconnect Profiler, Deep Profiling выключено. Build And Run в `Builds/NinjaSkyTrial13.apk`.
2. В Unity Window > Analysis > Profiler. В раскрывающемся списке цели (Active Profiler/Record target) выбери Android Player на телефоне, не Editor. Во время игры запиши CPU Usage и Rendering. Сделай скриншот Profiler с именем подключённого Android Player во время боя/частиц. Не заменяй его скриншотом Editor.
3. На телефоне с FX ON сделай скриншот реального FPS в активном игровом моменте. Требование 30+ FPS. Если ниже 30, не сдавай неподтверждённые результаты; проверь CPU/Rendering, затем можно уменьшить Bloom, particle counts или Mobile_RPAsset Render Scale, повторно измерить и записать фактическое изменение в DECISIONS.md.
4. Запиши одинаковый момент OFF и ON, например удар по Guardian или получение урона на одной платформе. Одинаковая сцена, ракурс, музыка. Для видео поставь два фрагмента рядом и подпиши OFF / ON.
5. Видео 2–3 мин MP4 с собственным голосом на английском: before/after бок о бок, 5+ событий, настоящий Shader Graph, взаимодействие скриптов. Покажи реальный FPS. Не подменяй FPS и Profiler выдуманными цифрами.
6. Обнови пункт 5 Week 13 в DECISIONS.md и testing status README.md фактическими результатами; сделай отдельные осмысленные коммиты в текущую ветку. Не коммить ZIP, APK, Library или Temp.
7. Canvas: APK, два скриншота (FPS на телефоне и Profiler подключённый к телефону), видео MP4 и ссылка на ветку GitHub в комментарии. DECISIONS.md в репозитории. Дедлайн OR1-2: 3 декабря 2026, 11:00.
