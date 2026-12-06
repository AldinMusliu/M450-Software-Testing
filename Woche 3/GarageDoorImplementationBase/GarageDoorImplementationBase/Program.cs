namespace GarageDoorImplementationBase
{
    internal class Program
    {
        private const int REFRESH_RATE = 200;

        private const char CORNER_TOP_LEFT = '\u2554';
        private const char CORNER_TOP_RIGHT = '\u2557';
        private const char CORNER_BOTTOM_LEFT = '\u255A';
        private const char HORIZONTAL = '\u2550';
        private const char VERTICAL = '\u2551';
        private const char CORNER_BOTTOM_RIGHT = '\u255D';

        private const int DOOR_LEFT = 35;
        private const int DOOR_HEIGHT = 15;
        private const int DOOR_WIDTH = 20;

        static void Main(string[] args)
        {
            ConsoleKeyInfo KEY_NONE = new((char)ConsoleKey.None, ConsoleKey.None, false, false, false);

            PrintTitle();
            DrawLine();
            PrintInstructions();
            DrawLine();

            var DrawingAreaTop = Console.CursorTop;
            var DrawingAreaLeft = Console.CursorLeft;

            Motor motor = new();
            DoorSim door = new(motor)
            {
                Position = Random.Shared.NextSingle(),
                InvocationPeriod = REFRESH_RATE,
                TimePerPercent = 100
            };
            DoorController controller = new(motor);

            ConsoleKeyInfo key;
            do
            {
                key = KEY_NONE;
                if (Console.KeyAvailable)
                {
                    key = Console.ReadKey();
                }

                ProcessKey(key, controller);

                door.Move();

                PrintStatus(DrawingAreaLeft, DrawingAreaTop, controller, motor);
                int emptyLines = DrawGarageDoor(DrawingAreaLeft + DOOR_LEFT, DrawingAreaTop + 1, DOOR_WIDTH, DOOR_HEIGHT, door.Position);
                CheckForEndPositions(motor, controller, emptyLines);

                if (key != KEY_NONE)
                {
                    OverwriteLastInputCharacter();
                }
                Thread.Sleep(REFRESH_RATE);
            }
            while (key.Key != ConsoleKey.Escape);
        }

        private static void PrintTitle()
        {
            Console.WriteLine("GarageDoorSimulation");
        }

        private static void PrintInstructions()
        {
            Console.WriteLine("Control the door as follows:");
            Console.WriteLine("- Press Enter to control the door");
            Console.WriteLine("- Signal end position reached through:");
            Console.WriteLine("  'u' = upper end   |   'l' = lower end");
            Console.WriteLine();
            Console.WriteLine("Note: Upper and lower end are automatically triggered if the ");
            Console.WriteLine("      animation reaches the position");
            Console.WriteLine("To end the simulation by hitting ESC");
        }

        private static void OverwriteLastInputCharacter()
        {
            Console.Write(' ');
        }

        private static void ProcessKey(ConsoleKeyInfo key, DoorController controller)
        {
            switch (key.Key)
            {
                case ConsoleKey.Enter:
                    controller.KeyPressed();
                    break;

                case ConsoleKey.U:
                    controller.DoorIsUp();
                    break;

                case ConsoleKey.L:
                    controller.DoorIsDown();
                    break;

                default:
                    break;
            }
        }

        private static void PrintStatus(int Left, int Top, DoorController controller, Motor motor)
        {
            var visible = Console.CursorVisible;
            Console.CursorVisible = false;

            Console.SetCursorPosition(Left, Top);
            WriteCompleteLine($"Door State: {controller.CurrentDoorState}");
            WriteCompleteLine($"Motor State: {motor.State}");

            Console.CursorVisible = visible;
        }

        private static void CheckForEndPositions(Motor motor, DoorController controller, int emptyLines)
        {
            if (motor.State != DriveState.Off)
            {
                if (emptyLines <= 0)
                {
                    controller.DoorIsDown();
                }
                else if (emptyLines >= (DOOR_HEIGHT - 2))
                {
                    controller.DoorIsUp();
                }
            }
        }

        private static int DrawGarageDoor(int left, int top, int width, int height, float position)
        {
            int numberOfEmptyLines = 0;
            var visible = Console.CursorVisible;
            Console.CursorVisible = false;
            {
                var door_pos = Math.Ceiling(height * position);

                width = width * 3; // 1 line equals approx. 3 characters

                Console.SetCursorPosition(left, top);
                DrawLine(CORNER_TOP_LEFT, HORIZONTAL, CORNER_TOP_RIGHT, width - 2, ConsoleColor.White, ConsoleColor.White);
                for (int row = 1; row < height - 1; row++)
                {
                    char fill = '\u2593';

                    if (door_pos < row)
                    {
                        fill = ' ';
                        numberOfEmptyLines++;
                    }

                    Console.SetCursorPosition(left, Console.CursorTop);
                    DrawLine(VERTICAL, fill, VERTICAL, width - 2, ConsoleColor.White, ConsoleColor.Red);
                }
                Console.SetCursorPosition(left, Console.CursorTop);
                DrawLine(CORNER_BOTTOM_LEFT, HORIZONTAL, CORNER_BOTTOM_RIGHT, width - 2, ConsoleColor.White, ConsoleColor.White);
            }
            Console.CursorVisible = visible;

            return numberOfEmptyLines;
        }

        private static void WriteCompleteLine(string str)
        {
            Console.Write(str);
            ClearRestLine();
            Console.WriteLine();
        }

        private static void ClearRestLine()
        {
            FillRestLineWith(' ');
        }

        private static void DrawLine(char left, char fill, char right, int width, ConsoleColor borderColor = ConsoleColor.White, ConsoleColor fillColor = ConsoleColor.White)
        {
            var oldColor = Console.ForegroundColor;
            {
                Console.ForegroundColor = borderColor;
                Console.Write($"{left}");
                Console.ForegroundColor = fillColor;
                Console.Write($"{new string(fill, width - 2)}");
                Console.ForegroundColor = borderColor;
                Console.WriteLine($"{right}");
            }
            Console.ForegroundColor = oldColor;
        }

        private static void DrawLine(char character = '\u2550')
        {
            FillRestLineWith(character);
            Console.WriteLine();
        }

        private static void FillRestLineWith(char character)
        {
            var start = Console.GetCursorPosition();
            var rest = Console.WindowWidth - start.Left;
            var blankString = new string(character, rest);

            Console.Write(blankString);
            Console.SetCursorPosition(start.Left, start.Top);
        }
    }
}
