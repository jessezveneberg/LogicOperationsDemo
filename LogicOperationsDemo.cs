// ============================================================
// ЛОГІЧНІ ОПЕРАЦІЇ ТА ЇХ ВИКОРИСТАННЯ В ІНФОРМАТИЦІ
// Практичний демонстраційний додаток на C#
// Курсова робота з інформатики
// ============================================================

using System;

namespace LogicOperationsDemo
{
    class Program
    {
        // ====================================================
        // РОЗДІЛ 1: Базові логічні операції
        // ====================================================

        /// <summary>Кон'юнкція (AND, ∧)</summary>
        static bool And(bool a, bool b) => a && b;

        /// <summary>Диз'юнкція (OR, ∨)</summary>
        static bool Or(bool a, bool b) => a || b;

        /// <summary>Заперечення (NOT, ¬)</summary>
        static bool Not(bool a) => !a;

        /// <summary>Виключне АБО (XOR, ⊕)</summary>
        static bool Xor(bool a, bool b) => a ^ b;

        /// <summary>Імплікація (→): A → B ≡ ¬A ∨ B</summary>
        static bool Implies(bool a, bool b) => !a || b;

        /// <summary>Еквівалентність (↔): A ↔ B ≡ (A → B) ∧ (B → A)</summary>
        static bool Equiv(bool a, bool b) => a == b;

        // Допоміжна функція: bool → "1"/"0"
        static string B(bool v) => v ? "1" : "0";

        // Допоміжна функція: bool → "Так"/"Ні"
        static string BStr(bool v) => v ? "Так" : "Ні";

        // ====================================================
        // РОЗДІЛ 2: Таблиці істинності
        // ====================================================

        /// <summary>Виводить таблицю істинності для двох змінних (A, B)</summary>
        static void PrintTwoVarTruthTable()
        {
            Console.WriteLine("\n╔══════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║          ТАБЛИЦІ ІСТИННОСТІ (дві змінні A, B)                ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");

            Console.WriteLine($"\n{"A",-5}{"B",-5}{"A∧B",-8}{"A∨B",-8}{"A⊕B",-8}{"¬A",-8}{"¬B",-8}{"A→B",-8}{"A↔B",-8}");
            Console.WriteLine(new string('─', 68));

            bool[] vals = { false, true };
            foreach (bool a in vals)
            {
                foreach (bool b in vals)
                {
                    Console.WriteLine(
                        $"{B(a),-5}{B(b),-5}" +
                        $"{B(And(a, b)),-8}" +
                        $"{B(Or(a, b)),-8}" +
                        $"{B(Xor(a, b)),-8}" +
                        $"{B(Not(a)),-8}" +
                        $"{B(Not(b)),-8}" +
                        $"{B(Implies(a, b)),-8}" +
                        $"{B(Equiv(a, b)),-8}"
                    );
                }
            }
        }

        /// <summary>
        /// Виводить таблицю істинності для трьох змінних та виразу:
        /// F = (A ∧ B) ∨ (¬A ∧ C)
        /// </summary>
        static void PrintThreeVarTruthTable()
        {
            Console.WriteLine("\n╔══════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║   ТАБЛИЦЯ ІСТИННОСТІ: F = (A∧B) ∨ (¬A∧C)                   ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");

            Console.WriteLine($"\n{"A",-5}{"B",-5}{"C",-5}{"A∧B",-8}{"¬A",-8}{"¬A∧C",-8}{"F",-5}");
            Console.WriteLine(new string('─', 48));

            bool[] vals = { false, true };
            foreach (bool a in vals)
            {
                foreach (bool b in vals)
                {
                    foreach (bool c in vals)
                    {
                        bool ab   = And(a, b);
                        bool notA = Not(a);
                        bool notAC = And(notA, c);
                        bool f = Or(ab, notAC);

                        Console.WriteLine(
                            $"{B(a),-5}{B(b),-5}{B(c),-5}" +
                            $"{B(ab),-8}{B(notA),-8}{B(notAC),-8}" +
                            $"{B(f),-5}"
                        );
                    }
                }
            }
            Console.WriteLine("\nПояснення: F дає 1 у 4 з 8 наборів вхідних значень.");
        }

        // ====================================================
        // РОЗДІЛ 3: Перевірка законів алгебри логіки
        // ====================================================

        static void CheckLogicLaws()
        {
            Console.WriteLine("\n╔══════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║              ПЕРЕВІРКА ЗАКОНІВ АЛГЕБРИ ЛОГІКИ               ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════════╝\n");

            bool[] vals = { false, true };
            bool law1 = true, law2 = true, law3 = true, law4 = true,
                 law5 = true, law6 = true, law7 = true;

            foreach (bool a in vals)
            {
                // Закони для однієї змінної
                if (And(a, a) != a)           law1 = false;  // Ідемпотентність AND
                if (Or(a, a) != a)            law2 = false;  // Ідемпотентність OR
                if (Not(Not(a)) != a)         law3 = false;  // Подвійне заперечення
                if (And(a, Not(a)) != false)  law4 = false;  // Суперечність
                if (Or(a, Not(a)) != true)    law5 = false;  // Виключений третій

                foreach (bool b in vals)
                {
                    // Закони де Моргана
                    if (Not(And(a, b)) != Or(Not(a), Not(b)))  law6 = false;
                    if (Not(Or(a, b)) != And(Not(a), Not(b)))  law7 = false;
                }
            }

            // Перевірка дистрибутивності (3 змінні)
            bool distrib1 = true, distrib2 = true;
            foreach (bool a in vals)
            {
                foreach (bool b in vals)
                {
                    foreach (bool c in vals)
                    {
                        // A ∧ (B ∨ C) = (A ∧ B) ∨ (A ∧ C)
                        if (And(a, Or(b, c)) != Or(And(a, b), And(a, c)))
                            distrib1 = false;
                        // A ∨ (B ∧ C) = (A ∨ B) ∧ (A ∨ C)
                        if (Or(a, And(b, c)) != And(Or(a, b), Or(a, c)))
                            distrib2 = false;
                    }
                }
            }

            string Ok(bool v) => v ? "✓ ПІДТВЕРДЖЕНО" : "✗ ПОРУШЕНО";

            Console.WriteLine($"  Ідемпотентність AND:  A∧A = A          → {Ok(law1)}");
            Console.WriteLine($"  Ідемпотентність OR:   A∨A = A          → {Ok(law2)}");
            Console.WriteLine($"  Подвійне заперечення: ¬(¬A) = A        → {Ok(law3)}");
            Console.WriteLine($"  Суперечність:         A∧¬A = 0         → {Ok(law4)}");
            Console.WriteLine($"  Виключений третій:    A∨¬A = 1         → {Ok(law5)}");
            Console.WriteLine($"  Де Морган 1:  ¬(A∧B) ≡ ¬A∨¬B          → {Ok(law6)}");
            Console.WriteLine($"  Де Морган 2:  ¬(A∨B) ≡ ¬A∧¬B          → {Ok(law7)}");
            Console.WriteLine($"  Дистрибутивн. 1: A∧(B∨C)=(A∧B)∨(A∧C) → {Ok(distrib1)}");
            Console.WriteLine($"  Дистрибутивн. 2: A∨(B∧C)=(A∨B)∧(A∨C) → {Ok(distrib2)}");
        }

        // ====================================================
        // РОЗДІЛ 4: Практичний приклад — Система доступу
        // ====================================================

        static void AccessControlDemo()
        {
            Console.WriteLine("\n╔══════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║              ПРАКТИЧНИЙ ПРИКЛАД: СИСТЕМА ДОСТУПУ             ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
            Console.WriteLine("\nУмова доступу: (isAdmin AND hasPassword) OR (isActive AND hasPassword)");
            Console.WriteLine("Логічний вираз: (A ∧ P) ∨ (I ∧ P)  ≡  P ∧ (A ∨ I)  (після спрощення)\n");

            // (string name, bool isAdmin, bool hasPassword, bool isActive)
            var users = new (string name, bool isAdmin, bool hasPassword, bool isActive)[]
            {
                ("Іваненко О.",  true,  true,  true),
                ("Петренко М.",  false, true,  true),
                ("Сидоренко В.", true,  false, true),
                ("Коваленко Н.", false, true,  false),
                ("Мороз К.",     false, false, false),
                ("Лисенко Т.",   true,  true,  false),
            };

            Console.WriteLine($"{"Ім'я",-14}{"Адмін",-8}{"Пароль",-10}{"Актив",-8}{"Доступ",-12}{"Рівень",-10}");
            Console.WriteLine(new string('─', 64));

            foreach (var u in users)
            {
                // Базова умова доступу
                bool access = (u.isAdmin && u.hasPassword) || (u.isActive && u.hasPassword);

                // Спрощена форма (закон дистрибутивності): P ∧ (A ∨ I)
                bool accessSimplified = u.hasPassword && (u.isAdmin || u.isActive);

                // Рівень доступу
                string level = u.isAdmin && access   ? "АДМІН"
                             : u.isActive && access  ? "Користувач"
                             : "Немає";

                // Перевірка рівності оригінального та спрощеного виразу
                string status = access ? "ДОЗВОЛЕНО" : "ЗАБОРОНЕНО";

                Console.WriteLine(
                    $"{u.name,-14}{BStr(u.isAdmin),-8}{BStr(u.hasPassword),-10}" +
                    $"{BStr(u.isActive),-8}{status,-12}{level,-10}"
                );

                // Перевірка, що спрощена форма дає той самий результат
                if (access != accessSimplified)
                    Console.WriteLine("  [ПОМИЛКА] Спрощена форма дає інший результат!");
            }

            Console.WriteLine("\nПримітка: вирази (A∧P)∨(I∧P) та P∧(A∨I) дають однакові результати");
            Console.WriteLine("         (підтверджено законом дистрибутивності алгебри логіки).");
        }

        // ====================================================
        // РОЗДІЛ 5: Демонстрація побітових операцій
        // ====================================================

        static void BitwiseDemo()
        {
            Console.WriteLine("\n╔══════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║           ПОБІТОВІ ЛОГІЧНІ ОПЕРАЦІЇ (int)                    ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════════╝\n");

            int a = 0b_1010_1100; // 172
            int b = 0b_1100_0110; // 198

            Console.WriteLine($"  A          = {a,4}  ({Convert.ToString(a, 2).PadLeft(8, '0')} у двійковій)");
            Console.WriteLine($"  B          = {b,4}  ({Convert.ToString(b, 2).PadLeft(8, '0')} у двійковій)");
            Console.WriteLine(new string('─', 50));
            Console.WriteLine($"  A AND B    = {a & b,4}  ({Convert.ToString(a & b, 2).PadLeft(8, '0')} у двійковій)");
            Console.WriteLine($"  A OR  B    = {a | b,4}  ({Convert.ToString(a | b, 2).PadLeft(8, '0')} у двійковій)");
            Console.WriteLine($"  A XOR B    = {a ^ b,4}  ({Convert.ToString(a ^ b, 2).PadLeft(8, '0')} у двійковій)");
            Console.WriteLine($"  NOT A      = {(byte)(~a),4}  ({Convert.ToString((byte)(~a), 2).PadLeft(8, '0')} у двійковій)");
            Console.WriteLine($"  A >> 1     = {a >> 1,4}  ({Convert.ToString(a >> 1, 2).PadLeft(8, '0')} зсув вправо)");
            Console.WriteLine($"  A << 1     = {a << 1,4}  ({Convert.ToString(a << 1, 2).PadLeft(8, '0')} зсув вліво)");

            // Практичне застосування: перевірка прапорців
            Console.WriteLine("\n  Перевірка бітових прапорців (permissions):");
            const int READ    = 0b001; // 1
            const int WRITE   = 0b010; // 2
            const int EXECUTE = 0b100; // 4

            int userPerm = READ | WRITE; // 3 — читання і запис
            Console.WriteLine($"  Права користувача: {Convert.ToString(userPerm, 2).PadLeft(3, '0')} (Read|Write)");
            Console.WriteLine($"  Може читати:    {((userPerm & READ) != 0 ? "Так" : "Ні")}");
            Console.WriteLine($"  Може писати:    {((userPerm & WRITE) != 0 ? "Так" : "Ні")}");
            Console.WriteLine($"  Може виконати:  {((userPerm & EXECUTE) != 0 ? "Так" : "Ні")}");
        }

        // ====================================================
        // MAIN
        // ====================================================

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║    ЛОГІЧНІ ОПЕРАЦІЇ ТА ЇХ ВИКОРИСТАННЯ В ІНФОРМАТИЦІ        ║");
            Console.WriteLine("║                  Курсова робота, C# Demo                    ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");

            PrintTwoVarTruthTable();
            PrintThreeVarTruthTable();
            CheckLogicLaws();
            AccessControlDemo();
            BitwiseDemo();

            Console.WriteLine("\n" + new string('═', 64));
            Console.WriteLine("Програму виконано успішно. Натисніть будь-яку клавішу...");
            Console.ReadKey();
        }
    }
}
