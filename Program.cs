using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace WelcomeToParadise
{
    internal class Program
    {
        // КОНСТАНТЫ
        const int FaithMinimum = -10;
        const int FaithMaximum = 10;
        const int ProsperityMinimum = 0;
        const int ProsperityMaximum = 10;
        const int MadnessMinimum = 0;
        const int MadnessMaximum = 10;
        const int MadnessCrisisThreshold = 10;
        const int MaxAgonyTurns = 3;

        // ПЕРЕМЕННЫЕ
        static int currentFaith;
        static int currentProsperity;
        static int currentMadness;
        static int currentTurn;
        static int agonyTurnCounter;
        static bool isGameRunning;

        // МАССИВЫ
        static string[] inventory = new string[3];
        static int invCount = 0;

        // Мейн
        static void Main(string[] args)
        {
            try
            {
                Console.OutputEncoding = System.Text.Encoding.UTF8;
            }
            catch
            {

            }

            Console.WriteLine("Добро пожаловать в Райский Мир Эспандор!");
            Console.WriteLine("Нажмите любую клавишу, чтобы начать...");
            Console.ReadKey();

            InitializeGame();

            while (isGameRunning)
            {
                DisplayGameScreen();
                string[] commandParts = ReadPlayerCommand();
                ApplyChoiceConsequences(commandParts);
                CheckGameStates();

                if (isGameRunning)
                {
                    AdvanceTurn();
                }
            }

            Console.Clear();
            Console.WriteLine("\n=== КОНЕЦ ИГРЫ ===");
            Console.WriteLine($"\nВаш итоговый ход: {currentTurn}");
            Console.WriteLine($"Вера: {currentFaith} Благосостояние: {currentProsperity} Безумие: {currentMadness}\n");
            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        // ИНИЦИАЛИЗАЦИЯ
        static void InitializeGame()
        {
            currentFaith = 2;
            currentProsperity = 5;
            currentMadness = 1;
            currentTurn = 1;
            agonyTurnCounter = 0;
            isGameRunning = true;

            for (int i = 0; i < inventory.Length; i++)
            {
                inventory[i] = "";
            }
        }

        // ЭКРАН
        static void DisplayGameScreen()
        {
            Console.Clear();
            Console.WriteLine("======================================");
            Console.WriteLine("         Райский Мир Эспандор");
            Console.WriteLine("======================================");

            DisplayHeroStatus();
            DisplayCurrentEvent();
        }

        static void DisplayHeroStatus()
        {
            Console.WriteLine($"\nХод: {currentTurn}");
            Console.WriteLine($"Вера: {currentFaith} Благосостояние: {currentProsperity} Безумие: {currentMadness}\n");
            Console.WriteLine("--------------------------------------\n");
        }
        static void DisplayInventory()
        {
            Console.WriteLine("\n--- ИНВЕНТАРЬ ---");
            bool isEmpty = true;
            int displayNumber = 1;

            for (int i = 0; i < inventory.Length; i++)
            {
                if (inventory[i] != "")
                {
                    Console.WriteLine($"* {displayNumber} = {inventory[i]}");
                    displayNumber++;
                    isEmpty = false;
                }
            }

            if (isEmpty) Console.WriteLine("Пусто.");
            Console.WriteLine("-----------------");
        }

        static void DisplayCurrentEvent()
        {
            Console.WriteLine("--- Событие: Безопасность? А зачем? ---");
            Console.WriteLine("Капитан, к нам прилетел фрегат снабжения с боеприпасами,");
            Console.WriteLine("с ними все в порядке, но они запросили у вас поддержку и защиту.\n");
            Console.WriteLine("По их словам, на них напали отродья хаоса в варпе, выделить им отряд?.\n");
            Console.WriteLine("  1 - Выделить им свободный взвод: Ангарус");
            Console.WriteLine("  2 - Выделить им взводы: Ангарус, Иркутус");
            Console.WriteLine("  3 - Какие взводы, какая защита, сержант? У нас приказ стоять здесь, рапорт о поддержке отклоняю.\n");
            Console.WriteLine(@"
                                                              =+.:.           
                                                             :#**-.    :.     
                                                          :=+###%#*::: +*.    
                      Боевой Фрегат снабжения:               .+########%#*+**-    
                                                :    .=*#**###*#####%#######*.
                                             .:=*-*###+**##****#%%%*#*##*#***.
                                   ...-=:*#**###**#%%%%%%*####%%%%%#########*.
                      ........-..-*##**+***##*#*##*#####*##%##%%%%###*####%#+.
                .+*############*%##*+++***#####**#*####*###%#***##%##*##%###: 
                .*+++***##########**#*++****###*#######*###########%#####*#=  
                .*++****########*#*###*#%%#####=-.%%###############%####%#+.  
                .*#****######*##*#######**+++=:.. =*%######%%##%%#*%%#%%%*:   
                :########%#%%###*+*+-.             *%#==: =#%%###%%%#=:.      
               .###%%%%%%%%#####*....              +#.    :+==:-+=::.         
             .=###########*+:-=*...                 .      :                  
            .=**+=---.                                                        
                                                                  
            ");
        }

        // ВВОД
        static string[] ReadPlayerCommand()
        {
            while (true)
            {
                Console.Write("Ваш выбор (1-3): \nДля выхода из игры, напишите 'exit' или 'q'\nДля захода в инвентарь, напишите 'инвентарь' или 'i'\nДля того, чтобы использовать предмет, напишите 'использовать'\n\n");
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input)) continue;

                string[] parts = input.Trim().ToLower().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length == 0) continue;

                if (parts[0] == "exit" || parts[0] == "q")
                {
                    return new string[] { "exit" };
                }

                if (parts[0] == "инвентарь" || parts[0] == "i")
                {
                    return new string[] { "inventory" };
                }

                if (parts[0] == "использовать" && parts.Length > 1)
                {
                    return new string[] { "use", parts[1] };
                }

                int command;
                if (int.TryParse(parts[0], out command) && command >= 1 && command <= 3)
                {
                    return new string[] { command.ToString() };
                }

                Console.WriteLine("Ошибка: введите число от 1 до 3.\n");
            }
        }

        // ПОСЛЕДСТВИЯ
        static void ApplyChoiceConsequences(string[] parts)
        {
            string action = parts[0];

            if (action == "exit")
            {
                Console.WriteLine("Вы решили убежать от ответственности...");
                isGameRunning = false;
                return;
            }

            if (action == "inventory")
            {
                ManageInventory();
                return;
            }

            if (action == "use")
            {
                UseItem(parts[1]);
                Console.WriteLine("Нажмите любую клавишу, чтобы продолжить...");
                Console.ReadKey();
                return;
            }

            int choice;
            if (int.TryParse(action, out choice))
            {
                switch (choice)
                {
                    case 1:
                        ChangeFaith(-1);
                        ChangeProsperity(-3);
                        ChangeMadness(+1);
                        Console.WriteLine("Вы отправили отряд Ангарус сопровождать фрегат.");
                        Console.WriteLine("Позже, этот фрегат пропал без вести, судьба Ангаруса неизвестна.");
                        AddItem("Обломок");
                        break;

                    case 2:
                        ChangeProsperity(+2);
                        ChangeFaith(+2);
                        ChangeMadness(+0);
                        Console.WriteLine("Вы отправили отряды Ангарус и Иркутус сопровождать фрегат.");
                        Console.WriteLine("Позже, фрегат вновь вышел из варпа, но уже в очень плачевном состоянии...");
                        Console.WriteLine("Иркутус в ходе битвы с еретиками в зеленых раскрасах, потерпел поражение...");
                        AddItem("Рапорт");
                        break;

                    case 3:
                        ChangeProsperity(-2);
                        ChangeFaith(+0);
                        ChangeMadness(+2);
                        Console.WriteLine("Вы решили не отправлять отряды на сопровождение...");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Неизвестная команда.");
            }
        }

        static void ManageInventory()
        {
            Console.Clear();
            DisplayInventory();

            Console.Write("Введите номер или название предмета для использования (или Enter, чтобы выйти): ");
            string input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input))
            {
                UseItem(input.Trim().ToLower());
                Console.WriteLine("Нажмите любую клавишу, чтобы продолжить...");
                Console.ReadKey();
            }
        }
        static void AddItem(string item)
        {
            if (invCount >= inventory.Length)
            {
                Console.WriteLine("[Внимание! Инвентарь полон, предмет потерян.]");
                return;
            }

            inventory[invCount] = item;
            invCount++;
            Console.WriteLine($"[Получен предмет: {item}]");
        }

        static void UseItem(string input)
        {
            bool itemFound = false;
            string actualItemName = "";
            int inventoryIndexToDelete = -1;

            input = input.ToLower();

            if (int.TryParse(input, out int itemNumber))
            {
                int currentNumber = 1;
                for (int i = 0; i < inventory.Length; i++)
                {
                    if (inventory[i] != "")
                    {
                        if (currentNumber == itemNumber)
                        {
                            actualItemName = inventory[i];
                            inventoryIndexToDelete = i;
                            itemFound = true;
                            break;
                        }
                        currentNumber++;
                    }
                }
            }

            else
            {
                for (int i = 0; i < inventory.Length; i++)
                {
                    if (inventory[i].ToLower() == input)
                    {
                        actualItemName = inventory[i];
                        inventoryIndexToDelete = i;
                        itemFound = true;
                        break;
                    }
                }
            }
            if (itemFound)
            {
                ApplyItemEffect(actualItemName);
                inventory[inventoryIndexToDelete] = "";
            }
            else
            {
                Console.WriteLine($"Предмет '{input}' не найден.");
            }
        }
        static void ApplyItemEffect(string itemName)
        {
            itemName = itemName.ToLower();

            if (itemName == "рапорт")
            {
                Console.WriteLine("Вы изучили рапорт Ангаруса. Вера укрепилась (+2 Веры).");
                ChangeFaith(+2);
            }
            else if (itemName == "обломок")
            {
                Console.WriteLine("Вы вгляделись в обломок. Осознали тщетность бытия (Безумие -2).");
                ChangeMadness(-2);
            }
        }

        // АРИФМЕТИКА
        static void ChangeFaith(int delta)
        {
            int newValue = currentFaith + delta;

            if (newValue < FaithMinimum) newValue = FaithMinimum;
            if (newValue > FaithMaximum) newValue = FaithMaximum;

            currentFaith = newValue;
        }

        static void ChangeProsperity(int delta)
        {
            int newValue = currentProsperity + delta;

            if (newValue < ProsperityMinimum) newValue = ProsperityMinimum;

            currentProsperity = newValue;
        }

        static void ChangeMadness(int delta)
        {
            int newValue = currentMadness + delta;

            if (newValue > MadnessMaximum) newValue = MadnessMaximum;

            currentMadness = newValue;
        }

        // ПРОВЕРКА СОСТОЯНИЙ
        static void CheckGameStates()
        {
            bool isMadnessCrisis = currentMadness >= MadnessCrisisThreshold;
            bool isProsperityCrisis = currentProsperity <= ProsperityMinimum;

            if (!isMadnessCrisis && !isProsperityCrisis)
            {
                agonyTurnCounter = 0;
                return;
            }

            if (isMadnessCrisis && isProsperityCrisis)
            {
                ShowDeathScreen("Безумие и нищета разорвали город.");
                return;
            }

            agonyTurnCounter++;
            Console.WriteLine($"Кризис! Ходов в агонии: {agonyTurnCounter}/{MaxAgonyTurns}");

            if (agonyTurnCounter >= MaxAgonyTurns)
            {
                string reason = isMadnessCrisis
                    ? "Тихий апокалипсис. Все замолчали."
                    : "Голодная смерть.";
                ShowDeathScreen(reason);
                return;
            }

            if (isMadnessCrisis) currentMadness = 8;
            if (isProsperityCrisis) currentProsperity = 1;

            Console.WriteLine("Народ выжил. Но едва. Ресурсы восстановлены частично.\n");
        }

        static void ShowDeathScreen(string reason)
        {
            Console.WriteLine("\n+----------------------------------+");
            Console.WriteLine("|          ЭКРАН СМЕРТИ            |");
            Console.WriteLine("+----------------------------------+");
            Console.WriteLine($"{reason}");
            Console.WriteLine("+----------------------------------+");
            isGameRunning = false;
        }

        // СДАЧА ХОДА
        static void AdvanceTurn()
        {
            currentTurn++;
            Console.WriteLine("Нажмите любую клавишу для следующего хода...");
            Console.ReadKey();
        }

        /*static void Main(string[] args)
        {
            // faith = -10 ... +10; madness = 0 ... 10; welfare = 0 ... 10; turn = 0 ... 1; 
            int faith = 4, madness = 0, welfare = 0, turn = 0, aTurn = 0;

            bool alive = true;

            // Ui / Состояние игрока

            Console.WriteLine($"Вера: {faith}, Общественное мнение: {madness}, Благосостояние: {welfare}, Ход: {turn}");

            // Ивент, Вывод события (Привязанный к одной из локаций / Ивент без локации)
            bool ivent01 = false;
            Console.WriteLine("Капитан, на Эспандор прибыл фрегат, который доставляет нам припасы. Однако на нем отсутсвует необходимая защита, по донесению от проверящих служб. Что прикажете ?");
            Console.WriteLine("Варианты ответов: A, B, C");
            Console.ReadKey();

            *//*// Визуализация дома, возможное прибежище для игрока, или какой-нибудь фракции. Сделано руками
            Console.WriteLine(@"   /===/|
                                  /===/ |
                                 |===|  |
                                /===/|  |
                               /===/ |  |
                               #===#=|==|
                               #___# |  |
                               #___#_|()|
            ");
            // Визуализация замка, возможное прибежище для игрока, или какой-нибудь фракции. Сделано руками
            Console.WriteLine(@"
                    /\
                   /  \      /\
                  /    \    /  \
                 /======\__/====\_    _
                /  __  __  |   /  /  / \
                \ |  ||  | |  /  /   |_|
                | ]  []  [ |  |<>|___| |
                | |__||__| |  |  |   \ /
                 \________ |  \__/    |
                    \    / \   //   __|
                     |   |  |  ||  / /|
                     |   |  |  ||__||_|
                     |   |  |    \_||/
                     |___|  |____/   \
                       _|    |   |   |
                      |#     |___|___|
                       |#      \   /
                        \#_    |   |
                          /   /#___#|
                          |#_#|
            ");*/

            // Визуализация космического корабля, одна из экономических построек игры. Сделана в ASCII-Converter Web

            /*Console.WriteLine(@"
                                                              =+.:.           
                                                             :#**-.    :.     
                                                          :=+###%#*::: +*.    
                      Боевая Баржа Ордена:               .+########%#*+**-    
                                                :    .=*#**###*#####%#######*.
                                             .:=*-*###+**##****#%%%*#*##*#***.
                                   ...-=:*#**###**#%%%%%%*####%%%%%#########*.
                      ........-..-*##**+***##*#*##*#####*##%##%%%%###*####%#+.
                .+*############*%##*+++***#####**#*####*###%#***##%##*##%###: 
                .*+++***##########**#*++****###*#######*###########%#####*#=  
                .*++****########*#*###*#%%#####=-.%%###############%####%#+.  
                .*#****######*##*#######**+++=:.. =*%######%%##%%#*%%#%%%*:   
                :########%#%%###*+*+-.             *%#==: =#%%###%%%#=:.      
               .###%%%%%%%%#####*....              +#.    :+==:-+=::.         
             .=###########*+:-=*...                 .      :                  
            .=**+=---.                                                        
                                                                  
            ");*/

            /*// ─────────────────────────────────────────────────────────────
            //  Крепость на холме · ASCII-сцена для консольной игры
            //  Сгенерировано математически: парабола y = a·(x−c)² · зубцы по x mod 4 · дорога: синус-меандра
            //  Сделано через нейросеть, проба создать визуал получше.
            // ─────────────────────────────────────────────────────────────

            Console.OutputEncoding = System.Text.Encoding.UTF8;

            var sceneCastle = new string[]
            {
            "                                                     '         *",
            "                                   *",
            "                   .                |~~~\\",
            "                                    |~/     .            *          '",
            " .                 .                |",
            "       . '       '     # #.#     .  |       # # #         '",
            "            .          ######  # # # # # #  ▒▒####",
            "                       #▒###▒  #####▒#####  ######.              .",
            "                       ##°###  #####▒####▒  ##°##▒",
            "                       ▒#####  ###°###°###  ######",
            "                       ######  #######▒### #######",
            "                       ########################▒##",
            "                       ###°##▒####▒#o▒▒########°##",
            "                       ##########*###▒*##▒########",
            "                       ###########====########▒###",
            "                       ###########░░░░##▒#######▒#",
            "                       ▒##########░░░░############",
            "                       ###▒#######░░░░#####▒###▒##",
            "                       ######▒##▒#░░░░####▒######▒",
            "                         *; ;_______:_______ ,",
            "                        _____        : .    _____* *",
            "                  ,  ___.  .   .. .   : .... .   ___ ;",
            "               *  ___  ,   ,..   .  . :::  ,...  .  ___",
            "             ; ___  .     .,   .    .::: . . . .  .   .___",
            "             __ .   ,.  . .   .     ::: .  .  , ,  .  .   __*;",
            " *  ;,     __ . .          .   ,:::::     . .    ..   .    .__, ,  * *",
            "___________     ,           . :::::  . .,  .     .  .  ...    __________",
            ", . . ..  . .. , ..    .     :::::. .   .  . .  .  .   .  ..   .  , ,"
            };

            foreach (var line in sceneCastle)
                Console.WriteLine(line);*/

            /*// ─────────────────────────────────────────────────────────────
            //  Башня мага · ASCII-сцена для консольной игры
            //  Сгенерировано математически: ступени √(1−u²) · эллипс орбиты · сужение: w − k·Δy
            //  Сделано через нейросеть, проба создать визуал получше.
            // ─────────────────────────────────────────────────────────────

            var sceneSpire = new string[]
            {
            "        '                              *     *",
            "                                 .  °                 .          '",
            "                                    ^             '        .",
            "                         .          \\.         ..      ))))  '",
            "                                   /=\\              ' ))",
            "      '  *  .   '                 /   \\               )",
            "                         ' '     /=====\\              ))         *",
            "       .                        /=======\\              ))))",
            " '                       .'  .. .. #▓# .. ..                           '",
            "                        ... o '   #°▓▓# .   . ...      *",
            "                      ...         #▓▓▓#         ...             .     '",
            "  *  .               ..           #▓▓▓#           ..   .",
            "'. '                 .       '    #°▓▓#            o",
            "                     ..           #▓▓▓#           ..",
            "                      ...         #▓▓▓#         ...",
            "                        ... .    #▓▓▓▓°#    . ...",
            "                             o. .#▓▓▓▓▓#.O..",
            "                              ;,,#▓▓▯▓▓# , ,",
            "                          ;;_____#▓°▯▓▓#_____",
            "                          __▒▒▒▒▒░▒░░░▒░▒▒░▒▒__",
            "                         _░▒    ░ :░░░ ░  ░  ▒▒_",
            "                          ░░   ░░ ░:░░░ ░░░░░░░",
            "                          ░░░░  ░░  ░::░░  ░░░░",
            "                           ░░: ░: ░:░ :: ░ ░ ░",
            "                             :░ ░ ░  :: ░  ░",
            "                                 ░ ░:░:",
            "                                  |   |",
            "                                    v"
            };

            foreach (var line in sceneSpire)
                Console.WriteLine(line);*/

            /*// ─────────────────────────────────────────────────────────────
            //  Заброшенные руины · ASCII-сцена для консольной игры
            //  Сгенерировано математически: хэш-зубчатость · вырез эллипсом · крен dx = k·(h−y)
            //  Сделано через нейросеть, проба создать визуал получше.
            // ─────────────────────────────────────────────────────────────

            var sceneRuins = new string[]
            {
            ".                                          *",
            "      '                      .                        *      '",
            "           .                                                '",
            "                                                      *",
            "                                        v                   *",
            "                 V             *",
            "                  '      v   .      .",
            "",
            "            # # #",
            "            ▒▒▒ ▒       #    ▒   ## ##          ##      #",
            "            ▒▒▒▒▒     # #    ##  ▒▒ ## #    #   ##     ▒#",
            "           ▒▒ ▒▒##   ####    #▒  #▒ ## #    #   ## #   #▒▒▒",
            "           ▒▒▒▒▒ #  ▒#### #▒  #     #  ###########▒##  ###\\ \\        °",
            "          ▒▒▒ ▒ ##▒ ##### ## ▒#        ##▒########▒##  #▒##\\ \\\\|    /",
            "          ▒▒▒ ▒ #####▒###### #▒      ▒ ####▒#▒ ######  ▒##▒ \\\\ \\   /",
            "          ▒▒▒ ▒ #▒#▒######## ##▒     # ▒▒###▒#▒#▒##▒#▒###▒▒   \\| //",
            "         ▒▒▒▒▒# #▒▒####▒###▒####     ###########▒####▒##▒#▒    \\/",
            "         ▒▒▒ ▒## #▒####### ##▒##     ###### ### ####▒▒#####    /",
            "         ▒▒▒▒▒▒#####▒####▒###▒##    ###### ###### #▒#######    |",
            "    .  .▒▒▒▒▒ ##▒▒#▒.######.####▒#####▒########▒#######.###    | .    ..",
            " \" ; \"  ▒▒▒▒▒ #▒#▒################### #▒#####o▒### ####▒###    |\"; ; \"",
            "________________________________________________________________________",
            ".     .,.   .░              .,   .  o  ..   .░.░ .      . .░ .   ░ ...",
            "    . . . .    . .  ,     ,    .    .    . . , .  .   .        ,.   ,  .",
            "  .       ,     .    .  . .   .         .  .       .  ,    ...     .. .",
            "       .      . .          .              . .    .,   .    .      .  .",
            ".    ,                      . .  ..  . ,   .     .  .  ,,.         .   ,",
            "  . , ..  , ..   ..    .        . . .   .  , ,  .  .   .  ..   ."
            };

            foreach (var line in sceneRuins)
                Console.WriteLine(line);*//*

            // Главный персонаж (Пока в процессе)

            *//*Console.WriteLine(@"..................................................................
            .----++#+--+##+--+++-++---+##+-------------+++++--++######-+###--.
            .----+++------++----++-+#####---------+++++---++++++#++---+++###+.
            .--++----------------+#####-######++++####+++---+++++---------+##.
            .-++-------------++-+###+-#########++######++++++++---++++++---+#.
            .--------------+++-+##++####+--+###++##-+++++-+#----+++-----+++-#.
            .-------------+#-+###----++##########++#####++##-------####+--+##.
            .----+------+++-####+--+########-##-##++++++-+#+---+--+##########.
            .--++----++++--#######---+-###+####++###+----++-+---+--####+##+-#.
            .-++-----++--+###+++-#+++++#+--##-###-+##+++++-++---+---+########.
            .++---+---+#####+++++-##+-##--+#########------++--++#+----+#####+.
            .+++--+-######+---+++++-++##--+##++++#+#####+---++####------##---.
            .+++-++######+-+########--#+--+#########+--+++++-##-##------+#---.
            .--++###+----++#######++-+++----+###########+---+##+##-------#+--.
            .+++-++++-----+##--#++#+-++---------------------+#####-------+#--.
            .+---+----+--+###+#+-##-+#---------++++##+++++--+###+#-----++++--.
            .-+-+-------++#+-++-##+-##---------------+--------++++--+++------.
            .-+#+------+++#+##++#-++#+-----------+++##+-----++-----------+++-.
            .----------+--#+###-++-#+---------+---+++-++----+---+++#+++--++--.
            .-------+------++-#+-##+----------++-+++++-+++----+-------+--++--.
            .-----------+++++-+###+------------++---++-+++-++++----+-+---+---.
            .----------++##+--+++--------------++----+-+-+-+++-+----++--+++--.
            .+++------+++--+++-----------------++----+--++---+###++------++++.
            .++---+++++--------+++--------------+++-----+--+####+++------+#++.
            .+-+-++++---------+--+-+++------------------+-+###++++----------+.
            .---++------------+++------------------------####-##-------++--++.
            .----------------------++++---------------+####++-+++--------+++-.
            .---------------------------------+-------+++#++----+------+#++--.
            .----------------------------------------++###-+-+###+++---+-----.
            .-----------+---------------------.--------+#####++++++----+-----.
            .------------------------------------------+######++--------+----.
            .-------------------------------+-+----------++++++---------+----.
            .-----------------------------------------------------------+----.
            .-------------------------+---------------------------------++###.
            .------------------------------------------------------------+++-.
            ..................................................................
            ");*//*

            // ─────────────────────────────────────────────────────────────
            //  "Эспандор": вид сверху · ASCII-сцена для консольной игры
            //  Сгенерировано математически: пэды: октагон-метрика · улицы по mod k · пиксель-шрифт 3×5
            //  Сделано через нейросеть, проба создать визуал получше.
            // ─────────────────────────────────────────────────────────────

            Console.OutputEncoding = System.Text.Encoding.UTF8;

            var sceneCity = new string[]
            {
            "        .  .   .     .▓▓▓    .  .           :   ..  .         .     .▓▓▓",
            " +----+----+----+---+.▓*▓###################++#######################▓*▓",
            " |   .     O        | ▓▓▓ ▓▓▓▓▓:▓▒▒▓▓▓:▓▒▓▓▓▒:▓▓▓▓▓    . ,           ▓▓▓",
            " |      ,.,|.    ,  |  #  ▒▓▓▓▓:▓▓▒▓▓▓:▓o▒▒▓▒:▓†▓▓▓  ######## #########",
            ".|  ###.  .|   ###  |  #  ▓▓▓▓▓:▒▓▓▒▒o:o▒▒▓▓▓:▓°°▓▓  #▒o▒o▒o# #▒o▒o▒o##",
            ".|,#░░░#  .   #░^░# | .#  ▓▒▓▓▒:▓▓▓▒▒▒:o▓▓▓▓▓:▓▓▓▓▓ .#======# #======##",
            " +#1░░░##    #2<#>##+, #  ▓▓▓▓▒:▓▓▓▒▓▒:▒o▓▓▓▓:▓▓▓▓▓  #▒▒▒▒▒▒# #▒▒▒▒▒▒##",
            " |.#░░░#     .#░v░# |  #  :::::+::::░░░░░::::+:::::  #======# #======##",
            " |  ###..      ###  |  #  ▓▓▓▓▓:▒▓▓░..°..░▓o▒:▓▓▓▓▓. #▒▒▒▒▒▒# #▒▒▒▒▒▒##",
            " | .           ,,   |  #  ▓▓▒▓▓:▓▒░.......░o▓:▓▒▓▒▓  ######## #########",
            " |░░--░░--░░--░░--░░| ,#  ▓▓▓▓▒:▓▒░†°.Ω.°†░▓▓:▓▓▓▓▓ .  .        . . . #",
            " +░░░░°░░░░░°░░░░░°:+::+::▓▒▒▓▓:▓▒░.......░▓▓:▓▓▓▒▒              .   ,#",
            " | .    .   .  .   o|  #  ▒▓o▓▓░.............░▓▓o▓▓   ###.###,### ### #.",
            " |----+----+----+--+|, #, :::::░.............░:::::   #O# #O# #O# #O# #",
            ".      ...         =  .#  ...*.░..#.#..#...##░##▓▓▓   ### ### ### ### #",
            "   ## ..#  ##  ### =   #  %&...░..###.#.#.#..░#▓#▒▓ . .=   =   = . =  #",
            "  ,# # #,# #.#  #. =  .#  .*≈≈.░..###.###.#..░##▓▓▓         .+        #.",
            "   ##  # # ##   #  =   # .%..&.░..#.#.#.#.#..░#▒#▓▓ /\\/\\/\\/\\/=/\\/\\/\\/\\#",
            "   #  .# # # # .#  =   #  *%...░░░#░#░#░#░░##░#▓#▓▓.o ###  # =##  ##oo#",
            "  .#    #  # #  #  =   #..:::::+::::::+::::::+:::::   #  .# #=# # # # #",
            " N     .        .  =   # .▓▒▒▓▒:▓▓▓▓▓o:▓▓▓▓▓o:▓▒▒▓▓   ##, ###=##. ##. #",
            " |          .      =   #. ▓▓▓▓▓:▓▓▓▒▓▒:▓▓▓▓▓▓:▓▓▒o▓.  #   # #=# # # # #",
            "-+-     .        . =,. # .▓▓▓o▓:▒▒o▒▒▓:▓▒▓▒▓▓:▓▓▓▒▓. .#   # #=##. # # #.",
            " |           . . . +==+=+===========o========================+    .  ▓▓▓",
            "          .  .        ▓*▓#############++#############################▓*▓",
            "≈≈≈≈≈ ~   ≈≈≈    ~  ~≈▓▓▓   ~  ~≈≈≈  |:~|  ≈≈≈~~  ~  ~≈≈≈ ~ ~~  ~≈≈≈ ▓▓▓",
            " ~ ~≈≈≈≈≈≈    ~≈≈≈      ~ ≈≈≈~    ~~ |:≈| ~~~~ ~≈≈≈~  ~  ~ ≈≈≈  ~    ~≈≈",
            " ≈≈≈    ~≈≈≈≈≈≈     ≈≈≈    ~   ≈≈≈ ~ |: | ≈≈≈ ~   ~~~≈≈≈     ~~ ≈≈≈  ~~"
            };

            foreach (var line in sceneCity)
                Console.WriteLine(line);



        }*/
    }
}
