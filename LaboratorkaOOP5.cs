using System;
namespace TaxesApp
{
    public interface IParent
    {
        string Info();     
        double Tax();      
    }
    public class Child1 : IParent
    {
        private double pole1_; 
        private double pole2_; 
        public double Pole1
        {
            get { return pole1_; }
            set
            {
                if (value >= 0)
                    pole1_ = value;
                else
                    pole1_ = 0;
            }
        }
        public double Pole2
        {
            get { return pole2_; }
            set
            {
                if (value > 0)
                    pole2_ = value;
                else
                    pole2_ = 1;
            }
        }
        public Child1(double income, double percent)
        {
            Pole1 = income;
            Pole2 = percent;
        }
        public string Info()
        {
            return $"Фізична особа,  Дохід: {Pole1:F2} грн, Ставка: {Pole2:F2}%";
        }
        public double Tax()
        {
            return Pole1 * Pole2 / 100;
        }
    }
    public class Child2 : IParent
    {
        private double pole3_;
        private double pole4_; 
        private double pole5_; 
        private double pole6_; 
        public double Pole3
        {
            get { return pole3_; }
            set { pole3_ = value >= 0 ? value : 0; }
        }
        public double Pole4
        {
            get { return pole4_; }
            set { pole4_ = value >= 0 ? value : 0; }
        }
        public double Pole5
        {
            get { return pole5_; }
            set { pole5_ = value >= 0 ? value : 0; }
        }
        public double Pole6
        {
            get { return pole6_; }
            set { pole6_ = value > 0 ? value : 1; }
        }
        public Child2(double revenue, double cost, double extra, double percent)
        {
            Pole3 = revenue;
            Pole4 = cost;
            Pole5 = extra;
            Pole6 = percent;
        }
        public string Info()
        {
            return $"Юридична особа,  Виручка: {Pole3:F2} грн " +
                   $"Собівартість: {Pole4:F2} грн " +
                   $"Додаткові витрати: {Pole5:F2} грн " +
                   $"Ставка: {Pole6:F2}%";
        }
        public double Tax()
        {
            double profit = Pole3 - Pole4 - Pole5;
            return profit * Pole6 / 100;
        }
    }
    class LaboratorkaOOP5
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();

            for (int i = 0; i < 5; i++)
            {
                IParent obj;

                int type = rnd.Next(2); // 0 або 1

                if (type == 0)
                {
                    double income = rnd.Next(10000, 100000);
                    double percent = rnd.Next(5, 25);

                    obj = new Child1(income, percent);
                }
                else
                {
                    double revenue = rnd.Next(50000, 200000);
                    double cost = rnd.Next(10000, 50000);
                    double extra = rnd.Next(5000, 20000);
                    double percent = rnd.Next(10, 30);

                    obj = new Child2(revenue, cost, extra, percent);
                }
                Console.WriteLine(obj.Info());
                Console.WriteLine($"Податок: {obj.Tax():F2} грн");
            }
        }
    }
}