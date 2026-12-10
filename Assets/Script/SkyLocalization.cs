using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Language is stored separately from progress. English keys are also the fallback.
public static class SkyLocalization
{
    private const string Pref = "Ninja.Language";
    private static TMP_FontAsset font;
    public static int Language => Mathf.Clamp(PlayerPrefs.GetInt(Pref, 0), 0, 2);
    public static void SetLanguage(int value) { PlayerPrefs.SetInt(Pref, Mathf.Clamp(value, 0, 2)); PlayerPrefs.Save(); }
    public static Font SourceFont => Resources.Load<Font>("NinjaLocalization/LiberationSans");
    public static TMP_FontAsset FontAsset
    {
        get
        {
            if (font == null)
            {
                Font source = SourceFont;
                font = source != null ? TMP_FontAsset.CreateFontAsset(source) : TMP_Settings.defaultFontAsset;
                if (source != null && font != null)
                {
                    font.atlasPopulationMode = AtlasPopulationMode.Dynamic;
                    font.TryAddCharacters("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯабвгдеёжзийклмнопрстуфхцчшщъыьэюяӘәҒғҚқҢңӨөҰұҮүҺһІі—!?.,:/-+%() ");
                }
            }
            return font;
        }
    }
    private static readonly Dictionary<string, string[]> Words = new Dictionary<string, string[]>
    {
        { "LEVEL COMPLETED!", new[] { "УРОВЕНЬ ПРОЙДЕН!", "ДЕҢГЕЙ АЯҚТАЛДЫ!" } },
        { "LEVEL RESULTS", new[] { "РЕЗУЛЬТАТЫ УРОВНЯ", "ДЕҢГЕЙ НӘТИЖЕЛЕРІ" } },
        { "NEXT LEVEL", new[] { "СЛЕДУЮЩИЙ УРОВЕНЬ", "КЕЛЕСІ ДЕҢГЕЙ" } },
        { "PLAY TIME", new[] { "ВРЕМЯ ИГРЫ", "ОЙЫН УАҚЫТЫ" } },
        { "COINS COLLECTED", new[] { "СОБРАНО МОНЕТ", "ЖИНАЛҒАН ТИЫНДАР" } },
        { "HEALTH LEFT", new[] { "ОСТАЛОСЬ ЗДОРОВЬЯ", "ҚАЛҒАН HP" } },
        { "LAST COMPLETED RUNS", new[] { "ПОСЛЕДНИЕ ПРОХОЖДЕНИЯ", "СОҢҒЫ НӘТИЖЕЛЕР" } },
        { "TOTAL SAVED COINS", new[] { "ВСЕ СОБРАННЫЕ МОНЕТЫ", "БАРЛЫҚ ЖИНАЛҒАН ТИЫНДАР" } },
        { "NO RESULT RECORDED", new[] { "НЕТ ЗАПИСИ", "НӘТИЖЕ ТІРКЕЛМЕГЕН" } },
        { "LOADING...", new[] { "ЗАГРУЗКА...", "ЖҮКТЕЛУДЕ..." } },
        { "COINS", new[] { "МОНЕТЫ", "ТИЫНДАР" } },
        { "Reach the arena. Defeat the Guardian!", new[] { "Доберись до арены. Победи Стража!", "Аренаға жетіп, сақшыны жең!" } },
        { "GUARDIAN PHASE {0} / 3", new[] { "ФАЗА СТРАЖА {0} / 3", "САҚШЫНЫҢ ШАЙҚАС КЕЗЕҢІ {0} / 3" } },
        { "LANGUAGE", new[] { "ЯЗЫК", "ТІЛ" } },
        { "VISUAL EFFECTS: ON", new[] { "ВИЗУАЛЬНЫЕ ЭФФЕКТЫ: ВКЛ", "ВИЗУАЛДЫ ӘСЕРЛЕР: ҚОСУЛЫ" } },
        { "VISUAL EFFECTS: OFF", new[] { "ВИЗУАЛЬНЫЕ ЭФФЕКТЫ: ВЫКЛ", "ВИЗУАЛДЫ ӘСЕРЛЕР: ӨШІРУЛІ" } },
        { "Drag the joystick to move.", new[] { "Двигайся джойстиком.", "Джойстикпен қозғал." } },
        { "Tap JUMP to cross gaps.", new[] { "Перепрыгивай пропасти кнопкой «Прыжок».", "«Секіру» батырмасымен шыңыраудан өт." } },
        { "Aim by moving, then tap FIRE.", new[] { "Повернись к цели и нажми «Огонь».", "Нысанаға бұрылып, «Ату» батырмасын бас." } },
        { "Collect coins and reach the portal.", new[] { "Собери монеты и доберись до портала.", "Тиын жинап, порталға жет." } },
        { "Avoid hazards. Crystals restore HP.", new[] { "Избегай ловушек. Кристаллы лечат.", "Тұзақтан сақтан. Кристалдар HP-ді қалпына келтіреді." } },
        { "Dodge attacks and defeat the Guardian.", new[] { "Уклоняйся от атак и победи Стража.", "Шабуылдардан жалтарып, сақшыны жең." } },
        { "Move with the joystick. Tap JUMP to cross gaps.", new[] { "Двигайся джойстиком. Перепрыгивай пропасти.", "Джойстикпен қозғал. Шыңыраудан секіріп өт." } },
        { "WASD to move. SPACE to jump across gaps.", new[] { "WASD — движение. Пробел — прыжок.", "WASD — қозғалу. Бос орын пернесі — секіру." } },
        { "YOUR PROGRESS", new[] { "ТВОЙ ПРОГРЕСС", "ОЙЫН БАРЫСЫ" } },
        { "{0} / 3 LEVELS COMPLETED", new[] { "ПРОЙДЕНО {0} / 3 УРОВНЕЙ", "{0} / 3 ДЕҢГЕЙ АЯҚТАЛДЫ" } },
        { "REPLAY FINAL LEVEL", new[] { "ПОВТОРИТЬ ФИНАЛ", "СОҢҒЫ ДЕҢГЕЙДІ ҚАЙТА ОЙНАУ" } },
        { "COLLECT {0} COINS", new[] { "СОБЕРИ МОНЕТЫ: {0}", "{0} ТИЫН ЖИНА" } },
        { "COMPLETED / REPLAY", new[] { "ПРОЙДЕН / ПОВТОР", "АЯҚТАЛДЫ / ҚАЙТА ОЙНАУ" } },
        { "UNLOCKED / PLAY", new[] { "ОТКРЫТ / ИГРАТЬ", "АШЫҚ / ОЙНАУ" } },
        { "LOCKED", new[] { "ЗАКРЫТ", "ЖАБЫҚ" } },
        { "3 LEVELS   /   PLATFORMER   /   GUARDIAN", new[] { "3 УРОВНЯ / ПЛАТФОРМЕР / СТРАЖ", "3 ДЕҢГЕЙ / ПЛАТФОРМЕР / САҚШЫ" } },
        { "START GAME", new[] { "НАЧАТЬ ИГРУ", "ОЙЫНДЫ БАСТАУ" } },
        { "LEVEL SELECT", new[] { "ВЫБОР УРОВНЯ", "ДЕҢГЕЙ ТАҢДАУ" } },
        { "HOW TO PLAY", new[] { "КАК ИГРАТЬ", "ОЙЫН НҰСҚАУЛЫҒЫ" } },
        { "SETTINGS", new[] { "НАСТРОЙКИ", "БАПТАУЛАР" } },
        { "QUIT", new[] { "ВЫХОД", "ШЫҒУ" } },
        { "COLLECT COINS. CROSS GAPS. DEFEAT THE GUARDIAN.", new[] { "СОБИРАЙ МОНЕТЫ. ПРЕОДОЛЕВАЙ ПРОПАСТИ. ПОБЕДИ СТРАЖА.", "ТИЫН ЖИНА. ШЫҢЫРАУДАН СЕКІРІП ӨТ. САҚШЫНЫ ЖЕҢ." } },
        { "CONTROLS AND OBJECTIVES", new[] { "УПРАВЛЕНИЕ И ЦЕЛИ", "БАСҚАРУ ЖӘНЕ МАҚСАТТАР" } },
        { "MOVE", new[] { "ДВИЖЕНИЕ", "ҚОЗҒАЛУ" } },
        { "WASD / ARROW KEYS  OR  ON-SCREEN JOYSTICK", new[] { "WASD / СТРЕЛКИ ИЛИ ДЖОЙСТИК", "WASD / БАҒЫТ ПЕРНЕЛЕРІ НЕМЕСЕ ДЖОЙСТИК" } },
        { "JUMP", new[] { "ПРЫЖОК", "СЕКІРУ" } },
        { "SPACE OR JUMP BUTTON", new[] { "ПРОБЕЛ ИЛИ КНОПКА ПРЫЖКА", "БОС ОРЫН ПЕРНЕСІ НЕМЕСЕ СЕКІРУ БАТЫРМАСЫ" } },
        { "FIRE", new[] { "ОГОНЬ", "АТУ" } },
        { "X / LEFT MOUSE OR FIRE BUTTON", new[] { "X / ЛЕВАЯ КНОПКА МЫШИ ИЛИ ОГОНЬ", "X / ТІНТУІРДІҢ СОЛ БАТЫРМАСЫ НЕМЕСЕ АТУ БАТЫРМАСЫ" } },
        { "LEVELS", new[] { "УРОВНИ", "ДЕҢГЕЙЛЕР" } },
        { "COLLECT THE REQUIRED COINS AND FIND THE PORTAL", new[] { "СОБЕРИ НУЖНОЕ ЧИСЛО МОНЕТ И НАЙДИ ПОРТАЛ", "ҚАЖЕТТІ МӨЛШЕРДЕ ТИЫН ЖИНАП, ПОРТАЛДЫ ТАП" } },
        { "HEALTH", new[] { "ЗДОРОВЬЕ", "ДЕНСАУЛЫҚ" } },
        { "AVOID HAZARDS AND PICK UP HEALING CRYSTALS", new[] { "ИЗБЕГАЙ ЛОВУШЕК И СОБИРАЙ КРИСТАЛЛЫ ЛЕЧЕНИЯ", "ТҰЗАҚТАРДАН САҚТАН, ЕМДІК КРИСТАЛДАРДЫ ЖИНА" } },
        { "BOSS", new[] { "БОСС", "БОСС" } },
        { "DODGE GUARDIAN ATTACKS AND SHOOT UNTIL 0 HP", new[] { "УКЛОНЯЙСЯ ОТ АТАК СТРАЖА И СТРЕЛЯЙ В НЕГО", "САҚШЫНЫҢ ШАБУЫЛДАРЫНАН ЖАЛТАРЫП, ОНЫ ЖЕҢ" } },
        { "BACK TO MENU", new[] { "В МЕНЮ", "МӘЗІРГЕ ҚАЙТУ" } },
        { "PLAYER, AUDIO AND PROGRESS", new[] { "ИГРОК, ЗВУК И ПРОГРЕСС", "ОЙЫНШЫ, ДЫБЫС ЖӘНЕ ОЙЫН БАРЫСЫ" } },
        { "PLAYER NAME", new[] { "ИМЯ ИГРОКА", "ОЙЫНШЫНЫҢ АТЫ" } },
        { "MUSIC VOLUME", new[] { "ГРОМКОСТЬ МУЗЫКИ", "МУЗЫКА ДЕҢГЕЙІ" } },
        { "SFX VOLUME", new[] { "ГРОМКОСТЬ ЭФФЕКТОВ", "ДЫБЫС ӘСЕРЛЕРІ" } },
        { "RESET PROGRESS", new[] { "СБРОСИТЬ ПРОГРЕСС", "ОЙЫН БАРЫСЫН ӨШІРУ" } },
        { "PRIVACY POLICY", new[] { "ПОЛИТИКА КОНФИДЕНЦИАЛЬНОСТИ", "ҚҰПИЯЛЫЛЫҚ САЯСАТЫ" } },
        { "PRIVACY OPTIONS", new[] { "НАСТРОЙКИ ДАННЫХ", "ҚҰПИЯЛЫЛЫҚ БАПТАУЛАРЫ" } },
        { "CHOOSE YOUR NEXT CHALLENGE", new[] { "ВЫБЕРИ СЛЕДУЮЩЕЕ ИСПЫТАНИЕ", "КЕЛЕСІ СЫНАҚТЫ ТАҢДА" } },
        { "FINISH A LEVEL TO UNLOCK THE NEXT ONE", new[] { "ПРОЙДИ УРОВЕНЬ, ЧТОБЫ ОТКРЫТЬ СЛЕДУЮЩИЙ", "КЕЛЕСІ ДЕҢГЕЙДІ АШУ ҮШІН АЛДЫҢҒЫСЫН АЯҚТА" } },
        { "LEVEL {0}", new[] { "УРОВЕНЬ {0}", "{0}-ДЕҢГЕЙ" } },
        { "LEVEL {0} - UNLOCKED", new[] { "УРОВЕНЬ {0} — ОТКРЫТ", "{0}-ДЕҢГЕЙ — АШЫҚ" } },
        { "LEVEL {0} - LOCKED", new[] { "УРОВЕНЬ {0} — ЗАКРЫТ", "{0}-ДЕҢГЕЙ — ЖАБЫҚ" } },
        { "CONTINUE - LEVEL {0}", new[] { "ПРОДОЛЖИТЬ — УР. {0}", "ЖАЛҒАСТЫРУ — {0}-ДЕҢГЕЙ" } },
        { "RESET PROGRESS?", new[] { "СБРОСИТЬ ПРОГРЕСС?", "ОЙЫН БАРЫСЫН ӨШІРУ КЕРЕК ПЕ?" } },
        { "Your completed levels and coins will be deleted.", new[] { "Пройденные уровни и монеты будут удалены.", "Аяқталған деңгейлер туралы деректер мен жиналған тиындар өшіріледі." } },
        { "CANCEL", new[] { "ОТМЕНА", "БАС ТАРТУ" } },
        { "DELETE", new[] { "УДАЛИТЬ", "ӨШІРУ" } },
        { "Delete saved game progress? This cannot be undone.", new[] { "Удалить прогресс? Это действие нельзя отменить.", "Ойын барысын өшіресің бе? Бұл әрекетті кері қайтару мүмкін емес." } },
        { "Delete {0} saved coins and all unlocked levels?\nThis cannot be undone.", new[] { "Удалить {0} монет и все открытые уровни?\nЭто действие нельзя отменить.", "Жиналған {0} тиын мен ашылған деңгейлер туралы деректерді өшіресің бе?\nБұл әрекетті кері қайтару мүмкін емес." } },
        { "VIBRATION: ON", new[] { "ВИБРАЦИЯ: ВКЛ", "ДІРІЛ: ҚОСУЛЫ" } },
        { "VIBRATION: OFF", new[] { "ВИБРАЦИЯ: ВЫКЛ", "ДІРІЛ: ӨШІРУЛІ" } },
        { "MUSIC: ON", new[] { "МУЗЫКА: ВКЛ", "МУЗЫКА: ҚОСУЛЫ" } },
        { "MUSIC: OFF", new[] { "МУЗЫКА: ВЫКЛ", "МУЗЫКА: ӨШІРУЛІ" } },
        { "ENTER PLAYER NAME", new[] { "ВВЕДИ ИМЯ ИГРОКА", "ОЙЫНШЫНЫҢ АТЫН ЕНГІЗ" } },
        { "FORGOTTEN TEMPLE", new[] { "ЗАБЫТЫЙ ХРАМ", "ҰМЫТЫЛҒАН ҒИБАДАТХАНА" } },
        { "SKY ISLANDS", new[] { "НЕБЕСНЫЕ ОСТРОВА", "АСПАН АРАЛДАРЫ" } },
        { "SHADOW FORTRESS", new[] { "КРЕПОСТЬ ТЕНЕЙ", "КӨЛЕҢКЕЛЕР ҚАМАЛЫ" } },
        { "LEVEL 0{0} / {1}", new[] { "УР. 0{0} / {1}", "0{0}-ДЕҢГЕЙ / {1}" } },
        { "HP", new[] { "ОЗ", "HP" } },
        { "PORTAL OPEN", new[] { "ПОРТАЛ ОТКРЫТ", "ПОРТАЛ АШЫҚ" } },
        { "DEFEAT THE GUARDIAN", new[] { "ПОБЕДИ СТРАЖА", "САҚШЫНЫ ЖЕҢ" } },
        { "PORTAL OPEN / {0} / {1}", new[] { "ПОРТАЛ ОТКРЫТ / {0} / {1}", "ПОРТАЛ АШЫҚ / {0} / {1}" } },
        { "COINS {0} / {1}", new[] { "МОНЕТЫ {0} / {1}", "ТИЫН {0} / {1}" } },
        { "GUARDIAN", new[] { "СТРАЖ", "САҚШЫ" } },
        { "GUARDIAN DEFEATED", new[] { "СТРАЖ ПОБЕЖДЁН", "САҚШЫ ЖЕҢІЛДІ" } },
        { "GUARDIAN {0} / {1}", new[] { "СТРАЖ {0} / {1}", "САҚШЫ {0} / {1}" } },
        { "Reach the portal. Collect {0} coins!", new[] { "Дойди до портала. Собери монеты: {0}!", "Порталға жет. {0} тиын жина!" } },
        { "Moving platforms ahead. Collect {0} coins!", new[] { "Впереди движущиеся платформы. Собери монеты: {0}!", "Алда қозғалмалы платформалар бар. {0} тиын жина!" } },
        { "BOSS BATTLE! Use FIRE to defeat the Guardian.", new[] { "БИТВА С БОССОМ! Стреляй в Стража.", "БОССПЕН ШАЙҚАС! Сақшыға оқ ат." } },
        { "Portal unlocked!", new[] { "Портал открыт!", "Портал ашылды!" } },
        { "Coins collected: {0}/{1}", new[] { "Собрано монет: {0}/{1}", "Жиналған тиындар: {0}/{1}" } },
        { "Defeat the boss first!", new[] { "Сначала победи босса!", "Алдымен сақшыны жең!" } },
        { "Collect {0} more coins!", new[] { "Собери ещё монет: {0}!", "Тағы {0} тиын жина!" } },
        { "GUARDIAN DEFEATED! Enter the portal!", new[] { "СТРАЖ ПОБЕЖДЁН! Войди в портал!", "САҚШЫ ЖЕҢІЛДІ! Порталға кір!" } },
        { "GAME OVER", new[] { "ПОРАЖЕНИЕ", "ЖЕҢІЛІС" } },
        { "You fell into the abyss.", new[] { "Ты упал в пропасть.", "Сен шыңырауға құладың." } },
        { "You ran out of health.", new[] { "У тебя закончились очки здоровья.", "Денсаулық ұпайларың таусылды." } },
        { "WATCH AD / REVIVE", new[] { "РЕКЛАМА / ВОЗРОЖДЕНИЕ", "ЖАРНАМА КӨРІП ТІРІЛУ" } },
        { "REVIVE ALREADY USED", new[] { "ВОЗРОЖДЕНИЕ ИСПОЛЬЗОВАНО", "ҚАЙТА ТІРІЛУ МҮМКІНДІГІ ҚОЛДАНЫЛДЫ" } },
        { "ONE REVIVE AVAILABLE", new[] { "ДОСТУПНО ОДНО ВОЗРОЖДЕНИЕ", "БІР РЕТ ҚАЙТА ТІРІЛУГЕ БОЛАДЫ" } },
        { "REWARDED AD NOT AVAILABLE", new[] { "РЕКЛАМА НЕДОСТУПНА", "ЖАРНАМА ҚОЛЖЕТІМСІЗ" } },
        { "OPENING REWARDED AD...", new[] { "ОТКРЫВАЕМ РЕКЛАМУ...", "ЖАРНАМА ЖҮКТЕЛУДЕ..." } },
        { "NO REWARD EARNED", new[] { "НАГРАДА НЕ ПОЛУЧЕНА", "СЫЙАҚЫ АЛЫНБАДЫ" } },
        { "RESTART LEVEL", new[] { "ПЕРЕИГРАТЬ УРОВЕНЬ", "ДЕҢГЕЙДІ ҚАЙТА БАСТАУ" } },
        { "MAIN MENU", new[] { "ГЛАВНОЕ МЕНЮ", "БАСТЫ МӘЗІР" } },
        { "GAME PAUSED", new[] { "ПАУЗА", "ҮЗІЛІС" } },
        { "RESUME", new[] { "ПРОДОЛЖИТЬ", "ЖАЛҒАСТЫРУ" } },
        { "RESTART", new[] { "ЗАНОВО", "ҚАЙТА БАСТАУ" } },
        { "VICTORY!", new[] { "ПОБЕДА!", "ЖЕҢІС!" } },
        { "ALL 3 LEVELS COMPLETED\nTHE GUARDIAN IS DEFEATED", new[] { "ВСЕ 3 УРОВНЯ ПРОЙДЕНЫ\nСТРАЖ ПОБЕЖДЁН", "ҮШ ДЕҢГЕЙ ДЕ АЯҚТАЛДЫ\nСАҚШЫ ЖЕҢІЛДІ" } },
        { "BACK TO MAIN MENU", new[] { "В ГЛАВНОЕ МЕНЮ", "БАСТЫ МӘЗІРГЕ ҚАЙТУ" } },
        { "FX ON", new[] { "FX ВКЛ", "FX ҚОСУЛЫ" } },
        { "FX OFF", new[] { "FX ВЫКЛ", "FX ӨШІРУЛІ" } },
        { "Measuring FPS...", new[] { "Замер FPS...", "FPS өлшеніп жатыр..." } },
    };
    public static string T(string key)
    {
        if (string.IsNullOrEmpty(key)) return key;
        int lang = Language;
        return lang != 0 && Words.TryGetValue(key, out var value) ? value[lang - 1] : key;
    }
    public static string F(string key, params object[] args) => string.Format(T(key), args);
    public static void Style(TMP_Text label, float size)
    {
        if (FontAsset != null) label.font = FontAsset;
        label.enableAutoSizing = true;
        label.fontSizeMax = size;
        label.fontSizeMin = Mathf.Max(12f, size * .65f);
    }
}
