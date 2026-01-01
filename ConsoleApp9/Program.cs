using System;

namespace ConsoleApp9
{
    class MusicalInstrument
    {
        protected string Name;
        protected string Description;
        protected string HistoryText;
        protected int SoundFrequency;

        public MusicalInstrument(string name, string description, string history, int frequency)
        {
            Name = name;
            Description = description;
            HistoryText = history;
            SoundFrequency = frequency;
        }

        public virtual void Sound()
        {
            Console.Beep(SoundFrequency, 500);
        }

        public virtual void Show()
        {
            Console.WriteLine("Назва інструмента: " + Name);
        }

        public virtual void Desc()
        {
            Console.WriteLine("Опис: " + Description);
        }

        public virtual void History()
        {
            Console.WriteLine("Історія: " + HistoryText);
        }
    }


    class Violin : MusicalInstrument
    {
        public Violin()
            : base(
                "Скрипка",
                "Струнний смичковий музичний інструмент.",
                "Скрипка виникла в Італії у XVI столітті.",
                880)
        { }
    }

    class Trombone : MusicalInstrument
    {
        public Trombone()
            : base(
                "Тромбон",
                "Мідний духовий музичний інструмент.",
                "Тромбон з'явився в XV столітті в Європі.",
                440)
        { }
    }

    class Ukulele : MusicalInstrument
    {
        public Ukulele()
            : base(
                "Укулеле",
                "Невеликий струнний інструмент, схожий на гітару.",
                "Укулеле походить з Гаваїв у XIX столітті.",
                660)
        { }
    }

    class Cello : MusicalInstrument
    {
        public Cello()
            : base(
                "Віолончель",
                "Струнний смичковий музичний інструмент низького регістру.",
                "Віолончель з'явилася в XVI столітті.",
                220)
        { }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            MusicalInstrument[] instruments =
            {
                new Violin(),
                new Trombone(),
                new Ukulele(),
                new Cello()
            };

            foreach (var instrument in instruments)
            {
                instrument.Show();
                instrument.Desc();
                instrument.History();
                instrument.Sound();
                Console.WriteLine();
            }

            Console.ReadLine();
        }
    }
}

