using System;
//onsole.WriteLine("Hello, World!");
namespace ooplab1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            textlabeL label = new textlabeL(
                text: "Я Курмеев Амир",
                x: 100,
                y: 200,
                font: "Arial",
                color: "Black",
                isBold: false,
                isItalic: false
             );

            Console.WriteLine("Это первое состояние");
            Console.WriteLine(label);

            label.ChangeText("Новая заметочка");
            Console.WriteLine("Это изменения текста");
            Console.WriteLine(label);
            Console.WriteLine();

            label.Move(15, -30);
            Console.WriteLine("Это после перемещения");
            Console.WriteLine(label);
            Console.WriteLine();

            label.ChangeStyle("italic");
            Console.WriteLine("Это добавление курсива");
            Console.WriteLine(label);
            Console.WriteLine();

            label.GetPosition(out int currentX, out int currentY);
            Console.WriteLine("Это координаты out:");
            Console.WriteLine($"X={currentX}, Y={currentY}");

            label.Color = "Красный";
            label.Font = "corrier noew";
            Console.WriteLine("Это изменения цвета");
            Console.WriteLine(label);
            Console.WriteLine();

            textlabeL defaultLabel = new textlabeL();
            label.ChangeText("Это должен быть объект от конструктора");
            Console.WriteLine(defaultLabel);
            Console.WriteLine();

            Console.WriteLine("Progarm` end");
            Console.WriteLine("Я устал, дайти мне баллы плиз");
            Console.ReadKey();
        }
    }
}


//using ooplab1;
//Animal animal = new Animal("Name");
//animal.Vois();

//Dog dog = new Dog("Bobic");
//dog.Vois();

//Cat cat = new Cat("Bars");
//cat.Vois();

















