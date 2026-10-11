namespace PromTrainer
{

    public enum PromClass
    {
        Undefined = 0,
        GermanTv = 1,
        GermaPolitics = 2,
        Hollywood = 3,
        World = 4
    }

    public class Person
    {
        public int Id { get; set; }
        public string Sex { get; set; }             // "male" / "female"
        public string Name { get; set; }            // voller Name
        public DateTime? Birthday { get; set; }     // nullable, falls Zellen leer/ungültig
        public int? Age { get; set; }               // nullable, falls Zellen leer/ungültig
        public string Nationality { get; set; }     // z. B. "deutsch", "österreichisch", ...        
        public PromClass PromClass{ get; set; }     // z. B. 1,2,3 etc...

        public Bitmap? Image1 { get; set; } = null;
        public Bitmap? Image2 { get; set; } = null;

        public void MakeGerman()
        {
            if (Sex == "male") Sex = "Mann"; // "♂";
            if (Sex == "female") Sex = "Frau"; // "♀)";
            Nationality = Nationality[0].ToString().ToUpper() + Nationality.Substring(1);
        }

        public override string ToString()
            => $"[{Id}] • {Name} • ({Sex}) • {Birthday:dd.MM.yyyy} • {Age} • {Nationality}";

        public string UiString()
    => $"{Name} • ({Sex}) • {Birthday:dd.MM.yyyy} • {Age}J. • {Nationality}";

        //public static implicit operator Person(Person v)
        //{
        //    throw new NotImplementedException();
        //}
    }
}